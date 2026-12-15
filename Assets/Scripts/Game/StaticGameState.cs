using Unity.Scripting.LifecycleManagement;

namespace KatsisVJam.Game
{
    [AutoStaticsCleanup]
    public partial class StaticGameState
    {
        public static GameState State { set; get; } = GameState.FromIntro;
    }

    public enum GameState
    {
        FromIntro,
        FromMinigame
    }
}
