# Version 1.1.4
Since the version 0.6.1 of the game, the empty none.bat file uncensors 100% of the game. The tool now detects if the game version is 0.6.1 or newer and it will skip the modification of game assets.
This tool is not necessary anymore, but I'll keep it for archival purposes and in case in the future modifying the game's assets is required.

## New Features:
- **Disabled the modification of game assets by default:** If the unity bundle's last modification date is newer than 23/12/2026 (v0.6.1+) the file is not touched.

## Key Improvements
- **Added the option to force the modification of the game assets:** The argument -f or --force will force the patching of the unity bundle regardless of the last modification date of the file.