using ModShardLauncher;
using ModShardLauncher.Mods;
using UndertaleModLib;
using UndertaleModLib.Models;

namespace Pugilism;

/// <summary>Pugilism for ModShardLauncher (MSL): a full skill tree that makes fighting bare-handed a real build.
/// The damage fix, Rhythm, twelve skills, their trainer and books, four fist weapons, what drinks do for Drunken Boxing, and a drink of its own.</summary>
public class Pugilism : Mod
{
    public override string Name => "Pugilism";
    public override string Author => "Crosstowndonkey";
    public override string ShortDesc => "A skill tree for fighting with your fists.";
    public override string Description => "Adds the Pugilism skill tree: fight bare-handed, build Rhythm with every blow and spend it.";
    public override string Version => "0.11.2.0";
    public override string TargetVersion => "0.9.4.25";

    /// <summary>A new object like the game's own: drawn, awake and with the same shape setting.</summary>
    static void Add(string name, string sprite, string parent) =>
        Msl.AddObject(name, sprite, parent, isVisible: true, isPersistent: false, isAwake: true, collisionShapeFlags: CollisionShapeFlags.Circle);

    static void On(string name, EventType type, uint sub, string code) => Msl.AddNewEvent(name, code, type, sub);

    public override void PatchMod()
    {
        // The skill pictures (Sprites/, frame 1 = grey, not learned yet) are placed by their middle, like the game's own.
        foreach (string icon in new[] { "one_two", "gut_punch", "hip_throw", "guard", "haymaker", "slip", "knuckles", "body_work", "drunken", "next_round", "iron_body", "donkey_kick" })
        {
            UndertaleSprite picture = DataLoader.data.Sprites.ByName("s_pugilism_" + icon);
            picture.OriginX = 12;
            picture.OriginY = 12;
        }
        // The effects' pictures sit where the game's own do.
        UndertaleSprite like = DataLoader.data.Sprites.ByName("s_b_rage");
        foreach (string icon in new[] { "rhythm", "guard_effect", "brew_ale", "brew_mead", "brew_fortified", "brew_vermouth", "brew_elven", "brew_brandy", "brew_spirit", "brew_donkey", "crash", "opening" })
        {
            UndertaleSprite picture = DataLoader.data.Sprites.ByName("s_pugilism_" + icon);
            picture.OriginX = like.OriginX;
            picture.OriginY = like.OriginY;
        }

        UndertaleSprite ground = DataLoader.data.Sprites.ByName("s_pugilism_book_ground");
        ground.OriginX = 11;
        ground.OriginY = 9;

        UndertaleSprite jug = DataLoader.data.Sprites.ByName("s_loot_donkeypunch");
        jug.OriginX = (int)jug.Width / 2;
        jug.OriginY = (int)jug.Height / 2;

        // The strikes' own effects. Speed in pictures per game step (the game's own strikes: 0.3 to 0.4).
        // The Haymaker's is quicker, so that its burst comes with the blow, five steps in.
        foreach (var (fx, x, y, speed) in new[] { ("snap", 29, 32, 0.4f), ("breath", 13, 45, 0.4f), ("hook", 43, 44, 0.5f), ("hook_full", 43, 44, 0.5f), ("arc", 33, 41, 0.4f), ("land", 19, 9, 0.4f) })
        {
            UndertaleSprite picture = DataLoader.data.Sprites.ByName("s_pugilism_fx_" + fx);
            picture.OriginX = x;
            picture.OriginY = y;
            // MSL makes plain old-style sprites, and those lose their speed when the file is saved.
            picture.IsSpecialType = true;
            picture.SVersion = DataLoader.data.Sprites.ByName("s_powerkick_hit").SVersion;
            picture.GMS2PlaybackSpeed = speed;
            picture.GMS2PlaybackSpeedType = AnimSpeedType.FramesPerGameFrame;
        }

        // 1. Objects first: the code below names them.
        Add("o_skill_category_pugilism", "", "o_skill_category_weapon");
        Add("o_skill_pugilism_one_two", "s_pugilism_one_two", "o_skill");
        Add("o_skill_pugilism_one_two_ico", "s_pugilism_one_two", "o_skill_ico");
        Add("o_pugilism_one_two", "s_powerkick_hit", "o_target_spell");
        Add("o_skill_pugilism_gut_punch", "s_pugilism_gut_punch", "o_skill");
        Add("o_skill_pugilism_gut_punch_ico", "s_pugilism_gut_punch", "o_skill_ico");
        Add("o_pugilism_gut_punch", "s_powerkick_hit", "o_target_spell");
        Add("o_pass_skill_pugilism_slip", "s_pugilism_slip", "o_skill_passive");
        Add("o_pass_skill_pugilism_knuckles", "s_pugilism_knuckles", "o_skill_passive");
        Add("o_b_pugilism_rhythm", "s_pugilism_rhythm", "o_buff_stage");
        Add("o_skill_pugilism_hip_throw", "s_pugilism_hip_throw", "o_skill");
        Add("o_skill_pugilism_hip_throw_ico", "s_pugilism_hip_throw", "o_skill_ico");
        Add("o_pugilism_hip_throw", "s_powerkick_hit", "o_target_spell");
        Add("o_skill_pugilism_guard", "s_pugilism_guard", "o_skill");
        Add("o_skill_pugilism_guard_ico", "s_pugilism_guard", "o_skill_ico");
        Add("o_b_pugilism_brew", "s_pugilism_brew_ale", "o_buff_stage");
        Add("o_b_pugilism_brew_ale", "s_pugilism_brew_ale", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_mead", "s_pugilism_brew_mead", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_fortified", "s_pugilism_brew_fortified", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_vermouth", "s_pugilism_brew_vermouth", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_elven", "s_pugilism_brew_elven", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_brandy", "s_pugilism_brew_brandy", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_spirit", "s_pugilism_brew_spirit", "o_b_pugilism_brew");
        Add("o_b_pugilism_brew_donkey", "s_pugilism_brew_donkey", "o_b_pugilism_brew");
        Add("o_b_pugilism_crash", "s_pugilism_crash", "o_buff_stage");
        Add("o_b_pugilism_opening", "s_pugilism_opening", "o_buff_stage");
        Add("o_skill_pugilism_donkey_kick", "s_pugilism_donkey_kick", "o_skill");
        Add("o_skill_pugilism_donkey_kick_ico", "s_pugilism_donkey_kick", "o_skill_ico");
        Add("o_pugilism_donkey_kick", "s_powerkick_hit", "o_target_spell");
        // The drink, set up like the game's own bottles.
        Msl.AddObject("o_inv_donkeypunch", "s_inv_donkeypunch", "o_inv_dishes_beverage", isVisible: true, isPersistent: true, isAwake: true, collisionShapeFlags: CollisionShapeFlags.Circle);
        Add("o_loot_donkeypunch", "s_loot_donkeypunch", "o_consument_loot");
        Add("o_b_pugilism_guard", "s_pugilism_guard_effect", "o_buff_stance");
        Add("o_pass_skill_pugilism_body_work", "s_pugilism_body_work", "o_skill_passive");
        Add("o_pass_skill_pugilism_drunken", "s_pugilism_drunken", "o_skill_passive");
        Add("o_skill_pugilism_haymaker", "s_pugilism_haymaker", "o_skill");
        Add("o_skill_pugilism_haymaker_ico", "s_pugilism_haymaker", "o_skill_ico");
        Add("o_pugilism_haymaker", "s_powerkick_hit", "o_target_spell");
        Add("o_pass_skill_pugilism_next_round", "s_pugilism_next_round", "o_skill_passive");
        Add("o_pass_skill_pugilism_iron_body", "s_pugilism_iron_body", "o_skill_passive");
        // Ram's two books: the item, and the book lying on the ground (it finds its item by name). Set up like the game's own treatises.
        foreach (int tier in new[] { 2, 3 })
        {
            Msl.AddObject($"o_inv_treatise_pugilism{tier}", $"s_pugilism_book{tier}", "o_inv_treatise", isVisible: true, isPersistent: true, isAwake: true, collisionShapeFlags: CollisionShapeFlags.Box);
            Add($"o_loot_treatise_pugilism{tier}", "s_pugilism_book_ground", "o_loot_treatise");
        }

        foreach (string sound in new[] { "jab", "jab2", "gut", "haymaker", "throw", "guard" })
            Sound(sound);

        // 2. Functions, in this order: MSL can only call one that has been added already.
        foreach (string f in new[] { "need", "hands", "known", "bare", "right", "drunk", "steady", "spirit", "crash", "antitoxin", "behind", "gloves", "fist_item", "refit", "worn", "glove_text", "fists", "wd", "mule", "gain", "push", "aim", "recipes", "hit", "evaded", "kick", "kick_text", "kick_kd", "brew", "brew_text", "menu", "tier", "lesson", "line", "shelf", "sound", "effect" })
            Msl.AddFunction(ModFiles.GetCode($"scr_pugilism_{f}.gml"), $"scr_pugilism_{f}");

        Tree();
        OneTwo();
        GutPunch();
        SlipAndCounter();
        HardKnuckles();
        HipThrow();
        DonkeyKick();
        FightersGuard();
        BodyWork();
        DrunkenBoxing();
        Haymaker();
        NextRound();
        IronBody();
        Rhythm();
        Brews();
        Crash();
        Texts();
        Hooks();
#if DONG_KICK
        KickName();
#endif
        Lesson();
        Books();
        Punch();
        FistWeapons();
    }

    /// <summary>One of the mod's own sounds (Sounds/, inside the dll). It goes into data.win itself, since the game's big sound files stay as they are.</summary>
    static void Sound(string name)
    {
        using Stream file = typeof(Pugilism).Assembly.GetManifestResourceStream(name) ?? throw new Exception($"Pugilism: the sound {name} is missing.");
        using MemoryStream copy = new();
        file.CopyTo(copy);
        byte[] wav = copy.ToArray();
        UndertaleData data = DataLoader.data;
        UndertaleSound like = data.Sounds.ByName("snd_SFX_empty");
        UndertaleEmbeddedAudio audio = new() { Name = data.Strings.MakeString("snd_pugilism_audio_" + name), Data = wav };
        data.EmbeddedAudio.Add(audio);
        data.Sounds.Add(new UndertaleSound
        {
            Name = data.Strings.MakeString("snd_pugilism_" + name),
            File = data.Strings.MakeString("snd_pugilism_" + name),
            Type = like.Type,
            Flags = UndertaleSound.AudioEntryFlags.IsEmbedded | UndertaleSound.AudioEntryFlags.Regular,
            Volume = 1,
            Pitch = like.Pitch,
            Preload = like.Preload,
            AudioGroup = like.AudioGroup,
            GroupID = like.GroupID,
            AudioFile = audio,
            AudioID = data.EmbeddedAudio.Count - 1
        });
    }

