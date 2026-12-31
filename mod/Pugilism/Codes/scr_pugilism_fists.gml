function scr_pugilism_fists()
{
    // Runs at the end of the game's combat sums (scr_atr_calc_combat). Bare hands there do 4 + a third of Strength + a third of glove Protection.
    // For a trained fighter: a flat bonus, less with something in one hand, and the shown damage counts Weapon Damage, as for a weapon.
    if (!is_player(id))
        exit;
    pugilism_blunt = -1;
    // True while a torch in the hand strikes instead of the fist: then it is not an unarmed strike (no Rhythm, no Body Work).
    pugilism_torch = false;
    var _worn = scr_pugilism_worn();
    var _known = scr_pugilism_known();
    if (_known < 1)
    {
        // Fist weapons are only gloves with something on them: they work for anyone. Without a skill of the tree the rest stays the game's own.
        if (_worn[0] > 0 && Blunt_Damage == melee_damage && DMG == melee_damage && last_skill != o_skill_ram && last_skill != o_skill_breakthrough)
        {
            Blunt_Damage += _worn[0];
            DMG = Blunt_Damage;
            Stun_Chance += _worn[1];
            Bleeding_Chance += _worn[2];
        }
        exit;
    }
    var _hands = scr_pugilism_hands();
    // The passives depend on hands, gloves, attributes and drink, but the game doesn't refresh them when an item is put on: do it when one changes.
    var _brew = -4;
    with (o_b_pugilism_brew)
        _brew = object_index;
    var _drunk_stage = 0;
    with (o_db_drunk)
        _drunk_stage = stage;
    var _state = string(_brew) + "|" + string(_drunk_stage) + "|" + string(_hands) + "|" + string(scr_pugilism_gloves()) + "|" + string(AGL) + "|" + string(_known) + "|" + string(scr_pugilism_drunk()) + "|" + string(Vitality) + "|" + string(STR) + "|" + string(PRC) + "|" + string(WIL);
    if (!variable_instance_exists(id, "pugilism_state"))
        pugilism_state = "";
    if (_state != pugilism_state)
    {
        pugilism_state = _state;
        with (o_pass_skill_pugilism_slip)
            event_user(7);
        with (o_pass_skill_pugilism_knuckles)
            event_user(7);
        with (o_pass_skill_pugilism_drunken)
            event_user(7);
        with (o_pass_skill_pugilism_iron_body)
            event_user(7);
        with (o_pass_skill_right_on_target)
            event_user(7);
        with (o_b_pugilism_brew)
            event_user(5);
        stats_is_change = true;
    }
    if (isGround == -1 || _hands < 1)
        exit;
    var _dmg = melee_damage + _worn[0] + 3 + 0.3 * (_known - 1);
    if (_hands == 1)
        _dmg *= 0.75;
    // A torch counts as a weapon of its own: fists take over only when they hit harder than it does. (A buff's fire helps both, so it doesn't count here.)
    if (scr_inv_param("DMG") != 0)
    {
        if (_dmg <= Blunt_Damage + Fire_Damage - scr_buff_param("Fire_Damage"))
        {
            pugilism_torch = true;
            exit;
        }
        scr_enemy_damage_reset();
        DamageType = "Blunt_Damage";
        offDMG = 0;
    }
    Blunt_Damage = _dmg;
    pugilism_blunt = _dmg;
    DMG = _dmg * Weapon_Damage / 100;
    // The game drops the element that Seal of Power and other buffs give to strikes when the hands are empty: give it back, in full as for a weapon.
    // Kicks set only their crushing damage after this, so they keep it. Shield bashes are shield work, not fists: they stay without, as in the game.
    if (last_skill == o_skill_ram || last_skill == o_skill_breakthrough)
        exit;
    // The kicks set both chances to nothing after this, so a fist weapon's stun and bleeding stay with the fists.
    Stun_Chance += _worn[1];
    Bleeding_Chance += _worn[2];
    Fire_Damage = scr_buff_param("Fire_Damage");
    Shock_Damage = scr_buff_param("Shock_Damage");
    Frost_Damage = scr_buff_param("Frost_Damage");
    Caustic_Damage = scr_buff_param("Caustic_Damage");
    Poison_Damage = scr_buff_param("Poison_Damage");
    Arcane_Damage = scr_buff_param("Arcane_Damage");
    Psionic_Damage = scr_buff_param("Psionic_Damage");
    Unholy_Damage = scr_buff_param("Unholy_Damage");
    Sacred_Damage = scr_buff_param("Sacred_Damage");
    // What the character sheet adds to the crushing damage.
    magicMainDMG = (Fire_Damage + Shock_Damage + Frost_Damage + Caustic_Damage + Poison_Damage + Arcane_Damage + Psionic_Damage + Unholy_Damage + Sacred_Damage) * Magic_Power / 100;
    magicOffDMG = magicMainDMG;
}
