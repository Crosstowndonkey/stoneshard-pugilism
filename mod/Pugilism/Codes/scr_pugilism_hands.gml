function scr_pugilism_hands()
{
    // How many hands are free to punch: 2, 1 (the other holds a shield, torch, lantern or hunting net), or 0 (a weapon, or both full).
    // It looks at what is in the slots, not at "equipped": the game unequips everything for the moment of an unarmed skill.
    var _free = 2;
    var _slots = [o_inv_right_hand, o_inv_left_hand];
    for (var _i = 0; _i < 2; _i++)
    {
        with (_slots[_i])
        {
            if (instance_exists(children))
            {
                var _light = object_is_ancestor(children.object_index, o_inv_torches) || children.object_index == o_inv_net;
                if (_light)
                    _free -= 1;
                else if (children.type == "shield")
                    _free -= 1;
                else
                    _free -= 2;
            }
        }
    }
    return max(0, _free);
}
