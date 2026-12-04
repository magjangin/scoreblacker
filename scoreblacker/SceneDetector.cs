using MelonLoader;

[assembly: MelonInfo(typeof(InventoryPopup.SceneDetector), "Judge Patcher", "1.0.0", "GitHub Copilot")]
[assembly: MelonGame("Lyrebird Studio", "Sixtar Gate STARTRAIL")]
[assembly: MelonColor(255, 192, 203, 255)] // Pink (R, G, B, A)

namespace InventoryPopup
{
    public class SceneDetector : MelonMod
    {
        private HarmonyLib.Harmony harmony;

        // 디버그 모드 설정
        public static bool DebugMode = false;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Judge Patcher 초기화");

            // Harmony 패치 적용
            harmony = new HarmonyLib.Harmony("JudgePatcher");
            ScorePatchManager.ApplyJudgePatches(harmony);
            MelonLogger.Msg("판정 패치 적용 완료");
        }

        public override void OnApplicationQuit()
        {
            try
            {
                harmony?.UnpatchSelf();
            }
            catch { }
        }
    }
}
