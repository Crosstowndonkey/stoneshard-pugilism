function scr_pugilism_aim(argument0, argument1, argument2, argument3)
{
    // Donkey Kick's tiles: may a kick from argument0, argument1 go to argument2, argument3? Only towards the side the thrown enemy came from:
    // the tile he came from and the two beside it, or the three beyond those. For the far ones the tile to hop to has to be free.
    var _way_x = 0;
    var _way_y = 0;
    with (o_b_pugilism_opening)
    {
        _way_x = way_x;
        _way_y = way_y;
    }
    if (_way_x == 0 && _way_y == 0)
        return false;
    var _gx = floor(argument0 / 26);
    var _gy = floor(argument1 / 26);
    var _tx = floor(argument2 / 26);
    var _ty = floor(argument3 / 26);
    var _far = max(abs(_tx - _gx), abs(_ty - _gy)) == 2;
    // A far tile is one of the near three, one step further the same way.
    var _nx = _tx - _gx - (_far ? _way_x : 0);
    var _ny = _ty - _gy - (_far ? _way_y : 0);
    // The near three: next to the kicker, and at most an eighth of a turn off the way.
    if (max(abs(_nx), abs(_ny)) != 1 || (_nx * _way_x + _ny * _way_y) <= 0)
        return false;
    // The first step towards the target: the target's own tile, or the one the kick hops to (o_pugilism_donkey_kick's Alarm 0 takes the same one).
    var _mx = _gx + sign(_tx - _gx);
    var _my = _gy + sign(_ty - _gy);
    if (!scr_grid_next_validate(_gx, _gy, _mx, _my, true))
        return false;
    var _x = _mx * 26 + 13;
    var _y = _my * 26 + 13;
    // The game's check also counts tiles with someone on them as blocked, so those are let through: he is who the kick is for.
    var _someone = instance_exists(scr_tile_get_instance(_x, _y, 0, 0));
    if (!_someone && scr_pat_prototype(_x, _y, 0, 0))
        return false;
    if (!_far)
        return true;
    if (_someone || !scr_is_ground(_x, _y))
        return false;
    _x = _tx * 26 + 13;
    _y = _ty * 26 + 13;
    if (!instance_exists(scr_tile_get_instance(_x, _y, 0, 0)) && scr_pat_prototype(_x, _y, 0, 0))
        return false;
    return scr_grid_next_validate(_mx, _my, _tx, _ty, true);
}
