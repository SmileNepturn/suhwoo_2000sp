
using SW25.Files;
using System;
using System.Collections.Generic;

namespace SW25
{
    public enum EState
    {
        IDLE = 0,
        AUTO,
        MANUAL,
        ERROR,
        ToSTOP,

        INITIAL,
    }

    public static class Data
    {
        public static bool IsVirtual = false;
        public static EState State { get; set; } = EState.IDLE;
        public static Dictionary<ESequence, EManual> CurSequence = new Dictionary<ESequence, EManual>();


        public static bool IsEnable => State == EState.IDLE || State == EState.ERROR;

        /// <summary>
        /// 버튼 배열.  0:Start  1:Stop  2:Reset
        /// </summary>
        public static bool[] IsButton = new bool[3];

        /// <summary>
        /// 오토모드 여부  true:오토모드  false:티치모드
        /// </summary>
        public static bool IsRunAllow { get; set; } = false;

        /// <summary>
        /// 웜업 수행 여부  true:웜업 수행됨  false:웜업 필요
        /// </summary>
        public static bool IsWarm { get; set; } = false;

        /// <summary>
        /// 웜업 최종 수행 시간
        /// </summary>
        public static DateTime WarmLastTime { get; set; } = DateTime.MinValue;

        public static ELevel Level { get; set; } = ELevel.MASTER;
        public static DateTime AutoLevel = DateTime.MinValue;

        #region Recipe
        public static string Group { get; private set; }
        public static string Recipe { get; private set; }

        public static string EditGroup{ get; set; }
        public static string EditRecipeName{ get; set; }
        /// <summary>
        /// 레시피 수정 화면에서 쓰이는 변수 
        /// 절대 시퀀스에서 사용하면 안됨
        /// </summary>
        public static Recipe EditRecipe = new Recipe();
        /// <summary>
        /// 패드 수정 화면에서 쓰이는 변수 
        /// 절대 시퀀스에서 사용하면 안됨
        /// </summary>
        public static Wheel TempPad = new Wheel();

        #endregion
        public static DataGrind[] Grind = new DataGrind[Globals.STAGE_COUNT];

        public static Table[] Table = new Table[Globals.STAGE_COUNT];

        public static Master Mst = new Master();

        public static void Initialize()
        {

            // 각 Sequence에 맞는 Manual 초기화
            foreach (ESequence nSeq in Enum.GetValues(typeof(ESequence)))
            {
                if (!CurSequence.ContainsKey(nSeq))
                {
                    CurSequence.Add(nSeq, EManual.NONE);
                }
            }


            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                Grind[i] = new DataGrind();
                Table[i] = new Table();

                string group = LastConfig.Data.Group[i];
                string recipe = LastConfig.Data.Recipe[i];
                if (group != null && group != "" &&
                    recipe != null && recipe != "")
                {
                    Grind[i].Recipe.Load(group, recipe);
                }

                if (LastConfig.Data.Wheel[i] == "" || LastConfig.Data.Wheel[i] == null)
                {
                    Grind[i].Pad.New($"Temp_{i}");
                    LastConfig.Data.Wheel[i] = $"Temp_{i}";
                    LastConfig.Save();
                }
                else
                {
                    //Grind[i].Wheel.Load(LastConfig.Data.Wheel[i]);
                    Grind[i].Pad.Load(LastConfig.Data.Wheel[i]);
                }

                Table[i].Load();
            }

            Mst.Load();
        }

        public static void RecipeApply(string group, string recipe)
        {
            Group = group;
            Recipe = recipe;

            Grind[0].Recipe = new Recipe();
            Grind[0].Recipe.Load(group, recipe);

            LastConfig.Data.Group[0] = group;
            LastConfig.Data.Recipe[0] = recipe;
            LastConfig.Save();
        }
    }
}
