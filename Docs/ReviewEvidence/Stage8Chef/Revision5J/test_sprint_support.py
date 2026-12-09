import unittest

from sprint_support import classify


class SprintSupportTests(unittest.TestCase):
    def setUp(self):
        left = dict(foot="Foot.L", floor_hit="1", controller_grounded="1",
                    clip_support="0", sole_clearance_m=".04", anim_state="Sprint")
        self.left = left
        self.right = dict(left, foot="Foot.R")

    def test_raised_claim_cannot_be_flight(self):
        self.assertEqual(classify([self.left, self.right]), "unclaimed_airborne")
        self.assertEqual(classify([dict(self.left, clip_support="1"), self.right]),
                         "invalid_claimed_support")

    def test_flight_excludes_missing_floor_and_non_sprint_state(self):
        self.assertEqual(classify([dict(self.left, floor_hit="0"), self.right]), "unknown")
        self.assertEqual(classify([dict(self.left, anim_state="Walk"), self.right]), "airborne_outside_sprint")

    def test_penetration_is_invalid_for_a_claimed_foot(self):
        self.assertEqual(classify([dict(self.left, clip_support="1", sole_clearance_m="-.031"), self.right]),
                         "invalid_claimed_support")
