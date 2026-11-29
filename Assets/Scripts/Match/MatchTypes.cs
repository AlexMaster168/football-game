using System.Collections.Generic;
using UnityEngine;

namespace FD
{
    /// <summary>Схема 4-3-3. x: -1..1 поперёк поля (лево/право), y: 0..1 от своих ворот к чужим.</summary>
    public static class Formation
    {
        public static readonly Vector2[] Slots =
        {
            new Vector2(0f, 0.04f),
            new Vector2(-0.72f, 0.24f), new Vector2(-0.26f, 0.2f), new Vector2(0.26f, 0.2f), new Vector2(0.72f, 0.24f),
            new Vector2(-0.42f, 0.42f), new Vector2(0f, 0.37f), new Vector2(0.42f, 0.42f),
            new Vector2(-0.7f, 0.64f), new Vector2(0f, 0.7f), new Vector2(0.7f, 0.64f),
        };

        public static readonly Pos[] SlotPos =
        {
            Pos.GK, Pos.DEF, Pos.DEF, Pos.DEF, Pos.DEF, Pos.MID, Pos.MID, Pos.MID, Pos.FWD, Pos.FWD, Pos.FWD
        };

        public static readonly string[] SlotNames = { "ВРТ", "ЛЗ", "ЦЗ", "ЦЗ", "ПЗ", "ЛПЗ", "ЦПЗ", "ППЗ", "ЛН", "ФРВ", "ПН" };
    }

    public class TeamSheet
    {
        public string name, code;
        public Color kit, kit2;
        public List<PlayerData> players;   // 11 в порядке слотов
        public CoachData coach;            // может быть null
        public int Rating => Database.TeamRating(players);

        /// <summary>id игроков на поле — чтобы один человек не оказался в обеих командах (Реал vs Франция).</summary>
        public HashSet<int> Ids
        {
            get { var s = new HashSet<int>(); foreach (var p in players) s.Add(p.id); return s; }
        }

        public static TeamSheet FromNation(int index, ICollection<int> exclude = null) => FromTeam(Database.Nations[index], exclude);
        public static TeamSheet FromClub(int index, ICollection<int> exclude = null) => FromTeam(Database.Clubs[index], exclude);

        /// <summary>Лучшие 11 команды (сборной или клуба) с поправкой на тренера: 5★ +2, 4★ +1, 2★ -1, 1★ -2.</summary>
        public static TeamSheet FromTeam(Nation n, ICollection<int> exclude = null)
        {
            var pool = new List<PlayerData>();
            foreach (var p in n.squad) if (exclude == null || !exclude.Contains(p.id)) pool.Add(p);
            int boost = n.coach != null ? n.coach.TeamBoost : 0;
            var numbers = new HashSet<int>();
            var list = new List<PlayerData>();
            foreach (var src in Database.AutoLineup(pool))
            {
                var p = src.Clone();
                if (boost != 0)
                {
                    p.pace = Mathf.Clamp(p.pace + boost, 20, 99);
                    p.shooting = Mathf.Clamp(p.shooting + boost, 15, 99);
                    p.passing = Mathf.Clamp(p.passing + boost, 20, 99);
                    p.dribbling = Mathf.Clamp(p.dribbling + boost, 15, 99);
                    p.defending = Mathf.Clamp(p.defending + boost, 15, 99);
                    if (p.pos == Pos.GK) p.keeping = Mathf.Clamp(p.keeping + boost, 20, 99);
                }
                // в клубе у игроков сборных номера могут совпасть — раздаём свободные
                if (p.number <= 0 || !numbers.Add(p.number))
                {
                    int x = p.pos == Pos.GK ? 1 : 2;
                    while (!numbers.Add(x)) x++;
                    p.number = x;
                }
                list.Add(p);
            }
            return new TeamSheet { name = n.name, code = n.code, kit = n.kit, kit2 = n.kit2, players = list, coach = n.coach };
        }

        public static TeamSheet FromCareer(Career c)
        {
            return new TeamSheet
            {
                name = c.teamName,
                code = MakeCode(c.teamName),
                kit = new Color(0.48f, 0.17f, 0.75f),
                kit2 = Color.white,
                players = c.MatchLineup(),
                coach = c.HiredCoach,
            };
        }

