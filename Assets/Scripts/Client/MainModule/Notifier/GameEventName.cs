namespace UApp.Client.Signals
{
    internal static class GameEventName
    {
        public static string BattleStarted => "battle_started";
        public static string BattleEnded => "battle_ended";
        public static string BattleClosed => "battle_closed";
        public static string WinBattle => "win_battle";
        public static string LoseBattle => "lose_battle";
        public static string FoeUnitDefeated => "foe_unit_defeated";
        public static string PlayerFlagSet => "player_flag_set";
        public static string PlayerGlobalVariableSet => "player_global_variable_set";
        public static string GamezoneExit => "gamezone_exit";
        public static string GamezoneEnter => "gamezone_enter";
    }
}
