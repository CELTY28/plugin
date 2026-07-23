# Client installation instructions for makas_hud.lua (updated)

1. Requirements on client (players):
   - Assetto Corsa with Custom Shaders Patch (CSP) installed (Content Manager recommended).
   - CSP must support `ac.onLuaMessage` and `ac.decodeJson` (CSP version that supports Lua messaging).

2. Installation (on each player's machine):
   - Copy `makas_hud.lua` to your CSP lua script folder, e.g.:
     <AssettoCorsaInstallFolder>\extension\lua\makas_hud.lua

   - Copy your logo image file (PNG recommended, transparent background) to:
     <AssettoCorsaInstallFolder>\extension\lua\ui\makas_logo.png

   - Optional: Create a config file to customize HUD (extension/lua/makas_hud_config.json)
     Example JSON content:
     {
       "logoPath": "ui/makas_logo.png",
       "logoSize": 64,
       "cornerX": 20,
       "cornerY": 20,
       "scale": 1.0,
       "showTop": true,
       "popupDuration": 3.0
     }

   - Restart Assetto Corsa / CSP.

3. Notes:
   - The HUD script avoids clickable elements (no links).
   - Popup auto-disappears. If you want it shorter/longer, edit popupDuration in the config.
   - If the logo doesn't appear, ensure the path in config matches the file location.
