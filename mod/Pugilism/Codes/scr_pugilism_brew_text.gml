function scr_pugilism_brew_text(argument0)
{
    // The middle text of an item's tooltip (self is the item): a drink also says what it does for Drunken Boxing, once that is learned.
    var _known = false;
    with (o_pass_skill_pugilism_drunken)
    {
        if (is_open && !is_enemy_skill)
            _known = true;
    }
    if (!_known)
        return argument0;
    var _line = "";
    switch (object_index)
    {
        case o_inv_ale:
            _line = "~lg~+5%~/~ Experience Gain, ~lg~-15%~/~ Abilities Energy Cost";
            break;
        case o_inv_mead:
            _line = "~lg~+5%~/~ Experience Gain, ~lg~+25%~/~ Knockback Resistance and ~lg~+25%~/~ Control Resistance";
            break;
        case o_inv_wine:
            _line = "~lg~+10%~/~ Experience Gain, ~lg~+10%~/~ Counter Chance. Counters that land grant an extra stack of ~lg~\"Rhythm\"~/~";
            break;
        case o_inv_wine1:
            _line = "~lg~+10%~/~ Experience Gain, ~lg~+10%~/~ Crit Chance. Unarmed crits gain ~lg~+25%~/~ Daze Chance";
            break;
        case o_inv_wine2:
            _line = "~lg~+15%~/~ Experience Gain, ~lg~+8%~/~ Dodge Chance, removes the Fumble Chance penalty of ~r~Drunkenness~/~";
            break;
        case o_inv_brandy:
            _line = "~lg~+15%~/~ Experience Gain, unarmed strikes that land replenish ~lg~1%~/~ Max Health";
            break;
        case o_inv_spirit:
            _line = "~lg~+5%~/~ Experience Gain, ~lg~+50%~/~ Weapon Damage, and it works at ~sy~IV~/~ stacks of ~r~Drunkenness~/~ too. When it wears off, you lose all Energy and get a long ~r~Hangover~/~ with no ~lg~\"Rhythm\"~/~ and ~r~-25%~/~ Weapon Damage";
            break;
    }
    if (_line == "")
        return argument0;
    return argument0 + ((argument0 == "") ? "" : "\n\n") + "~w~Drunken Boxing:~/~ " + _line + ".";
}
