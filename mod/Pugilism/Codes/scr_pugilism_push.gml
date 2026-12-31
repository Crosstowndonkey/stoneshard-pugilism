function scr_pugilism_push(argument0, argument1, argument2)
{
    // A kick knocks argument1 back: the game's own knockback, argument2 tiles (1 if not given).
    // Donkey Punch: a tile further, and Rhythm for whoever is stopped short by a wall or another body.
    var _far = (argument2 == undefined) ? 1 : argument2;
    var _mule = false;
    if (is_player(argument0))
        _mule = scr_pugilism_mule();
    if (_mule)
        _far += 1;
    var _x = argument1.xx;
    var _y = argument1.yy;
    var _done = scr_cast_knockback(argument0, argument1, _far);
    if (_done && _mule)
    {
        var _stopped = true;
        if (instance_exists(argument1))
            _stopped = max(abs(argument1.xx - _x), abs(argument1.yy - _y)) < _far * 26;
        if (_stopped)
            scr_pugilism_gain(1);
    }
    return _done;
}
