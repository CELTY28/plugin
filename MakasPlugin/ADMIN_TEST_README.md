# Quick deploy notes (added admin test command)

I added a small admin command `/makastest` to help test the client HUD without needing actual overtakes.

Usage (in-game, as admin or via server console):
- `/makastest` -> shows a +10 hud popup for the caller.
- `/makastest 5` -> shows a +5 hud popup for the caller.
- `/makastest 10 all` -> broadcasts a HUD popup to all connected clients (+10).

If you don't have admin privileges in-game, you can still run the command from RCON or the server console if your server setup supports it.