    static void Tree()
    {
        On("o_skill_category_pugilism", EventType.Create, 0, @"
event_inherited();
text = ""Pugilism"";
skill = [o_skill_pugilism_one_two_ico, o_pass_skill_pugilism_slip, o_skill_pugilism_gut_punch_ico, o_pass_skill_pugilism_knuckles,
    o_skill_pugilism_hip_throw_ico, o_skill_pugilism_guard_ico, o_pass_skill_pugilism_body_work, o_pass_skill_pugilism_drunken,
    o_skill_pugilism_donkey_kick_ico, o_pass_skill_pugilism_next_round, o_skill_pugilism_haymaker_ico, o_pass_skill_pugilism_iron_body];
branch_sprite = s_pugilism_branch;");
        On("o_skill_category_pugilism", EventType.Other, 24, @"
event_inherited();
var _oneTwo = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_one_two_ico, 24, 55);
var _slip = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_slip, 62, 55);
var _gutPunch = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_gut_punch_ico, 100, 55);
var _knuckles = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_knuckles, 138, 55);
var _hipThrow = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_hip_throw_ico, 24, 111);
var _guard = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_guard_ico, 62, 111);
var _bodyWork = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_body_work, 100, 111);
var _drunken = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_drunken, 138, 111);
var _donkeyKick = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_donkey_kick_ico, 24, 167);
var _nextRound = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_next_round, 62, 167);
var _haymaker = new ctr_SkillPoint(connectionsRender, o_skill_pugilism_haymaker_ico, 100, 167);
var _ironBody = new ctr_SkillPoint(connectionsRender, o_pass_skill_pugilism_iron_body, 138, 167);
var _line1 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 24, 70);
var _line2 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 62, 70);
var _line3 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 100, 70);
var _line4 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 138, 70);
var _line5 = new ctr_SkillLine(connectionsRender, s_skill_line_64, 100, 70);
var _line6 = new ctr_SkillLine(connectionsRender, s_skill_line_63, 24, 126);
var _line7 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 62, 126);
var _line8 = new ctr_SkillLine(connectionsRender, s_skill_line_63, 62, 126);
var _line9 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 100, 126);
var _line10 = new ctr_SkillLine(connectionsRender, s_skill_line_63, 100, 126);
var _line11 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 138, 126);
var _line12 = new ctr_SkillLine(connectionsRender, s_skill_line_26, 24, 126);
array_push(_hipThrow.pointsArray, [_oneTwo]);
array_push(_hipThrow.linesArray, [_line1]);
array_push(_guard.pointsArray, [_slip], [_gutPunch]);
array_push(_guard.linesArray, [_line2], [_line5]);
array_push(_bodyWork.pointsArray, [_gutPunch]);
array_push(_bodyWork.linesArray, [_line3]);
array_push(_drunken.pointsArray, [_knuckles]);
array_push(_drunken.linesArray, [_line4]);
array_push(_line1.pointsArray, [_oneTwo]);
array_push(_line2.pointsArray, [_slip]);
array_push(_line3.pointsArray, [_gutPunch]);
array_push(_line4.pointsArray, [_knuckles]);
array_push(_line5.pointsArray, [_gutPunch]);
array_push(_donkeyKick.pointsArray, [_hipThrow]);
array_push(_donkeyKick.linesArray, [_line12]);
array_push(_line12.pointsArray, [_hipThrow]);
array_push(_nextRound.pointsArray, [_hipThrow], [_guard]);
array_push(_nextRound.linesArray, [_line6], [_line7]);
array_push(_haymaker.pointsArray, [_guard], [_bodyWork]);
array_push(_haymaker.linesArray, [_line8], [_line9]);
array_push(_ironBody.pointsArray, [_bodyWork], [_drunken]);
array_push(_ironBody.linesArray, [_line10], [_line11]);
array_push(_line6.pointsArray, [_hipThrow]);
array_push(_line7.pointsArray, [_guard]);
array_push(_line8.pointsArray, [_guard]);
array_push(_line9.pointsArray, [_bodyWork]);
array_push(_line10.pointsArray, [_bodyWork]);
array_push(_line11.pointsArray, [_drunken]);");
        // Each pushed array is one way in: Fighter's Guard and all of tier 3 open from either of two skills so that nobody has to learn a skill they can't use.
    }

    /// <summary>What a tier 2 skill needs, as in the game's own trees: tier 1 taught, then level 10 or 8 points in its attributes; or its own treatise.</summary>
    static string Tier2(string attributes) => Tier(attributes, 8, 10);

    /// <summary>The same for tier 3: level 16 or 14 points, as in the game's own weapon trees.</summary>
    static string Tier3(string attributes) => Tier(attributes, 14, 16);

    static string Tier(string attributes, int points, int level) => $@"
