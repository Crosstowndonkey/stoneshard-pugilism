function scr_pugilism_kick_text(argument0)
{
    // The same sums for the numbers in the kicks' tooltips. argument0: the name of the crit chance there.
    if (!instance_exists(owner) || is_enemy_skill)
        exit;
    if (!is_player(owner))
        exit;
    if (scr_pugilism_known() < 1 || scr_pugilism_hands() < 1)
        exit;
    var _rhythm = 0;
    with (o_b_pugilism_rhythm)
        _rhythm = stage;
    ds_map_replace(data, "Damage", ds_map_find_value(data, "Damage") * (owner.Weapon_Damage + (scr_pugilism_mule() ? 40 : 0)) / 100);
    ds_map_replace(data, "Hit_Chance", ds_map_find_value(data, "Hit_Chance") + 2 * _rhythm);
    ds_map_replace(data, argument0, ds_map_find_value(data, argument0) + 2 * _rhythm);
}
