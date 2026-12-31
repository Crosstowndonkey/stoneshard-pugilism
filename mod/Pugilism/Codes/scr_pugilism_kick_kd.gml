function scr_pugilism_kick_kd(argument0)
{
    // Runs in every skill as its cooldown starts (self is the skill); argument0 = that cooldown. Donkey Punch: kicks come back 2 turns sooner.
    if (skill != "Power_Kick" && skill != "Sweep" && skill != "Pugilism_Donkey_Kick")
        return argument0;
    if (!is_player(owner))
        return argument0;
    if (!scr_pugilism_mule())
        return argument0;
    return max(1, argument0 - 2);
}
