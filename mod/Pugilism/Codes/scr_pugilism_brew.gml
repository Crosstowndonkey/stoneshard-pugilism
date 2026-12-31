function scr_pugilism_brew()
{
    // Runs at the end of having a drink (self is the bottle). For someone who knows Drunken Boxing, the last kind drunk leaves its own small effect.
    var _known = false;
    with (o_pass_skill_pugilism_drunken)
    {
        if (is_open && !is_enemy_skill)
            _known = true;
    }
    if (!_known)
        exit;
    var _brew = -4;
    switch (object_index)
    {
        case o_inv_ale:
            _brew = o_b_pugilism_brew_ale;
            break;
        case o_inv_mead:
            _brew = o_b_pugilism_brew_mead;
            break;
        case o_inv_wine:
            _brew = o_b_pugilism_brew_fortified;
            break;
        case o_inv_wine1:
            _brew = o_b_pugilism_brew_vermouth;
            break;
        case o_inv_wine2:
            _brew = o_b_pugilism_brew_elven;
            break;
        case o_inv_brandy:
            _brew = o_b_pugilism_brew_brandy;
            break;
        case o_inv_spirit:
            _brew = o_b_pugilism_brew_spirit;
            break;
        case o_inv_donkeypunch:
            _brew = o_b_pugilism_brew_donkey;
            break;
    }
    if (_brew == -4)
        exit;
    // Spirit stays to the end, whatever is drunk after it: its price can't be dodged with another drink. And none of its strength during that hangover.
    if (instance_exists(o_b_pugilism_brew_spirit))
        exit;
    if (_brew == o_b_pugilism_brew_spirit && instance_exists(o_b_pugilism_crash))
        exit;
    with (o_b_pugilism_brew)
    {
        if (object_index != _brew)
            instance_destroy();
    }
    if (!instance_exists(_brew))
        scr_effect_create(_brew, -1, o_player, o_player);
    with (_brew)
        alarm[9] = 5;
}
