using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace UniversalSensitivity
{
    [BepInPlugin("com.sipto.universalsensitivity", "Universal Sensitivity", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            new StateSensitivityPatch().Enable();
            new SprintDrainPatch().Enable();
            new FreeLookPatch().Enable();
            new AirTurnPatch().Enable();
            Log.LogInfo("Universal Sensitivity loaded");
        }
    }
}