attributes_names_to_open = [{attributes}];
attributes_value_to_open = {points};
level_to_open = {level};
tier_to_open = [""Pugilism"", o_skill_pugilism_one_two_ico, o_pass_skill_pugilism_slip, o_skill_pugilism_gut_punch_ico, o_pass_skill_pugilism_knuckles];";

    /// <summary>A skill of the tree's left side: greyed out unless both hands are empty (the game's own check only asks for one free hand).</summary>
    static void BothHands(string ico) => On(ico, EventType.Other, 25, @"
event_inherited();
if (scr_pugilism_hands() < 2)
    can_skill_use = false;");

    static void OneTwo()
    {
        // KD = cooldown, MP = Energy: the same as Double Lunge.
        SkillRow("Pugilism_One_Two;o_pugilism_one_two;Target Object;1;8;10;0;0;0;0;0;normal;;skill;0;s_powerkick_;pugilism;0;;weapon;0;0;1;;;;;");

        On("o_skill_pugilism_one_two_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_one_two;
event_perform_object(child_skill, ev_create, 0);");

        BothHands("o_skill_pugilism_one_two_ico");

        On("o_skill_pugilism_one_two", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_One_Two"";
info = scr_pugilism_need(2);
ds_list_add(attribute, ds_map_find_value(global.attribute, ""AGL""), ds_map_find_value(global.attribute, ""PRC""));
scr_skill_atr(""Pugilism_One_Two"");
startcast_sprite_tag = ""s_powerkick_"";
target_group = o_enemy;");
        // The numbers in the tooltip; the same sums as in the blow below.
        On("o_skill_pugilism_one_two", EventType.Other, 17, @"
if (instance_exists(owner))
{
    ds_map_replace(data, ""Weapon_Damage"", owner.AGL);
    ds_map_replace(data, ""Hit_Chance"", math_round(owner.PRC / 2));
}
event_inherited();");

        // The blows themselves. ""noWeapon"" makes the game put the shield or torch aside for the punch.
        On("o_pugilism_one_two", EventType.Create, 0, @"
event_inherited();
turns_left = 2;
hit = 0;
alarm0_delay = 2;
category = ""weapon"";
type = ""noWeapon"";");
        On("o_pugilism_one_two", EventType.Alarm, 0, @"
if (turns_left > 0 && instance_exists(target) && instance_exists(owner))
{
    if (turns_left == 2)
        scr_skill_call_buff(o_b_pugilism_guard, owner);
    with (owner)
    {
        if (other.turns_left == 1)
        {
            // The second punch comes from the other side, already at its crack.
            var _side = (other.target.x < x) ? 1 : -1;
            with (other.target)
                scr_pugilism_effect(s_pugilism_fx_snap, _side, 1);
            scr_pugilism_sound(snd_pugilism_jab2);
        }
        if (scr_skill_attack(""noWeapon""))
            other.hit += is_deal_damage > 0;
        scr_hit_deformation(other.target, o_hit_specialstrike);
        scr_atr_calc(id);
    }
    if (instance_exists(target))
    {
        if (target.HP <= 0)
            turns_left = 1;
    }
    alarm[0] = 5;
}
else
{
    event_user(1);
    event_inherited();
}
turns_left--;");
        // The sound starts with the swing: the hit comes two frames in, with the first blow.
        On("o_pugilism_one_two", EventType.Alarm, 10, @"
if (instance_exists(owner))
{
    with (owner)
        scr_pugilism_sound(snd_pugilism_jab);
}
if (instance_exists(target) && instance_exists(owner))
{
    var _side = (target.x < owner.x) ? -1 : 1;
    with (target)
        scr_pugilism_effect(s_pugilism_fx_snap, _side, 0);
}
event_inherited();");
        On("o_pugilism_one_two", EventType.Other, 11, @"
if (hit == 2 && is_player(owner))
    scr_skill_change_KD(o_skill_pugilism_one_two_ico, -3);");
        On("o_pugilism_one_two", EventType.Other, 25, @"
with (owner)
{
    Weapon_Damage += AGL;
    Hit_Chance += math_round(PRC / 2);
}");
    }

    /// <summary>One blow to the body: drains Energy and makes the target fumble. Works with a shield or torch too.</summary>
    static void GutPunch()
    {
        SkillRow("Pugilism_Gut_Punch;o_pugilism_gut_punch;Target Object;1;8;10;0;0;0;0;0;normal;;skill;0;s_powerkick_;pugilism;0;;weapon;0;0;1;;;;;");
        On("o_skill_pugilism_gut_punch_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_gut_punch;
event_perform_object(child_skill, ev_create, 0);");
        On("o_skill_pugilism_gut_punch", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_Gut_Punch"";
info = scr_pugilism_need(1);
ds_list_add(attribute, ds_map_find_value(global.attribute, ""STR""), ds_map_find_value(global.attribute, ""PRC""));
scr_skill_atr(""Pugilism_Gut_Punch"");
startcast_sprite_tag = ""s_powerkick_"";
target_group = o_enemy;");
        // The same sums as in the blow below.
        On("o_skill_pugilism_gut_punch", EventType.Other, 17, @"
if (instance_exists(owner))
{
    ds_map_replace(data, ""Weapon_Damage"", owner.STR);
    ds_map_replace(data, ""Energy"", 10 + owner.STR);
    ds_map_replace(data, ""FMB"", 10 + owner.PRC);
}
event_inherited();");
        On("o_pugilism_gut_punch", EventType.Create, 0, @"
event_inherited();
alarm0_delay = 3;
category = ""weapon"";
type = ""noWeapon"";");
        On("o_pugilism_gut_punch", EventType.Alarm, 0, @"
if (instance_exists(target) && instance_exists(owner))
{
    var _landed = false;
    scr_skill_call_buff(o_b_pugilism_guard, owner);
    with (owner)
    {
        scr_pugilism_sound(snd_pugilism_gut);
        if (scr_skill_attack(""noWeapon""))
            _landed = is_deal_damage > 0;
        scr_hit_deformation(other.target, o_hit_specialstrike);
        scr_atr_calc(id);
    }
    if (_landed && instance_exists(target))
    {
        if (target.HP > 0)
        {
            scr_restore_mp(target, -(target.max_mp * (10 + owner.STR) / 100));
            scr_temp_effect_update(object_index, target, ""FMB"", 10 + owner.PRC, 3);
        }
    }
}
event_inherited();");
        On("o_pugilism_gut_punch", EventType.Alarm, 10, @"
if (instance_exists(target) && instance_exists(owner))
{
    var _side = (target.x < owner.x) ? -1 : 1;
    with (target)
        scr_pugilism_effect(s_pugilism_fx_breath, _side, 0);
}
event_inherited();");
        On("o_pugilism_gut_punch", EventType.Other, 25, @"
with (owner)
    Weapon_Damage += STR;
with (target)
    Body_Part_target = ""tors"";");
    }

    /// <summary>Dodge, then answer. Both hands empty.</summary>
    static void SlipAndCounter()
    {
        On("o_pass_skill_pugilism_slip", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(2);
scr_skill_atr(""Pugilism_Slip"");
ds_list_add(attribute, ds_map_find_value(global.attribute, ""AGL""));");
        On("o_pass_skill_pugilism_slip", EventType.Other, 17, @"
ds_map_clear(data);
if (instance_exists(owner))
{
    var _dodge = math_round(owner.AGL / 2);
    ds_map_replace(text_map, ""EVS"", _dodge);
    if (is_open && scr_pugilism_hands() == 2)
        ds_map_add(data, ""EVS"", _dodge);
}
event_inherited();");
        // The player was attacked: a dodge, full (""miss"", and the attacker's note says it was no plain miss) or partial (""fumble""), or any fumbled strike readies the counter.
        On("o_pass_skill_pugilism_slip", EventType.Other, 14, @"
event_inherited();
var _slipped = attack_result == ""fumble"";
if (attack_result == ""miss"" && instance_exists(attacker))
    _slipped = variable_instance_exists(attacker, ""pugilism_evaded"") && attacker.pugilism_evaded;
if (_slipped && scr_pugilism_hands() == 2)
    scr_temp_effect_update(object_index, owner, ""CTA"", 12, 4, 3);");
        // The player is about to strike: is it a counter?
        On("o_pass_skill_pugilism_slip", EventType.Other, 20, @"
event_inherited();
if (is_open && global.contrattack && owner.counterattack_target == target && scr_pugilism_hands() == 2)
{
    with (owner)
        Weapon_Damage += 25;
}");
    }

    /// <summary>Fists against armour, better with heavier gloves.</summary>
    static void HardKnuckles()
    {
        On("o_pass_skill_pugilism_knuckles", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(1);
scr_skill_atr(""Pugilism_Knuckles"");");
        On("o_pass_skill_pugilism_knuckles", EventType.Other, 17, @"
ds_map_clear(data);
if (instance_exists(owner))
{
    var _gloves = scr_pugilism_gloves();
    var _piercing = math_round(5 + 0.6 * _gloves);
    var _armor = math_round(10 + _gloves);
    // Arms only: punches read the gloves themselves, so this adds no damage.
    var _arms = 2 + (max(1, scr_pugilism_known()) div 2);
    ds_map_replace(text_map, ""AP"", _piercing);
    ds_map_replace(text_map, ""AD"", _armor);
    if (is_open && scr_pugilism_hands() > 0)
    {
        ds_map_add(data, ""Armor_Piercing"", _piercing);
        ds_map_add(data, ""Armor_Damage"", _armor);
        ds_map_add(data, ""Arms_DEF"", _arms);
    }
}
event_inherited();");
    }

    /// <summary>Throws the target over to the other side, staggered. Both hands empty.</summary>
    static void HipThrow()
    {
        SkillRow("Pugilism_Hip_Throw;o_pugilism_hip_throw;Target Object;1;12;14;0;0;0;0;0;normal;;skill;0;s_powerkick_;pugilism;0;;weapon;0;0;1;;;;;");
        On("o_skill_pugilism_hip_throw_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_hip_throw;
event_perform_object(child_skill, ev_create, 0);" + Tier2(@"""STR"", ""AGL"", ""PRC"""));
        BothHands("o_skill_pugilism_hip_throw_ico");
        On("o_skill_pugilism_hip_throw", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_Hip_Throw"";
info = scr_pugilism_need(2);
ds_list_add(attribute, ds_map_find_value(global.attribute, ""STR""), ds_map_find_value(global.attribute, ""AGL""));
scr_skill_atr(""Pugilism_Hip_Throw"");
startcast_sprite_tag = ""s_powerkick_"";
target_group = o_enemy;");
        // The same sums as in the blow below.
        On("o_skill_pugilism_hip_throw", EventType.Other, 17, @"
if (instance_exists(owner))
{
    ds_map_replace(data, ""Move_Chance"", 100 + 2 * owner.STR);
    ds_map_replace(data, ""Weapon_Damage"", owner.STR + owner.AGL);
    ds_map_replace(data, ""Stagger_Chance"", 75 + owner.STR + owner.AGL);
}
event_inherited();");
        On("o_pugilism_hip_throw", EventType.Create, 0, @"
event_inherited();
thrown = false;
way_x = 0;
way_y = 0;
landed = false;
alarm0_delay = 3;
category = ""weapon"";
type = ""noWeapon"";");
        // First the throw; the blow follows once the target has slid across.
        On("o_pugilism_hip_throw", EventType.Alarm, 0, @"
if (instance_exists(target) && instance_exists(owner))
{
    if (!landed)
    {
        landed = true;
        scr_skill_call_buff(o_b_pugilism_guard, owner);
        var _spot = scr_pugilism_behind(owner, target);
        if (is_array(_spot))
        {
            if (scr_chance_value(100 + 2 * owner.STR - target.Knockback_Resistance))
            {
                thrown = true;
                // The way he came from: where Donkey Kick goes.
                way_x = sign(floor(target.x / 26) - floor(owner.x / 26));
                way_y = sign(floor(target.y / 26) - floor(owner.y / 26));
                // Over the thrower, from the old tile to the new one; the landing comes with the blow.
                var _side = (_spot[0] < target.x) ? -1 : 1;
                with (owner)
                    scr_pugilism_effect(s_pugilism_fx_arc, _side, 0);
                with (target)
                    scr_change_coordinat(_spot[0], _spot[1]);
                with (o_player)
                    event_user(5);
            }
        }
        if (instance_exists(target))
        {
            with (owner)
                scr_setside(other.target);
        }
        alarm[0] = thrown ? 8 : 1;
        exit;
    }
    var _thrown = thrown;
    with (target)
    {
        if (_thrown)
            scr_pugilism_effect(s_pugilism_fx_land, 1, 0);
        else
            scr_guiAnimation(s_powerkick_hit, 1, 1, 0);
    }
    with (owner)
    {
        if (other.thrown)
            scr_pugilism_sound(snd_pugilism_throw);
        else
            scr_audio_play_at(choose(snd_unarmed_hit_1, snd_unarmed_hit_2, snd_unarmed_hit_3));
        scr_skill_attack(""noWeapon"");
        scr_hit_deformation(other.target, o_hit_specialstrike);
        scr_atr_calc(id);
    }
    if (_thrown && is_player(owner))
    {
        var _known = false;
        with (o_skill_pugilism_donkey_kick_ico)
        {
            if (is_open && !is_enemy_skill)
                _known = true;
        }
        if (_known)
        {
            // Two turns for the kick: the throw's own turn isn't counted, the game skips a new effect's first one.
            scr_effect_create(o_b_pugilism_opening, -1, o_player, o_player, 2);
            with (o_b_pugilism_opening)
            {
                way_x = other.way_x;
                way_y = other.way_y;
            }
        }
    }
}
event_inherited();");
        On("o_pugilism_hip_throw", EventType.Other, 25, @"
var _thrown = thrown;
with (owner)
{
    Weapon_Damage += STR + AGL;
    if (_thrown)
        Stagger_Chance += 75 + STR + AGL;
}");
    }

    /// <summary>For two turns after a throw: a kick back the way the thrown enemy came from. Both hands empty.</summary>
    static void DonkeyKick()
    {
        // Counts as an attack and a charge, like the game's own strikes that step in. Hip Throw's cooldown is what limits it.
        SkillRow("Pugilism_Donkey_Kick;o_pugilism_donkey_kick;Target Object;2;4;8;0;0;0;0;1;normal;;skill;0;s_powerkick_;pugilism;1;;weapon;0;0;1;;1;;;knockback;");
        // How long the kick is open: stage = turns left. The way isn't saved, so after loading a save the opening is gone.
        On("o_b_pugilism_opening", EventType.Create, 0, @"
event_inherited();
scr_buff_atr();
max_stage = 2;
draw_duration = false;
buff_snd = -4;
way_x = 0;
way_y = 0;");
        On("o_b_pugilism_opening", EventType.Other, 10, @"
stage -= 1;
if (stage < 1 || (way_x == 0 && way_y == 0))
{
    instance_destroy();
    exit;
}
event_inherited();");
        On("o_skill_pugilism_donkey_kick_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_donkey_kick;
event_perform_object(child_skill, ev_create, 0);" + Tier3(@"""STR"", ""AGL"", ""PRC"""));
        On("o_skill_pugilism_donkey_kick_ico", EventType.Other, 25, @"
event_inherited();
var _open = false;
with (o_b_pugilism_opening)
    _open = way_x != 0 || way_y != 0;
if (!_open || scr_pugilism_hands() < 2)
    can_skill_use = false;");
        On("o_skill_pugilism_donkey_kick", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_Donkey_Kick"";
info = scr_pugilism_need(2);
ds_list_add(attribute, ds_map_find_value(global.attribute, ""STR""), ds_map_find_value(global.attribute, ""AGL""), ds_map_find_value(global.attribute, ""PRC""));
scr_skill_atr(""Pugilism_Donkey_Kick"");
startcast_sprite_tag = ""s_powerkick_"";
target_group = o_enemy;
filter = 777777;
skill_single_tile_check = 0;");
        // MSL can't compile a function's name as a value, so the number above is swapped for it here.
        Msl.LoadAssemblyAsString("gml_Object_o_skill_pugilism_donkey_kick_Create_0")
            .MatchFrom("push.i 777777")
            .ReplaceBy("push.i gml_Script_scr_pugilism_aim")
            .Save();
        // Mighty Kick's sums with a bonus on top; the same as in the blow below.
        On("o_skill_pugilism_donkey_kick", EventType.Other, 17, @"
if (instance_exists(owner))
{
    var _bonus = 25 + owner.STR + owner.AGL;
    var _base = 6 + 0.3 * owner.Legs_DEF + 0.4 * owner.STR;
    ds_map_replace(data, ""Damage"", _base);
    ds_map_replace(data, ""Hit_Chance"", 100 + 2 * owner.PRC);
    ds_map_replace(data, ""CRT"", owner.PRC);
    ds_map_replace(data, ""Armor_Piercing"", owner.STR);
    ds_map_replace(data, ""Knockback_Chance"", 100 + 2 * owner.STR);
    scr_pugilism_kick_text(""CRT"");
    var _counts = !is_enemy_skill && scr_pugilism_known() > 0 && scr_pugilism_hands() > 0;
    ds_map_replace(data, ""Damage"", ds_map_find_value(data, ""Damage"") + (_counts ? _base * _bonus / 100 : 0));
}
event_inherited();");
        On("o_pugilism_donkey_kick", EventType.Create, 0, @"
event_inherited();
ready = false;
alarm0_delay = 3;
category = ""weapon"";
type = ""noWeapon"";");
        // First the hop, if there is a tile between; then the kick.
        On("o_pugilism_donkey_kick", EventType.Alarm, 0, @"
if (instance_exists(target) && instance_exists(owner))
{
    if (!ready)
    {
        ready = true;
        with (o_b_pugilism_opening)
            instance_destroy();
        scr_skill_call_buff(o_b_pugilism_guard, owner);
        var _hop = scr_tile_distance_min(owner, target) > 1;
        if (_hop)
        {
            // Straight to the tile between, which scr_pugilism_aim found free. Not scr_one_path_move: past a corner its path can go round, and the kick would be lost.
            // The calls around the step are the ones that function makes.
            var _x = (floor(owner.x / 26) + sign(floor(target.x / 26) - floor(owner.x / 26))) * 26 + 13;
            var _y = (floor(owner.y / 26) + sign(floor(target.y / 26) - floor(owner.y / 26))) * 26 + 13;
            with (owner)
            {
                scr_movementDust();
                scr_skill_call_passive(o_enemy_pass_cindertrail);
                scr_change_coordinat(_x, _y, id);
                with (o_pass_skill_stay_out)
                {
                    target = other.id;
                    event_user(3);
                }
                scr_skill_call_passive(o_enemy_pass_unsteady_gait);
                scr_skill_call_buff(o_db_revelation_move);
                scr_skill_call_buff(o_b_seal_finesse);
                scr_skill_call_buff(o_db_judgement_day);
                scr_skill_call_buff(o_b_elusive, id);
                scr_skill_call_buff(o_db_boiling_blood, id);
            }
            with (o_player)
                event_user(5);
            with (o_fogrender)
                event_user(2);
        }
        alarm[0] = _hop ? 4 : 1;
        exit;
    }
    if (scr_tile_distance_min(owner, target) > 1)
    {
        event_inherited();
        exit;
    }
    with (target)
        scr_guiAnimation(s_powerkick_hit, 1, 1, 0);
    var _hit = false;
    var _result = """";
    with (owner)
    {
        scr_setside(other.target);
        scr_audio_play_at(snd_skill_power_kick);
        _hit = scr_skill_attack(""noWeapon"");
        _result = attack_result;
        scr_hit_deformation(other.target, o_hit_specialstrike);
    }
    if (_hit && _result != ""miss"" && _result != ""fumble"" && _result != ""fumbleBlock"" && instance_exists(target))
    {
        if (scr_chance_value(100 + 2 * owner.STR - target.Knockback_Resistance))
            scr_pugilism_push(owner, target, 2);
    }
    with (owner)
        scr_atr_calc(id);
}
event_inherited();");
        On("o_pugilism_donkey_kick", EventType.Other, 25, @"
with (owner)
{
    scr_damage_chance_reset();
    Blunt_Damage = 6 + 0.3 * Legs_DEF + 0.4 * STR;
    Hit_Chance = 100 + 2 * PRC;
    CRT = PRC;
    Armor_Piercing = STR;
    Knockback_Chance = -200;
    Weapon_Damage += 25 + STR + AGL;
}
scr_pugilism_kick();
with (target)
    Body_Part_target = scr_choose_body_part(""rlegs"", ""legs"", ""tors"");");
    }

    /// <summary>The tree's stance, on the game's own stance rules (o_buff_stance): the tree's skills add a stack, plain blows prolong it and take one.</summary>
    static void FightersGuard()
    {
        SkillRow("Pugilism_Guard;o_b_pugilism_guard;No Target;0;12;14;0;10;0;0;0;normal;AVOID_TILEMARKS;skill;0;;pugilism;0;;weapon;0;0;;1;;;;");
        On("o_skill_pugilism_guard_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_guard;
event_perform_object(child_skill, ev_create, 0);" + Tier2(@"""STR"", ""AGL"", ""PRC"""));
        On("o_skill_pugilism_guard", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_Guard"";
info = scr_pugilism_need(1);
scr_skill_atr(""Pugilism_Guard"");");
        On("o_b_pugilism_guard", EventType.Create, 0, @"
event_inherited();
stack = 0;
stage = 1;
max_stage = 4;
image_speed = 0;
delay = duration;
scr_buff_atr();
max_duration = 10;
buff_snd = snd_pugilism_guard;
audio_sound_gain(snd_pugilism_guard, global.gain_sfx, 0);
weapon = ""pugilism"";
with (o_b_pugilism_rhythm)
    struck = true;");
        // The game plays buff_snd itself, for a new stance and for one taken up again; the gain is the effects slider (see scr_pugilism_sound).
        // (The last two lines above: taking up the stance costs a turn, and without them that turn would cost Rhythm.)
        // With a shield or torch only Gut Punch can add stacks (One-Two and Hip Throw need both hands), so plain blows don't take any away.
        On("o_b_pugilism_guard", EventType.Other, 20, @"
if (is_player(target) && scr_pugilism_hands() == 1)
    can_lose_stage = false;
event_inherited();");
        On("o_b_pugilism_guard", EventType.Alarm, 2, @"
stage = 1;
event_inherited();");
        On("o_b_pugilism_guard", EventType.Other, 14, @"
stage++;
event_inherited();");
        On("o_b_pugilism_guard", EventType.Other, 15, @"
event_inherited();
ds_map_replace(data, ""EVS"", 5 * stage);
ds_map_replace(data, ""CTA"", 5 * stage);
ds_map_replace(data, ""Stun_Resistance"", 10 * stage);");
    }

    /// <summary>Blow after blow to the same place injures it faster.</summary>
    static void BodyWork()
    {
        On("o_pass_skill_pugilism_body_work", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(1);
scr_skill_atr(""Pugilism_Body_Work"");
last_target = -4;
parts = [""head"", ""tors"", ""lhand"", ""rhand"", ""legs"", ""rlegs""];
struck = [0, 0, 0, 0, 0, 0];
bonus = 0;" + Tier2(@"""STR"", ""PRC"""));
        // About to strike. The game would pick the body part a moment later, in the same way; it has to be known here already.
        On("o_pass_skill_pugilism_body_work", EventType.Other, 20, @"
event_inherited();
bonus = 0;
if (is_open && instance_exists(target) && instance_exists(owner))
{
    if (variable_instance_exists(owner, ""pugilism_torch"") && owner.pugilism_torch)
        exit;
    if (object_is_ancestor(target.object_index, o_unit) && !owner.shoot_attack && scr_pugilism_hands() > 0 && owner.last_skill != o_skill_ram && owner.last_skill != o_skill_breakthrough)
    {
        if (target != last_target)
        {
            last_target = target;
            struck = [0, 0, 0, 0, 0, 0];
        }
        with (target)
        {
            if (Body_Part_target == """")
                Body_Part_target = scr_choose_body_part();
        }
        bonus = 20;
        for (var _i = 0; _i < 6; _i++)
        {
            if (parts[_i] == target.Body_Part_target)
                bonus += 20 * struck[_i];
        }
        var _bonus = bonus;
        with (owner)
            Bodypart_Damage += _bonus;
    }
}");
        // Has struck: remember where.
        On("o_pass_skill_pugilism_body_work", EventType.Other, 15, @"
event_inherited();
if (is_open && bonus > 0 && damage > 0 && instance_exists(target))
{
    for (var _i = 0; _i < 6; _i++)
    {
        if (target == last_target && parts[_i] == target.Body_Part)
            struck[_i] = min(struck[_i] + 1, 4);
    }
}");
    }

    /// <summary>The drunkard's own trick: works on the game's Drunkenness effect, stacks I to III.</summary>
    static void DrunkenBoxing()
    {
        On("o_pass_skill_pugilism_drunken", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(1);
scr_skill_atr(""Pugilism_Drunken"");" + Tier2(@"""AGL"", ""Vitality"""));
        // Gives back exactly what the drink takes from Accuracy and Dodge, whatever the game's numbers are.
        On("o_pass_skill_pugilism_drunken", EventType.Other, 17, @"
ds_map_clear(data);
if (instance_exists(owner))
{
    if (is_open && scr_pugilism_drunk() > 0)
    {
        var _hit = 0;
        var _dodge = 0;
        with (o_db_drunk)
        {
            if (is_player(target))
            {
                if (ds_map_exists(data, ""Hit_Chance""))
                    _hit = max(0, -ds_map_find_value(data, ""Hit_Chance""));
                if (ds_map_exists(data, ""EVS""))
                    _dodge = max(0, -ds_map_find_value(data, ""EVS""));
            }
        }
        ds_map_add(data, ""Hit_Chance"", _hit);
        ds_map_add(data, ""EVS"", _dodge);
    }
}
event_inherited();");
    }

    /// <summary>One huge blow that spends all Rhythm. Energy and cooldown are Knockout's. Works with a shield or torch too.</summary>
    static void Haymaker()
    {
        SkillRow("Pugilism_Haymaker;o_pugilism_haymaker;Target Object;1;16;20;0;0;0;0;0;normal;;skill;0;s_powerkick_;pugilism;0;;weapon;0;0;1;;;;;");
        On("o_skill_pugilism_haymaker_ico", EventType.Create, 0, @"
event_inherited();
child_skill = o_skill_pugilism_haymaker;
event_perform_object(child_skill, ev_create, 0);" + Tier3(@"""STR"", ""AGL"", ""PRC"""));
        On("o_skill_pugilism_haymaker", EventType.Create, 0, @"
event_inherited();
skill = ""Pugilism_Haymaker"";
info = scr_pugilism_need(1);
ds_list_add(attribute, ds_map_find_value(global.attribute, ""STR""));
scr_skill_atr(""Pugilism_Haymaker"");
startcast_sprite_tag = ""s_powerkick_"";
target_group = o_enemy;");
        // The same sums as in the blow below.
        On("o_skill_pugilism_haymaker", EventType.Other, 17, @"
if (instance_exists(owner))
{
    ds_map_replace(data, ""Weapon_Damage"", owner.STR);
    ds_map_replace(data, ""Stun_Chance"", 10 + owner.STR);
}
event_inherited();");
        On("o_pugilism_haymaker", EventType.Create, 0, @"
event_inherited();
alarm0_delay = 5;
category = ""weapon"";
type = ""noWeapon"";");
        On("o_pugilism_haymaker", EventType.Alarm, 0, @"
if (instance_exists(target) && instance_exists(owner))
{
    var _landed = false;
    scr_skill_call_buff(o_b_pugilism_guard, owner);
    with (owner)
    {
        if (scr_skill_attack(""noWeapon""))
            _landed = is_deal_damage > 0;
        scr_hit_deformation(other.target, o_hit_specialstrike);
    }
    // A blow that misses keeps the Rhythm.
    if (_landed && is_player(owner))
    {
        with (o_b_pugilism_rhythm)
            instance_destroy();
    }
    with (owner)
        scr_atr_calc(id);
}
event_inherited();");
        // The sound starts with the swing: the hit comes five frames in, with the blow.
        On("o_pugilism_haymaker", EventType.Alarm, 10, @"
if (instance_exists(owner))
{
    with (owner)
        scr_pugilism_sound(snd_pugilism_haymaker);
}
if (instance_exists(target) && instance_exists(owner))
{
    var _side = (target.x < owner.x) ? -1 : 1;
    var _picture = s_pugilism_fx_hook;
    if (is_player(owner))
    {
        with (o_b_pugilism_rhythm)
        {
            if (stage >= 5)
                _picture = s_pugilism_fx_hook_full;
        }
    }
    with (target)
        scr_pugilism_effect(_picture, _side, 0);
}
event_inherited();");
        On("o_pugilism_haymaker", EventType.Other, 25, @"
var _rhythm = 0;
if (is_player(owner))
{
    with (o_b_pugilism_rhythm)
        _rhythm = stage;
}
with (owner)
{
    Weapon_Damage += STR + 25 * _rhythm;
    Stun_Chance += 10 + STR + 10 * _rhythm;
}");
    }

    /// <summary>A kill at full Rhythm gives the breath for the next opponent. Both hands empty.</summary>
    static void NextRound()
    {
        On("o_pass_skill_pugilism_next_round", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(2);
scr_skill_atr(""Pugilism_Next_Round"");
struck = -4;
full = false;
ds_list_add(attribute, ds_map_find_value(global.attribute, ""WIL""));" + Tier3(@"""STR"", ""AGL"", ""WIL"""));
        On("o_pass_skill_pugilism_next_round", EventType.Other, 17, @"
event_inherited();
if (instance_exists(owner))
    ds_map_replace(text_map, ""Regen_MP"", 10 + owner.WIL);");
        // About to strike: note whom, and whether Rhythm is full. Haymaker will have spent it by the time they are dead, and a fumbled blow
        // can kill too, so neither can be asked afterwards.
        On("o_pass_skill_pugilism_next_round", EventType.Other, 20, @"
event_inherited();
struck = -4;
full = false;
if (is_open && instance_exists(target) && instance_exists(owner))
{
    if (!owner.shoot_attack && owner.last_skill != o_skill_ram && owner.last_skill != o_skill_breakthrough && scr_pugilism_hands() == 2)
    {
        struck = target;
        with (o_b_pugilism_rhythm)
            other.full = stage >= max_stage;
    }
}");
        // Every turn: forget them, so that someone who bleeds to death later doesn't count.
        On("o_pass_skill_pugilism_next_round", EventType.Other, 16, @"
event_inherited();
struck = -4;");
        // The player has killed someone.
        On("o_pass_skill_pugilism_next_round", EventType.Other, 19, @"
event_inherited();
if (is_open && full && struck != -4 && struck == target && instance_exists(owner))
{
    struck = -4;
    scr_restore_mp(owner, owner.max_mp * (10 + owner.WIL) / 100, scr_actionsLogGetName(id));
    scr_skill_category_change_KD(o_skill_category_pugilism, 3);
    with (o_b_pugilism_rhythm)
        hold = 3;
}");
    }

    /// <summary>Taking a beating, as long as the fists are up.</summary>
    static void IronBody()
    {
        On("o_pass_skill_pugilism_iron_body", EventType.Create, 0, @"
event_inherited();
info = scr_pugilism_need(1);
scr_skill_atr(""Pugilism_Iron_Body"");
ds_list_add(attribute, ds_map_find_value(global.attribute, ""Vitality""));" + Tier3(@"""STR"", ""Vitality"""));
        On("o_pass_skill_pugilism_iron_body", EventType.Other, 17, @"
ds_map_clear(data);
if (instance_exists(owner))
{
    var _less = math_round(owner.Vitality / 2);
    ds_map_replace(text_map, ""Damage_Received"", _less);
    ds_map_replace(text_map, ""Pain_Resistance"", owner.Vitality);
    if (is_open && scr_pugilism_hands() > 0)
    {
        ds_map_add(data, ""Damage_Received"", -_less);
        ds_map_add(data, ""Pain_Resistance"", owner.Vitality);
    }
}
event_inherited();");
    }

    /// <summary>What the last drink does for a drunken boxer: one small effect per kind, for as long as the Drunkenness lasts, active only while Drunken Boxing is.</summary>
    static void Brews()
    {
        On("o_b_pugilism_brew", EventType.Create, 0, @"
event_inherited();
scr_buff_atr();
max_stage = 1;
have_stages = false;
draw_duration = false;
max_stage = 400;
buff_snd = -4;");
        // Just after the drink: during a hangover a strong one only lengthens that, and the game takes the Drunkenness away again. Then there is nothing to show.
        On("o_b_pugilism_brew", EventType.Alarm, 9, @"
var _drunk = false;
with (o_db_drunk)
{
    if (is_player(target))
        _drunk = true;
}
if (!_drunk)
{
    instance_destroy();
    exit;
}
// The drink took: from here on spirit's price is due, also when the next thing is a night's sleep.
if (object_index == o_b_pugilism_brew_spirit)
    stage = max(stage, 2);");
        On("o_b_pugilism_brew", EventType.Other, 10, @"
var _drunk = false;
with (o_db_drunk)
{
    if (is_player(target))
        _drunk = true;
}
// Spirit counts its turns in stage, which a save keeps: at most 320, however much is drunk on top. Then, or once sober, comes the price.
// (Not on its first turn: during a hangover the game may still be about to take the Drunkenness away.)
if (object_index == o_b_pugilism_brew_spirit)
{
    if ((!_drunk && stage > 1) || stage >= 321)
    {
        scr_pugilism_crash();
        _drunk = false;
    }
    stage += 1;
}
if (!_drunk)
{
    instance_destroy();
    exit;
}
event_inherited();");
        On("o_b_pugilism_brew", EventType.Other, 15, @"
event_inherited();
ds_map_clear(data);
if (scr_pugilism_drunk() > 0)
{
    // A little more Experience, so that nikkaf (+25%, and it can't be mixed with drink) isn't always the better choice.
    switch (object_index)
    {
        case o_b_pugilism_brew_fortified:
        case o_b_pugilism_brew_vermouth:
            ds_map_replace(data, ""Received_XP"", 10);
            break;
        case o_b_pugilism_brew_elven:
        case o_b_pugilism_brew_brandy:
        case o_b_pugilism_brew_donkey:
            ds_map_replace(data, ""Received_XP"", 15);
            break;
        default:
            ds_map_replace(data, ""Received_XP"", 5);
    }
    switch (object_index)
    {
        case o_b_pugilism_brew_ale:
            ds_map_replace(data, ""Abilities_Energy_Cost"", -15);
            break;
        case o_b_pugilism_brew_mead:
            ds_map_replace(data, ""Knockback_Resistance"", 25);
            ds_map_replace(data, ""Stun_Resistance"", 25);
            break;
        case o_b_pugilism_brew_fortified:
            ds_map_replace(data, ""CTA"", 10);
            break;
        case o_b_pugilism_brew_vermouth:
            ds_map_replace(data, ""CRT"", 10);
            break;
        case o_b_pugilism_brew_elven:
            // Exactly what the drink adds, whatever the game's numbers are.
            var _fumble = 0;
            with (o_db_drunk)
            {
                if (is_player(target) && ds_map_exists(data, ""FMB""))
                    _fumble = max(0, ds_map_find_value(data, ""FMB""));
            }
            ds_map_replace(data, ""FMB"", -_fumble);
            ds_map_replace(data, ""EVS"", 8);
            break;
        case o_b_pugilism_brew_spirit:
            // At IV no more than the drink adds at III (15%).
            var _extra = 0;
            with (o_db_drunk)
            {
                if (is_player(target) && ds_map_exists(data, ""FMB""))
                    _extra = max(0, ds_map_find_value(data, ""FMB"") - 15);
            }
            ds_map_replace(data, ""FMB"", -_extra);
            ds_map_replace(data, ""Weapon_Damage"", 50);
            break;
    }
}");
    }

    /// <summary>What comes after spirit: as long as the hangover lasts.</summary>
    static void Crash()
    {
        On("o_b_pugilism_crash", EventType.Create, 0, @"
event_inherited();
scr_buff_atr();
have_stages = false;
draw_duration = false;
max_stage = 2;
before = 0;
buff_snd = -4;");
        On("o_b_pugilism_crash", EventType.Other, 10, @"
var _sick = false;
with (o_db_hangover)
{
    if (is_player(target))
        _sick = true;
}
if (!_sick)
{
    instance_destroy();
    exit;
}
event_inherited();");
        On("o_b_pugilism_crash", EventType.Other, 15, @"
event_inherited();
ds_map_clear(data);
ds_map_replace(data, ""Weapon_Damage"", -25);");
    }

    static void Rhythm()
    {
        On("o_b_pugilism_rhythm", EventType.Create, 0, @"
event_inherited();
scr_buff_atr();
max_stage = 5;
draw_duration = false;
buff_snd = -4;
struck = true;
idle = 0;
hold = 0;");
        // Every turn: a turn without a landed blow costs one Rhythm (every second one with Drunken Boxing, stacks I and II); the last one ends it.
        On("o_b_pugilism_rhythm", EventType.Other, 10, @"
if (struck)
{
    struck = false;
    idle = 0;
}
else if (hold > 0)
{
    // Next Round: a few turns to reach the next opponent.
    hold--;
}
else
{
    var _drunk = scr_pugilism_drunk();
    idle++;
    if (idle >= ((_drunk == 1 || _drunk == 2) ? 2 : 1))
    {
        idle = 0;
        stage -= 1;
        if (stage < 1)
        {
            instance_destroy();
            exit;
        }
    }
}
event_inherited();");
        On("o_b_pugilism_rhythm", EventType.Other, 15, @"
event_inherited();
ds_map_replace(data, ""Hit_Chance"", 2 * stage);
ds_map_replace(data, ""CRT"", 2 * stage);");
    }

    // The rows in the game's text and skill tables. MSL has helpers for these too, but the ones in the official 0.13.2.0 download differ from the newer ones, so the mod writes its own.

    /// <summary>One text, English in all twelve languages, at the end of its part of a table (each part ends with a row like ";skill_name_end;...").</summary>
    /// <summary>A text in the game's twelve languages: Russian comes first and is in Russian.cs, all the others are English.</summary>
    static void Text(string table, string part, string id, string text, string? russian = null)
        => Row("gml_GlobalScript_" + table, rows => rows.FindIndex(x => x.StartsWith($";{part}_end;")),
            $"{id};{russian ?? Russian.Texts.GetValueOrDefault($"{part}:{id}", text)};" + string.Concat(Enumerable.Repeat(text + ";", 11)));

    static void Row(string table, Func<List<string>, int> where, string row)
    {
        List<string> rows = ModLoader.GetTable(table) ?? throw new Exception($"Pugilism: {table} was not found.");
        int at = where(rows);
        if (at < 0)
            throw new Exception($"Pugilism: no place in {table} for {row.Split(';')[0]}.");
        rows.Insert(at, row);
        ModLoader.SetTable(rows, table);
    }

    /// <summary>A skill's numbers, just under the daggers' heading. Columns: id, object, target, range, cooldown, energy, reserved, duration, area (2), movement, pattern, validators, class, bonus range, starcast, branch,
    /// knockback, crime, metacategory, fumble, armour penetration, attack, stance, charge, maneuver, spell.</summary>
    static void SkillRow(string row)
        => Row("gml_GlobalScript_table_skills_stats", rows => rows.FindIndex(x => x.Contains("// DAGGERS")) is var at and >= 0 ? at + 1 : -1, row);

    static void SkillText(string id, string name, string about)
    {
        Text("table_skills", "skill_name", id, name);
        // The drink's name differs in the DONG Kick version; the Russian texts are written with the plain one.
        const string drink = "consum_name:donkeypunch:";
        string? russian = Russian.Texts.GetValueOrDefault("skill_desc:" + id)?.Replace(Russian.Texts[drink + "Mule Punch"], Russian.Texts[drink + PunchName]);
        Text("table_skills", "skill_desc", id, about, russian);
    }

    static void EffectText(string id, string name, string about)
    {
        Text("table_effects", "buff_name", id, name);
        Text("table_effects", "buff_desc", id, about);
    }

    static void TreeText(string id, string name, string about)
    {
        Text("table_text", "Tier_name", id, name);
        Text("table_text", "skilltree_hover", id, about);
    }

    static void BookText(string id, string name, string content, string short_text, string about, string type)
    {
        Text("table_books", "book_name", id, name);
        Text("table_books", "book_content", id, content);
        Text("table_books", "book_mid_text", id, short_text);
        Text("table_books", "book_desc", id, about);
        Text("table_books", "book_type", id, type);
    }

    static void Texts()
    {
        TreeText("Pugilism", "Pugilism",
            "Fight with your bare hands and wear opponents down blow by blow.##~y~Main focus:~/~#~w~Rhythm~/~, ~w~Crowd Control~/~, ~w~Survivability~/~"
            + "##Each learned skill improves unarmed damage, which then also benefits from ~w~Weapon Damage~/~.##Unarmed strikes build ~w~\"Rhythm\"~/~."
            + "##Holding a shield, a torch, or a lantern reduces the damage of unarmed strikes by ~r~25%~/~.");
        SkillText("Pugilism_One_Two", "One-Two",
            "Delivers two unarmed strikes with ~lg~+/*Weapon_Damage*/%~/~ Weapon Damage and ~lg~+/*Hit_Chance*/%~/~ Accuracy."
            + "##If both strikes deal damage, reduces the skill's cooldown by ~lg~3~/~ turns.");
        SkillText("Pugilism_Gut_Punch", "Gut Punch",
            "Delivers an unarmed strike to the torso with ~lg~+/*Weapon_Damage*/%~/~ Weapon Damage."
            + "##If the strike deals damage, the target loses ~r~/*Energy*/%~/~ of its Max Energy and receives ~r~+/*FMB*/%~/~ Fumble Chance for ~w~3~/~ turns.");
        SkillText("Pugilism_Slip", "Slip and Counter",
            "Grants ~lg~+/*EVS*/%~/~ Dodge Chance.##Each dodged or fumbled enemy strike grants ~lg~+12%~/~ Counter Chance for ~w~4~/~ turns.##The effect stacks up to ~w~3~/~ times."
            + "##Unarmed counterattacks gain ~lg~+25%~/~ Weapon Damage.");
        SkillText("Pugilism_Knuckles", "Hard Knuckles",
            "Grants unarmed strikes ~lg~+/*AP*/%~/~ Armor Penetration and ~lg~+/*AD*/%~/~ Armor Damage.##Both bonuses depend on the equipped ~w~gloves'~/~ Protection."
            + "##Grants the arms ~lg~+2~/~ Protection (~lg~+1~/~ for every ~w~2~/~ learned ~w~Pugilism~/~ abilities).");
        SkillText("Pugilism_Hip_Throw", "Hip Throw",
            "With ~w~/*Move_Chance*/%~/~ chance ~w~throws~/~ the target to a free tile behind the character."
            + "##Then delivers an unarmed strike with ~lg~+/*Weapon_Damage*/%~/~ Weapon Damage.##If the target was ~w~thrown~/~, grants the strike ~lg~+/*Stagger_Chance*/%~/~ Stagger Chance."
            + "##The skill can't throw giant or stationary targets.");
        SkillText("Pugilism_Donkey_Kick", "Donkey Kick",
            "Can only be used for ~w~2~/~ turns after ~w~Hip Throw~/~ throws a target, and only on the three tiles on the side the target was thrown from, or the three beyond them."
            + "##Performs a ~w~charge~/~ towards the target, then deals ~w~/*Damage*/ Crushing Damage~/~ with ~w~/*Hit_Chance*/%~/~ Accuracy, ~w~/*Armor_Piercing*/%~/~ Armor Penetration, ~w~/*CRT*/%~/~ Crit Chance, and ~w~/*Knockback_Chance*/%~/~ chance to ~w~knock~/~ the target ~w~2~/~ tiles back."
            + "##The damage dealt depends on the equipped ~w~boots'~/~ Protection."
            + "##Hitting the target grants an extra stack of ~lg~\"Rhythm\"~/~.");
        SkillText("Pugilism_Guard", "Fighter's Guard",
            "Activates ~lg~\"Fighter's Guard\"~/~ for ~w~10~/~ turns:##~lg~+5%~/~ Dodge Chance#~lg~+5%~/~ Counter Chance#~lg~+10%~/~ Control Resistance"
            + "##Using the ability tree's skills grants an extra stack of the effect (up to ~w~IV~/~)."
            + "##Basic unarmed strikes prolong the effect's duration by ~lg~1~/~ turn (up to ~w~10~/~) but reduce its number of stacks (no more than once per turn). Holding a shield, a torch, or a lantern prevents this reduction."
            + "##Activating the skill doesn't reduce ~lg~\"Rhythm\"~/~."
            + "##Only one ~w~Stance~/~ effect can be active at a time.");
        SkillText("Pugilism_Body_Work", "Body Work",
            "Grants unarmed strikes ~lg~+20%~/~ Bodypart Damage."
            + "##Each damaging strike to a body part grants later strikes to the same part of that target another ~lg~+20%~/~ Bodypart Damage (up to ~lg~+100%~/~ in total)."
            + "##Striking a different target resets the bonus.");
        SkillText("Pugilism_Drunken", "Drunken Boxing",
            "Changes the effects of ~r~Drunkenness~/~ while fighting unarmed:"
            + "##~sy~I~/~, ~sy~II~/~, and ~sy~III~/~ stacks: removes its Accuracy and Dodge Chance penalties and prevents it from causing ~r~Confusion~/~."
            + "#~sy~I~/~ and ~sy~II~/~ stacks: ~lg~\"Rhythm\"~/~ loses a stack every ~lg~2~/~ turns without a landed unarmed strike instead of every turn."
            + "#~sy~III~/~ stacks: each unarmed strike that lands has a ~lg~50%~/~ chance to grant ~w~2~/~ stacks of ~lg~\"Rhythm\"~/~ instead of one."
            + "##Each alcoholic drink also grants its own effect, shown in the drink's tooltip. Only the last drink's effect is active.##Unlocks the ~w~" + PunchName + "~/~ recipe."
            + "##Doesn't work at ~sy~IV~/~ stacks.");
        SkillText("Pugilism_Haymaker", "Haymaker",
            "Delivers an unarmed strike with ~lg~+/*Weapon_Damage*/%~/~ Weapon Damage and ~lg~+/*Stun_Chance*/%~/~ Stun Chance."
            + "##Each stack of ~lg~\"Rhythm\"~/~ grants the strike an additional ~lg~+25%~/~ Weapon Damage and ~lg~+10%~/~ Stun Chance."
            + "##If the strike deals damage, removes all stacks of ~lg~\"Rhythm\"~/~.");
        SkillText("Pugilism_Next_Round", "Next Round",
            "Killing enemies with unarmed strikes at ~sy~V~/~ stacks of ~lg~\"Rhythm\"~/~ replenishes ~bl~/*Regen_MP*/%~/~ Max Energy and reduces the ability tree's cooldowns by ~lg~3~/~ turns."
            + "##It also prevents ~lg~\"Rhythm\"~/~ from fading for ~w~3~/~ turns."
            + "##Kills with ~w~Haymaker~/~ count as well.");
        SkillText("Pugilism_Iron_Body", "Iron Body",
            "While fighting unarmed, grants ~lg~-/*Damage_Received*/%~/~ Damage Taken and ~lg~+/*Pain_Resistance*/%~/~ Pain Resistance.");
        EffectText("o_b_pugilism_guard", "Fighter's Guard",
            "Using the ability tree's skills grants an extra stack of the effect (up to ~sy~IV~/~ stacks).##Basic unarmed strikes prolong the effect's duration by ~lg~1~/~ turn (up to ~sy~10~/~) but reduce its number of stacks (no more than once per turn). Holding a shield, a torch, or a lantern prevents this reduction.");
        EffectText("o_b_pugilism_brew_ale", "Working Man's Wind",
            "Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_mead", "Northern Stubbornness",
            "Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_fortified", "Old Soldier",
            "Counters that land grant an extra stack of ~lg~\"Rhythm\"~/~.##Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_vermouth", "Spice",
            "Unarmed crits gain ~lg~+25%~/~ Daze Chance.##Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_elven", "Grace of the Elves",
            "Removes the Fumble Chance penalty of ~r~Drunkenness~/~.##Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_opening", "Donkey Kick Ready",
            "~lg~Donkey Kick~/~ can be used towards the side the last target was thrown from.");
        EffectText("o_b_pugilism_brew_donkey", "Kicks Like a Mule",
            "Kicks gain ~lg~+40%~/~ Weapon Damage, knock enemies back ~lg~1~/~ tile further, and their cooldowns are ~lg~2~/~ turns shorter. Knocking an enemy into something grants an extra stack of ~lg~\"Rhythm\"~/~.##Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_brandy", "Doctor's Orders",
            "Unarmed strikes that land replenish ~lg~1%~/~ Max Health.##Lasts while ~r~Drunk~/~. Works while fighting unarmed.");
        EffectText("o_b_pugilism_brew_spirit", "Too Drunk to Stop",
            "Drunken Boxing also works at ~sy~IV~/~ stacks. At ~sy~III~/~ and ~sy~IV~/~, unarmed strikes always grant ~lg~2~/~ stacks of ~lg~\"Rhythm\"~/~.##You can't fall asleep from ~r~Drunkenness~/~, and other drinks don't replace this effect.##When it wears off, or after ~r~320~/~ turns: lose all Energy and get a long ~r~Hangover~/~.");
        EffectText("o_b_pugilism_crash", "Spirit Hangover",
            "You can't gain ~lg~\"Rhythm\"~/~.##Lasts as long as the ~r~Hangover~/~. Only the first ~w~Antitoxin~/~ shortens it.");
        EffectText("o_b_pugilism_rhythm", "Rhythm",
            "Each unarmed strike that lands grants an extra stack of the effect (up to ~sy~V~/~).##Each turn without one removes a stack.");
    }

    /// <summary>At the start of the game's "what kind of weapon is held": asked for "all" (anything at all), a trained fighter's empty hands say yes.</summary>
    const string AnyWeapon = "push.v arg.argument0\npush.s \"all\"\ncmp.s.v EQ\nbf [901]\ncall.i gml_Script_scr_pugilism_bare(argc=0)\nconv.v.b\nbf [901]\npushi.e 1\nconv.b.v\nret.v\n\n:[901]";

    static void Hooks()
    {
        // The very end of the combat sums, where every branch comes together:
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_atr_calc_combat")
            .MatchFrom(":[66]")
            .InsertBelow("call.i gml_Script_scr_pugilism_fists(argc=0)\npopz.v")
            .Save();
        // "With empty hands, Weapon Damage is 1": ask scr_pugilism_wd instead. The first of the two such lines is the player's.
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_damage_calculation")
            .Apply(PlayerWeaponDamage)
            .Save();
        // "pugilism" as a kind of weapon, so skills and stances of the tree ask for free hands the way others ask for a dagger:
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_is_weapon_type_any_hand")
            .MatchFrom("> gml_Script_scr_is_weapon_type_any_hand ")
            .InsertBelow("push.v arg.argument0\npush.s \"pugilism\"\ncmp.s.v EQ\nbf [900]\ncall.i gml_Script_scr_pugilism_hands(argc=0)\nret.v\n\n:[900]\n" + AnyWeapon)
            .Save();
        // "Seized Initiative" asks the two hands one by one and ends itself when both are empty:
        foreach (string f in new[] { "scr_is_weapon_type", "scr_is_right_hand_type" })
            Msl.LoadAssemblyAsString("gml_GlobalScript_" + f)
                .MatchFrom("> gml_Script_" + f + " ")
                .InsertBelow(AnyWeapon)
                .Save();
        // Right on Target (Warfare): the bonuses for one weapon and an empty hand, for two empty hands too. Added before the parent event sums them up.
        Msl.LoadAssemblyAsString("gml_Object_o_pass_skill_right_on_target_Other_17")
            .MatchFrom("call.i event_inherited(argc=0)")
            .InsertAbove("call.i gml_Script_scr_pugilism_right(argc=0)\npopz.v")
            .Save();
        // Sudden Lunge's "- Requires a melee weapon" line, in English and Russian: other languages keep their own.
        Msl.LoadAssemblyAsString("gml_Object_o_skill_sudden_strike_Create_0")
            .MatchFrom("pop.v.v self.info")
            .InsertBelow("push.s \"Requires a melee weapon or Pugilism\"\nconv.s.v\npush.s \"Requires a melee weapon\"\nconv.s.v\npush.v self.info\ncall.i string_replace(argc=3)\npop.v.v self.info\npush.s \"Требуется оружие ближнего боя или изученная способность Кулачного боя\"\nconv.s.v\npush.s \"Требуется оружие ближнего боя\"\nconv.s.v\npush.v self.info\ncall.i string_replace(argc=3)\npop.v.v self.info")
            .Save();
        // The game's two kicks: the blow itself, then the numbers in the tooltip.
        foreach (string kick in new[] { "power_kick", "sweep" })
        {
            Msl.LoadAssemblyAsString($"gml_Object_o_{kick}_Other_25")
                .MatchFrom(":[end]")
                .InsertAbove("call.i gml_Script_scr_pugilism_kick(argc=0)\npopz.v")
                .Save();
            Msl.LoadAssemblyAsString($"gml_Object_o_skill_{kick}_Other_17")
                .MatchFrom("call.i event_inherited(argc=0)")
                .InsertAbove("push.s \"" + (kick == "sweep" ? "CRT_Hit" : "CRT") + "\"\nconv.s.v\ncall.i gml_Script_scr_pugilism_kick_text(argc=1)\npopz.v")
                .Save();
        }
        // A skill's cooldown as it starts: Donkey Punch makes the kicks' shorter.
        Msl.LoadAssemblyAsString("gml_Object_o_skill_Other_13")
            .MatchFrom("push.v self.maxKD")
            .InsertBelow("call.i gml_Script_scr_pugilism_kick_kd(argc=1)")
            .Save();
        // Mighty Kick's knockback, for Donkey Punch:
        Msl.LoadAssemblyAsString("gml_Object_o_power_kick_Alarm_0")
            .MatchFrom("call.i gml_Script_scr_cast_knockback(argc=2)")
            .ReplaceBy("call.i gml_Script_scr_pugilism_push(argc=2)")
            .Save();
        // The crafting window's list of known recipes. The first such line is the campfire's, the second the crafting kit's.
        Msl.LoadAssemblyAsString("gml_Object_o_craftingMenu_Other_23")
            .Apply(KnownRecipes)
            .Save();
        // What Drunkenness may do each turn: no confusion for a drunken boxer, and on spirit no sleep (vomiting stays).
        Msl.LoadAssemblyAsString("gml_Object_o_db_drunk_Other_10")
            .MatchFrom(":[9]")
            .InsertBelow("push.v self.target\ncall.i gml_Script_scr_pugilism_steady(argc=1)\nconv.v.b\nbf [900]\npushi.e 0\npop.v.i local._confuse_chance\n\n:[900]\npush.v self.target\ncall.i gml_Script_scr_pugilism_spirit(argc=1)\nconv.v.b\nbf [901]\npushi.e 0\npop.v.i local._sleep_chance\n\n:[901]")
            .Save();
        // Antitoxin against a hangover from spirit: look before, put it right after.
        Msl.LoadAssemblyAsString("gml_Object_o_inv_antitoxin_Other_24")
            .MatchFrom("call.i event_inherited(argc=0)")
            .InsertAbove("pushi.e 0\nconv.b.v\ncall.i gml_Script_scr_pugilism_antitoxin(argc=1)\npopz.v")
            .Save();
        Msl.LoadAssemblyAsString("gml_Object_o_inv_antitoxin_Other_24")
            .MatchFrom(":[end]")
            .InsertAbove("pushi.e 1\nconv.b.v\ncall.i gml_Script_scr_pugilism_antitoxin(argc=1)\npopz.v")
            .Save();
        // Having a drink, and what a drink's tooltip says.
        foreach (string drink in new[] { "ale", "mead", "wine", "wine1", "wine2", "brandy", "spirit" })
            Msl.LoadAssemblyAsString($"gml_Object_o_inv_{drink}_Other_24")
                .MatchFrom(":[end]")
                .InsertAbove("call.i gml_Script_scr_pugilism_brew(argc=0)\npopz.v")
                .Save();
        Msl.LoadAssemblyAsString("gml_Object_o_hoverConsum_Other_20")
            .MatchFrom(":[27]")
            .InsertBelow("pushloc.v local._middleText\ncall.i gml_Script_scr_pugilism_brew_text(argc=1)\npop.v.v local._middleText")
            .Save();
        // What a piece of gear's tooltip says: the text goes through our script just before the tooltip keeps it.
        // Never a label number here: UI+ rewrites this event, so its labels are not the plain game's.
        Msl.LoadAssemblyAsString("gml_Object_o_hoverWeapon_Other_20")
            .MatchFrom("pop.v.v other.middleText")
            .InsertAbove("call.i gml_Script_scr_pugilism_glove_text(argc=1)")
            .Save();
        // Every piece of gear names itself here, right after it is made, and after it comes back from a save: worn, in the pack, in a container or shop, or on the ground.
        Msl.LoadAssemblyAsString("gml_Object_o_inv_slot_Other_17")
            .MatchFrom("pop.v.v local._idName")
            .InsertBelow("call.i gml_Script_scr_pugilism_refit(argc=0)\npopz.v")
            .Save();
        // A blow lands (the start of the function; not blocked, dodged or fumbled):
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_attack_result_hit")
            .MatchFrom("> gml_Script_scr_attack_result_hit ")
            .InsertBelow("push.v arg.argument6\npush.v arg.argument0\ncall.i gml_Script_scr_pugilism_hit(argc=2)\npopz.v")
            .Save();
        // Dodged or simply missed? The game's last argument here knows, but only its log hears of it.
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_attack_result_dodge")
            .MatchFrom("> gml_Script_scr_attack_result_dodge ")
            .InsertBelow("push.v arg.argument6\ncall.i gml_Script_scr_pugilism_evaded(argc=1)\npopz.v")
            .Save();
        // Ram's lesson: what he teaches, the choice in his list, and what he says.
        Msl.LoadAssemblyAsString("gml_Object_o_npc_drunkard_osbrook_Create_0")
            .MatchFrom("pop.v.v self.skill_branch_array")
            .InsertBelow("call.i gml_Script_scr_pugilism_tier(argc=0)\npush.v self.skill_branch_array\ncall.i array_push(argc=2)\npopz.v")
            .Save();
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_skill_branch_study")
            .MatchFrom("pushloc.v local._tier")
            .InsertAbove("pushloc.v local._tier\npushloc.v local._skill\ncall.i gml_Script_scr_pugilism_lesson(argc=2)\npop.v.v local._tier")
            .Save();
        Msl.LoadAssemblyAsString("gml_GlobalScript_scr_skill_branch_study")
            .MatchFrom("pushloc.v local._story_text")
            .InsertBelow("call.i gml_Script_scr_pugilism_line(argc=1)")
            .Save();
        // What the printer in Brynn has for sale:
        Msl.LoadAssemblyAsString("gml_Object_o_npc_printergsMS_Other_19")
            .MatchFrom("call.i gml_Script_scr_selling_loot_singular_stock(argc=21)\npopz.v")
            .InsertBelow("call.i gml_Script_scr_pugilism_shelf(argc=0)\npopz.v")
            .Save();
        // The skill window has just listed its trees:
        Msl.LoadAssemblyAsString("gml_Object_o_skillmenu_Create_0")
            .MatchFrom("pop.v.v local._metaCategoriesArray")
            .InsertBelow("pushloc.v local._metaCategoriesArray\ncall.i gml_Script_scr_pugilism_menu(argc=1)\npop.v.v local._metaCategoriesArray")
            .Save();
    }

    /// <summary>What Ram says. His old line stays word for word in every language, and ours follows it.</summary>
    static void Lesson()
    {
        const string wagons = "S-sober, I lost every t-time... D-drunk, they c-couldn't lay a hand on me!#F-fists up!.. Ch-chin down!..";
        const string both = "And at n-night, behind the supply w-wagons, nobody had a sh-shield... Just f-fists, and a month's p-pay for the last man s-standing. " + wagons;
        const string fists = "Sh-shields? You h-hold yours well enough, n-nothing for me to teach... But t-take it away, and what's l-left? F-fists!"
            + "#We used to f-fight behind the supply w-wagons, a month's p-pay for the last man s-standing. " + wagons;
        static Dictionary<ModLanguage, string> In(string english, string russian)
            => Enum.GetValues<ModLanguage>().ToDictionary(l => l, l => l == ModLanguage.Russian ? russian : english);
        const string row = "trainer_osbrook_drunkard;";
        // The row: the name, five columns saying who may use it, then one column per language in ModLanguage's order.
        string[] old = DataLoader.data.Strings.Single(x => x.Content != null && x.Content.StartsWith(row)).Content.Split(';');
        ModLanguage[] languages = Enum.GetValues<ModLanguage>();
        if (old.Length < 6 + languages.Length)
            throw new Exception("Pugilism: the drunkard's line is not as expected.");
        var joined = languages.Select((l, i) => (l, text: old[6 + i] + "#" + (l == ModLanguage.Russian ? Russian.Both : both))).ToDictionary(x => x.l, x => x.text);
        Msl.InjectTableDialogLocalization(
            new LocalizationSentence("trainer_osbrook_drunkard_both", joined),
            new LocalizationSentence("trainer_osbrook_drunkard_fists", In(fists, Russian.Fists)),
            new LocalizationSentence("learn_pugilism_t1", In("*Take a beginner lesson in Pugilism* ~y~[250 crowns]~/~", Russian.Learn)));
    }

    /// <summary>Ram's diaries, Pugilism Treatise II and III. There is no Volume One: he traded it for brandy.</summary>
    static void Books()
    {
        Book(2, 50, "Pugilism Treatise II", "Volume Two",
            "~lg~Hip Throw~/~#~lg~Fighter's Guard~/~#~y~Body Work~/~#~y~Drunken Boxing~/~",
            "There is no Volume One: the author traded the only copy for a bottle of brandy. He insists it was the best of the three.",
            "( . . . )"
            + "##Day 1. The sergeant says a soldier without a shield still has two fists and a chin, and should keep the first in front of the second. Then he showed us why."
            + "##Day 2. Can't chew."
            + "##Day 3. Kept my fists up. The sergeant hit me in the belly."
            + "##Day 4. Kept my elbows down. The sergeant hit me in the chin."
            + "##Day 5. Asked the sergeant which one it would be today, so I could prepare. He said it was the first clever question he'd heard all war, and hit me in both."
            + "##Day 6. Had to fight the biggest man in the company. He leaned in to laugh at me, and I got him over my hip. He landed in the soup. Nobody has eaten, and they all blame me."
            + "##Day 7. Day of rest. Drank."
            + "##Day 8. Still drunk at morning drill. The sergeant swung at me three times and missed three times. He looked at me for a long while, then asked what I'd been drinking."
            + "##Day 9. The sergeant is drunk. Nobody got hit. Best day of the campaign."
            + "##Day 10. The enemy attacked. We couldn't form a line, or find the shields. We won. They say the enemy had never seen anything like it."
            + "##( . . . )");
        Book(3, 75, "Pugilism Treatise III", "Volume Three",
            "~lg~Donkey Kick~/~#~lg~Haymaker~/~#~y~Next Round~/~#~y~Iron Body~/~",
            "The author promised a fourth volume. His publisher has asked him, in writing, not to.",
            "( . . . )"
            + "##Day 1. A stranger paid me 250 crowns to teach them how to fight. Bought brandy."
            + "##Day 2. No entry."
            + "##Day 3. No entry."
            + "##Day 4. Woke up in a ditch. It was my own ditch, so that's all right."
            + "##Day 5. The carpenter bet me that nobody could take a blow from his mallet and stay standing. Won three crowns."
            + "##Day 6. The smith heard about it. He has a bigger hammer. Won five crowns."
            + "##Day 7. Can't remember the word for spoon."
            + "##Day 8. A caravan guard called me an old pig. I told him to wait while I got ready to hit him, and he waited. They always wait, I don't know why. He woke up around noon."
            + "##Day 9. His two friends came by. After the first one I felt better than I had in years. After the second I felt so good that I walked to the tavern and back without lying down."
            + "##Day 10. Lay down."
            + "##Day 11. The stranger is still alive. Heard they're out there hitting bears. I never said anything about bears."
            + "##( . . . )");
    }

    /// <summary>One treatise. The item table alone puts it in shops and random finds: the game picks from every row marked "treatise" and looks for the object of that name.</summary>
    static void Book(int tier, int xp, string name, string volume, string skills, string about, string page)
    {
        string id = $"treatise_pugilism{tier}";
        On("o_inv_" + id, EventType.Create, 0, $"event_inherited();\ngain_xp = {xp};\nskills_array = scr_pugilism_tier({tier});");
        // Price, tier and rarity (and "found only once" for tier 3) are the shield treatise's own row under our name. MSL's helper for this writes an older, shorter row.
        const string items = "gml_GlobalScript_table_items_stats";
        string like = $"treatise_shield{tier};";
        List<string> table = ModLoader.GetTable(items) ?? throw new Exception("Pugilism: the item table was not found.");
        table.Add($"{id};" + table.Single(x => x.StartsWith(like))[like.Length..]);
        ModLoader.SetTable(table, items);
        BookText(id, name, page,
            $"\"The Life and Bruises of Ram of Osbrook, {volume}\"##~gr~Allows you to learn the following Pugilism abilities:~/~##{skills}##Reading this book grants some ~y~Experience~/~.",
            about, "Written by Ram of Osbrook");
    }

#if DONG_KICK
    const string PunchName = "Donkey Punch";
#else
    const string PunchName = "Mule Punch";
#endif

    /// <summary>The tree's own drink. It is never sold or found, only made: from wine or brandy, two fruits and a berry, by whoever knows Drunken Boxing (scr_pugilism_recipes).
    /// Public builds call it Mule Punch.</summary>
    static void Punch()
    {
        // Two draughts, as strong as Brynn Vermouth. The empty jug is the game's own.
        On("o_inv_donkeypunch", EventType.Create, 0, @"
event_inherited();
bar_color = make_colour_rgb(122, 31, 36);
charge = 2;
drop_gui_sound = snd_gui_consumables_drop;
pickup_sound = snd_gui_consumables_pick;
sec_charge = charge;
max_charge = charge;
dishes_object = o_inv_clay_jug;");
        On("o_inv_donkeypunch", EventType.Draw, 0, "scr_draw_consum_scale();");
        On("o_inv_donkeypunch", EventType.Other, 24, @"
event_inherited();
audio_play_sound(snd_gui_drink_potion, 3, 0);
scr_effect_create(o_db_drunk, 100 * (1.25 + 0.01 * scr_atr(""Hunger"") - 0.025 * o_player.Vitality) * (1 - o_player.Toxicity_Resistance / 100));
scr_pugilism_brew();");
        On("o_loot_donkeypunch", EventType.Create, 0, "event_inherited();\ninv_object = o_inv_donkeypunch;\nnumber = 0;");

        // Its row is Brynn Vermouth's with a few changes. "special" keeps it out of shops and finds, like the game's own Spirit; the price is less than its ingredients'.
        const string items = "gml_GlobalScript_table_items_stats";
        List<string> table = ModLoader.GetTable(items) ?? throw new Exception("Pugilism: the item table was not found.");
        string[] columns = table.Single(x => x.StartsWith("id;")).Split(';');
        string[] row = table.Single(x => x.StartsWith("wine1;")).Split(';');
        foreach (var (column, value) in new[] { ("id", "donkeypunch"), ("Price", "60"), ("tier", ""), ("Material", "pottery"), ("bottle", ""), ("tags", "special") })
        {
            int at = Array.IndexOf(columns, column);
            if (at < 0 || at >= row.Length)
                throw new Exception($"Pugilism: the item table has no column {column}.");
            row[at] = value;
        }
        table.Add(string.Join(";", row));
        ModLoader.SetTable(table, items);
        Text("table_items", "consum_name", "donkeypunch", PunchName, Russian.Texts["consum_name:donkeypunch:" + PunchName]);
        Text("table_items", "consum_mid", "donkeypunch", "Causes light ~r~Drunkenness~/~.");
        Text("table_items", "consum_desc", "donkeypunch", "Fruit and berries left to soak in strong drink. The fruit hides how strong it is.");
        Row("gml_GlobalScript_table_recipes_craft", rows => rows.FindIndex(x => x.StartsWith("antitoxin;advanced;")), "donkeypunch;advanced;craftkit, workbench;wine, wine1, brandy;fruit;fruit;berry;-;1;20;Other;");
    }

    /// <summary>Fist weapons: gloves that hit harder and protect less, so both hands stay free. What they add to unarmed strikes is in scr_pugilism_fist_item.
    /// The rows in the game's tables alone put them in shops, chests and on enemies: the game picks from every row by slot, tier and tag.</summary>
    static void FistWeapons()
    {
        FistWeapon("Studded Hand Wraps", "Novice Hand Wraps", "The studs are for the opponent. The wraps are for the hand behind them.",
            ("Tier", "1"), ("id", "arms33"), ("class", "Light"), ("Mat", "cloth"), ("Price", "75"), ("Markup", "1"), ("MaxDuration", "40"), ("DEF", "1"), ("Hit_Chance", "3"), ("Bleeding_Resistance", "4"), ("Physical_Resistance", "4"), ("fragment_cloth01", "1"));
        FistWeapon("Cestus", "Tied Gloves", "Leather straps weighted with bronze plates. They were made for prize fights, and banned from most of them.",
            ("Tier", "2"), ("id", "arms34"), ("class", "Light"), ("Mat", "leather"), ("Price", "350"), ("Markup", "1"), ("MaxDuration", "70"), ("DEF", "2"), ("Armor_Damage", "10"), ("Bleeding_Resistance", "8"), ("Physical_Resistance", "6"), ("fragment_leather01", "2"));
        FistWeapon("Knuckledusters", "Work Gloves", "Iron bars shaped to the fist. Easy to hide and easy to explain away, until somebody gets hit.",
            ("Tier", "3"), ("id", "arms35"), ("class", "Medium"), ("Mat", "metal"), ("Price", "1100"), ("Markup", "1"), ("MaxDuration", "150"), ("DEF", "9"), ("FMB", "2"), ("MP", "-2"), ("Bleeding_Resistance", "18"), ("Physical_Resistance", "12"), ("fragment_metal01", "1"));
        FistWeapon("Spiked Gauntlets", "Plate Gloves", "Plate gauntlets with spikes over the knuckles. The wearer should not scratch their nose.",
            ("Tier", "4"), ("id", "arms36"), ("class", "Heavy"), ("Mat", "metal"), ("Price", "3200"), ("Markup", "1"), ("MaxDuration", "260"), ("DEF", "12"), ("FMB", "3"), ("MP", "-16"), ("MP_Restoration", "-4"), ("Abilities_Energy_Cost", "5"), ("Bleeding_Resistance", "27"), ("Physical_Resistance", "22"), ("fragment_metal01", "3"), ("fragment_metal02", "1"));
    }

    /// <summary>One fist weapon: its row, its texts (English in every language, like the rest of the mod) and its pictures. Worn, on the ground and on a body it looks like the game's own gloves "like".</summary>
    static void FistWeapon(string name, string like, string about, params (string Column, string Value)[] stats)
    {
        const string armor = "gml_GlobalScript_table_armor", texts = "gml_GlobalScript_table_equipment";
        List<string> table = ModLoader.GetTable(armor) ?? throw new Exception("Pugilism: the armour table was not found.");
        string[] columns = table.Single(x => x.StartsWith("name;Tier;")).Split(';');
        string[] row = new string[columns.Length];
        Array.Fill(row, "");
        foreach (var (column, value) in stats.Append(("name", name)).Append(("Slot", "Arms")).Append(("rarity", "Common")).Append(("tags", "aldor")))
        {
            int at = Array.IndexOf(columns, column);
            if (at < 0)
                throw new Exception($"Pugilism: the armour table has no column {column}.");
            row[at] = value;
        }
        table.Insert(table.FindIndex(x => x.StartsWith("Work Gloves;")), string.Join(";", row));
        ModLoader.SetTable(table, armor);

        // Its pronoun, description and name stand beside those of the Work Gloves, each in its own part of the text table.
        List<string> words = ModLoader.GetTable(texts) ?? throw new Exception("Pugilism: the gear texts were not found.");
        int found = 0;
        for (int i = words.Count - 1; i >= 0; i--)
        {
            if (!words[i].StartsWith("Work Gloves;"))
                continue;
            string[] old = words[i].Split(';');
            string text = old[1] == "They" ? words[i]["Work Gloves;".Length..]
                : Russian.Texts[(old[2] == "Work Gloves" ? "gear_name:" : "gear_desc:") + name] + ";" + string.Concat(Enumerable.Repeat((old[2] == "Work Gloves" ? name : about) + ";", old.Length - 3));
            words.Insert(i, $"{name};{text}");
            found++;
        }
        if (found != 3)
            throw new Exception($"Pugilism: the Work Gloves' texts were found {found} times, not 3.");
        ModLoader.SetTable(words, texts);

        string mine = name.Replace(" ", "").ToLower(), theirs = like.Replace(" ", "").ToLower();
        foreach (string kind in new[] { "inv", "loot", "char", "corpse" })
        {
            // A picture of our own (Sprites/) comes first; it sits where the game's does.
            UndertaleSprite game = DataLoader.data.Sprites.ByName($"s_{kind}_{theirs}");
            if (game == null)
                continue;
            UndertaleSprite own = DataLoader.data.Sprites.ByName($"s_{kind}_{mine}");
            if (own != null)
            {
                own.OriginX = game.OriginX;
                own.OriginY = game.OriginY;
                continue;
            }
            UndertaleSprite copy = new()
            {
                Name = DataLoader.data.Strings.MakeString($"s_{kind}_{mine}"),
                Width = game.Width, Height = game.Height,
                MarginLeft = game.MarginLeft, MarginRight = game.MarginRight, MarginTop = game.MarginTop, MarginBottom = game.MarginBottom,
                Transparent = game.Transparent, Smooth = game.Smooth, Preload = game.Preload, BBoxMode = game.BBoxMode, SepMasks = game.SepMasks,
                OriginX = game.OriginX, OriginY = game.OriginY,
                IsSpecialType = game.IsSpecialType, SVersion = game.SVersion, GMS2PlaybackSpeed = game.GMS2PlaybackSpeed, GMS2PlaybackSpeedType = game.GMS2PlaybackSpeedType
            };
            foreach (var texture in game.Textures)
                copy.Textures.Add(new UndertaleSprite.TextureEntry { Texture = texture.Texture });
            foreach (var mask in game.CollisionMasks)
                copy.CollisionMasks.Add(mask);
            DataLoader.data.Sprites.Add(copy);
        }
    }

#if DONG_KICK
    /// <summary>The community's own name for Mighty Kick, wherever the English text says it (its name, one other skill, a treatise).</summary>
    static void KickName()
    {
        int changed = 0;
        foreach (UndertaleString text in DataLoader.data.Strings)
        {
            if (text.Content == null || !text.Content.Contains("Mighty Kick"))
                continue;
            text.Content = text.Content.Replace("Mighty Kick", "Mighty DONG Kick");
            changed++;
        }
        if (changed == 0)
            throw new Exception("Pugilism: the name Mighty Kick was not found.");
    }
#endif

    static IEnumerable<string> KnownRecipes(IEnumerable<string> lines)
    {
        List<string> all = lines.ToList();
        int at = all.FindIndex(l => l.Contains("\"recipesConsumsOpened\""));
        int keep = at < 0 ? -1 : all.FindIndex(at, l => l.Trim() == "pop.v.v local._recipesOpenedList");
        if (keep < 0)
            throw new Exception("Pugilism: the crafting window has changed, its list of recipes was not found.");
        all.Insert(keep, "call.i gml_Script_scr_pugilism_recipes(argc=1)");
        return all;
    }

    static IEnumerable<string> PlayerWeaponDamage(IEnumerable<string> lines)
    {
        List<string> all = lines.ToList();
        int at = all.FindIndex(l => l.Trim() == "pop.v.i local._WD");
        if (at < 1 || all[at - 1].Trim() != "pushi.e 1")
            throw new Exception("Pugilism: the game's damage code has changed, the Weapon Damage line was not found.");
        all[at - 1] = "call.i gml_Script_scr_pugilism_wd(argc=0)";
        all[at] = "pop.v.v local._WD";
        return all;
    }
}
