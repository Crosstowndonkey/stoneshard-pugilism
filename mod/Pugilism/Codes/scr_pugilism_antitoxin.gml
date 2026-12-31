function scr_pugilism_antitoxin(argument0)
{
    // Around the game's own Antitoxin, which halves a hangover (argument0: false = just before, true = just after).
    // Of a hangover from spirit only the first one does. The effect's stage keeps count: 1 = none yet, 2 = used; a save keeps it.
    with (o_b_pugilism_crash)
    {
        var _left = 0;
        with (o_db_hangover)
        {
            if (is_player(target))
                _left = duration;
        }
        if (!argument0)
            before = _left;
        else if (stage < 2)
            stage = 2;
        else
        {
            var _before = before;
            with (o_db_hangover)
            {
                if (is_player(target))
                    duration = _before;
            }
        }
    }
}
