"""Synthesises every sound of the demo from scratch (numpy only): no samples, no third-party recordings.
Usage: python Tools/gen_audio.py Assets/Resources/Audio [name ...]
Give names to generate only those files; the full run regenerates everything.
"""
import os
import sys
import wave

import numpy as np

SR = 44100
rng = np.random.default_rng(199)


def t_axis(sec):
    return np.arange(int(SR * sec)) / SR


def loop_noise(sec, lo, hi, slope=0.0):
    """Band noise built in the frequency domain, so it is periodic and loops without a click."""
    n = int(SR * sec)
    f = np.fft.rfftfreq(n, 1 / SR)
    soft = np.clip((f - lo * 0.8) / (lo * 0.2 + 1), 0, 1) * np.clip((hi * 1.2 - f) / (hi * 0.2), 0, 1)
    mag = soft * np.power(np.maximum(f, 20) / 1000, slope)
    x = np.fft.irfft(mag * np.exp(2j * np.pi * rng.random(f.size)), n)
    return x / np.max(np.abs(x))


def loop_sine(sec, hz, phase=0.0):
    """Sine snapped to a whole number of cycles."""
    return np.sin(2 * np.pi * round(hz * sec) / sec * t_axis(sec) + phase)


def lowpass(x, hz):
    """Circular FFT filter, so loops stay loops."""
    f = np.fft.rfftfreq(x.size, 1 / SR)
    return np.fft.irfft(np.fft.rfft(x) / (1 + (f / hz) ** 4), x.size)


def env(n, attack, decay):
    t = np.arange(n) / SR
    return np.minimum(1, t / attack) * np.exp(-t / decay)


