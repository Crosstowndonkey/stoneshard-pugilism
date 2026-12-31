function scr_pugilism_crash()
{
    // The price of spirit: sober at once, no Energy, no Rhythm, and a hangover twice as long as the game's (1200 turns, longer with Intoxication).
    // o_b_pugilism_crash stays as long as the hangover, so what shortens the one shortens the other (Antitoxin: only the first, scr_pugilism_antitoxin).
    with (o_db_drunk)
    {
        if (is_player(target))
        {
            // At I the game adds no hangover of its own.
            stage = 1;
            instance_destroy();
        }
    }
    with (o_b_pugilism_rhythm)
        instance_destroy();
    o_player.MP = 0;
    var _length = math_round(2400 * (1 + scr_atr("Intoxication") * 0.01));
    var _have = false;
    with (o_db_hangover)
    {
        if (is_player(target))
        {
            duration = max(duration, _length);
            _have = true;
        }
    }
    if (!_have)
        scr_effect_create(o_db_hangover, _length, o_player, o_player);
    if (!instance_exists(o_b_pugilism_crash))
        scr_effect_create(o_b_pugilism_crash, -1, o_player, o_player);
}
