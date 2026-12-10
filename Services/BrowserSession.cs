using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services;

public sealed class BrowserSession(IJSRuntime js)
{
    private const string StorageKey = "eventease.session.v1";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public SessionData? Current { get; private set; }
    public bool IsLoaded { get; private set; }
    public string? Error { get; private set; }

    public async Task LoadAsync()
    {
        Error = null;
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            var data = json is null ? null : JsonSerializer.Deserialize<SessionData>(json, JsonOptions);
            if (json is not null && (data is null || !IsValid(data)))
            {
                throw new JsonException("Invalid stored session.");
            }

            Current = data;
            IsLoaded = true;
        }
        catch (JsonException)
        {
            Current = null;
            IsLoaded = false;
            Error = "The saved session is invalid. Clear local data to start again.";
        }
        catch (JSException)
        {
            Current = null;
            IsLoaded = false;
            Error = "Browser storage is unavailable. Check your browser settings and try again.";
        }
    }

    public async Task<bool> RegisterAsync(int eventId, RegistrationInput input)
    {
        if (!IsLoaded)
        {
            throw new InvalidOperationException("The session must be loaded before registration.");
        }

        var profile = new RegistrationInput { Name = input.Name.Trim(), Email = input.Email.Trim() };
        if (EventCatalog.Find(eventId) is null || !Validator.TryValidateObject(profile, new ValidationContext(profile), null, true))
        {
            throw new ArgumentException("The event and registration details must be valid.");
        }

        var registrations = Current?.Registrations.ToList() ?? [];
        if (!registrations.Exists(registration => registration.EventId == eventId))
        {
            registrations.Add(new Participation(eventId, false));
        }

        return await SaveAsync(new SessionData(profile.Name, profile.Email, registrations));
    }

    public async Task<bool> SetAttendanceAsync(int eventId, bool attended)
    {
        if (!IsLoaded || Current is null || !Current.Registrations.Exists(registration => registration.EventId == eventId))
        {
            throw new InvalidOperationException("Register for the event before changing attendance.");
        }

        var registrations = Current.Registrations
            .Select(registration => registration.EventId == eventId ? registration with { Attended = attended } : registration)
            .ToList();
        return await SaveAsync(Current with { Registrations = registrations });
    }

    public async Task<bool> ClearAsync()
    {
        Error = null;
        try
        {
            await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
            Current = null;
            IsLoaded = true;
            return true;
        }
        catch (JSException)
        {
            Error = "Could not clear browser storage. Check your browser settings and try again.";
            return false;
        }
    }

    private async Task<bool> SaveAsync(SessionData data)
    {
        Error = null;
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(data, JsonOptions));
            Current = data;
            return true;
        }
        catch (JSException)
        {
            Error = "Could not save your changes in this browser. Check your browser settings and try again.";
            return false;
        }
    }

    private static bool IsValid(SessionData data)
    {
        var profile = new RegistrationInput { Name = data.Name, Email = data.Email };
        return Validator.TryValidateObject(profile, new ValidationContext(profile), null, true)
            && data.Registrations is not null
            && data.Registrations.All(registration => registration is not null && registration.EventId > 0)
            && data.Registrations.Select(registration => registration.EventId).Distinct().Count() == data.Registrations.Count;
    }
}

public sealed record SessionData(string Name, string Email, List<Participation> Registrations);
public sealed record Participation(int EventId, bool Attended);