def save(folder, name, x, peak):
    x = x / np.max(np.abs(x)) * peak
    with wave.open(os.path.join(folder, name + ".wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((x * 32767).astype("<i2").tobytes())


# ---------- Ambience loops ----------

def cicada():
    sec = 16
    out = np.zeros(int(SR * sec))
    for i, (carrier, pulse) in enumerate([(4300, 92), (4750, 110), (5200, 78), (3900, 101)]):
        tone = loop_noise(sec, carrier - 160, carrier + 160)
        buzz = np.clip(loop_sine(sec, pulse, i), 0, 1) ** 0.6
        swell = 0.35 + 0.65 * np.clip(0.5 + 0.75 * loop_sine(sec, (i % 3 + 1) / sec, i * 1.7), 0, 1)
        out += tone * buzz * swell
    return out


def night():
    sec = 16
    n = int(SR * sec)
    out = 0.10 * loop_noise(sec, 80, 500, -0.6)
    for hz, rate, phase, gain in [(4150, 2.0, 0.0, 0.5), (3720, 1.5, 0.35, 0.4), (4520, 2.5, 0.6, 0.25)]:
        chirps = np.zeros(n)
        for k in range(int(rate * sec)):
            if rng.random() < 0.18:
                continue
            for p in range(3):
                start = int((k / rate + phase / rate + p * 0.045) * SR)
                m = int(0.032 * SR)
                idx = (start + np.arange(m)) % n
                chirps[idx] += np.sin(2 * np.pi * hz * np.arange(m) / SR) * np.hanning(m)
        out += gain * chirps
    return out


def city():
    sec = 20
    out = 0.8 * loop_noise(sec, 90, 520, -0.4) + 0.25 * loop_noise(sec, 400, 1600, -0.6)
    out *= 0.75 + 0.25 * loop_sine(sec, 2 / sec)
    n = out.size
    for _ in range(5):  # far-away bells and horns
        start = int(rng.random() * n)
        m = int(0.5 * SR)
        hz = rng.choice([420, 520, 2100])
        idx = (start + np.arange(m)) % n
        out[idx] += 0.05 * np.sin(2 * np.pi * hz * np.arange(m) / SR) * env(m, 0.01, 0.12)
    return lowpass(out, 1800)


def fan():
    sec = 6
    air = loop_noise(sec, 120, 1600, -0.5) * (0.8 + 0.2 * loop_sine(sec, 11))
    hum = 0.35 * loop_sine(sec, 100) + 0.15 * loop_sine(sec, 200) + 0.05 * loop_sine(sec, 300)
    rattle = loop_noise(sec, 1800, 3200) * np.clip(loop_sine(sec, 5.5), 0, 1) ** 24
    return air + hum + 0.30 * rattle


def neighbours():
    """Two voices through a wall: pitched pulses, syllable rhythm, everything above 400 Hz gone."""
    sec = 14
    n = int(SR * sec)
    out = np.zeros(n)
    at = 0.2
    while at < sec - 2.2:
        base = rng.choice([118, 205])
        for _ in range(rng.integers(3, 7)):
            m = int(rng.uniform(0.11, 0.22) * SR)
            f0 = base * rng.uniform(0.88, 1.2)
            glide = f0 * np.linspace(1, rng.uniform(0.85, 1.18), m)
            ph = 2 * np.pi * np.cumsum(glide) / SR
            v = sum(np.sin(k * ph) / k for k in range(1, 6)) * np.hanning(m)
            s = int(at * SR)
            out[s:s + m] += v
            at += m / SR + rng.uniform(0.01, 0.06)
        at += rng.uniform(0.5, 1.4)
    return lowpass(out, 400) + 0.01 * loop_noise(sec, 60, 300)


# ---------- Music (original) ----------

def note(semi):
    return 440.0 * 2 ** (semi / 12)


def pluck(hz, sec):
    n = int(SR * sec)
    period = int(SR / hz)
    buf = rng.uniform(-1, 1, period)
    out = np.empty(n)
    for i in range(n):
        out[i] = buf[i % period]
        buf[i % period] = 0.4985 * (buf[i % period] + buf[(i + 1) % period])
    return out * env(n, 0.002, sec * 0.5)


def add_wrapped(track, start_sec, sound, gain):
    s = int(start_sec * SR)
    np.add.at(track, (s + np.arange(sound.size)) % track.size, gain * sound)


def cassette():
    """Eight slow bars in A minor, plucked over a soft pad, then aged: narrow band, flutter, hiss."""
    beat = 60 / 80
    sec = 8 * 4 * beat
    track = np.zeros(int(SR * sec))
    chords = [(-12, -9, -5), (-12, -9, -5), (-7, -4, 0), (-7, -4, 0), (-14, -10, -7), (-9, -5, -2), (-5, -1, 2), (-12, -9, -5)]
    for bar, chord in enumerate(chords):
        n = int(4 * beat * SR * 1.1)
        t = np.arange(n) / SR
        pad = sum(np.sin(2 * np.pi * note(c) * t) + 0.3 * np.sin(4 * np.pi * note(c) * t) for c in chord)
        add_wrapped(track, bar * 4 * beat, pad * np.minimum(1, t / 0.4) * np.clip((t[-1] - t) / 0.5, 0, 1), 0.05)
        for k in range(4):
            add_wrapped(track, (bar * 4 + k) * beat, pluck(note((chord[0] - 12, chord[1], chord[2], chord[1])[k]), 1.1), 0.22)
    melody = [(0, 1.5, 3), (1.5, .5, 5), (2, 2, 7), (4.5, .5, 7), (5, 1, 5), (6, 2, 3), (8, 1.5, 5), (9.5, .5, 8), (10, 2, 7),
              (13, 1, 3), (14, 1, 5), (15, 1, 3), (16, 1.5, 2), (17.5, .5, 3), (18, 2, 5), (20, 1.5, 7), (21.5, .5, 5), (22, 2, 3),
              (24, 1, 2), (25, 1, -1), (26, 2, 2), (28, 3, 0)]
    for at, dur, semi in melody:
        add_wrapped(track, at * beat, pluck(note(semi), max(0.9, dur * beat * 1.4)), 0.5)
    n = track.size
    flutter = 18 * loop_sine(sec, 0.75) + 5 * loop_sine(sec, 6)
    track = np.interp(np.arange(n) + flutter, np.arange(-100, n + 100), np.concatenate([track[-100:], track, track[:100]]))
    track = lowpass(track, 3600) - lowpass(track, 220)
    return track / np.max(np.abs(track)) + 0.012 * loop_noise(sec, 1500, 6000)


def news():
    """Original evening-news style jingle heard from several televisions."""
    n = int(5 * SR)
    out = np.zeros(n)
    for at, dur, semis in [(0, .28, (-9, -2)), (.3, .28, (-4, 3)), (.6, .9, (0, 7)), (1.6, .28, (-2, 5)), (1.9, .28, (0, 7)), (2.2, 1.6, (3, 10, -9))]:
        m = int((dur + 0.35) * SR)
        t = np.arange(m) / SR
        for s in semis:
            brass = sum(np.sin(2 * np.pi * note(s) * k * t) / k ** 1.3 for k in range(1, 8))
            out[int(at * SR):int(at * SR) + m] += brass * np.minimum(1, t / 0.03) * np.clip((dur + 0.35 - t) / 0.35, 0, 1)
    echo = np.zeros(n)
    for delay, gain in [(0, 1), (0.09, .55), (0.17, .4), (0.31, .25)]:
        d = int(delay * SR)
        echo[d:] += gain * out[:n - d]
    return lowpass(echo, 1500) * np.clip((5 - np.arange(n) / SR) / 0.6, 0, 1)


# ---------- One-shots ----------

def blip():
    n = int(0.045 * SR)
    t = np.arange(n) / SR
    return (np.sin(2 * np.pi * 620 * t) + 0.35 * np.sin(2 * np.pi * 1240 * t)) * np.hanning(n)


def bell():
    out = np.zeros(int(0.9 * SR))
    for at in (0, 0.13):
        m = out.size - int(at * SR)
        t = np.arange(m) / SR
        out[-m:] += sum(g * np.sin(2 * np.pi * hz * t) * np.exp(-t / d) for hz, g, d in [(2350, 1, .22), (3870, .5, .13), (5620, .25, .07)])
    return out


def horn(freqs, pattern, total):
    n = int(total * SR)
    t = np.arange(n) / SR
    tone = sum(np.tanh(2.2 * np.sin(2 * np.pi * f * t)) for f in freqs)
    gate = np.zeros(n)
    for a, b in pattern:
        gate += np.clip((t - a) / 0.012, 0, 1) * np.clip((b - t) / 0.03, 0, 1) * (t >= a) * (t <= b)
    return lowpass(tone * gate, 2600)


def thud():
    n = int(0.45 * SR)
    t = np.arange(n) / SR
    body = np.sin(2 * np.pi * (150 * t - 90 * t ** 2)) * np.exp(-t / 0.09)
    scrape = rng.normal(0, 1, n) * np.exp(-((t - 0.16) / 0.07) ** 2)
    return body + 0.22 * lowpass(scrape, 1800)


def step(seed):
    r = np.random.default_rng(seed)
    n = int(0.16 * SR)
    t = np.arange(n) / SR
    heel = lowpass(r.normal(0, 1, n) * np.exp(-t / 0.018), 900)
    slap = lowpass(r.normal(0, 1, n) * np.exp(-((t - 0.055) / 0.012) ** 2), 2400)
    return (heel / np.max(np.abs(heel)) + 0.35 * slap / np.max(np.abs(slap))) * np.minimum(1, t / 0.002) * np.clip((0.16 - t) / 0.03, 0, 1)


def page():
    n = int(0.32 * SR)
    t = np.arange(n) / SR
    x = rng.normal(0, 1, n)
    x = x - lowpass(x, 1400)
    return lowpass(x, 6500) * (np.exp(-((t - 0.08) / 0.05) ** 2) + 0.6 * np.exp(-((t - 0.21) / 0.04) ** 2))


def coin():
    n = int(0.3 * SR)
    t = np.arange(n) / SR
    paper = lowpass(rng.normal(0, 1, n), 5000) * np.exp(-((t - 0.04) / 0.025) ** 2)
    ping = sum(np.sin(2 * np.pi * f * t) for f in (1980, 2640)) * np.clip((t - 0.07) / 0.003, 0, 1) * np.exp(-np.maximum(0, t - 0.07) / 0.06)
    return paper / np.max(np.abs(paper)) * 0.6 + 0.35 * ping


# ---------- Story sounds (each with its own seeded rng, so the files above never change) ----------

def edges(t, sec, attack=0.002, release=0.03):
    """Click-free start and end: every story sound begins and finishes at silence."""
    return np.minimum(1, t / attack) * np.clip((sec - t) / release, 0, 1)


def phone_band(x):
    """Telephone line: roughly 200 Hz to 3.4 kHz."""
    return lowpass(x, 3400) - lowpass(x, 200)


def breaker_off():
    """Breaker lever clunk, then the mains hum of the room dying away."""
    sec = 1.8
    n = int(SR * sec)
    t = np.arange(n) / SR
    r = np.random.default_rng(401)
    click = lowpass(r.normal(0, 1, n), 2500) * np.exp(-t / 0.006)
    click /= np.max(np.abs(click))
    thunk = np.sin(2 * np.pi * (110 - 50 * np.minimum(t, 0.1) / 0.1) * t) * np.exp(-t / 0.04)
    hum_env = np.exp(-np.maximum(0, t - 0.03) / 0.4)
    hum = sum(a * np.sin(2 * np.pi * 50 * k * t) for k, a in [(1, 1.0), (2, 0.4), (3, 0.15)]) * hum_env * 0.5
    return (0.9 * click + 0.8 * thunk + hum) * edges(t, sec, release=0.05)


def breaker_on():
    """Sharp clack of the breaker going home, then the hum swelling back in."""
    sec = 1.6
    n = int(SR * sec)
    t = np.arange(n) / SR
    r = np.random.default_rng(402)
    x = r.normal(0, 1, n)
    clack = (x - lowpass(x, 2500)) * np.minimum(1, t / 0.004) * np.exp(-t / 0.012)
    clack /= np.max(np.abs(clack))
    ping = (np.sin(2 * np.pi * 2200 * t) + 0.5 * np.sin(2 * np.pi * 3300 * t)) * np.exp(-t / 0.02)
    hum_env = np.clip((t - 0.1) / 0.35, 0, 1)
    hum = sum(a * np.sin(2 * np.pi * 50 * k * t) for k, a in [(1, 1.0), (2, 0.4), (3, 0.15)]) * hum_env * 0.5
    return (0.9 * clack + 0.5 * ping + hum) * edges(t, sec, release=0.06)


def phone_ring():
    """Vietnamese ringback: one second of 425 Hz through the telephone band."""
    sec = 1.0
    t = t_axis(sec)
    tone = np.sin(2 * np.pi * 425 * t) + 0.12 * np.sin(2 * np.pi * 850 * t)
    return phone_band(tone * edges(t, sec, attack=0.02, release=0.05))


def phone_cut():
    """Two busy beeps (tút, tút) at 425 Hz after the line is cut."""
    sec = 1.0
    t = t_axis(sec)
    gate = np.zeros(t.size)
    for start in (0.0, 0.5):
        gate += np.clip((t - start) / 0.008, 0, 1) * np.clip((start + 0.3 - t) / 0.01, 0, 1) * (t >= start) * (t < start + 0.3)
    return phone_band(np.sin(2 * np.pi * 425 * t) * gate)


def calendar_tear():
    """Paper tear: broadband ragged crackle that rises fast and rips out over half a second."""
    sec = 0.7
    n = int(SR * sec)
    t = np.arange(n) / SR
    r = np.random.default_rng(404)
    white = r.normal(0, 1, n)
    grit = np.abs(lowpass(r.normal(0, 1, n), 90))
    grit /= np.max(grit)
    hiss = white - lowpass(white, 1500)
    rip = np.minimum(1, t / 0.04) * np.exp(-np.maximum(0, t - 0.45) / 0.12)
    return hiss * (0.25 + 0.75 * grit) * rip * edges(t, sec, release=0.05)


def loudspeaker():
    """Tin school loudspeaker: clipped, narrow horn tone with short crackles."""
    sec = 1.3
    n = int(SR * sec)
    t = np.arange(n) / SR
    r = np.random.default_rng(405)
    tone = np.tanh(2.2 * (np.sin(2 * np.pi * 780 * t) + 0.35 * np.sin(2 * np.pi * 1560 * t)))
    tone *= 0.6 + 0.4 * np.abs(np.sin(2 * np.pi * 6 * t))
    crackle = lowpass((r.random(n) < 0.003).astype(float) * r.normal(0, 1, n), 4000)
    x = (tone + 1.2 * crackle) * edges(t, sec, attack=0.01, release=0.08)
    return lowpass(x, 2600) - lowpass(x, 300)


# ---------- Rain and Saturday's cassette ----------

def rain():
    """Rain on a fibro-cement roof: a wide hiss, a low drumming, and hard single drops."""
    sec = 14
    n = int(SR * sec)
    hiss = loop_noise(sec, 900, 7500, -0.35) * (0.85 + 0.15 * loop_sine(sec, 3 / sec))
    out = 0.55 * hiss + 0.5 * loop_noise(sec, 140, 700, -0.3)
    m = int(0.03 * SR)
    for start in rng.integers(0, n, 900):
        idx = (start + np.arange(m)) % n
        hz = rng.uniform(500, 1500)
        out[idx] += rng.uniform(0.05, 0.4) * np.sin(2 * np.pi * hz * np.arange(m) / SR) * env(m, 0.0005, 0.006)
    return out


def thunder():
    """The clip waits a moment after the flash, then rolls away."""
    sec = 5.0
    n = int(SR * sec)
    lead = int(0.9 * SR)
    t = np.maximum(0, np.arange(n) - lead) / SR
    roll = np.exp(-t / 1.3) * np.minimum(1, t / 0.08) * (0.65 + 0.35 * np.sin(2 * np.pi * 1.7 * t + 0.6 * np.sin(2 * np.pi * 0.6 * t)))
    x = loop_noise(sec, 32, 170, -0.7) * roll + 0.25 * loop_noise(sec, 170, 900, -0.6) * np.exp(-t / 0.35) * np.minimum(1, t / 0.03)
    x[:lead] = 0
    return x * np.minimum(1, (n - np.arange(n)) / (0.5 * SR))


def radio_fixed():
    """Two scratches of static, then a few bars of a made-up tune through a small speaker."""
    n = int(SR * 4.2)
    t = np.arange(n) / SR
    gate = ((t > 0.05) & (t < 0.4)) * 0.7 + ((t > 0.65) & (t < 1.25)) * 1.0
    static = loop_noise(4.2, 700, 5000, -0.2) * lowpass(gate, 60) * (0.6 + 0.4 * np.sin(2 * np.pi * 13 * t))
    tune = np.zeros(n)
    for start, hz, length in [(1.35, 392, .32), (1.7, 440, .32), (2.05, 523, .6), (2.7, 440, .3), (3.0, 392, .3), (3.3, 330, .85)]:
        a = int(start * SR)
        m = min(int(length * SR), n - a)
        tt = np.arange(m) / SR
        tone = sum(np.sin(2 * np.pi * hz * k * tt + 0.03 * np.sin(2 * np.pi * 5.5 * tt)) / k ** 1.4 for k in range(1, 6))
        tune[a:a + m] += tone * np.minimum(1, tt / 0.02) * np.minimum(1, (length - tt) / 0.06)
    return 0.8 * static + 0.4 * tune


def main():
    folder = sys.argv[1]
    only = set(sys.argv[2:])  # optional: generate just these names, e.g. the story sounds
    os.makedirs(folder, exist_ok=True)
    for name, make, peak in [
        ("amb_cicada", cicada, 0.5), ("amb_night", night, 0.5), ("amb_city", city, 0.6), ("fan", fan, 0.6),
        ("neighbours", neighbours, 0.6), ("cassette", cassette, 0.7), ("news", news, 0.7), ("blip", blip, 0.5),
        ("bell", bell, 0.6), ("horn_scooter", lambda: horn((523, 659), [(0, .14), (.2, .5)], .6), 0.6),
        ("horn_bus", lambda: horn((233, 294), [(0, .75)], .85), 0.7), ("thud", thud, 0.8), ("page", page, 0.5), ("coin", coin, 0.5),
        ("step_1", lambda: step(1), 0.5), ("step_2", lambda: step(2), 0.5), ("step_3", lambda: step(3), 0.5), ("step_4", lambda: step(4), 0.5),
        ("breaker_off", breaker_off, 0.6), ("breaker_on", breaker_on, 0.6), ("phone_ring", phone_ring, 0.5),
        ("phone_cut", phone_cut, 0.5), ("calendar_tear", calendar_tear, 0.5), ("loudspeaker", loudspeaker, 0.6),
        ("amb_rain", rain, 0.5), ("thunder", thunder, 0.75), ("radio_fixed", radio_fixed, 0.5),
    ]:
        if only and name not in only:
            continue
        save(folder, name, make(), peak)


if __name__ == "__main__":
    main()
