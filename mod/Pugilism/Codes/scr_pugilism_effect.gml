function scr_pugilism_effect(argument0, argument1, argument2)
{
    // Plays one of the mod's strike effects on the caller. argument1 = which way it points (1 right, -1 left), argument2 = the frame it starts on.
    // The game's own effects turn with the unit they are on (scale_update); mine keep pointing the way of the blow.
    var _effect = scr_guiAnimation(argument0, 1, 1, 0);
    with (_effect)
    {
        scale_update = false;
        image_xscale = argument1;
        image_index = argument2;
    }
    return _effect;
}
