function scr_pugilism_wd()
{
    // The game ignores Weapon Damage for bare hands. A trained fighter's own punches count it; blows with their own damage
    // (Mighty Kick, a torch strike) have changed Blunt_Damage since scr_pugilism_fists, so they stay as the game has them.
    if (is_player(id))
    {
        if (variable_instance_exists(id, "pugilism_blunt"))
        {
            if (pugilism_blunt > 0 && Blunt_Damage == pugilism_blunt)
                return Weapon_Damage / 100;
        }
    }
    return 1;
}
