"""Reproduce the 16 listening-review replacements. Accepted cues are excluded."""
import math
from pathlib import Path
import random
import struct
import wave

RATE = 24000
TAU = math.tau
HERE = Path(__file__).resolve().parent
OUT = HERE.parents[2] / "Assets/_Game/Audio/Resources/Stage8C"


def smooth(t, attack, tail):
    return min(1.0, max(0.0, t / attack), max(0.0, tail))


class Cue:
    def __init__(self, name, duration, peak):
        self.name, self.peak = name, peak
        self.samples = [0.0] * round(duration * RATE)
        self.random = random.Random(name)

    def mix(self, at, length, sample):
        start = round(at * RATE)
        for n in range(min(round(length * RATE), len(self.samples) - start)):
            self.samples[start + n] += sample(n / RATE)

    def modes(self, at, modes):
        """Impulse-excited wood, metal, membrane and ceramic resonances."""
        for pitch, decay, amplitude in modes:
            self.mix(at, 8 * decay, lambda t:
                     amplitude * math.sin(TAU * pitch * t) * smooth(t, .0015, 1)
                     * math.exp(-t / decay))

    def slide(self, at, length, start, end, amp, harmonics, attack=.012, drop=.15, bend=1,
              wobble=0):
        """Pitch-integrated ribbon with independent waveform and amplitude contour."""
        phase = 0.0

        def sample(t):
            nonlocal phase
            u = t / length
            pitch = start + (end - start) * u ** bend
            phase += TAU * pitch * (1 + wobble * math.sin(TAU * 13 * t)) / RATE
            shape = sum(v * math.sin((k + 1) * phase) for k, v in enumerate(harmonics))
            return amp * shape * smooth(t, attack, (1 - u) / drop)

        self.mix(at, length, sample)

    def air(self, at, length, start, end, amp, low, attack_position=.35):
        """Moving turbulence band. Its flow peaks and decays rather than clicking."""
        fast = slow = 0.0
        highpass = 1 - math.exp(-TAU * low / RATE)

        def sample(t):
            nonlocal fast, slow
            u = t / length
            cutoff = start + (end - start) * math.sin(math.pi * u)
            noise = self.random.uniform(-1, 1)
            fast += (1 - math.exp(-TAU * cutoff / RATE)) * (noise - fast)
            slow += highpass * (noise - slow)
            rise = min(1, u / attack_position)
            fall = min(1, (1 - u) / (1 - attack_position))
            return amp * (fast - slow) * (rise * fall) ** 1.55

        self.mix(at, length, sample)

    def grains(self, at, duration, count, amplitude):
        """Discrete fragments, centred on irregular cracks rather than a noise bed."""
        for _ in range(count):
            age = duration * self.random.random() ** 1.75
            pitch = self.random.uniform(850, 7400)
            decay = self.random.uniform(.0012, .011)
            strength = amplitude * self.random.uniform(.25, 1) * math.exp(-age * 14)
            self.modes(at + age, [(pitch, decay, strength)])

    def foley(self, file, at, amp, ratio=1):
        with wave.open(str(HERE / "Foley" / file), "rb") as stream:
            assert (stream.getframerate(), stream.getnchannels(), stream.getsampwidth()) == (RATE, 1, 2)
            raw = struct.unpack(f"<{stream.getnframes()}h", stream.readframes(stream.getnframes()))
        peak = max(map(abs, raw))

        def sample(t):
            position = t * RATE * ratio
            i = min(int(position), len(raw) - 2)
            return amp * (raw[i] + (raw[i + 1] - raw[i]) * (position - i)) / peak

        self.mix(at, (len(raw) - 1) / (RATE * ratio), sample)

    def save(self):
        # Limit peaks, retain transient shape, and remove residual energy at EOF.
        mix = [math.tanh(value) * min(1, (len(self.samples) - 1 - i) / (RATE * .018))
               for i, value in enumerate(self.samples)]
        scale = self.peak * 32767 / max(map(abs, mix))
        with wave.open(str(OUT / f"{self.name}.wav"), "wb") as output:
            output.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
            output.writeframes(struct.pack(f"<{len(mix)}h", *(round(scale * x) for x in mix)))


