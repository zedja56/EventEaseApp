# EventEase

EventEase is a Blazor event-browsing demo. Registration, the user session, and
self-reported attendance are stored only in the current browser profile. They
are not sent to an organizer and are not shared across devices. Anyone with
access to that browser profile can see or change them; use **My events** to
clear the local data. One profile is shared by all registrations in that
browser. Open tabs do not synchronize live; reload before making changes in
another tab to avoid overwriting newer data.

The demo has no authentication, central registration database, or verified
check-in. It is not suitable for real event registration or sensitive data
without those features and an appropriate privacy and security review.

## Run

From this directory, install the .NET 10 SDK and run:

```powershell
dotnet run --launch-profile http
```

Open the address printed by the application, normally
`http://localhost:5182`. From the workspace root, VS Code's **Launch EventEase**
debug configuration also builds and starts the app.

## Publish

```powershell
dotnet publish -c Release -o .\publish
dotnet .\publish\EventEase.dll
```

The deployment host must support ASP.NET Core 10 and interactive server
connections. Configure HTTPS and the host's listening address for the target
environment.
