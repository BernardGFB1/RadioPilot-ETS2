# RadioPilot 2.2 for Euro Truck Simulator 2

[Polska instrukcja](docs/README.pl.md) · Windows 10/11 x64 · English / Polski

**Choose Code → Download ZIP, extract the whole archive and run `RadioPilot.exe` in the top folder.** Keep the `files` folder next to it. The Windows app is ready to run.

Tap one button on your steering wheel to switch between ETS2 radio and Spotify or Apple Music. Your usual radio buttons follow the selected source. RadioPilot controls the desktop player through Windows and leaves your radio stations in `live_streams.sii` alone.

![RadioPilot controls and wheel mapping](docs/controls.png)

## First drive

1. Connect your wheel and set it up in ETS2. Save your profile, then close the game.
2. Launch RadioPilot from a writable folder. [Pick your language](docs/language.png), **English** or **Polski**, and confirm. The initial selection follows the Windows display language, with English as the fallback. Use the globe in the title bar to change it later.
3. In **Settings**, select the same profile and controller you use in ETS2. If detection fails, browse to the profile’s `controls.sii` and the game’s `bin\win_x64\eurotrucks2.exe`. You can skip installation with **Later**.
4. Check the four radio controls. For missing bindings, choose **Start setup**, click **Assign** and press the corresponding button or D-pad direction. Choose a separate unused button for **Switch source**. Press Esc to cancel an assignment.
5. With ETS2 closed, choose **Install in ETS2** and review the changes. RadioPilot backs up `controls.sii` alongside the original, updates four radio bindings in that profile and copies `RadioPilotInput.dll` to `bin\win_x64\plugins`. Enable SDK plugins if the game prompts you.
6. In **Controls**, use **Test buttons** to check the inputs, then end the test. Play a song in the Windows app, pause it and pick the same player in RadioPilot. Minimize RadioPilot to the system tray.
7. Launch ETS2, start a station and try switching while parked. The wheel starts in radio mode. Keep the game in focus and release the other buttons before switching.

| Wheel input | ETS2 radio | Spotify or Apple Music |
| --- | --- | --- |
| Tap source | Switch to music | Switch to radio |
| Previous / next | Change station | Change track |
| Volume up / down | Adjust radio | Adjust app volume in the Windows mixer |
| Hold source for 1 second, then release | Toggle radio | Play or pause |
| Hold source for 2 seconds, then release | Toggle radio only | Toggle radio without changing controls |

**Both sources playing or both silent?** Hold the source button for two seconds and release it. The game exposes a radio toggle command without reporting whether a station is playing. Using the in-game menu can put the two sources out of sync.

## Compatibility and troubleshooting

- Requires .NET Framework 4.8, 64-bit ETS2 and a DirectInput controller. The Logitech G923 was tested in-game with the original controls. Additional mappings were tested with synthetic profiles. Check your wheel in `joy.cpl` if it is missing.
- Up to 128 buttons and four four-way D-pads are supported on one controller. The source switch needs a regular button. Axes and button combinations are unsupported. Choose a button free of other shortcuts.
- Use the local Windows Spotify or Apple Music app. Browser playback and remote Spotify Connect devices are unsupported. Player metadata and commands depend on the Windows media session. The overlay works best in borderless windowed mode.
- If the game or Steam Cloud changes your bindings, close ETS2 and reload the profile. Check `game.log.txt` for `[RadioPilot] Source switch v2 ready`. A different plugin binary will not be overwritten. Use the original package to remove it first.
- Upgrading from 2.1? Close the old copy in the system tray first. To keep your preferences, copy your own `ustawienia.xml` next to the new executable before launch. The plugin is unchanged from 2.1.
- Settings stay in `ustawienia.xml` next to the executable. It contains local paths and controller identifiers. Keep it private. RadioPilot uses the player already signed in on your computer.

## Remove the integration

Close ETS2. Select the matching profile and wheel in **Settings** and choose **Disconnect profile**. RadioPilot backs up the current state, removes its conditions from the bindings and removes the matching plugin when no other detected profile needs it. Check custom profile locations separately. If needed, restore the original `controls.sii` from its timestamped `.bak` file while the game is closed.

## Build from source

Install Visual Studio 2022 Build Tools with MSVC x64, MSBuild, Roslyn, Windows SDK with Windows.winmd, .NET Framework 4.8 and Windows PowerShell. Extract [SCS SDK 1.17](https://download.eurotrucksimulator2.com/scs_sdk_1_17.zip) into `source\build\sdk` so it contains `include\scssdk_input.h` and `sdk_license.txt`.

Run `source\build.cmd` to build into `source\build\package` and run the logic, profile and plugin tests. Run `source\build\WindowTest.exe` in a Windows desktop session for the UI tests. The SDK license is included in `files\sdk_license.txt`.

The [ETS2 input conditions](https://modding.scssoft.com/wiki/Documentation/Engine/Advanced_input_configuration) and SCS Input SDK plugin route wheel controls. If RadioPilot stops sending updates, the plugin returns control to ETS2 after 1.5 seconds. Audio stays in the media player.

RadioPilot is an independent community project.
