function scr_pugilism_worn()
{
    // The same three numbers for the gloves the player wears, less when they are worn out: the game lowers a damaged item's other bonuses by the same share.
    var _own = [0, 0, 0];
    with (o_inv_gloves)
    {
        if (instance_exists(children))
        {
            with (children)
            {
                _own = scr_pugilism_fist_item(ds_map_find_value(data, "idName"));
                _own = [_own[0] * DurDecrease, math_round(_own[1] * DurDecrease), math_round(_own[2] * DurDecrease)];
            }
        }
    }
    return _own;
}
