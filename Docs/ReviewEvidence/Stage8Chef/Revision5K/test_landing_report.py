import csv
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from landing_report import summarize


class LandingReportTests(unittest.TestCase):
    def test_sprint_flight_and_brake_air_are_separate(self):
        with TemporaryDirectory() as directory:
            path = Path(directory) / "frames.csv"
            common = dict(target_kg=60, repetition=1, floor_hit=1, controller_grounded=1,
                          clip_support=0, root_x=0, root_z=0, sole_x=0, sole_z=.2)
            data = []
            for frame, phase, state, height in (
                (1, "sprint", "Sprint", .05), (2, "sprint", "Sprint", .0),
                (3, "sprint_stop", "Sprint", .05), (4, "sprint_stop", "Walk", .05),
                (5, "sprint_stop", "Idle", .0),
            ):
                for foot in ("Foot.L", "Foot.R"):
                    data.append(dict(common, phase=phase, frame=frame, game_time_s=frame * .01,
                                     anim_state=state, sole_clearance_m=height, foot=foot))
            with path.open("w", encoding="utf-8", newline="") as stream:
                writer = csv.DictWriter(stream, fieldnames=list(data[0]))
                writer.writeheader()
                writer.writerows(data)
            rows = {row[2]: row for row in summarize(path)}
            self.assertEqual(rows["sprint"][7:9], (1, 0))
            self.assertEqual(rows["sprint_stop"][7:9], (0, 2))
            self.assertEqual(rows["sprint_stop"][9], 10.0)
            self.assertEqual(rows["sprint_stop"][3], 2)
