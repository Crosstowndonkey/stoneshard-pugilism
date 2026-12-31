function scr_pugilism_known()
{
    // How many skills of the Pugilism tree the player has learned.
    var _known = 0;
    with (o_skill_ico)
    {
        if (is_open && !is_enemy_skill && branch == "pugilism")
            _known++;
    }
    return _known;
}
