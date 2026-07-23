# Server-side changes for CSP messages and client HUD support

1) Enable client messages in server config (extra_cfg.yml or server config Extra section):

Extra:
  EnableClientMessages: true
  EnableUdpClientMessages: false

2) The plugin will now send LuaMessage JSON payloads to clients when makas is detected.

3) Client-side makas_hud.lua will listen to these messages and display the HUD elements (logo, popup, total).

4) Ensure players install the client-side files as described in client/INSTALL_CLIENT.md
