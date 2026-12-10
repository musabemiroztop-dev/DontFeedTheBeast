import unittest

from support_loss import physical_contact, time_to_limit, violation


class SupportLossTests(unittest.TestCase):
    def test_reach_time_uses_linear_and_angular_motion(self):
        row = dict(hip_x="1", hip_y="0", hip_z="0", target_x="1", target_y="0", target_z="0",
                   root_x="0", root_z="0", velocity_x="0", velocity_y="0", velocity_z="0",
                   yaw_deg_s="90", max_reach_m="1")
        self.assertAlmostEqual(time_to_limit(row), 2 / 3.141592653589793)
        self.assertEqual(time_to_limit(dict(row, target_z="1.1")), 0)

    def test_high_planted_sole_is_not_sprint_flight(self):
        raised = dict(controller_grounded="1", floor_hit="1", sole_clearance_m=".031",
                      planted="1", pivot="0", margin_m="-.04")
        swing = dict(raised, planted="0", sole_clearance_m=".08")
        self.assertFalse(physical_contact(raised))
        self.assertEqual(violation([raised, swing]), "planted_above_30mm")
        self.assertEqual(violation([dict(raised, planted="0"), swing]), "")

    def test_pivot_requires_an_opposite_measured_contact(self):
        support = dict(controller_grounded="1", floor_hit="1", sole_clearance_m=".002",
                       planted="1", pivot="0", margin_m=".02")
        swing = dict(support, planted="0", pivot="1", sole_clearance_m=".08")
        self.assertEqual(violation([support, swing]), "")
        self.assertEqual(violation([dict(support, floor_hit="0"), swing]),
                         "pivot_without_opposite_support")


if __name__ == "__main__":
    unittest.main()
