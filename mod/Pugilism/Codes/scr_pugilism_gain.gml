function scr_pugilism_gain(argument0)
{
    // The player gains this much Rhythm. After spirit there is none until the hangover is over.
    if (instance_exists(o_b_pugilism_crash))
        exit;
    var _gain = argument0;
    var _rhythm = -4;
    with (o_b_pugilism_rhythm)
        _rhythm = id;
    if (_rhythm == -4)
        scr_effect_create(o_b_pugilism_rhythm, -1, o_player, o_player, _gain);
    else
    {
        with (_rhythm)
        {
            stage = min(stage + _gain, max_stage);
            struck = true;
            event_user(5);
        }
    }
}
