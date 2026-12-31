function scr_pugilism_drunk()
{
    // Drunken Boxing: how drunk the player is (I, II or III), or 0 when the skill does nothing: not learned, no free hand, sober, or too drunk (IV).
    // With spirit as the last drink, IV counts as III.
    var _open = false;
    with (o_pass_skill_pugilism_drunken)
    {
        if (is_open && !is_enemy_skill)
            _open = true;
    }
    if (!_open || scr_pugilism_hands() < 1)
        return 0;
    var _stage = 0;
    with (o_db_drunk)
    {
        if (is_player(target))
            _stage = stage;
    }
    if (_stage == 4 && instance_exists(o_b_pugilism_brew_spirit))
        return 3;
    return (_stage <= 3) ? _stage : 0;
}