def chef():
    s = Cue("Eat", .72, .58)
    s.foley("AppleBite.wav", 0, 1.0)
    s.foley("AppleChew.wav", .25, .55, .89)
    s.foley("AppleChew.wav", .385, .43, .77)
    s.slide(.54, .13, 173, 69, .28, (1, .38, .16), bend=.65, attack=.021)
    yield s

    s = Cue("Dodge", .22, .42)
    s.air(0, .214, 2100, 8350, 1, 1620, .47)
    s.slide(.077, .087, 850, 490, .058, (1, .18), attack=.03)
    yield s

    s = Cue("ShoulderBash", .22, .71)
    s.modes(.003, [(114,.023,1), (236,.017,.57), (487,.012,.29), (1350,.004,.39)])
    s.grains(.003, .024, 7, .19)
    s.modes(.029, [(83,.036,.28), (309,.014,.23)])
    yield s

    s = Cue("BellySlam", .65, .76)
    s.slide(.002, .39, 96, 42, 1, (1,.29,.11), attack=.009, drop=.90, bend=.38, wobble=.045)
    s.modes(.018, [(77,.073,.78), (141,.038,.36), (264,.023,.30)])
    s.foley("TomatoSplash.wav", .02, .40, .70)
    s.slide(.184, .29, 139, 60, .33, (1,.3), attack=.014, drop=.82, wobble=.10)
    yield s

    s = Cue("Shockwave", .96, .65)
    for at, frequency, gain in ((0,675,.66),(.092,505,.52),(.221,362,.40),(.408,248,.29)):
        s.slide(at, .48, frequency, frequency*.59, gain, (1,.27,.29,.13),
                attack=.019, drop=.86, bend=.42, wobble=.024)
        s.modes(at + .049, [(frequency*1.37,.084,.19), (frequency*.76,.12,.17)])
    yield s

    s = Cue("ChefHit", .22, .46)
    s.slide(.01,.16,207,131,.66,(1,.59,.22,.34,.15),attack=.017,drop=.74,bend=.58)
    s.modes(0, [(286,.018,.52),(640,.013,.28),(194,.028,.43)])
    yield s

    s = Cue("ChefDeath", .90, .55)
    for at, note in ((.0,377),(.15,317),(.33,251)):
        s.slide(at,.23,note,note*.86,.5,(1,.49,.18,.14),attack=.018,drop=.63,wobble=.035)
    s.slide(.49,.38,179,87,.48,(1,.31,.13),attack=.027,drop=.86,bend=1.5)
    yield s


def lokmaci():
    s = Cue("ProjectileThrow", .28, .58)
    s.slide(.008,.108,235,1170,.89,(1,.36,.15),attack=.012,drop=.24,bend=.74,wobble=.035)
    s.slide(.095,.15,1110,394,.51,(1,.43,.10),attack=.007,drop=.8,wobble=.095)
    s.modes(.02, [(470,.034,.23),(761,.027,.22)])
    yield s

    s = Cue("ProjectileImpact", .36, .62)
    s.foley("TomatoSplash.wav", 0, 1.0)
    s.modes(.017, [(108,.036,.47),(225,.016,.26)])
    s.foley("TomatoSplash.wav", .136, .27, .85)
    yield s

    s = Cue("BombWarning", 1.60, .55)
    for at, note, gain in ((.01,481,.51),(.51,567,.63),(.94,684,.71),(1.27,819,.81)):
        s.modes(at, [(note,.098,gain), (note*2.48,.034,.42*gain),
                     (note*3.19,.021,.33*gain)])
        s.modes(at + .022, [(note*.505,.065,.24)])
    yield s

    s = Cue("BombBurst", .82, .76)
    s.slide(0, .42, 108, 40, .98, (1,.39,.21), attack=.006, drop=.96, bend=.36)
    s.modes(0, [(73,.087,.81),(153,.062,.62),(322,.038,.5)])
    s.grains(0, .26, 38, .38)
    s.foley("TomatoSplash.wav", .035, .42, .80)
    s.grains(.19, .25, 20, .17)
    yield s

    s = Cue("DashWarning", .85, .55)
    s.slide(0,.82,83,231,.65,(1,.63,.37,.17),attack=.59,drop=.14,bend=1.65,wobble=.033)
    s.slide(.18,.64,172,466,.32,(1,.45,.15),attack=.39,drop=.21,bend=1.5)
    s.air(.28,.54,870,2980,.48,481,.79)
    yield s

    s = Cue("DashRush", .42, .57)
    s.air(0,.40,750,4480,1.22,260,.23)
    s.slide(.028,.28,179,74,.69,(1,.54,.20),attack=.028,drop=.95,bend=.48,wobble=.067)
    s.grains(.04,.10,9,.14)
    yield s

    s = Cue("DashImpact", .38, .73)
    s.modes(.003,[(82,.061,1),(180,.044,.62),(415,.043,.43),(582,.057,.38),(921,.038,.27)])
    s.grains(.003,.047,12,.21)
    s.modes(.047,[(61,.062,.42),(707,.032,.18)])
    yield s

    s = Cue("LokmaciHit", .27, .48)
    s.modes(0,[(138,.031,.56),(525,.042,.64),(1016,.030,.42),(1447,.015,.31)])
    s.foley("TomatoSplash.wav", .026, .34, 1.2)
    yield s

    s = Cue("LokmaciDeath", .94, .55)
    s.slide(0,.42,229,91,.55,(1,.49,.19),attack=.032,drop=.72,wobble=.10)
    s.foley("TomatoSplash.wav", .24, .48, .70)
    s.slide(.42,.40,132,48,.67,(1,.39,.17),attack=.035,drop=.92,bend=.63,wobble=.055)
    s.modes(.60,[(69,.072,.41),(124,.055,.24)])
    yield s


if __name__ == "__main__":
    for group in (chef(), lokmaci()):
        for cue in group:
            cue.save()
