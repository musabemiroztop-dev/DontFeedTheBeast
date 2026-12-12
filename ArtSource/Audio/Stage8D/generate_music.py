"""Render the original Stage 8D score as a 64-second, gapless stereo WAV."""
from array import array
import math
from pathlib import Path
import random
import sys
import wave

RATE, BPM = 24000, 120
BEAT = 60 / BPM
BAR = 4 * BEAT
BAR_COUNT = 32
COUNT = int(RATE * BAR * BAR_COUNT)
TAU = math.tau
rng = random.Random(1968)
left = array("f", [0]) * COUNT
right = array("f", [0]) * COUNT

# Root plus playable chord voicing. D minor and its relative major, with a
# brighter Dorian middle section and an A7 turnaround at the loop boundary.
CHORDS = {
    "Dm": (38, (57, 62, 65)), "Gm": (43, (55, 58, 62)),
    "Bb": (46, (58, 62, 65)), "A7": (45, (57, 61, 67)),
    "F": (41, (57, 60, 65)), "C": (36, (55, 60, 64)),
    "G": (43, (55, 59, 62)), "Em7": (40, (55, 59, 62)),
}
HARMONY = (
    "Dm Gm Bb A7 Dm F Gm A7 "
    "F C Bb F Gm Dm Em7 A7 "
    "Dm G Dm Bb F C G A7 "
    "Dm Gm Bb A7 Dm F Gm A7"
).split()

# Each pair is pitch and duration in eighth notes. A rest is written as 0.
MELODY = (
    ((74,1),(77,1),(81,2),(79,1),(77,1),(74,2)),
    ((70,1),(74,1),(79,2),(77,1),(74,1),(72,2)),
    ((70,1),(74,1),(77,1),(79,1),(77,2),(74,2)),
    ((73,1),(76,1),(81,2),(79,1),(76,1),(73,1),(0,1)),
    ((74,1),(77,1),(81,1),(84,1),(81,2),(77,2)),
    ((72,1),(76,1),(77,2),(81,1),(77,1),(76,2)),
    ((74,1),(79,2),(82,1),(81,1),(79,1),(77,2)),
    ((76,1),(73,1),(69,2),(73,1),(76,1),(81,1),(0,1)),
    ((77,2),(81,1),(84,1),(86,2),(84,2)),
    ((79,1),(76,1),(72,2),(76,1),(79,1),(84,2)),
    ((82,2),(81,1),(77,1),(74,2),(77,2)),
    ((81,1),(84,1),(89,2),(88,1),(84,1),(81,2)),
    ((79,1),(82,1),(86,2),(84,1),(82,1),(79,2)),
    ((77,1),(81,1),(86,2),(84,1),(81,1),(77,2)),
    ((74,1),(76,1),(79,2),(83,1),(79,1),(76,2)),
    ((73,1),(76,1),(81,1),(85,1),(84,1),(81,1),(79,1),(0,1)),
    ((0,1),(74,1),(77,1),(81,1),(0,1),(77,1),(74,2)),
    ((0,1),(71,1),(74,1),(79,1),(83,2),(79,2)),
    ((81,1),(77,1),(74,2),(69,1),(74,1),(77,2)),
    ((0,1),(77,1),(82,2),(81,1),(77,1),(74,2)),
    ((72,1),(77,1),(81,2),(77,1),(81,1),(84,2)),
    ((79,2),(76,1),(72,1),(76,2),(79,2)),
    ((83,1),(81,1),(79,1),(77,1),(74,2),(71,2)),
    ((73,1),(76,1),(79,2),(81,1),(79,1),(76,1),(0,1)),
    ((74,1),(77,1),(81,2),(84,1),(81,1),(77,2)),
    ((79,1),(82,1),(86,2),(84,1),(82,1),(79,2)),
    ((77,1),(74,1),(70,2),(74,1),(77,1),(82,2)),
    ((81,1),(76,1),(73,2),(76,1),(79,1),(81,2)),
    ((86,2),(84,1),(81,1),(77,1),(74,1),(77,2)),
    ((81,1),(84,1),(89,2),(88,1),(86,1),(84,2)),
    ((82,1),(79,1),(77,2),(79,1),(77,1),(74,2)),
    ((73,1),(76,1),(79,1),(81,1),(76,1),(73,1),(69,1),(0,1)),
)


