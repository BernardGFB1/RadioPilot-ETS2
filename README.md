<h1 align="center">RadioPilot for Euro Truck Simulator 2</h1>

<p align="center">
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/latest"><img alt="Latest version" src="https://img.shields.io/github/v/release/BernardGFB1/RadioPilot-ETS2?style=flat-square&amp;label=release&amp;color=0b5aa6&amp;labelColor=25282b"></a>
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases"><img alt="Total release downloads" src="https://img.shields.io/github/downloads/BernardGFB1/RadioPilot-ETS2/total?style=flat-square&amp;label=downloads&amp;color=256966&amp;labelColor=25282b"></a>
</p>

<p align="center">
  Switch between ETS2 radio and <strong>Spotify</strong> or <strong>Apple Music</strong> with one button on your steering wheel.<br>Use the same D-pad to change stations, skip tracks and adjust volume.
</p>

<p align="center">
  <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/latest"><img src="docs/download-en.png" width="256" alt="Download the latest RadioPilot release for Windows"></a>
</p>

<p align="center">
  Windows 10 / 11 x64 &nbsp;·&nbsp; <a href="https://github.com/BernardGFB1/RadioPilot-ETS2/releases/download/v3.1.0/RadioPilot-3.1.zip">Direct ZIP (v3.1.0)</a> &nbsp;·&nbsp; <a href="docs/README.pl.md">Polski</a>
</p>

Under **Assets**, choose the **RadioPilot** ZIP. Extract the entire archive and run **`RadioPilot.exe`**. Keep the `files` folder next to it.


## What happens when you press →?

| ETS2 radio · Next station | Spotify or Apple Music · Next track |
| :---: | :---: |
| [![The ETS2 radio sign is blue and D-pad right selects the next station](docs/radio-en.png)](docs/radio-en.png) | [![The Spotify sign is blue and D-pad right skips to the next track](docs/music-en.png)](docs/music-en.png) |

The **blue sign** is the source of your wheel controls. The grey sign shows which button switches to it. The input you are pressing lights up in **yellow**.

On this Logitech G923, **Button 1** switches sources. Pick any free button on your own Logitech wheel. The screenshots use a sample profile and track. Click either image to enlarge it.


## Set up your wheel

1. **Save your ETS2 profile.** Connect the wheel, configure it in the game and exit ETS2. If you have an older copy of RadioPilot running, close it from the system tray.
2. **Choose a language.** RadioPilot suggests [English or Polish](docs/language.png) based on your Windows display language. Use the globe in the title bar to change it later.
3. **Select the profile and wheel you drive with.** If detection fails, browse to your profile’s `controls.sii` and the game’s `bin\win_x64\eurotrucks2.exe`. Choose **Later** to skip this step and return through **Settings**.
4. **Check the four radio buttons.** For missing bindings, choose **Start setup**, click **Assign** and press a button or D-pad direction. Choose a separate free button for **Switch source**. Press Esc to cancel an assignment.
5. **Choose Install in ETS2** with the game closed. Review the changes before confirming. RadioPilot backs up `controls.sii` next to the original, updates the four radio controls for that profile and copies `RadioPilotInput.dll` to `bin\win_x64\plugins`. Your station list in `live_streams.sii` stays intact.

<p align="center">
  <a href="docs/setup-en.png"><img src="docs/setup-en.png" width="640" alt="RadioPilot settings with a Steam profile, the G923 source button and the Install in ETS2 option"></a>
</p>


## First drive

- In **Controls**, select **Test buttons** and press each control. It should light up in yellow. End the test before driving.
- Play a song in the Spotify or Apple Music desktop app and pause it. Choose that player in RadioPilot, then minimize RadioPilot to the system tray.
- Launch ETS2, enable SDK plugins if prompted and start a station. The wheel starts in radio mode. While parked, keep ETS2 in focus, release the other controls and tap your source button.

