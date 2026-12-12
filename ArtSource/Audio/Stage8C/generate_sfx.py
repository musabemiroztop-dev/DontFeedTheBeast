"""Generate the original, offline Stage 8C mono PCM sound bank."""
import math
import random
import struct
import wave
from pathlib import Path

RATE = 24000
TAU = math.tau
OUT = Path(__file__).resolve().parents[3] / "Assets/_Game/Audio/Resources/Stage8C"

# length, peak, resonant contact layers (delay, pitch, decay, strength),
# and filtered texture layers (delay, low pass, high pass, decay, strength).
BANK = {
    "Walk": (.16,.23,[(0,114,.032,1),(.035,230,.022,.16)],[(0,3300,630,.027,.36)]),
    "Sprint": (.20,.31,[(0,98,.046,1),(.028,203,.033,.39)],[(0,3900,430,.036,.48)]),
    "Eat": (.43,.49,[(.03,245,.032,.25),(.17,175,.040,.28),(.285,139,.046,.37)],[(.025,3800,480,.028,1),(.15,2650,630,.042,.75),(.29,3000,560,.035,.68)]),
    "Dodge": (.34,.39,[(.11,144,.05,.16)],[(.025,2100,660,.065,.35),(.085,6500,920,.065,.65),(.153,2750,460,.073,.52)]),
    "ShoulderBash": (.35,.66,[(.04,112,.065,1),(.049,260,.045,.4),(.076,68,.074,.37)],[(.012,2200,290,.038,.50),(.04,5100,710,.031,.72)]),
    "BellySlam": (.68,.76,[(.07,50,.14,1),(.08,85,.105,.59),(.11,125,.12,.29)],[(.01,1250,105,.063,.46),(.07,3100,160,.068,.67),(.22,550,90,.12,.24)]),
    "Shockwave": (.74,.66,[(.04,142,.12,.51),(.10,93,.14,.43),(.22,63,.14,.29),(.31,188,.076,.16)],[(.03,4500,860,.090,.65),(.16,2750,490,.12,.45),(.30,1400,240,.12,.31)]),
    "ChefHit": (.23,.40,[(0,162,.048,.62),(.028,307,.045,.33)],[(0,1600,290,.039,.56)]),
    "ChefDeath": (.64,.46,[(.05,159,.093,.41),(.17,104,.11,.60),(.32,64,.105,.71)],[(.02,2180,430,.085,.32),(.30,1780,240,.094,.36)]),
    "ProjectileThrow": (.23,.41,[(.018,370,.043,.61),(.027,222,.034,.39)],[(0,7400,1200,.035,.72)]),
    "ProjectileImpact": (.21,.45,[(.014,122,.053,.70),(.029,196,.043,.36)],[(0,2900,275,.044,.82)]),
    "BombWarning": (1.60,.46,[(0,345,.061,.53),(.48,411,.057,.6),(.91,490,.051,.64),(1.24,582,.046,.73)],[(.03,2500,670,.070,.18),(.51,2920,780,.047,.20),(.95,3300,940,.048,.24),(1.26,3800,1110,.040,.26)]),
    "BombBurst": (.57,.70,[(.007,64,.092,.75),(.023,89,.096,.47),(.081,125,.071,.29)],[(0,3800,270,.077,.93),(.043,1850,180,.114,.62),(.225,2280,380,.075,.22)]),
    "DashWarning": (.85,.52,[(.0,99,.085,.73),(.16,141,.086,.65),(.33,184,.105,.52),(.52,239,.062,.62)],[(.01,1080,155,.12,.44),(.26,1300,180,.13,.45),(.52,1510,305,.10,.49)]),
    "DashRush": (.40,.52,[(.024,92,.094,.48),(.11,73,.089,.47)],[(0,4800,720,.064,.58),(.047,3050,485,.102,.81),(.18,1900,380,.078,.36)]),
    "DashImpact": (.29,.58,[(0,86,.067,.81),(.014,170,.054,.50),(.04,230,.043,.30)],[(0,4250,465,.046,.77)]),
    "LokmaciHit": (.27,.46,[(.011,190,.055,.55),(.035,116,.078,.56)],[(0,2600,390,.050,.60)]),
    "LokmaciDeath": (.70,.56,[(.033,110,.102,.56),(.16,93,.12,.63),(.32,58,.12,.65)],[(0,1720,260,.078,.46),(.19,2500,410,.099,.43),(.335,1450,240,.118,.43)]),
    "MenuClick": (.16,.31,[(0,518,.033,.56),(.012,818,.032,.48),(.021,312,.040,.24)],[(0,4010,1700,.025,.51)]),
    "Results": (.83,.46,[(0,329,.117,.62),(.086,261,.14,.56),(.22,196,.164,.56),(.40,130,.14,.34)],[(.02,3250,880,.075,.27),(.23,2400,620,.097,.27)]),
}


def generate(name, spec):
    duration, peak, bodies, textures = spec
    rng = random.Random(name)
    length = round(duration * RATE)
    samples = [0.0] * length
    for delay, pitch, decay, strength in bodies:
        start = round(delay * RATE)
        phase = 0
        for i in range(start, length):
            t = (i - start) / RATE
            phase += TAU * pitch * (0.91 + 0.20 * math.exp(-22*t)) / RATE
            tone = math.sin(phase) + .31 * math.sin(2.05*phase) + .11 * math.sin(3.37*phase)
            samples[i] += strength * tone * min(t/.004, 1) * math.exp(-t/decay)
    for delay, low, high, decay, strength in textures:
        start = round(delay * RATE)
        a = 1 - math.exp(-TAU * low / RATE)
        b = 1 - math.exp(-TAU * high / RATE)
        slow = fast = 0.0
        for i in range(start, length):
            t = (i - start) / RATE
            raw = rng.uniform(-1, 1)
            fast += a*(raw-fast)
            slow += b*(raw-slow)
            samples[i] += 2.2 * strength * (fast-slow) * min(t/.010, 1) * math.exp(-t/decay)
    for i in range(length):
        samples[i] = math.tanh(samples[i]) * min((length-i)/(.025*RATE), 1)
    gain = (32767 * peak) / max(map(abs, samples))
    path = OUT / f"{name}.wav"
    with wave.open(str(path), "wb") as target:
        target.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        target.writeframes(struct.pack(f"<{length}h", *(round(gain*x) for x in samples)))


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for cue, recipe in BANK.items():
        generate(cue, recipe)
