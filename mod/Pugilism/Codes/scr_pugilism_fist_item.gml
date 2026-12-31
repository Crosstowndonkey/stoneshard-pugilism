function scr_pugilism_fist_item(argument0)
{
    // What a pair of gloves adds to unarmed strikes by itself, on top of its Protection: [damage, Stun Chance, Bleed Chance]. argument0: the item's name in the game's table.
    // Only the fist weapons have any. These numbers never help a sword or a mace; their other bonuses are in the item's own row (FistWeapons in Pugilism.cs).
    switch (argument0)
    {
        case "Studded Hand Wraps":
            return [2, 0, 0];
        case "Cestus":
            return [3, 0, 0];
        case "Knuckledusters":
            return [4, 5, 0];
        case "Spiked Gauntlets":
            return [5, 0, 15];
    }
    return [0, 0, 0];
}
