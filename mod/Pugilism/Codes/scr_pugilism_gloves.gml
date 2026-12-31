function scr_pugilism_gloves()
{
    // Protection of the worn gloves, taken back out of the game's own sum for bare hands (4 + 0.33 x Strength + 0.33 x glove Protection).
    var _def = 0;
    with (o_player)
        _def = max(0, (melee_damage - 4 - 0.33 * STR) / 0.33);
    return _def;
}
