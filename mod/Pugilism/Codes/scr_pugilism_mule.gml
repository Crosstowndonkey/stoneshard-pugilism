function scr_pugilism_mule()
{
    // Donkey Punch: does its bonus for kicks work now? As for every drink, only while Drunken Boxing does.
    if (!instance_exists(o_b_pugilism_brew_donkey))
        return false;
    return scr_pugilism_drunk() > 0;
}
