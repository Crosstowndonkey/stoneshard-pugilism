function scr_pugilism_steady(argument0)
{
    // Drunken Boxing works for the one who is drunk (argument0): then drink doesn't confuse him. o_db_drunk asks each turn.
    if (!instance_exists(argument0))
        return false;
    if (!is_player(argument0))
        return false;
    return scr_pugilism_drunk() > 0;
}
