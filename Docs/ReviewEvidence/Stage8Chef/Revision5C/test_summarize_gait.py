import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Revision5B"))
from summarize_gait import contact_windows, window_metrics, summarize


def sample(t, *, state="Walk", transition="0", contact="1",
           controller_grounded="1", floor_hit="1",
           root_x=None, root_z=0.0, sole_x=None, sole_z=0.0):
    return {
        "real_time_s": str(t),
        "phase": "walk",
        "anim_state": state,
        "anim_transition": transition,
        "contact": contact,
        "controller_grounded": controller_grounded,
        "floor_hit": floor_hit,
        "root_x": str(t if root_x is None else root_x),
        "root_z": str(root_z),
        "sole_x": str(t if sole_x is None else sole_x),
        "sole_z": str(sole_z),
    }


class ContactWindowTests(unittest.TestCase):
    def test_idle_and_transition_samples_are_excluded(self):
        rows = [
            sample(0.00, state="Idle"),
            sample(0.01, transition="1"),
            sample(0.02),
            sample(0.03),
            sample(0.04),
            sample(0.05, state="Idle"),
        ]
        windows = list(contact_windows(rows))
        self.assertEqual(len(windows), 1)
        self.assertEqual([row["real_time_s"] for row in windows[0]],
                         ["0.02", "0.03", "0.04"])

    def test_false_grounded_or_missing_floor_hit_is_not_stance(self):
        rows = [
            sample(0.00, controller_grounded="0"),
            sample(0.01, floor_hit="0"),
            sample(0.02),
            sample(0.03),
            sample(0.04),
        ]
        windows = list(contact_windows(rows))
        self.assertEqual(len(windows), 1)
        self.assertEqual([row["real_time_s"] for row in windows[0]],
                         ["0.02", "0.03", "0.04"])

    def test_swing_ends_stance_and_is_not_counted(self):
        rows = [sample(0.00), sample(0.01), sample(0.02),
                sample(0.03, contact="0"),
                sample(0.04, contact="0"), sample(0.05, contact="0"),
                sample(0.06), sample(0.07), sample(0.08)]
        windows = list(contact_windows(rows))
        self.assertEqual(len(windows), 2)
        self.assertEqual(len(windows[0]), 3)
        self.assertEqual(len(windows[1]), 3)

    def test_large_real_time_gap_splits_window(self):
        rows = [sample(0.00), sample(0.01), sample(0.02),
                sample(0.20), sample(0.21), sample(0.22)]
        self.assertEqual([len(w) for w in contact_windows(rows)], [3, 3])

    def test_turn_uses_horizontal_world_displacement(self):
        rows = [
            sample(0.00, root_x=0.0, root_z=0.0, sole_x=0.0, sole_z=0.0),
            sample(0.01, root_x=0.0, root_z=0.01, sole_x=0.0, sole_z=0.002),
            sample(0.02, root_x=0.0, root_z=0.02, sole_x=0.0, sole_z=0.004),
        ]
        metrics = window_metrics(rows)
        self.assertAlmostEqual(metrics["root_displacement_m"], 0.02)
        self.assertAlmostEqual(metrics["net_sole_displacement_m"], 0.004)
        self.assertAlmostEqual(metrics["root_cancel_ratio"], 0.8)

    def test_short_contact_fragment_is_discarded(self):
        rows = [sample(0.00), sample(0.01)]
        self.assertEqual(list(contact_windows(rows)), [])

    def test_phase_summary_reports_real_time_gaps_and_stance_only(self):
        import csv
        import tempfile
        from pathlib import Path

        fields = ["variant", "target_kg", "phase", "foot", "real_time_s",
                  "anim_state", "anim_transition", "contact", "controller_grounded", "floor_hit", "root_x", "root_z",
                  "sole_x", "sole_z", "root_speed_mps", "anim_speed"]
        rows = [
            sample(0.00, state="Idle"), sample(0.01, transition="1"),
            sample(0.02), sample(0.03), sample(0.04),
            sample(0.10, state="Idle"),
        ]
        for row in rows:
            row.update({"variant": "baseline", "target_kg": "60",
                        "phase": "walk", "foot": "Foot.L",
                        "root_speed_mps": "1.0", "anim_speed": "1.0"})
        with tempfile.TemporaryDirectory() as directory:
            source = Path(directory) / "frames.csv"
            with source.open("w", newline="") as handle:
                writer = csv.DictWriter(handle, fieldnames=fields)
                writer.writeheader()
                writer.writerows(rows)
            result = list(summarize(source))
        self.assertEqual(len(result), 1)
        self.assertEqual(result[0][5], 1)
        self.assertAlmostEqual(float(result[0][10]), 0.06, places=5)
        self.assertEqual(result[0][6], "0.0200")


if __name__ == "__main__":
    unittest.main()
