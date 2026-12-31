function scr_pugilism_lesson(argument0, argument1)
{
    // A trainer's list of lessons is being made: argument0 = the skills of one lesson, argument1 = the choice the game found for it.
    if (is_array(argument0) && argument0[0] == "Pugilism")
        return "learn_pugilism_t1";
    return argument1;
}
