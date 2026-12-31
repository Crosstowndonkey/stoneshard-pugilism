function scr_pugilism_hit(argument0, argument1)
{
    // argument0 = who was hit, argument1 = a critical blow.
    // Someone's blow has landed (not dodged, blocked or fumbled). The player's unarmed blows, kicks too, build Rhythm.
    if (!is_player(id))
        exit;
    if (shoot_attack)
        exit;
    // Shield bashes are shield work, not fists.
    if (last_skill == o_skill_ram || last_skill == o_skill_breakthrough)
        exit;
    if (scr_pugilism_known() < 1 || scr_pugilism_hands() < 1)
        exit;
    // The torch struck, not the fist. (Unarmed skills put it away for the blow, so they still count.)
    if (variable_instance_exists(id, "pugilism_torch") && pugilism_torch)
        exit;
    // Drunken Boxing, very drunk: every other blow or so counts twice; on spirit, every blow.
    var _boxing = scr_pugilism_drunk();
    var _gain = 1;
    if (_boxing == 3)
    {
        if (scr_pugilism_spirit(id) || scr_chance_value(50))
            _gain = 2;
    }
    if (_boxing > 0)
    {
        // Brynn Vermouth: a critical blow dazes, as a mace's does (the game adds that in the same place, just after this).
        if (instance_exists(o_b_pugilism_brew_vermouth) && argument1 != undefined && argument1)
            Daze_Chance += 25;
        // Mannshire Fortified: a counter gives one more.
        if (instance_exists(o_b_pugilism_brew_fortified) && argument0 != undefined && global.contrattack && counterattack_target == argument0)
            _gain += 1;
        // Brandy: every blow that lands heals.
        with (o_b_pugilism_brew_brandy)
            scr_restore_hp(other.id, max(1, math_round(other.max_hp * 0.01)), "~w~" + string(name) + "~/~");
    }
    // After spirit there is no Rhythm until the hangover is over.
    if (instance_exists(o_b_pugilism_crash))
        exit;
    var _rhythm = -4;
    with (o_b_pugilism_rhythm)
        _rhythm = id;
    if (_rhythm == -4)
        scr_effect_create(o_b_pugilism_rhythm, -1, o_player, o_player, _gain);
    else
    {
        with (_rhythm)
        {
            stage = min(stage + _gain, max_stage);
            struck = true;
            event_user(5);
        }
    }
}
