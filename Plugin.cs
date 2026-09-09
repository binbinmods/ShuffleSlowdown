// These are your imports, mostly you'll be needing these 5 for every plugin. Some will need more.

using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
using BepInEx.Bootstrap;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Collections;
// using static ShuffleSlowdown.EssentialsCompatibility;


// The Plugin csharp file is used to specify some general info about your plugin. and set up things for 


// Make sure all your files have the same namespace and this namespace matches the RootNamespace in the .csproj file
// All files that are in the same namespace are compiled together and can "see" each other more easily.

namespace ShuffleSlowdown
{
    // These are used to create the actual plugin. If you don't need Obeliskial Essentials for your mod, 
    // delete the BepInDependency and the associated code "RegisterMod()" below.

    // If you have other dependencies, such as obeliskial content, make sure to include them here.
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    [BepInDependency("com.stiffmeds.obeliskialessentials", BepInDependency.DependencyFlags.SoftDependency)] // this is the name of the .dll in the !libs folder.
    [BepInProcess("AcrossTheObelisk.exe")] //Don't change this

    // If PluginInfo isn't working, you are either:
    // 1. Using BepInEx v6
    // 2. Have an issue with your csproj file (not loading the analyzer or BepInEx appropriately)
    // 3. You have an issue with your solution file (not referencing the correct csproj file)


    public class Plugin : BaseUnityPlugin
    {

        // If desired, you can create configs for users by creating a ConfigEntry object here, 
        // Configs allows users to specify certain things about the mod. 
        // The most common would be a flag to enable/disable portions of the mod or the entire mod.
        // You can use: config = Config.Bind() to set the title, default value, and description of the config.
        // It automatically creates the appropriate configs.


        public static ConfigEntry<bool> EnableMod { get; set; }
        public static ConfigEntry<bool> EnableDebugging { get; set; }
        public static ConfigEntry<int> ModSpeed { get; set; }
        public static ConfigEntry<int> ModIterations { get; set; }
        public static ConfigEntry<bool> DisableShuffle { get; set; }
        // public static ConfigEntry<bool> DisablePairsShuffle { get; set; }
        // public static ConfigEntry<bool> EnablePerkChangeWhenever { get; set; }

        public static string PluginName;
        public static string PluginVersion;
        public static string PluginGUID;

        internal static int ModDate = int.Parse(DateTime.Today.ToString("yyyyMMdd"));
        private readonly Harmony harmony = new(PluginInfo.PLUGIN_GUID);
        internal static ManualLogSource Log;


        public static string debugBase = $"{PluginInfo.PLUGIN_GUID} ";

        private void Awake()
        {

            // The Logger will allow you to print things to the LogOutput (found in the BepInEx directory)
            Log = Logger;

            // Sets the title, default values, and descriptions
            string modName = "ShuffleSlowdown";
            EnableMod = Config.Bind(new ConfigDefinition(modName, "EnableMod"), true, new ConfigDescription("Enables the mod. If false, the mod will not work then next time you load the game."));
            EnableDebugging = Config.Bind(new ConfigDefinition(modName, "EnableDebugging"), false, new ConfigDescription("Enables the debugging"));
            ModSpeed = Config.Bind(new ConfigDefinition(modName, "ModSpeed"), 10, new ConfigDescription("Speed of the cardpack Shuffler. 10 is the default, 1 is the slowest. 100 is the fastest."));
            ModIterations = Config.Bind(new ConfigDefinition(modName, "ModIterations"), 10, new ConfigDescription("Iterations of the cardpack Shuffler. 10 is the default, 1 is the fewest`. 100 is the most."));
            DisableShuffle = Config.Bind(new ConfigDefinition(modName, "DisableShuffle"), false, new ConfigDescription("Disables the shuffling of the cardpack. Makes it so you should always win."));
            // DisablePairsShuffle = Config.Bind(new ConfigDefinition(modName, "DisablePairsShuffle"), false, new ConfigDescription("Disables the shuffling of the card pairs during the matching minigame. Makes it so you should always win."));

            ModSpeed.Value = Mathf.Clamp(ModSpeed.Value, 1, 100);
            ModIterations.Value = Mathf.Clamp(ModIterations.Value, 1, 100);

            ModSpeed.SettingChanged += (s, e) =>
            {
                ModSpeed.Value = Mathf.Clamp(ModSpeed.Value, 1, 100);
            };
            ModIterations.SettingChanged += (s, e) =>
            {
                ModIterations.Value = Mathf.Clamp(ModIterations.Value, 1, 100);
            };
            // apply patches, this functionally runs all the code for Harmony, running your mod
            PluginName = PluginInfo.PLUGIN_NAME;
            PluginVersion = PluginInfo.PLUGIN_VERSION;
            PluginGUID = PluginInfo.PLUGIN_GUID;
            if (EnableMod.Value)
            {
                if (EssentialsCompatibility.Enabled)
                    EssentialsCompatibility.EssentialsRegister();
                else
                    LogInfo($"{PluginGUID} {PluginVersion} has loaded!");
                harmony.PatchAll();
            }
        }


        // These are some functions to make debugging a tiny bit easier.
        internal static void LogDebug(string msg, [CallerMemberName] string caller = "")
        {
            if (EnableDebugging.Value)
            {
                Log.LogDebug($"{debugBase}- {caller} - {msg}");
            }
        }
        internal static void LogInfo(string msg)
        {
            Log.LogInfo(debugBase + msg);
        }
        internal static void LogError(string msg, [CallerMemberName] string caller = "")
        {
            Log.LogError($"{debugBase}- {caller} - {msg}");
        }

        public static IEnumerator RunAfter(IEnumerator original, Action action)
        {
            while (original.MoveNext())
                yield return original.Current;
            action();
        }


    }
}