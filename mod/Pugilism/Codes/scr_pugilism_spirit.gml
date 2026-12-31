function scr_pugilism_spirit(argument0)
{
    // Too Drunk to Stop: spirit was drunk, and Drunken Boxing works. Then the drink doesn't put him to sleep, and every strike gives double Rhythm.
    return instance_exists(o_b_pugilism_brew_spirit) && scr_pugilism_steady(argument0);
}
