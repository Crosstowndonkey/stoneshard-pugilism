function scr_pugilism_sound(argument0)
{
    // Plays one of the mod's own sounds where the caller stands. They are not in the game's file of effects, so the effects slider is applied here.
    var _sound = scr_audio_play_at(argument0);
    audio_sound_gain(_sound, global.gain_sfx, 0);
    return _sound;
}
