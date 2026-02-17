using HarmonyLib;
using System.IO;

namespace Tweaks
{
	[HarmonyPatch(typeof(Terraria.Main), "UpdateAudio_DecideOnTOWMusic")]
    public class Patch
    {
        public static void Execute()
        {
            var harmony = new Harmony("com.pezeee.no_otherworld_music");
			
			harmony.PatchAll();
        }
		
		public static bool Prefix(Terraria.Main __instance)
		{
            AccessTools.Method(typeof(Terraria.Main), "UpdateAudio_DecideOnNewMusic").Invoke(__instance, null);
			return false;
		}
    }
}