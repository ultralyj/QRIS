---
name: procedural-game-audio-pipeline
description: >-
  Code-driven soundtrack composition, hybrid FluidSynth + Python DSP rendering, procedural &
  surface-aware Foley synthesis, seamless musical loop folding, and automated EBU R128 loudness
  mastering/audit pipeline (distilled from QRIS). Use when composing reproducible game music from
  Python/MIDI, synthesizing original SFX or multi-surface footsteps, mixing frame-synced trailers,
  or enforcing broadcast-grade loudness and format checks on game audio assets.
---

# Code-Driven Game Music, Foley & EBU R128 Mastering Pipeline

Use this workflow to produce a cohesive, copyright-clean, byte-reproducible game soundtrack and SFX bank using Python (`mido`, `numpy`, `scipy`, `soundfile`), `FluidSynth` + open SoundFont (MIT/CC0), and `FFmpeg` EBU R128 metering.

## Core Principles

1. **Audio as source code.** Store symbolic harmony/melody scripts (`Score.py`), rendered MIDI + `cues.json`, procedural SFX scripts (`Foley.py`), and any dry raw source recording (lossless FLAC) in version control—never opaque DAW project binaries.
2. **Exact sample-accurate loops via tail folding.** Render 5 seconds past the musical loop boundary so reverb and sustain ring naturally, then fold the overhang back onto the start of the loop with a linear taper and micro-ramps—eliminating both hard cuts and loop-seam clicks.
3. **Hybrid Foley beats pure synthesis for organic transients.** Use pure DSP for harmonic chimes, bells, wind, rain, water, and mechanical rumble; for crisp organic contacts like footsteps, record or generate *one* ultra-dry 10 s lossless source (`FlatSoles.flac`) and derive every surface + left/right foot via polyphase resampling, modal floor resonances, and close reflections.
4. **Automate loudness & format QA as a hard gate.** Every master WAV and game MP3/WAV must pass automated `ffprobe` + `ffmpeg ebur128` assertions (`48 kHz`, stereo, target LUFS, LRA window, and true-peak ceiling).

## Workflow Steps

### Step 1: Compose Symbolic Score to MIDI + Cue Sheet

Design `Score.py` around explicit, musical primitives:
- **Voiced harmony table (`HARMONY`)**: Map chord symbols to explicit 6-note voicings `(bass, fifth, tenor, third, colour, top)` so piano left-hand, inner voices, and strings never muddy each other.
- **Readable ASCII melody notation**: One character per eighth note, `-` to sustain, `.` for rest, barlines `|` for visual alignment, paired with a per-section dynamics curve (`curve` tuple in `0..1`).
- **Leitmotif cohesion**: Embed one signature interval (e.g., an unanswered fourth + upward second `E–A–B`) across chapter themes, interactive chimes, and finale cues.
- **Deterministic cue manifest (`cues.json`)**: Export exact bar timestamps (`bars`), track duration (`seconds`), and integer `loopSamples` at `48,000 Hz` (`TPQ = 960`) so downstream DSP and game loops stay sample-locked.

### Step 2: Render & Polish BGM (`Render.py`)

Follow the exact DSP chain documented in [DSP & Mastering Recipes](./references/dsp-and-mastering-recipes.md):

1. **Dry SoundFont render**: Invoke `fluidsynth` at `48 kHz` 32-bit float WAV with moderate built-in reverb (`level=0.18`, `room-size=0.74`, `damp=0.57`) and gain `0.58` to preserve headroom. Extract SoundFont license notices directly from RIFF `INAM/IENG/ICOP/ICMT` chunks into `docs/` & `StreamingAssets/Notices/`.
2. **Tonal shaping & transient warmth**:
   - `34 Hz` 2nd-order Butterworth high-pass (sub-rumble cleanup).
   - Warm low-mid shelf / harshness dip (`2010–3740 Hz` notch) + gentle `np.tanh(w * 3.7) / 3.7` soft saturation to tame brittle SoundFont piano hammers while keeping room attack alive.
