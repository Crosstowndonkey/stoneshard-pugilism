function scr_pugilism_line(argument0)
{
    // What a trainer says before a lesson (argument0 = the name of the line). Only Ram, the Osbrook drunkard, teaches Pugilism.
    if (argument0 != "trainer_osbrook_drunkard")
        return argument0;
    if (!scr_skill_branch_can_study(scr_pugilism_tier()))
        return argument0;
    if (scr_skill_branch_can_study(global.shields_tier1))
        return "trainer_osbrook_drunkard_both";
    return "trainer_osbrook_drunkard_fists";
}
