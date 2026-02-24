using System.Collections.Generic;

namespace NOTED.Helpers
{
    internal class JobsHelper
    {
        public static JobRoles RoleForJob(uint jobId)
        {
            if (JobRolesMap.TryGetValue(jobId, out var role))
            {
                return role;
            }

            return JobRoles.Unknown;
        }

        public static Dictionary<uint, JobRoles> JobRolesMap = new Dictionary<uint, JobRoles>()
        {
            // tanks
            [JobIDs.GLA] = JobRoles.Tank,
            [JobIDs.MRD] = JobRoles.Tank,
            [JobIDs.PLD] = JobRoles.Tank,
            [JobIDs.WAR] = JobRoles.Tank,
            [JobIDs.DRK] = JobRoles.Tank,
            [JobIDs.GNB] = JobRoles.Tank,

            // healers
            [JobIDs.CNJ] = JobRoles.Healer,
            [JobIDs.WHM] = JobRoles.Healer,
            [JobIDs.SCH] = JobRoles.Healer,
            [JobIDs.AST] = JobRoles.Healer,
            [JobIDs.SGE] = JobRoles.Healer,

            // melee dps
            [JobIDs.PGL] = JobRoles.DPSMelee,
            [JobIDs.LNC] = JobRoles.DPSMelee,
            [JobIDs.ROG] = JobRoles.DPSMelee,
            [JobIDs.MNK] = JobRoles.DPSMelee,
            [JobIDs.DRG] = JobRoles.DPSMelee,
            [JobIDs.NIN] = JobRoles.DPSMelee,
            [JobIDs.SAM] = JobRoles.DPSMelee,
            [JobIDs.RPR] = JobRoles.DPSMelee,
            [JobIDs.VPR] = JobRoles.DPSMelee,

            // ranged phys dps
            [JobIDs.ARC] = JobRoles.DPSRanged,
            [JobIDs.BRD] = JobRoles.DPSRanged,
            [JobIDs.MCH] = JobRoles.DPSRanged,
            [JobIDs.DNC] = JobRoles.DPSRanged,

            // ranged magic dps
            [JobIDs.THM] = JobRoles.DPSCaster,
            [JobIDs.ACN] = JobRoles.DPSCaster,
            [JobIDs.BLM] = JobRoles.DPSCaster,
            [JobIDs.SMN] = JobRoles.DPSCaster,
            [JobIDs.RDM] = JobRoles.DPSCaster,
            [JobIDs.BLU] = JobRoles.DPSCaster,
            [JobIDs.PCT] = JobRoles.DPSCaster,

            // crafters
            [JobIDs.CRP] = JobRoles.Crafter,
            [JobIDs.BSM] = JobRoles.Crafter,
            [JobIDs.ARM] = JobRoles.Crafter,
            [JobIDs.GSM] = JobRoles.Crafter,
            [JobIDs.LTW] = JobRoles.Crafter,
            [JobIDs.WVR] = JobRoles.Crafter,
            [JobIDs.ALC] = JobRoles.Crafter,
            [JobIDs.CUL] = JobRoles.Crafter,

            // gatherers
            [JobIDs.MIN] = JobRoles.Gatherer,
            [JobIDs.BOT] = JobRoles.Gatherer,
            [JobIDs.FSH] = JobRoles.Gatherer,
        };

        public static Dictionary<JobRoles, List<uint>> JobsByRole = new Dictionary<JobRoles, List<uint>>()
        {
            // tanks
            [JobRoles.Tank] = new List<uint>() {
                JobIDs.GLA,
                JobIDs.MRD,
                JobIDs.PLD,
                JobIDs.WAR,
                JobIDs.DRK,
                JobIDs.GNB,
            },

            // healers
            [JobRoles.Healer] = new List<uint>()
            {
                JobIDs.CNJ,
                JobIDs.WHM,
                JobIDs.SCH,
                JobIDs.AST,
                JobIDs.SGE
            },

            // melee dps
            [JobRoles.DPSMelee] = new List<uint>() {
                JobIDs.PGL,
                JobIDs.LNC,
                JobIDs.ROG,
                JobIDs.MNK,
                JobIDs.DRG,
                JobIDs.NIN,
                JobIDs.SAM,
                JobIDs.RPR,
                JobIDs.VPR
            },

            // ranged phys dps
            [JobRoles.DPSRanged] = new List<uint>()
            {
                JobIDs.ARC,
                JobIDs.BRD,
                JobIDs.MCH,
                JobIDs.DNC,
            },

            // ranged magic dps
            [JobRoles.DPSCaster] = new List<uint>()
            {
                JobIDs.THM,
                JobIDs.ACN,
                JobIDs.BLM,
                JobIDs.SMN,
                JobIDs.RDM,
                JobIDs.BLU,
                JobIDs.PCT
            },

            // crafters
            [JobRoles.Crafter] = new List<uint>()
            {
                JobIDs.CRP,
                JobIDs.BSM,
                JobIDs.ARM,
                JobIDs.GSM,
                JobIDs.LTW,
                JobIDs.WVR,
                JobIDs.ALC,
                JobIDs.CUL,
            },

            // gatherers
            [JobRoles.Gatherer] = new List<uint>()
            {
                JobIDs.MIN,
                JobIDs.BOT,
                JobIDs.FSH,
            },

            // unknown
            [JobRoles.Unknown] = new List<uint>()
        };

