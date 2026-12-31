function scr_pugilism_aim(argument0, argument1, argument2, argument3)
{
    // Donkey Kick's tiles: may a kick from argument0, argument1 go to argument2, argument3? Only back the way the thrown enemy came from,
    // one tile away or two, and for two the tile between has to be free to hop to.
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
    var _mx = _gx + _way_x;
    var _my = _gy + _way_y;
    if (!scr_grid_next_validate(_gx, _gy, _mx, _my, true))
        return false;
    var _x = _mx * 26 + 13;
    var _y = _my * 26 + 13;
    // The game's check also counts tiles with someone on them as blocked, so those are let through: he is who the kick is for.
    var _someone = instance_exists(scr_tile_get_instance(_x, _y, 0, 0));
    if (!_someone && scr_pat_prototype(_x, _y, 0, 0))
        return false;
    if (_tx == _mx && _ty == _my)
        return true;
    if (_tx != _mx + _way_x || _ty != _my + _way_y)
        return false;
    if (_someone || !scr_is_ground(_x, _y))
        return false;
    _x = _tx * 26 + 13;
    _y = _ty * 26 + 13;
    if (!instance_exists(scr_tile_get_instance(_x, _y, 0, 0)) && scr_pat_prototype(_x, _y, 0, 0))
        return false;
    return scr_grid_next_validate(_mx, _my, _tx, _ty, true);
}
