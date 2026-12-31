function scr_pugilism_behind(argument0, argument1)
{
    // Hip Throw: where argument1 lands when argument0 throws it: the tile behind the thrower, or else one of the two beside that tile.
    // Gives [x, y], or -4 when the target is too big or fixed in place, or all three tiles are taken.
    if (argument1.size == "giant" || argument1.is_poly_cell || argument1.no_tp || argument1.Knockback_Immunity)
        return -4;
    var _dx = [1, 1, 0, -1, -1, -1, 0, 1];
    var _dy = [0, 1, 1, 1, 0, -1, -1, -1];
    var _turn = [0, 1, 7];
    var _gx = floor(argument0.x / 26);
    var _gy = floor(argument0.y / 26);
    var _sx = sign(_gx - floor(argument1.x / 26));
    var _sy = sign(_gy - floor(argument1.y / 26));
    for (var _i = 0; _i < 8; _i++)
    {
        if (_dx[_i] == _sx && _dy[_i] == _sy)
        {
            for (var _j = 0; _j < 3; _j++)
            {
                var _k = (_i + _turn[_j]) % 8;
                var _nx = _gx + _dx[_k];
                var _ny = _gy + _dy[_k];
                var _x = _nx * 26 + 13;
                var _y = _ny * 26 + 13;
                // The first check is for walls and furniture, the second for anyone standing there.
                if (!scr_pat_prototype(_x, _y, 0, 0) && !instance_exists(scr_tile_get_instance(_x, _y, 0, 0)) && scr_is_ground(_x, _y))
                {
                    // Not through a wall corner either.
                    if (scr_grid_next_validate(_gx, _gy, _nx, _ny, true))
                        return [_x, _y];
                }
            }
        }
    }
    return -4;
}