| Wheel input | ETS2 radio | Spotify or Apple Music |
| --- | --- | --- |
| Tap 'source' | Switch to music | Switch to radio |
| Previous / next | Change station | Change track |
| Volume up / down | Adjust radio | Adjust app volume in the Windows mixer |
| Hold 'source' for 1 second, then release | Toggle radio | Play or pause |
| Hold 'source' for 2 seconds, then release | Toggle radio only | Toggle radio without changing controls |

**Both sources playing or both silent?** Hold the source button for two seconds and release it. The game exposes a radio toggle command without reporting whether a station is playing. After you change the radio in the in-game menu, the sound may not match the blue sign in RadioPilot.


Hold a volume button to repeat the adjustment. Choose a step of 2, 5 or 10 percentage points in **Settings**. RadioPilot changes the selected app’s volume in the Windows mixer.


## Compatibility and support

- The app requires .NET Framework 4.8, 64-bit ETS2 and a DirectInput controller. The Logitech G923 was tested in ETS2. Additional mappings were tested with sample profiles.
- Up to 128 buttons and four four-way D-pads are supported on one controller. The source switch needs a regular button. Axes and button combinations are unsupported. Choose a button free of other shortcuts.
- Use the local Windows Spotify or Apple Music app. Browser playback and remote Spotify Connect devices are unsupported. Player metadata and commands depend on the Windows media session. The overlay works best in borderless windowed mode.
- If the game or Steam Cloud changes your bindings, close ETS2 and reload the profile. Check `game.log.txt` for `[RadioPilot] Source switch v2 ready`. A different plugin binary will not be overwritten. Use the original package to remove it first.
- Upgrading from 2.1 or 2.2? Close the old copy in the system tray first. To keep your preferences, copy your own `ustawienia.xml` next to the new executable before launch. Versions 2.1, 2.2 and 3.1 use the same plugin.
- Settings stay in `ustawienia.xml` next to the executable. It contains local paths and controller identifiers. Keep it private. RadioPilot uses the player already signed in on your computer.

<details>
<summary>My wheel or profile is missing</summary>

If you see the [empty controls screen](docs/controls.png) message, check the wheel in Windows with `joy.cpl`. Select it in ETS2, save your profile and close the game. Choose **Settings → Reload** in RadioPilot. If you have several devices, select the correct one at the top.

</details>

<details>
<summary>Remove the integration or recover a backup</summary>

Close Euro Truck Simulator 2. Select the matching profile and wheel in **Settings** and choose **Disconnect profile**. RadioPilot backs up the current state, removes its conditions from the bindings and removes the matching plugin when no other detected profile needs it. Check custom profile locations separately. If needed, restore the original `controls.sii` from its timestamped `.bak` file while the game is closed.

</details>

[Report a problem](https://github.com/BernardGFB1/RadioPilot-ETS2/issues/new) with your wheel model, RadioPilot version and steps to reproduce it. Please leave out your settings file and private profile paths.


## Build from source

Install Visual Studio 2022 Build Tools with MSVC x64, MSBuild, Roslyn, Windows SDK with Windows.winmd, .NET Framework 4.8 and Windows PowerShell. Extract [SCS SDK 1.17](https://download.eurotrucksimulator2.com/scs_sdk_1_17.zip) into `source\build\sdk` so it contains `include\scssdk_input.h` and `sdk_license.txt`.

Run `source\build.cmd` to build into `source\build\package` and run the logic, profile and plugin tests. Run `source\build\WindowTest.exe` in a Windows desktop session for the UI tests. The SDK license is included in `files\sdk_license.txt`.

The [ETS2 input conditions](https://modding.scssoft.com/wiki/Documentation/Engine/Advanced_input_configuration) and SCS Input SDK plugin route wheel controls. If RadioPilot stops sending updates, the plugin returns control to ETS2 after 1.5 seconds. Audio stays in the media player.

RadioPilot is an independent community project.