        static string MakeCode(string name)
        {
            string s = "";
            foreach (char ch in name) if (char.IsLetter(ch)) s += char.ToUpperInvariant(ch);
            if (s.Length < 3) s = (s + "DRM").Substring(0, 3);
            return s.Substring(0, 3);
        }
    }

    public class MatchConfig
    {
        public TeamSheet home, away;
        public bool homeHuman = true;
        /// <summary>Второй игрок управляет гостями (стрелки + J/K/L/I/O/U или второй геймпад).</summary>
        public bool awayHuman;
        public bool knockout;
        public float durationSeconds = 240f;
        public string title = "Товарищеский матч";
    }

    public class MatchResult
    {
        public string homeName, awayName;
        public int homeGoals, awayGoals, homePens, awayPens;
        public bool pens, forfeit;
        public int homeShots, awayShots;
        public float homePossession = 0.5f;
        public readonly List<string> scorers = new List<string>();

        /// <summary>1 — победа хозяев, 0 — ничья, -1 — поражение (с учётом пенальти).</summary>
        public int HomeOutcome
        {
            get
            {
                if (homeGoals != awayGoals) return homeGoals > awayGoals ? 1 : -1;
                if (pens) return homePens > awayPens ? 1 : -1;
                return 0;
            }
        }
    }

    public struct PadInput
    {
        public Vector3 move;
        public bool sprint, passHeld, passDown, lobDown, shootHeld, shootDown, switchDown, throughDown, skillDown;
    }

    public class TeamController
    {
        public string name, code;
        public int sign;                 // +1 атакует в сторону +z
        public bool human;
        public Color kit, shorts, gkKit;
        public int rating;
        public readonly List<FootballPlayer> players = new List<FootballPlayer>();
        public FootballPlayer controlled, chaser, chaser2;
        public TeamController opp;
        public int playerNo;             // 1 или 2 для команды под управлением человека
        public PadInput input;
        public float shotCharge;
        public float callPress;          // человек позвал партнёра на двойной прессинг

        // модификаторы сложности (для ИИ-соперника)
        public float speedMul = 1f, reaction = 1f, tackleBonus, gkBonus;
        public bool doublePress;

        // тренер и его стиль
        public CoachData coach;
        public float passError = 1f, passChance = 1f, forwardBias = 1.2f, lineShift;

        public void ApplyCoach(CoachData c)
        {
            coach = c;
            if (c == null) return;
            switch (c.style)
            {
                case CoachStyle.Press: doublePress = true; tackleBonus += 0.04f; lineShift = 0.05f; break;
                case CoachStyle.Possession: passError = 0.75f; passChance = 1.45f; break;
                case CoachStyle.Counter: speedMul *= 1.03f; forwardBias = 2.2f; break;
                case CoachStyle.Defense: lineShift = -0.05f; gkBonus += 0.04f; tackleBonus += 0.02f; break;
            }
        }

        public Vector3 AttackDir => new Vector3(0f, 0f, sign);
        public Vector3 OppGoal => new Vector3(0f, 0f, sign * MatchManager.HalfL);
        public Vector3 OwnGoal => new Vector3(0f, 0f, -sign * MatchManager.HalfL);
        public FootballPlayer GK => players[0];

        /// <summary>0 — у своих ворот, 1 — у чужих.</summary>
        public float Progress(Vector3 p) => (p.z * sign + MatchManager.HalfL) / (2f * MatchManager.HalfL);

        public Vector3 SlotWorld(int slot, float zNorm, float xOffset)
        {
            float x = Formation.Slots[slot].x * MatchManager.HalfW * 0.85f * sign + xOffset;
            x = Mathf.Clamp(x, -MatchManager.HalfW + 1.5f, MatchManager.HalfW - 1.5f);
            return new Vector3(x, 0f, sign * (zNorm * 2f * MatchManager.HalfL - MatchManager.HalfL));
        }

        public bool InOwnBox(Vector3 p)
        {
            return Mathf.Abs(p.z - OwnGoal.z) < 16.5f && Mathf.Abs(p.x) < 20.16f;
        }
    }
}
