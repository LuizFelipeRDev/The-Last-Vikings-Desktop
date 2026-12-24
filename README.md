# The Last Vikings — desktop port

A native PC port of **The Last Vikings** (Android, MonoGame/XNA), built from the
game's own .NET assemblies.

This is a **personal-use project**, created to help with some of my own work and
studies. The Android IL was decompiled to C# and retargeted to **MonoGame
3.8.6.1 DesktopGL** on **.NET 8**, so the game runs as a normal desktop
executable instead of inside an emulator.

> *The Last Vikings* and all of its art, audio, text, and code are
> © Springloaded. The repository does not include the game, the APK, or
> extracted assets. You must own a copy of the game; do not redistribute the
> port or its content without permission.

## How it works

The port keeps the original game logic and replaces only the platform layer:

1. `tools/Prepare-Content.ps1` unpacks the APK and copies `assets/Content` into
   `extracted/`, creating the OGG music copies used by the desktop build.
2. The game's .NET assemblies are decompiled to C# with `ilspycmd` and compiled
   as SDK-style projects against MonoGame DesktopGL; the old MonoAndroid project
   files are not used.
3. `SEngine.Input.TouchInput` turns the left mouse button (plus the keyboard
   shortcuts) into the touch gestures the original UI expects, so the menus, map
   and battles keep working without a rewrite.
4. Everything that needs a server or a mobile store (IAP, ads, analytics,
   Google Play Games, Facebook, cloud saves, PvP) is stubbed in
   `src/Platform.Desktop`; the call sites in the game code stay untouched.
5. Saves keep the original encrypted `Viking_DataFile11` format, so an Android
   save can be copied straight into the desktop save folder.

## Status

Working on Windows (validated):

- splash screen, intro cutscene and skip button
- title screen, campfire main menu and tutorial
- mouse input for the touch-driven UI (tap and drag/swipe)
- raid map, solo-adventure setup and the opening sea-battle tutorial
  (hold-to-row)
- save creation and loading in the original encrypted save format
- music (via generated OGG copies) and sound effects
- windowed mode, resizable window, `F11` fullscreen

Platform services that have no desktop equivalent are intentionally stubbed:

- Google Play / App Store purchases (IAP)
- ads, analytics, Google Play Games, Facebook and the Spring social backend
- cloud saves and the online/PvP backend

The game is expected to be playable offline. Online-only features will fail or
show their normal "not signed in" states.

## Monetization audit

Every HackSilver cost, real-money pack and rewarded-ad location (with exact
amounts, prices and reward tables) is catalogued in
[`PESQUISA-MONETIZACAO.md`](PESQUISA-MONETIZACAO.md). It also lists
the desktop hooks needed to replace IAP and ads in a standalone build.

## Requirements

