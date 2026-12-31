function scr_pugilism_brew_text(argument0)
{
    // The middle text of an item's tooltip (self is the item): a drink also says what it does for Drunken Boxing, once that is learned.
    var _known = false;
    with (o_pass_skill_pugilism_drunken)
    {
        if (is_open && !is_enemy_skill)
            _known = true;
    }
    if (!_known)
        return argument0;
    // In the language the game is set to: 1 = Russian, all others English.
    var _russian = global.language == 1;
    var _line = "";
    switch (object_index)
    {
        case o_inv_ale:
            _line = _russian ? "~lg~+5%~/~ к получаемому опыту, ~lg~-15%~/~ к затратам на способности"
                : "~lg~+5%~/~ Experience Gain, ~lg~-15%~/~ Abilities Energy Cost";
            break;
        case o_inv_mead:
            _line = _russian ? "~lg~+5%~/~ к получаемому опыту, ~lg~+25%~/~ к сопр. перемещению и ~lg~+25%~/~ к сопр. контролю"
                : "~lg~+5%~/~ Experience Gain, ~lg~+25%~/~ Move Resistance and ~lg~+25%~/~ Control Resistance";
            break;
        case o_inv_wine:
            _line = _russian ? "~lg~+10%~/~ к получаемому опыту, ~lg~+10%~/~ к шансу контрудара. Успешные безоружные контрудары дают дополнительную степень ~lg~\"Ритма\"~/~"
                : "~lg~+10%~/~ Experience Gain, ~lg~+10%~/~ Counter Chance. Counters that land grant an extra stack of ~lg~\"Rhythm\"~/~";
            break;
        case o_inv_wine1:
            _line = _russian ? "~lg~+10%~/~ к получаемому опыту, ~lg~+10%~/~ к шансу крита. Даёт критическим безоружным ударам ~lg~+25%~/~ к шансу ошеломления"
                : "~lg~+10%~/~ Experience Gain, ~lg~+10%~/~ Crit Chance. Unarmed crits gain ~lg~+25%~/~ Daze Chance";
            break;
        case o_inv_wine2:
            _line = _russian ? "~lg~+15%~/~ к получаемому опыту, ~lg~+8%~/~ к шансу уклонения. Убирает штраф к шансу неудачи у ~r~опьянения~/~"
                : "~lg~+15%~/~ Experience Gain, ~lg~+8%~/~ Dodge Chance, removes the Fumble Chance penalty of ~r~Drunkenness~/~";
            break;
        case o_inv_brandy:
            _line = _russian ? "~lg~+15%~/~ к получаемому опыту. Успешные безоружные удары восполняют ~lg~1%~/~ запаса здоровья"
                : "~lg~+15%~/~ Experience Gain, unarmed strikes that land replenish ~lg~1%~/~ Max Health";
            break;
        case o_inv_donkeypunch:
            _line = _russian ? "~lg~+15%~/~ к получаемому опыту.\nДаёт умениям-пинкам ~lg~+40%~/~ к урону оружия, увеличивает дистанцию их отбрасывания на ~lg~1~/~ клетку и уменьшает их время восст. на ~lg~2~/~ хода. Отбрасывание цели умением-пинком в любое препятствие даёт степень ~lg~\"Ритма\"~/~"
                : "~lg~+15%~/~ Experience Gain. Kicks gain ~lg~+40%~/~ Weapon Damage, knock enemies back ~lg~1~/~ tile further, and their cooldowns are ~lg~2~/~ turns shorter. Knocking an enemy into something grants an extra stack of ~lg~\"Rhythm\"~/~";
            break;
        case o_inv_spirit:
            _line = _russian ? "~lg~+5%~/~ к получаемому опыту, ~lg~+50%~/~ к урону оружия. Позволяет бонусам этого пассивного умения работать и при ~sy~IV~/~ степени ~r~опьянения~/~.\nПосле окончания эффекта или после ~r~320~/~ ходов выжигает весь запас энергии и накладывает длительное ~r~похмелье~/~, не позволяющее получать ~lg~\"Ритм\"~/~ и дающее ~r~-25%~/~ к урону оружия"
                : "~lg~+5%~/~ Experience Gain, ~lg~+50%~/~ Weapon Damage, and it works at ~sy~IV~/~ stacks of ~r~Drunkenness~/~ too. When it wears off, you lose all Energy and get a long ~r~Hangover~/~ with no ~lg~\"Rhythm\"~/~ and ~r~-25%~/~ Weapon Damage";
            break;
    }
    if (_line == "")
        return argument0;
    return argument0 + ((argument0 == "") ? "" : "\n\n") + (_russian ? "~w~\"Пьяный бокс\":~/~ " : "~w~Drunken Boxing:~/~ ") + _line + ".";
}
