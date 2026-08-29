using BepInEx;
using HarmonyLib;

namespace UniversalSensitivity
{
    [BepInPlugin("com.sipto.universalsensitivity", "Universal Sensitivity", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            new Harmony("com.sipto.universalsensitivity").PatchAll();
            Logger.LogInfo("Universal Sensitivity loaded");
        }
    }
}
