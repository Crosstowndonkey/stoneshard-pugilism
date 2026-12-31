function scr_pugilism_glove_text(argument0)
{
    // The middle text of a piece of gear's tooltip (self is the item): what gloves do for unarmed strikes. The fist weapons always say it; other gloves only to someone who knows Pugilism.
    if (scr_weapon_array_get_simple("Slot", ds_map_find_value(data, "idName"), "") != "Arms")
        return argument0;
    var _own = scr_pugilism_fist_item(ds_map_find_value(data, "idName"));
    if (_own[0] == 0 && scr_pugilism_known() < 1)
        return argument0;
    // The game's own word for "no middle text".
    if (argument0 == "N/A")
        argument0 = "";
    var _def = ds_map_find_value(data, "DEF");
    if (is_undefined(_def))
        _def = 0;
    // The game's own sum: a third of the gloves' Protection; all of it as the item is now, damaged or not.
    var _damage = string_replace(string_format((_own[0] + 0.33 * scr_real_lite(_def)) * DurDecrease, 1, 1), ".0", "");
    // In the language the game is set to: 1 = Russian, all others English.
    var _russian = global.language == 1;
    var _line = "~lg~+" + _damage + (_russian ? "~/~ к урону" : "~/~ Damage");
    if (_own[1] > 0)
        _line += ", ~lg~+" + string(math_round(_own[1] * DurDecrease)) + (_russian ? "%~/~ к шансу оглушения" : "%~/~ Stun Chance");
    if (_own[2] > 0)
        _line += ", ~lg~+" + string(math_round(_own[2] * DurDecrease)) + (_russian ? "%~/~ к шансу кровотечения" : "%~/~ Bleed Chance");
    return argument0 + ((argument0 == "") ? "" : "\n\n") + (_russian ? "~w~Безоружные удары:~/~ " : "~w~Unarmed strikes:~/~ ") + _line + ".";
}
