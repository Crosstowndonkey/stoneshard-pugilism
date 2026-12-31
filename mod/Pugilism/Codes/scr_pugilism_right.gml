function scr_pugilism_right()
{
    // Runs in Warfare's Right on Target, at the end of its own sums. The game gives its big bonuses only for a one-handed weapon with the other hand empty;
    // a trained fighter with two empty hands gets the same ones, except Main Hand Efficiency: that grows with every weapon skill learned,
    // and Pugilism already pays +0.3 damage per skill for that (with both, fists would beat two-handed weapons by a third).
    if (is_open && !is_enemy_skill && scr_pugilism_bare())
    {
        ds_map_replace(data, "Weapon_Damage", 0.5 * owner.AGL);
        ds_map_replace(data, "Armor_Piercing", 0.5 * owner.STR);
        ds_map_replace(data, "FMB", -0.5 * owner.PRC);
        ds_map_replace(data, "Damage_Received", -0.5 * owner.Vitality);
        ds_map_replace(data, "Abilities_Energy_Cost", -0.5 * owner.WIL);
    }
}
