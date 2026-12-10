import csv
import io
import unittest

from reach_budget import report


class ReachBudgetTests(unittest.TestCase):
    def test_geometry_and_claimed_support(self):
        base = dict(kg="60", phase="sprint", repeat="1", frame="1", floor_hit="1",
                    controller_grounded="1", planted="1", sole_clearance_m=".04",
                    anim_state="Sprint", velocity_x="3", velocity_z="0", max_reach_m="5",
                    hip_y="4", target_y="0", yaw_deg_s="0", hip_x="0", hip_z="0",
                    root_x="0", root_z="0", margin_m="-.01", pivot_remaining_s="0",
                    gait_estimated_remaining_s="0")
        swing = dict(base, planted="0", gait_estimated_remaining_s=".1")
        source = io.StringIO()
        writer = csv.DictWriter(source, fieldnames=base)
        writer.writeheader()
        writer.writerows((base, swing, dict(swing, frame="2"), dict(swing, frame="2")))
        source.seek(0)
        result = io.StringIO()
        report(source, result)
        row = next(csv.DictReader(io.StringIO(result.getvalue())))
        self.assertEqual(float(row["median_one_sided_horizontal_m"]), 3.0)
        self.assertAlmostEqual(float(row["median_required_travel_95ms_m"]), .285)
        self.assertEqual(float(row["theoretical_min_steps_per_s_at_medians"]), .5)
        self.assertEqual(row["sprint_unclaimed_flight_frames"], "1")
        self.assertEqual(row["sprint_raised_claimed_support_frames"], "1")
        self.assertEqual(row["planted_overreach_samples"], "1")


if __name__ == "__main__":
    unittest.main()
