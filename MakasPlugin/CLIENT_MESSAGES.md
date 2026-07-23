# Server-side changes for CSP messages and client HUD support (updated)

1) Ensure client messages enabled in server config (extra_cfg.yml or server Extra section):

Extra:
  EnableClientMessages: true
  EnableUdpClientMessages: false

2) What I changed in the plugin (summary):
- AI cars are now considered for overtakes (so passing AI gives points).
- Crash detection added: big instant speed drop resets player's points (configurable).
- Plugin no longer broadcasts score changes to server chat; only the player's client receives HUD updates (CSPLuaMessage).
- Client HUD script redesigned, animated border, persistent corner total, popup animations. Clients must install makas_hud.lua and logo.
- Added config options (MakasConfiguration) for crash behavior and distances.

3) Deploy:
- git pull
- dotnet build -c Release
- dotnet publish -c Release -r <your-rid> (optional)
- Copy publish files to <AssettoServerBase>/plugins/MakasPlugin/
- Ensure players install client files and CSP is up-to-date.