def tone(start, pitch, duration, gain, pan, voice):
    freq = 440 * 2 ** ((pitch - 69) / 12)
    attack, release = {"pluck": (.005,.085), "reed": (.026,.080),
                       "brass": (.018,.070), "bass": (.009,.074)}[voice]
    offset = round(start * RATE)
    lg, rg = gain * math.sqrt(1 - pan), gain * math.sqrt(pan)
    for n in range(round((duration + release) * RATE)):
        t = n / RATE
        env = min(t / attack, 1) * max(0, min(1, (duration + release - t) / release)) ** 1.6
        phase = TAU * freq * t
        if voice == "pluck":
            value = (math.sin(phase) + .36 * math.sin(2 * phase) + .22 * math.sin(3.01 * phase)
                     + .11 * math.sin(4.04 * phase)) * math.exp(-5.6 * t)
        elif voice == "reed":
            phase += .12 * min(t * 8, 1) * math.sin(TAU * 5.3 * t)
            value = (math.sin(phase) + .32 * math.sin(3 * phase) + .13 * math.sin(5 * phase)
                     + .14 * math.sin(phase * 1.006)) * (.83 + .17 * math.sin(TAU * 3.2 * t))
        elif voice == "brass":
            value = math.tanh(1.35 * (math.sin(phase) + .41 * math.sin(2 * phase)
                                      + .20 * math.sin(3 * phase))) * math.exp(-1.1 * t)
        else:
            value = (math.sin(phase) + .34 * math.sin(2 * phase) + .10 * math.sin(3 * phase)) * math.exp(-2.4 * t)
        i = (offset + n) % COUNT
        left[i] += env * value * lg
        right[i] += env * value * rg


def drum(start, kind, gain, pan):
    offset = round(start * RATE)
    lg, rg = gain * math.sqrt(1 - pan), gain * math.sqrt(pan)
    low = slower = 0
    for n in range(round((.23 if kind == "skin" else .15) * RATE)):
        t = n / RATE
        env = min(t / .002, 1) * math.exp(-t / {"skin": .055, "rim": .025, "shake": .021}[kind])
        noise = rng.uniform(-1, 1)
        low += .28 * (noise - low)
        slower += .06 * (noise - slower)
        if kind == "skin":
            sound = .85 * math.sin(TAU * (68*t + 1.8*(1-math.exp(-35*t)))) + .32 * (low-slower)
        elif kind == "rim":
            sound = .44 * math.sin(TAU*288*t) + .24 * math.sin(TAU*512*t) + 1.1 * (low-slower)
        else:
            sound = noise - low + .20 * math.sin(TAU*1890*t)
        i = (offset + n) % COUNT
        left[i] += sound * env * lg
        right[i] += sound * env * rg


def render():
    for bar, (chord, phrase) in enumerate(zip(HARMONY, MELODY)):
        assert sum(length for _, length in phrase) == 8
        time = bar * BAR
        root, notes = CHORDS[chord]
        next_root, _ = CHORDS[HARMONY[(bar + 1) % BAR_COUNT]]
        beat = 0
        for index, (pitch, length) in enumerate(phrase):
            if pitch:
                start = time + beat * BEAT / 2
                voice = "pluck" if 16 <= bar < 20 else "reed"
                tone(start, pitch, length * BEAT * .42, .19 if voice == "reed" else .26, .54, voice)
                if 8 <= bar < 16 or bar >= 28:
                    tone(start + .012, pitch - 12, length * BEAT * .38, .076, .67, "brass")
            beat += length
        for beat, pitch in ((0,root),(1,root+7),(2,root+12 if bar % 4 == 2 else root),(3,next_root + (1 if next_root < root else -1))):
            tone(time + beat * BEAT, pitch, .29 if beat != 3 else .21, .20, .48, "bass")
        for beat in (.5, 1.5, 2.5, 3.5):
            for order, pitch in enumerate(notes):
                tone(time + beat * BEAT + order*.011, pitch, .18, .073, .27 + order*.08, "pluck")
        if bar % 4 in (1, 3):
            tone(time + 2.75*BEAT, notes[1]+12, .16, .086, .77, "brass")
        for beat in range(4):
            drum(time + beat*BEAT, "skin" if beat % 2 == 0 else "rim", .14 if beat % 2 == 0 else .095, .45)
            if bar not in (16, 17) or beat % 2:
                drum(time + (beat+.5)*BEAT, "shake", .047, .72)
        if bar % 8 == 7:
            drum(time+3.75*BEAT, "rim", .10, .49)


def save(path):
    # All echoes read from the dry circular buffer. The last bar's tail folds
    # into the first bar instead of being cut at the write boundary.
    dry_l, dry_r = left[:], right[:]
    a, b = round(.079*RATE), round(.143*RATE)
    for i in range(COUNT):
        left[i] = math.tanh(dry_l[i] + .15*dry_r[(i-a)%COUNT] + .085*dry_l[(i-b)%COUNT])
        right[i] = math.tanh(dry_r[i] + .15*dry_l[(i-a)%COUNT] + .085*dry_r[(i-b)%COUNT])
    gain = .72 * 32767 / max(max(map(abs, left)), max(map(abs, right)))
    samples = array("h")
    for l, r in zip(left, right):
        samples.extend((round(gain*l), round(gain*r)))
    if sys.byteorder != "little":
        samples.byteswap()
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as output:
        output.setparams((2, 2, RATE, 0, "NONE", "not compressed"))
        output.writeframes(samples.tobytes())


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[3]
    render()
    save(root / "Assets/_Game/Audio/Resources/Stage8D/FestivalArena.wav")
