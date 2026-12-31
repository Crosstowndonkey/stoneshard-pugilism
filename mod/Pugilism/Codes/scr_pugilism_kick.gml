function scr_pugilism_kick()
{
    // Runs in Mighty Kick, Leg Sweep and Donkey Kick, right after they have set their own damage. For the player with the tree active,
    // kicks count Weapon Damage and Rhythm. No flat bonus per skill: kicks are cheap and quick to come back, and should stay below punches.
    if (!is_player(owner))
        exit;
    if (scr_pugilism_known() < 1 || scr_pugilism_hands() < 1)
        exit;
    var _rhythm = 0;
    with (o_b_pugilism_rhythm)
        _rhythm = stage;
    // Donkey Punch: kicks hit harder.
    var _mule = scr_pugilism_mule() ? 40 : 0;
    with (owner)
    {
        Blunt_Damage *= (Weapon_Damage + _mule) / 100;
        Hit_Chance += 2 * _rhythm;
        CRT += 2 * _rhythm;
    }
}
