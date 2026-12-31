function scr_pugilism_need(argument0)
{
    // The line under a skill that says what it needs: argument0 = free hands (1 or 2). In the language the game is set to (1 = Russian; all others English).
    if (global.language == 1)
        return (argument0 == 2) ? "- Требуется две свободных руки" : "- Требуется одна свободная рука";
    return (argument0 == 2) ? "- Requires both hands to be empty" : "- Requires a free hand";
}
