namespace SiTu8X.Narrative.Tests
{
    /// <summary>Small in-memory tables for unit tests (independent of the real CSV files).</summary>
    internal static class TestData
    {
        public const string Variables =
            "var_id,kind,type,default,min,max,save,note_vi\n" +
            "money,stat,int,450000,0,,1,\n" +
            "hunger,stat,int,60,0,100,1,\n" +
            "spirit,stat,int,70,0,100,1,\n" +
            "rel_baba,relation,int,0,-1,6,1,\n" +
            "rel_403,relation,int,0,0,2,1,\n" +
            "rel_ti,relation,int,0,-7,5,1,\n" +
            "good_relations,derived,int,0,0,3,0,\n" +
            "debt_cotu_meals,counter,int,0,0,3,1,\n" +
            "debt_cotu_amount,counter,int,0,0,,1,\n" +
            "clean_count,counter,int,0,0,8,1,\n" +
            "day,time,int,1,1,7,1,\n" +
            "clock,time,int,930,0,1439,1,\n" +
            "got_lost_nhon,flag,bool,0,,,1,\n" +
            "got_baba_tip,flag,bool,0,,,1,\n" +
            "late_after_17h,flag,bool,0,,,1,\n" +
            "pawn_fan,flag,bool,0,,,1,\n";

        public const string Items =
            "item_id,name_vi,source_vi\n" +
            "item_fan,Quạt con cóc,\n" +
            "item_key_404,Chìa khóa phòng 404,\n";

        public const string Quests =
            "quest_id,quest_type,parent_id,name_vi,start_condition\n" +
            "Q01_A_ASK_BABA,main,,Hỏi đường phải ngồi,\n" +
            "Q02_B_NEGOTIATE,main,,Mặc cả,\n";

        public const string Speakers =
            "speaker_id,display_name_vi,note_vi\n" +
            "TUNG,Tùng,\n" +
            "BA_BA,Bà Ba,\n" +
            "NARRATOR,,\n";

        public const string DialogueHeader =
            "line_id,scene_id,speaker_id,line_type,text_vi,condition,effects,next_id,else_id,choice_group,time_limit,is_default,meme_tag,voice_file,notes\n";

        public static NarrativeDatabase Db(string dialogueRows = "")
        {
            return NarrativeDatabase.LoadFromTexts(DialogueHeader + dialogueRows, Variables, Items, Speakers, Quests);
        }

        public static GameState State(string dialogueRows = "") => new GameState(Db(dialogueRows));
    }
}