3. **Procedural harmonic "air strings"**: Synthesize slow-blooming detuned sine+harmonic pads directly from each bar's `HARMONY` chord tones, scaled by the section's dynamics curve—giving organic breath between notes without third-party vocal/string samples.
4. **3-band diffused convolution hall**: Convolve stereo audio (`scipy.signal.oaconvolve`) with a deterministic 3-band exponentially decaying noise impulse response (`6700 Hz` fast, `2300 Hz` mid, `635 Hz` dark tail, `138 Hz` HPF) preceded by discrete early wooden-room reflections.
5. **Seamless loop folding**: Fold `w[loopSamples:]` back onto `w[:len(remainder)]` with a `1 → 0` fade, then apply `35 ms` leading/trailing micro-ramps to prevent clicks on seek or loop wrap.

### Step 3: Synthesize Procedural & Surface-Aware Foley (`Foley.py`)

1. **Harmonic chimes & UI tones**: Additive inharmonic partial stacks with fast exponential attacks (`~3 ms`) and frequency-dependent decay rates, optionally layered with filtered noise puffs and short hall reverb.
2. **Multi-surface footstep bank (`footfalls`)**:
   - Start from one clean, dry lossless source (`FlatSoles.flac`, `48 kHz`) containing crisp alternating heel/toe taps with silence between steps.
   - Define a table per surface (`wood`, `step`, `lightstep`, `slush`, `grass`, `snow`, `land`) specifying: distinct L/R timestamps, polyphase playback speed (`resample_poly`), 4 modal floor resonance frequencies, bandpass high-cut, and resonance weight.
   - Layer the resampled dry transient (`tanh` shaped), a two-tap heel+forefoot modal body resonance, optional surface sparkle (wet water chirps for `slush`, bright harmonic ping for `lightstep`), and two quiet early reflections (`10.3 ms` L, `16.7 ms` R).
   - Normalize using crest-factor-aware loudness scaling so soft grass/snow footsteps stay balanced against hard stone/wood without clipping.
   - Preserve deterministic RNG state (`rng.bit_generator.advance(...)`) when regenerating a subset of SFX so unrelated seeded sounds remain byte-identical.
3. **Runtime footstep hygiene**: Alternate L/R clips (`step` / `stepR`), scale landing volume by fall velocity, and suppress normal step triggers within `~90 ms` after a landing impact to eliminate double-tap artifacts.

### Step 4: Master, Encode & Audit (`Audit.py` & `Preview.py`)

1. **Phrase-level LRA shaping + look-ahead limiter**:
   - Measure dry mix via `ffmpeg -af ebur128=peak=true`.
   - If Loudness Range (`LRA`) deviates from target (e.g., `9.2 LU` ± `1.6`), apply slow `2.3 s` RMS envelope expansion/compression so micro-transients stay untouched.
   - Gain-stage to `-14.7 LUFS`, apply a `24 ms` look-ahead stereo-linked peak limiter with slow secondary release at `-1.84 dBTP` ceiling, write `24-bit PCM` master WAV, and re-verify (running a corrective trim pass if `|I - target| > 0.24 LU`).
2. **Game encode**: Encode BGM to `48 kHz` stereo `224 kbps` MP3 (or Vorbis in Unity `Streaming` mode) with embedded metadata; keep short SFX as `48 kHz` stereo `16-bit PCM` WAV (`DecompressOnLoad`).
3. **Automated QA audit (`Audit.py`)**: Assert across every master WAV and game file:
   - `sample_rate == 48000` and `channels == 2`
   - `abs(duration - cue['seconds']) < 0.1`
   - `-15.5 <= I <= -13.5` LUFS, `TP <= -1.0` dBTP, `7 <= LRA <= 12` LU
   - Auto-generate a Markdown audit table (`docs/score-audit.md`).
4. **Frame-accurate trailer/preview stem mix (`Preview.py`)**: Read `60 Hz` gameplay event logs (`events.tsv` with `frame, screen, sound, pitch, pan, gain`), resample SFX with `resample_poly`, crossfade location ambient beds with equal-power sin²/cos² fades, export `music`/`foley`/`air` 24-bit stems, and master to broadcast target (`~ -14.8 LUFS`, `-1.8 dBTP`).

## Verification Checklist

- [ ] `python3 Music/Score.py && python3 Music/Render.py && python3 Music/Audit.py` completes with zero assertion failures.
- [ ] Every audio asset in the game directory is `48 kHz` stereo (`2 ch`) with non-zero length and no NaN/Inf samples.
- [ ] Footstep re-generation reproduces exact target files byte-for-byte; single-step 99% energy time stays crisp (`< 90 ms`) on rapid runs.
- [ ] SoundFont / third-party attribution notices are automatically extracted and shipped in `StreamingAssets/Notices/`.
