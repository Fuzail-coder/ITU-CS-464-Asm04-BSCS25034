# ITU-CS-464-Asm04-BSCS25034
Sounds
https://drive.google.com/file/d/1sBPZIyiCdVQ4XFDUudKpbaycZaBBReFQ/view?usp=sharing
# CS464 Assignment 04 · Fuzail · BSCS25034

<p>
<img src="Docs/hud-16x9.png" width="320" alt="The HUD at 16:9">
<img src="Docs/hud-4x3.png" width="240" alt="The HUD at 4:3">
<img src="Docs/hud-gray.png" width="320" alt="The HUD in grayscale">
</p>

<p>
<img src="Docs/win.png" width="320" alt="Win panel">
<img src="Docs/lose.png" width="320" alt="Lose panel">
</p>

## Settings

Colours and ratios were measured from screenshots, so they are approximate.

| Part | Setting | Value | Why |
|---|---|---|---|
| A | Harmony · base hue | Not a strict scheme · base hue 20° (brown/orange) | Warm brown and orange for the lose screen, green and yellow for the win screen, so the two outcomes read differently at a glance. |
| A | Dark · mid · light | #5A260D · #EC5600 · #F5F5F5 | Dark brown lose panel, orange button, near-white button. |
| A | Accents | #FFFF40 · #008F00 | Yellow title and green panel on the win screen. |
| A | HUD text on its panel | 1.73 : 1 (#FEFEFE on the sky) | The Time and Score text has no panel, so it sits directly on the sky. |
| A | Button label on the button | Restart 2.21 : 1 · Quit 3.57 : 1 · Next Level 2.16 : 1 | All below the 4.5 : 1 WCAG AA target. |
| B | Music · SFX groups, as mixed | No mixer yet · No mixer yet | Music and SFX are not routed through an AudioMixer yet. |
| B | Slider at 1 · 0.5 · 0.0001 | 0 dB · -6 dB · -80 dB | `Save.ToDecibels` uses `Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20`, so the slider is perceptually even and never reaches log(0). |
| C | Damage (hazard hit), in Levels 2–4 | 2D (spatial blend 0) · no rolloff · Min 1 m · Max 500 m (unused) | Played through `SfxPlayer`, whose four AudioSources are 2D, so distance does not change the volume. |
| C | Coin pickup | Logarithmic · Min 1 m · Max 500 m | Played with `AudioSource.PlayClipAtPoint`, which uses Unity's default 3D settings. |
| C | AudioListener | On the Main Camera (every scene) | Hearing is relative to the camera, which follows the player. |
| D | `unlocked` | int · default 1 | Level 1 must always be playable on a fresh install. |
| D | `best1` ... `best5` | float · `HasKey` checked first | 0 is a valid-looking time, so a missing key has to be distinguished from a real record. |
| D | `MusicVolume` | float · default 1 | A missing key must not mean silence. |

## Answers

1. **What `Time.timeScale = 0` stops in my game, and what it doesn't:**
   `GameManager` sets it to 0 in `Win()` and `Lose()`. That freezes everything driven by scaled time: the countdown timer (`timeLeft -= Time.deltaTime`), physics and rigidbody movement, the respawn delay (`WaitForSeconds`) and the hit flash loop in `Hazard` (`t += Time.deltaTime`). It does not stop `Update` from running, so the Restart, Quit and Next Level buttons still respond. Audio keeps playing, and the loading screen progress bar still works because it only uses `yield return null`. `Load()` sets `timeScale` back to 1 before loading, so the next scene does not start frozen.

2. **What survives a LoadScene in my game, and how:**
   `SfxPlayer` survives because its `Awake` calls `DontDestroyOnLoad(gameObject)`, and a singleton guard (`if (Instance != null) { Destroy(gameObject); return; }`) destroys any duplicate that a reloaded scene brings with it. Saved data survives through `PlayerPrefs`, accessed only in `Save.cs`: the unlocked level, the best times and the music volume. Everything else is rebuilt in each scene: `GameManager.Instance` is set again in `Awake`, so score, lives and the timer start fresh.

3. **Why every PlayerPrefs read in my game has a default:**
   On a first run, or after the data is cleared, no keys exist. Without a default, `GetFloat` and `GetInt` return 0. For `MusicVolume` that would silently mute the game. For `unlocked` it would lock every level. For `best1`–`best5` it would show a fake record of 0 seconds. A default (`unlocked` = 1, `MusicVolume` = 1) gives a sensible first-run state, and `HasKey` lets `Save.TryGetBest` tell "no record yet" apart from a real value.

4. **An exception a forgotten unsubscribe would throw, and why mine can't:**
   If `HealthBar` stayed subscribed to `Health.Damaged` and the HealthBar's UI was destroyed (for example on a scene load or restart), the next `Damaged` event would call `Set` on a destroyed object. That throws a `MissingReferenceException` when it touches the `Fill` or `Lag` image. Mine can't because `HealthBar` and `HurtSfxListener` subscribe in `OnEnable` and unsubscribe in `OnDisable`, so every `+=` has a matching `-=` before the object goes away.

## Credits

All sounds are from Pixabay and used under the [Pixabay Content License](https://pixabay.com/service/license-summary/).

| Sound | File | Title on Pixabay | Who made it | Source | Licence |
|---|---|---|---|---|---|
| Background music | `Background.mp3` | That Game Arcade | MoodMode | Pixabay (track ID 236111) | Pixabay Content License |
| Coin pickup | `Coin.mp3` | coin recieved | RibhavAgrawal (marked "AI generated" on Pixabay) | Pixabay | Pixabay Content License |
| Damage | `Damage.mp3` | Metal Hit Cartoon | Johnnyfarmer (Freesound) | Pixabay | Pixabay Content License |
| Powerup | `Powerup.mp3` | power up (Type 1) | RibhavAgrawal (marked "AI generated" on Pixabay) | Pixabay | Pixabay Content License |
