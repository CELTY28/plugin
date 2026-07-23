# Client installation instructions for makas_hud.lua

1. Requirements on client (players):
   - Assetto Corsa with Custom Shaders Patch (CSP) installed (Content Manager recommended).
   - CSP must support `ac.onLuaMessage` and `ac.decodeJson` (CSP version that supports Lua messaging).

2. Installation (on each player's machine):
   - Copy `makas_hud.lua` to your CSP lua script folder, e.g.:
     <AssettoCorsaInstallFolder>\extension\lua\
   - Copy `makas_logo.png` to the CSP UI image folder (or accessible path mentioned in script):
     <AssettoCorsaInstallFolder>\extension\lua\ui\makas_logo.png
   - Restart Assetto Corsa / CSP.

3. Test:
   - Connect to the server. When you perform an overtake, server will send a `makas_update` message to your client and the HUD popup and counter should appear.

Notes:
- If players use Content Manager and different CSP installation paths, adjust the path accordingly.
- If ac.drawImage cannot find the image, put the image in the standard CSP UI folder or full path.