        public static Dictionary<JobRoles, string> RoleNames = new Dictionary<JobRoles, string>()
        {
            [JobRoles.Tank] = "Tank/坦克",
            [JobRoles.Healer] = "Healer/治疗 ",
            [JobRoles.DPSMelee] = "Melee/近战",
            [JobRoles.DPSRanged] = "Ranged/远敏",
            [JobRoles.DPSCaster] = "Caster/远法",
            [JobRoles.Crafter] = "Crafter/制作",
            [JobRoles.Gatherer] = "Gatherer/采集",
            [JobRoles.Unknown] = "Unknown/未知"
        };

        public static Dictionary<uint, string> JobNames = new Dictionary<uint, string>()
        {
            [JobIDs.ACN] = "ACN/秘术师",
            [JobIDs.ALC] = "ALC/炼金术士",
            [JobIDs.ARC] = "ARC/弓箭手",
            [JobIDs.ARM] = "ARM/铸甲匠",
            [JobIDs.AST] = "AST/占星术士",

            [JobIDs.BLM] = "BLM/黑魔法师",
            [JobIDs.BLU] = "BLU/青魔法师",
            [JobIDs.BRD] = "BRD/吟游诗人",
            [JobIDs.BSM] = "BSM/锻铁匠",
            [JobIDs.BOT] = "BOT/园艺工",

            [JobIDs.CNJ] = "CNJ/幻术师",
            [JobIDs.CRP] = "CRP/刻木匠",
            [JobIDs.CUL] = "CUL/烹调师",

            [JobIDs.DNC] = "DNC/舞者",
            [JobIDs.DRG] = "DRG/龙骑士",
            [JobIDs.DRK] = "DRK/暗黑骑士",

            [JobIDs.FSH] = "FSH/捕鱼人",

            [JobIDs.GLA] = "GLA/剑术师",
            [JobIDs.GNB] = "GNB/绝枪战士",
            [JobIDs.GSM] = "GSM/雕金匠",

            [JobIDs.MRD] = "MRD/斧术士",
            [JobIDs.PLD] = "PLD/骑士",
            [JobIDs.WAR] = "WAR/战士",

            [JobIDs.LNC] = "LNC/枪术师",
            [JobIDs.LTW] = "LTW/制革匠",

            [JobIDs.MCH] = "MCH/机工士",
            [JobIDs.MIN] = "MIN/采矿工",
            [JobIDs.MNK] = "MNK/武僧",

            [JobIDs.NIN] = "NIN/忍者",

            [JobIDs.PCT] = "PCT/ 绘灵法师",
            [JobIDs.PGL] = "PGL/格斗家",

            [JobIDs.RDM] = "RDM/赤魔法师",
            [JobIDs.RPR] = "RPR/钐镰客",
            [JobIDs.ROG] = "ROG/双剑师",

            [JobIDs.SAM] = "SAM/武士",
            [JobIDs.SCH] = "SCH/学者",
            [JobIDs.SGE] = "SGE/贤者",
            [JobIDs.SMN] = "SMN/召唤师",

            [JobIDs.THM] = "THM/咒术师",

            [JobIDs.VPR] = "VPR/蝰蛇战士",

            [JobIDs.WVR] = "WVR/裁衣匠",

            [JobIDs.WHM] = "WHM/白魔法师",
        };
    }

    public enum JobRoles
    {
        Tank = 0,
        Healer = 1,
        DPSMelee = 2,
        DPSRanged = 3,
        DPSCaster = 4,
        Crafter = 5,
        Gatherer = 6,
        Unknown
    }

    internal static class JobIDs
    {
        public const uint GLA = 1;
        public const uint MRD = 3;
        public const uint PLD = 19;
        public const uint WAR = 21;
        public const uint DRK = 32;
        public const uint GNB = 37;

        public const uint CNJ = 6;
        public const uint WHM = 24;
        public const uint SCH = 28;
        public const uint AST = 33;
        public const uint SGE = 40;

        public const uint PGL = 2;
        public const uint LNC = 4;
        public const uint ROG = 29;
        public const uint MNK = 20;
        public const uint DRG = 22;
        public const uint NIN = 30;
        public const uint SAM = 34;
        public const uint RPR = 39;
        public const uint VPR = 41;

        public const uint ARC = 5;
        public const uint BRD = 23;
        public const uint MCH = 31;
        public const uint DNC = 38;

        public const uint THM = 7;
        public const uint ACN = 26;
        public const uint BLM = 25;
        public const uint SMN = 27;
        public const uint RDM = 35;
        public const uint BLU = 36;
        public const uint PCT = 42;

        public const uint CRP = 8;
        public const uint BSM = 9;
        public const uint ARM = 10;
        public const uint GSM = 11;
        public const uint LTW = 12;
        public const uint WVR = 13;
        public const uint ALC = 14;
        public const uint CUL = 15;

        public const uint MIN = 16;
        public const uint BOT = 17;
        public const uint FSH = 18;
    }
}
