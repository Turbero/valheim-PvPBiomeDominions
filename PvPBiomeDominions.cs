using BepInEx;
using HarmonyLib;
using PvPBiomeDominions.FilesManagement;
using PvPBiomeDominions.WardPlaceManagement;
using UnityEngine;

namespace PvPBiomeDominions
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency("org.bepinex.plugins.groups", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("org.bepinex.plugins.guilds", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("Azumatt.WardIsLove", BepInDependency.DependencyFlags.SoftDependency)]
    public class PvPBiomeDominions : BaseUnityPlugin
    {
        public const string GUID = "Turbero.PvPBiomeDominions";
        public const string NAME = "PvP Biome Dominions";
        public const string VERSION = "1.8.6";

        private readonly Harmony harmony = new Harmony(GUID);

        void Awake()
        {
	        ModPaths.Initialize();
	        
            ConfigurationFile.LoadConfig(this);
            
            harmony.PatchAll();
        }
        
        private void Start()
        {
	        StartCoroutine(WaitForNetworking());
        }

        private System.Collections.IEnumerator WaitForNetworking()
        {
	        // Wait until full networking initialization
	        while (ZRoutedRpc.instance == null || ZNet.instance == null)
		        yield return new WaitForSeconds(1f);
            
	        // Commands registration
	        WardCommands.RegisterConsoleCommand();
            
	        Logger.LogInfo($"Console commands registered successfully. IsServer: {ZNet.instance.IsServer().ToString().ToUpperInvariant()}");
        }

        void onDestroy()
        {
            harmony.UnpatchSelf();
        }
    }

    [HarmonyPatch]
    public class NoWarnings
    {
	    [HarmonyPatch(typeof(Debug), nameof(Debug.LogWarning), typeof(object), typeof(Object))]
	    [HarmonyPrefix]
	    private static bool LogWarning(object message, Object context)
	    {
		    if (message.ToString().Contains("The LiberationSans SDF Font Asset was not found") || 
		        message.ToString().Contains("The character used for Ellipsis is not available in font asset"))
		    {
			    return false;
		    }

		    return true;
	    }
    }
}