- Windows 10/11 (the code is portable, but only Windows has been tested)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- the original APK (for the game content)
- optional: [ffmpeg](https://ffmpeg.org/) with `libvorbis` support, used once
  to convert the APK's MP3 music to Ogg Vorbis

## Setup

1. Put the APK in the repository root. The default name expected by the script
   is:

   ```text
   The+Last+Vikings_1.4.0_APKPure.apk
   ```

2. Extract the content and generate the desktop music files:

   ```powershell
   pwsh -File tools\Prepare-Content.ps1
   ```

   This writes `extracted\assets\Content\*` and creates `.ogg` copies next to
   the original `.mp3` tracks. The build only ships the OGG copies because
   MonoGame DesktopGL's `Song` implementation cannot stream MP3.

3. Build:

   ```powershell
   pwsh -File tools\Build.ps1
   ```

   or directly:

   ```powershell
   dotnet build src\TinyNiceVikings\TinyNiceVikings.csproj -c Release
   ```

4. Run:

   ```powershell
   pwsh -File tools\Run.ps1
   ```

   The executable is placed at
   `src\TinyNiceVikings\bin\Release\net8.0\TinyNiceVikings.exe` and can be
   launched directly. Keep the `Content` folder next to it.

## Controls

| Input | Action |
| --- | --- |
| Mouse | Acts as a finger: click buttons, drag to swipe/scroll |
| Space | Click / tap at the mouse cursor |
| Space (sea battle) | Hold the ROW button |
| Q | Fire weapon (sea and beach battles) |
| E (sea battle) | Enter the city when a port is in the clickable area |
| Click / E / Q / Space (gate) | Hit the gate target without aiming |
| Left / Right | Move the town shop focus, then previous / next town screen |
| E (town) | Open the focused shop or town target (pier ship, Loot Cave or owl on Options) |
| Arrows (panel) | Move the gold focus reticle between the panel buttons |
| E (panel) | Activate the focused button |
| Delete (panel) | Unequip an active weapon / equip a reserve weapon |
| Up / Down | Scroll a vertical panel (hero details, map, weapon lists) |
| A / D | Drag the screen sideways (free scrolling) |
| Escape / Right-click | Back / close menu (also skips the intro cutscene) |
| F11 | Toggle fullscreen |
| F1 | Open / close the input configuration overlay (gamepad and remapping) |
| Gamepad left stick | Move the on-screen pointer (when enabled in F1) |
| Gamepad D-pad | Arrow keys: move the focus reticle / browse town screens |
| Gamepad Start (default) | Open / close the town shortcut (`+`) menu (remappable) |
| Gamepad A (default) | Click at the on-screen pointer (remappable) |
| Gamepad B | Back / cancel (Esc) - fixed |
| Gamepad RT (default) | Interact / confirm (E) (remappable) |
| Gamepad LT (default) | Fire weapon (Q) (remappable) |
| Gamepad Y (default) | Hold Space / ROW in sea battle (remappable) |
| P | Debug pause |
| S | Debug speed up |
| Enter | Debug skip |
| I | Add inventory |
| R | Debug rotate |
| B | Debug toggle tracker claimed |

The original game has no keyboard movement: it is a touch game. Mouse drags are
translated into the same swipe gestures the Android build used. Space emulates a
tap at the cursor. In the town, `Left` and `Right` first move a pulsing gold
reticle between the physical shops of the current screen and only switch screens
at the edges; `E` opens the marked shop. On the pier screen the gold reticle
automatically frames the ship, and `E` opens the raid route menu with the
keyboard or controller instead of requiring the mouse or virtual pointer.
On the Options screen the gold reticle appears on arrival and marks the Loot
Cave and the available owls; all four arrow keys move it in the pressed
direction and `E` activates the focused target. Hidden, disabled or offline-only
owls are skipped, and `Left`/`Right` only switch screens when no target lies in
that direction. `Up`/`Down` scroll vertical panels, so
the town can be browsed without holding the mouse. `A` and `D` still emulate the
horizontal drag for free scrolling.

The `+` shortcut menu in the top-right of the town lists the destinations that
are unlocked on the current save (pier, boat shop, recruit shop, Loot Cave,
vault, merchant, Barry and HackSilver). `Start` on the controller opens and
closes that same menu in the states where the `+` icon is on screen. While it is
open the arrow keys / D-pad move a gold lock-in reticle from entry to entry —
the same corner brackets used by the town and panel focus, with the text in
bright gold — and `E` (or `RT`)
opens the highlighted entry. `Esc`, `B` or `Start` close the menu again, and
behind it the town is neither dragged nor re-focused.

Inside a shop or panel the arrow keys move the gold reticle between the panel
buttons and `E` confirms the focused one (open, buy, equip or merge). `Delete`
is the alternative action where it exists: it unequips an active weapon or
equips a reserve weapon in the first compatible empty slot. `Shift`+`Up`/`Down`
remains a fine vertical drag. Moving the mouse hides the reticle. This works in
the travelling merchant, recruitment, hero selection/view, weapon assignment,
potion tavern, boat yard, shop hints, gold exchange, HackSilver purchase,
alchemist, weapon merge and premium currency panels. In weapon assignment the
reserve rack scrolls on its own to keep the focused icon fully inside the frame,
and in hero selection/view the hero list scrolls the same way to follow the
focused hero, including the last row fully inside the frame.
The same focus works on the boat departure (raid route) menu: the arrow keys
move the reticle between the available route icons — Solo Adventure, Dailies,
Missions, Ghost Merchant, Multiplayer and World Boss — and `E` selects the
focused one. Locked or hidden icons are skipped. The back button can also be
focused and confirmed with `E`.

The full key list is also available in [`CONTROLES-TECLADO.md`](CONTROLES-TECLADO.md).

Press `F1` to open a simple **Input Configuration** overlay. Its first option
toggles gamepad support (`USE CONTROLLER: ON/OFF`). The five rows below remap
the action buttons and name what each one does: `CLICK AT POINTER`,
`INTERACT / CONFIRM (E)`, `FIRE WEAPON (Q)`, `SPACE / ROW (NAVIGATION)` and
`OPEN TOWN MENU`. Click a row and press `A`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`
or `Start`; if the button already belongs to another action, the two swap. `B`
always stays Back/Cancel (`Esc`), and `B` or `Esc` cancels a remap in progress.
The controller toggle
and the mapping are stored in `InputConfig.txt` in the same folder as the save
and do not change the save format; old files without the `fire` key stay
readable and get a free button for firing. When enabled, a connected Xbox
controller draws a gold crosshair: the left stick moves it, `A` (default)
clicks at it, `B` goes back (`Esc`), `RT` (default) interacts / confirms (`E`),
`LT` (default) fires (`Q`) and `Y` (default) holds `Space` / the ROW button in
sea battle. The D-pad mirrors the arrow keys, so it moves the keyboard focus
reticle and browses the town screens exactly like `Left`/`Right`/`Up`/`Down`.
The overlay lists this mapping. While the overlay is open, clicks, touches,
keyboard actions and controller buttons are consumed so the screen behind it
does not react.

PC battle shortcuts:

- In the sea battle, hold `Space` to work the ROW button (release it to choose
  the option) and press `Q` (or `LT` on the controller) to fire. When a port
  enters the clickable area, `E` (or `RT` on the controller) enters that city;
  firing no longer triggers the city by accident.
- In the beach battle, the town gate has spinning targets. Any click or press
  of `Space`, `E` or `Q` (or `LT` on the controller) hits the next target
  without having to aim at it.

## Desktop balance changes

- **Auto-fire:** no longer reduces hero XP. A sea raid finished with auto-fire
  off grants a **+10% XP** bonus, shown on the results screen.
- **Stamina:** rewarded ads are gone, so sea and land battles both offer a
  HackSilver bar refill when stamina is too low. It costs **2 HS per stamina
  point** (minimum **20 HS**) and always restores at least 10 points, so a refill
  usually runs **20–70 HS**.
- **Black Hand:** the gold ball costs **50 HS** and pays **450/500/550 gold**.
  The resource ball now lets you pick wood, nails, rope or cloth before paying:
  tapping it opens a `SELECT` picker and the price is **120 HS for 80 units**
  (1.5 HS per unit) instead of the old random roll for 100 HS; closing the
  picker with `BACK` charges nothing. Legacy saves that still hold the old
  3,000–5,000 predictions are repaired
  when Barry opens, so the old payout cannot happen again. The ghost merchant
  is no longer permanently available: claiming the daily reward grants **+1
  appearance**, and every **10 stamina** spent in sea or land battles grants
  another (the remainder carries over). Entering the ship spends one appearance
  and saves immediately; each visit lets you buy only one of the three chests,
  and after the reward you return to the pier. With none left, the route icon
  is locked, the quick-link
  disappears and the `GHOST MERCHANT` resource buttons are hidden. Legacy saves
  start with 0 appearances; the first-visit tutorial grants one if the counter
  is empty.
- **Loot Cave:** a spin costs **50 gold**. The **250 gold** prize has a **3%**
  chance, and the **6th spin** grants **20 HS (70%)**, **30 HS (20%)** or
  **60 HS (10%)** instead of the rolled prize (otherwise it gives 2/4/8
  resources). The cave banks spins: each stamina point spent in a sea or land
  battle adds one spin (up to twelve), and claiming the daily reward fills it.
  A bar in the stamina style at the top of the cave shows the stored spins, one
  segment per spin, and stays saved until spent; it stops filling at the cap.
  When the bank is empty the spin button is disabled (`CAVE RECHARGING`), so the
  loop is raid → up to 12 spins → raid, with HS paid on the 6th and 12th spins.
- **Travelling merchant:** the shop opens every day after 3 raids attempted;
  the weekly hero box is still Thursday–Sunday (UTC). The first FTB pack is the
  **Wolf pet** at 10 land-battle wins (500 gold, 400 hero souls and 600 HS).
  After that, a **repeatable supply pack** (25 wood/nails/rope/cloth + 250 gold
  + 250 HS) unlocks at 20 wins and again every 10 wins. Locked pack icons show
  a compact progress label (for example `7/10 BATTLES` or `22/30 BATTLES`), and
  the merchant's dialogue says how many land battles are still needed.
- **First capture:** the first land-battle victory in a city rolls **40 HS
  (60%)**, **50 HS (30%)** or **60 HS (10%)**. The amount is shown in a dark
  strip under the three reward slots and is paid only once per city; the three
  regular slots are untouched. Beating the same land battle again pays one
  fifth of that roll on the same strip: **8 HS (60%)**, **10 HS (30%)** or
  **12 HS (10%)**.
- **First barricade break:** the raid that breaks a city's barricade for the
  first time pays **3× the gold** rolled on the battle reward panel. The gold is
  tripled before it is paid and before it is shown, and barricade health never
  regenerates, so the bonus happens once per city.

## Desktop fixes

- Boat yard: after buying a new, smaller boat, crew members that were still
  attached to the old boat appeared outside the hull at the pier. They now
  return to walking around the town, and seat positions use the boat's actual
  type.
- Gate targets in the beach battle: a target that was already hit stays active
  only while fading out, but it used to swallow the following clicks. After the
  first shot no other viking could fire. Now each click or press of `Space`,
  `E` or `Q` hits the next target, so every crew member fires once.
- The hero walking around the town is now the **selected hero** instead of
  always Eric. When a raid starts, the town hero is hidden while the same hero
  jumps into the boat, so the hero never appears twice. Changing or evolving the
  selected hero updates the town character when the hero screen is closed.
- The Valhalla **revive portal is gone**: it was a rewarded-video offer and the
  desktop build has no ad SDK. Heroes are never actually taken by Odin in this
  port, so nothing is charged either — Ratatoskr still closes the scene and the
  owl flies you back to town.

## Save files

The port keeps the Android save format, including its encryption. Saves live in
the OS application-data folder:

- Windows: `%LOCALAPPDATA%\TheLastVikings\`
- Linux: `~/.local/share/TheLastVikings/`
- macOS: `~/Library/Application Support/TheLastVikings/`

The main file is `Viking_DataFile11`. An Android save can be copied into that
folder under the same name. Back up the file before experimenting.

Progress is written at the game's normal checkpoints and also when the window is
closed. A `Viking_DataFile11_bk` backup is written on load, and the port falls
back to it if the main save cannot be read.

## Project layout

| Project | Purpose |
| --- | --- |
| `src/TinyNiceVikings` | Game code (decompiled), desktop entry point, content copy rules |
| `src/SEngine` | Decompiled game engine, retargeted to DesktopGL |
| `src/PixelCharacter` | Pixel-character rendering library |
| `src/Spring.Comms` | Network/comms assembly; local save crypto is unchanged |
| `src/Platform.Desktop` | Desktop implementations/stubs for IAP, ads, analytics, GPGS and social |
| `src/Shared` | Small Android API shims used by the decompiled code |

`extracted/` and `refs/` are local, git-ignored working data. `refs/` contains
the original and decompiled platform assemblies used as reference while
building the stubs.

## Implementation notes

- The Android APK's assemblies are .NET IL (MonoGame/Xamarin.Android), so this
  is a decompile-and-retarget port, not an ARM recompilation.
- `ilspycmd` was used to produce the sources. SDK-style projects compile the
  decompiled code directly; the old MonoAndroid project files are not used.
- The game's UI is touch-first. `SEngine.Input.TouchInput` now falls back to a
  left-mouse-button touch on desktop, which keeps the original menus working
  without rewriting them.
- The original network packet cipher used a 256-bit Rijndael block size, which
  .NET 8 rejects. `Spring.Comms.Utils.StringCipher` now uses the supported
  128-bit block size. This only affects online packets, not local saves.
- Missing event-specific music tracks (for example `SongKranTrackOne`) are not
  present in the APK; the game logs a message and continues without them.
- The Loot Cave signboard has `FREE LOOT!` baked into its sprite, so the
  desktop build repaints just that lettering band as `LOOT CAVE` while
  `SpriteSheet` loads. The plank, torch, arrow and wood grain are untouched, and
  the festival sheets are left alone.
- IAP, ads and social calls are no-ops. `Platform.Desktop` exists only to
  satisfy the original platform call sites and keep the game logic intact.
