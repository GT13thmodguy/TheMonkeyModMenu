using BepInEx;
using The_Monkey_Mod_Menu;
using The_Monkey_Mod_Menu.Mods;
using UnityEngine;
using UnityEngine.Rendering;
using Utilla;
using Utilla.Attributes;


namespace The_Monkey_Mod_Menu
{
    [BepInPlugin("com.GT13.gtag.monkemodmenu", "The Monkey Mod Menu", "1.0.0")]
    [BepInDependency("org.legoandmars.gorillatag.utilla", "1.5.0")]
    [ModdedGamemode]
    public class Plugin : BaseUnityPlugin
    {
        internal static bool InModdedRoom { get; private set; }

        private void Awake()
        {
            Logger.LogInfo("[ModdedOnlyMenu] Loaded");

            var go = new GameObject("ModdedOnlyMenu_Manager");
            DontDestroyOnLoad(go);

            go.AddComponent<Menu>();
            go.AddComponent<Movement>();
            go.AddComponent<Visual>();
        }

        [ModdedGamemodeJoin]
        private void OnJoin(string gamemode)
        {
            InModdedRoom = true;
            Logger.LogInfo($"[ModdedOnlyMenu] Joined modded room: {gamemode}");
        }

        [ModdedGamemodeLeave]
        private void OnLeave(string gamemode)
        {
            InModdedRoom = false;
            Logger.LogInfo("[ModdedOnlyMenu] Left modded room");
        }
        
    }
}