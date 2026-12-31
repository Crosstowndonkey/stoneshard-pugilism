function scr_pugilism_recipes(argument0)
{
    // The crafting window lists the recipes the character knows. Whoever knows Drunken Boxing also sees the punch.
    // It goes into a copy of the list, never into the character's own: that one is saved, and a save must open without the mod.
    var _known = false;
    with (o_pass_skill_pugilism_drunken)
    {
        if (is_open && !is_enemy_skill)
            _known = true;
    }
    if (!_known)
        return argument0;
    if (!variable_global_exists("pugilism_recipe_list"))
        global.pugilism_recipe_list = ds_list_create();
    ds_list_copy(global.pugilism_recipe_list, argument0);
    ds_list_add(global.pugilism_recipe_list, "donkeypunch");
    return global.pugilism_recipe_list;
}
