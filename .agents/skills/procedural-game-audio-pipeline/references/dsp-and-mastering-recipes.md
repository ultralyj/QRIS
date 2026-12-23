# DSP, Foley & EBU R128 Mastering Recipes

Concrete, battle-tested formulas extracted from `Music/Render.py`, `Music/Foley.py`, `Music/Audit.py`, and `Music/Preview.py`.

---

## 1. Dry FluidSynth Render Command

```python
command = [
    "fluidsynth", "-n", "-i", "-q",
    "-F", str(raw_wav),
    "-r", "48000",
    "-T", "wav", "-O", "float",
    "-g", "0.58",
    "-R", "1", "-C", "1",
    "-o", "synth.reverb.level=0.18",
    "-o", "synth.reverb.room-size=0.74",
    "-o", "synth.reverb.damp=0.57",
    str(soundfont_sf3), str(midi_file),
]
```

**Why `-O float` and `-g 0.58`:** Prevents internal int16 clipping on dense piano chords while leaving ~4.7 dB headroom for downstream EQ, harmonic strings, and convolution reverb.

---

## 2. Three-Band Diffused Convolution Hall (`hall`)

Split late decay into three frequency bands so highs fade dark and wooden while lows remain warm, preceded by 6 discrete early reflections:

```python
# Per channel (ch in 0, 1):
noise = rng.standard_normal(len(tm), dtype='f')
ir  = filter_audio(noise, 6700) * np.exp(-tm * 11.0 / seconds) * 0.53
ir += filter_audio(noise, 2300) * np.exp(-tm * 6.42 / seconds) * 0.75
ir += filter_audio(noise,  635) * np.exp(-tm * 5.62 / seconds) * 0.94
ir  = filter_audio(ir, 138, 'highpass')
ir *= np.minimum(1, np.maximum(0, (tm - early) / 0.093))
ir /= np.sqrt(np.sum(ir * ir))
for k, vol in enumerate([0.35, -0.31, 0.21, 0.15, -0.12, 0.085]):
    ir[frames(early * (1 + (0.55 + 0.008 * ch) * k) + 0.004 * ch)] += vol
src = a[:, ch] * 0.67 + a[:, 1 - ch] * 0.33
wet[:, ch] = sig.oaconvolve(src, ir, 'full')[:len(src)]
out = a + wet * (send * rms(a) / max(1e-7, rms(wet)))
```

---

## 3. Seamless Musical-Boundary Loop Folding

```python
size = cue['loopSamples']
# 1. Pad/keep 5 s beyond loop boundary so reverb tail decays cleanly
w = np.pad(w[:size + frames(5)], ((0, max(0, size + frames(5) - len(w))), (0, 0)))
# ... apply EQ, saturation, air strings, and convolution hall ...
# 2. Fold overhang back onto loop start with linear taper
remainder = w[size:]
w = w[:size].copy()
w[:len(remainder)] += remainder * np.linspace(1, 0, len(remainder), dtype='f')[:, None]
# 3. 35 ms micro-ramps guard against seek/loop boundary clicks
m = frames(0.035)
w[:m] *= np.linspace(0, 1, m)[:, None]
w[-m:] *= np.linspace(1, 0, m)[:, None]
```

---

## 4. Hybrid Surface-Aware Footstep Bank (`footfalls`)

Derive 13 stereo 48 kHz footsteps (6 surfaces × L/R + 1 landing thud) from a single dry 10 s source (`FlatSoles.flac`):

| Surface | Speed (%) | Modal Floor Notes (Hz) | High-Cut (Hz) | Resonance | Target Level |
| --- | ---: | --- | ---: | ---: | ---: |
| `wood` / `woodR` | 113 | `181, 302, 591, 1070` | 5100 | 0.26 | `-22.2 dB` |
| `step` / `stepR` | 119 | `207, 376, 812, 1651` | 6800 | 0.25 | `-22.2 dB` |
| `lightstep` / `lightstepR` | 128 | `271, 481, 978, 1943` | 6500 | 0.31 | `-22.2 dB` (+ `1482 Hz` shimmer) |
| `slush` / `slushR` | 108 | `219, 447, 957, 1827` | 5600 | 0.21 | `-22.2 dB` (+ upward chirp drops) |
| `grass` / `grassR` | 115 | `184, 363, 590, 1130` | 2700 | 0.16 | `-23.8 dB` |
| `snow` / `snowR` | 123 | `199, 331, 652, 1315` | 3200 | 0.13 | `-23.8 dB` |
| `land` | 101 | `161, 303, 646, 1261` | 4900 | 0.34 | `-21.6 dB` |

### Key Synthesis Details
- **Windowing**: Extract `[mark - 9 ms, mark + 190 ms]`, resample with `resample_poly(dry, 100, speed)`, bandpass `(95, cutoff)`, apply `4 ms` attack ramp and `((0.136 - u) / 0.071)^1.6` tail taper, normalize RMS, soft-clip with `np.tanh(0.55 * dry)`.
- **Heel + forefoot double tap**: Layer modal body resonances at `9 ms` (heel, gain `1.46×`) and `28–32 ms` (forefoot, gain `1.12×`, slightly varied between L and R).
- **Close dry reflections**: Mix attenuated dry copies at `+10.3 ms` (pan `-0.35`, gain `0.074`) and `+16.7 ms` (pan `+0.39`, gain `0.048`) to add physical space without reverb wash.
- **Crest-factor-aware peak ceiling**:
  ```python
  crest = 20 * np.log10(np.max(np.abs(a)) / (rms(a) * np.sqrt(len(a) / frames(0.25))))
  save(name, a, peak=min(-3.6, level + crest))
  ```

---

## 5. EBU R128 Metering, Phrase LRA Control & Look-Ahead Limiter

### Metering via `ffmpeg` + `ffprobe`
```bash
ffmpeg -hide_banner -nostats -i track.wav -af ebur128=peak=true -f null -
```
Parse `Summary:` block for `I:` (Integrated LUFS), `LRA:` (Loudness Range LU), and `Peak:` (True Peak dBTP).

### Look-Ahead Linked Stereo Limiter (`-1.84 dBTP` Ceiling)
```python
def limiter(w, ceiling=-1.84):
    limit = 10 ** (ceiling / 20)
    local = np.max(np.abs(w), axis=1)
    pk    = np.maximum(limit, maximum_filter1d(local, size=frames(0.024)))
    gain  = uniform_filter1d(limit / pk, size=frames(0.014))
    slow  = uniform_filter1d(maximum_filter1d(1 - gain, size=frames(0.105)), size=frames(0.128))
    return w * np.minimum(gain, 1 - 0.42 * slow)[:, None]
```

### Unity AudioImporter Pairing
- **BGM (`.mp3`)**: `loadType = Streaming`, `compressionFormat = Vorbis`, `quality = 0.84`, `loadInBackground = true`.
- **SFX (`.wav`)**: `loadType = DecompressOnLoad`, `compressionFormat = PCM`, `loadInBackground = false`.

### Hard Audit Thresholds (`Audit.py`)
- Sample rate: `48000 Hz`, Channels: `2` (stereo)
- Duration drift vs cue sheet: `< 0.1 s`
- Integrated loudness (`I`): `-15.5 <= I <= -13.5 LUFS` (target `-14.7`)
- True Peak (`TP`): `<= -1.0 dBTP` (target `-1.8`)
- Loudness Range (`LRA`): `7.0 <= LRA <= 12.0 LU` (target `9.2`)
