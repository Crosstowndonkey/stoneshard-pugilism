function scr_pugilism_refit()
{
    // Fist weapons made with an older version get the numbers of today (self is the item, or the item lying on the ground). The game keeps every item's own numbers in the save, so a change to the table alone only reaches new ones.
    // [stat, what it was]; what it is now comes from the game's table. First the numbers before 0.11.0: Physical Resistance comes first, it changed on all four pairs then, so it tells such a pair from a newer one.
    var _id = ds_map_find_value(data, "idName"), _was = [];
    switch (_id)
    {
        case "Studded Hand Wraps":
            _was = [["Physical_Resistance", 0]];
            break;
        case "Cestus":
            _was = [["Physical_Resistance", 5], ["Bleeding_Resistance", 6]];
            break;
        case "Knuckledusters":
            _was = [["Physical_Resistance", 6], ["Bleeding_Resistance", 8], ["DEF", 5], ["FMB", 3]];
            break;
        case "Spiked Gauntlets":
            _was = [["Physical_Resistance", 20], ["Bleeding_Resistance", 25], ["DEF", 12]];
            break;
        default:
            exit;
    }
    // An item without any numbers yet is still being made.
    if (is_undefined(ds_map_find_value(data, "DEF")))
        exit;
    // Without what an enchantment added: the game notes each one as text, like "Physical_Resistance +7%".
    var _base = ds_map_find_value(data, "Physical_Resistance");
    if (is_undefined(_base))
        _base = 0;
    for (var _i = 0; _i < 10; _i++)
    {
        var _enchant = ds_map_find_value(data, "Char" + string(_i));
        if (is_undefined(_enchant))
            break;
        if (string_pos("Physical_Resistance ", _enchant) == 1)
            _base -= real(string_digits(_enchant));
    }
    if (_base != _was[0][1])
    {
        // Not that old. 0.11.0 and 0.11.1 had 1 more Protection on two of them; "Main" holds the plain Protection, without what an enchantment added.
        var _plain = ds_map_find_value(data, "Main");
        var _spot = is_undefined(_plain) ? -1 : ds_list_find_index(_plain, "DEF");
        if (_spot < 0)
            exit;
        var _old = (_id == "Knuckledusters") ? 10 : ((_id == "Spiked Gauntlets") ? 13 : -1);
        if (ds_list_find_value(_plain, _spot + 1) != _old)
            exit;
        _was = [["DEF", _old]];
    }
    // Only the difference, so enchantments and curses keep what they added. Wear isn't touched.
    for (var _i = 0; _i < array_length(_was); _i++)
    {
        var _stat = _was[_i][0], _more = scr_weapon_array_get_simple(_stat, _id, 0) - _was[_i][1], _value = ds_map_find_value(data, _stat);
        if (is_undefined(_value))
            _value = 0;
        ds_map_set(data, _stat, _value + _more);
        if (_stat == "DEF")
        {
            // The game keeps the plain Protection a second time.
            var _main = ds_map_find_value(data, "Main");
            var _at = is_undefined(_main) ? -1 : ds_list_find_index(_main, "DEF");
            if (_at >= 0)
                ds_list_set(_main, _at + 1, ds_list_find_value(_main, _at + 1) + _more);
        }
    }
}
