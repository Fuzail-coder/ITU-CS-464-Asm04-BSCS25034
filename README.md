# CS464 Assignment 04 · Fuzail · BSCS25034

**Course:** CS464 – Game Development
**Assignment:** 04 – Menus, Sound and a Memory
**Engine:** Unity
**Student:** Fuzail
**Roll Number:** BSCS25034

---

## Gameplay Video

**Video (90–180 s):** https://drive.google.com/file/d/1Y2wJOliXzmAAfcC09iLXGOalo7j-IaYL/view?usp=sharing

The demonstration should include:

- HUD and gameplay
- Coin pickup and damage sound effects
- Pickup and hit feedback
- Pause and restart functionality
- Win and game-over screens
- Level progression and saving

---

## Screenshots

### HUD and Game Interface

\<p align="center">   \<img src="hud-4x3.png" width="45%" alt="HUD at 4:3">   \<img src="hud-gray.png" width="45%" alt="HUD in grayscale"> \</p>

### Game States

\<p align="center">   \<img src="lose.png" width="45%" alt="Game Over Screen">   \<img src="win.png" width="45%" alt="Victory Screen"> \</p>

---

## Settings

The following settings document the current implementation. Colour values and contrast ratios are approximate measurements from the available screenshots.

| Part | Setting                    | Value                                                  | Why                                                                                              |
| ---- | -------------------------- | ------------------------------------------------------ | ------------------------------------------------------------------------------------------------ |
| A    | Harmony · Base hue         | No strict harmony · 20°                                | Brown and orange distinguish the lose screen, while green and yellow distinguish the win screen. |
| A    | Dark · Mid · Light         | `#5A260D` · `#EC5600` · `#F5F5F5`                      | Used for the dark lose panel, orange buttons and light UI elements.                              |
| A    | Accents                    | `#FFFF40` · `#008F00`                                  | Yellow highlights and green elements distinguish the victory interface.                          |
| A    | HUD text on background     | 1.73 : 1                                               | Time and Score text currently appear directly over the sky without a solid panel.                |
| A    | Button label contrast      | Restart 2.21 : 1 · Quit 3.57 : 1 · Next Level 2.16 : 1 | These values are below the required 4.5 : 1 contrast target.                                     |
| B    | Music · SFX groups         | No Audio Mixer yet                                     | Music and sound effects are not currently routed through separate Audio Mixer groups.            |
| B    | Slider at 1 · 0.5 · 0.0001 | 0 dB · -6 dB · -80 dB                                  | `Save.ToDecibels` converts linear slider values into logarithmic decibels.                       |
| C    | Damage sound · Levels 2–4  | 2D · Spatial Blend 0                                   | Played through the SfxPlayer, so its volume does not change with distance.                       |
| C    | Coin pickup                | Logarithmic · Min 1 m · Max 500 m                      | Played using `AudioSource.PlayClipAtPoint` with Unity's default 3D audio settings.               |
| C    | AudioListener              | Main Camera · Every scene                              | The camera follows the player, keeping the listener positioned with the gameplay view.           |
| D    | `unlocked`                 | Integer · Default 1                                    | Ensures Level 1 remains accessible on a fresh installation.                                      |
| D    | `best1`–`best5`            | Float · HasKey checked first                           | Distinguishes an actual recorded time from a missing saved record.                               |
| D    | `MusicVolume`              | Float · Default 1                                      | Ensures the game does not start muted when no previous volume setting exists.                    |

---

## Answers

### 1. What `Time.timeScale = 0` stops in my game, and what it doesn't:

In my game, `GameManager` sets `Time.timeScale` to zero when `Win()` or `Lose()` is called. This stops gameplay systems that depend on scaled time, including the countdown timer, physics, rigidbody movement, respawn delays using `WaitForSeconds`, and hit-flash timing. However, `Update()` continues running, so UI buttons remain responsive. Audio also continues playing, and the loading progress coroutine can continue. Before loading another scene, `Load()` restores `Time.timeScale` to 1.

### 2. What survives a `LoadScene` in my game, and how:

The `SfxPlayer` survives scene changes because its `Awake()` method uses `DontDestroyOnLoad()`. It also implements a singleton check that destroys duplicate instances when another scene loads. Persistent information is stored through `PlayerPrefs`, with `Save.cs` managing unlocked levels, best completion times and music volume. Other gameplay objects, including `GameManager`, are recreated when a new scene loads, resetting temporary gameplay information such as score, lives and the timer.

### 3. Why every PlayerPrefs read in my game has a default:

When a player launches the game for the first time, or clears saved data, PlayerPrefs may not contain the required keys. Without appropriate defaults, integer and float reads can return zero, potentially locking every level, muting the game or displaying an incorrect best time. My implementation uses sensible defaults, such as 1 for unlocked levels and music volume. Additionally, `HasKey()` checks whether a best-time record actually exists before displaying it.

### 4. An exception a forgotten unsubscribe would throw, and why mine can't:

If a component remains subscribed to a C# event after its GameObject has been destroyed, a later event invocation may attempt to access an invalid Unity object. In my implementation, this could cause a `MissingReferenceException` when accessing the HealthBar's Fill or Lag images. To prevent this, `HealthBar` and `HurtSfxListener` subscribe to the damage event in `OnEnable()` and unsubscribe in `OnDisable()`, ensuring that destroyed objects do not remain registered as listeners.

---

## Credits

All externally sourced audio assets are obtained from Pixabay and used under the Pixabay Content License.

| Sound            | File             | Title             | Creator                  | Source / Licence        |
| ---------------- | ---------------- | ----------------- | ------------------------ | ----------------------- |
| Background Music | `Background.mp3` | That Game Arcade  | MoodMode                 | Pixabay Content License |
| Coin Pickup      | `Coin.mp3`       | coin recieved     | RibhavAgrawal            | Pixabay Content License |
| Damage           | `Damage.mp3`     | Metal Hit Cartoon | Johnnyfarmer (Freesound) | Pixabay Content License |
| Powerup          | `Powerup.mp3`    | power up (Type 1) | RibhavAgrawal            | Pixabay Content License |

**Audio Resources:** [View Audio Assets](https://drive.google.com/file/d/1sBPZIyiCdVQ4XFDUudKpbaycZaBBReFQ/view?usp=sharing)

**Licence:** [Pixabay Content License](https://pixabay.com/service/license-summary/)

---

**Repository:** [ITU-CS-464-Asm04-BSCS25034](https://github.com/Fuzail-coder/ITU-CS-464-Asm04-BSCS25034)
