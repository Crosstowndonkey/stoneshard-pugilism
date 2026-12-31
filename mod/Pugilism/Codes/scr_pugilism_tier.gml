function scr_pugilism_tier(argument0)
{
    // The skills of one tier as the game's lessons and books want them: a name, then the skills it unlocks. No number = tier 1.
    if (argument0 == 2)
        return ["Pugilism", o_skill_pugilism_hip_throw_ico, o_skill_pugilism_guard_ico, o_pass_skill_pugilism_body_work, o_pass_skill_pugilism_drunken];
    if (argument0 == 3)
        return ["Pugilism", o_skill_pugilism_donkey_kick_ico, o_skill_pugilism_haymaker_ico, o_pass_skill_pugilism_next_round, o_pass_skill_pugilism_iron_body];
    return ["Pugilism", o_skill_pugilism_one_two_ico, o_pass_skill_pugilism_slip, o_skill_pugilism_gut_punch_ico, o_pass_skill_pugilism_knuckles];
}
