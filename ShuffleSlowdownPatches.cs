using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
// using static Obeliskial_Essentials.Essentials;
using System;
using static ShuffleSlowdown.Plugin;
using static ShuffleSlowdown.CustomFunctions;
using static ShuffleSlowdown.ShuffleSlowdownFunctions;
using System.Collections.Generic;
using static Functions;
using UnityEngine;
// using Photon.Pun;
using TMPro;
using System.Linq;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
// using Unity.TextMeshPro;

// Make sure your namespace is the same everywhere
namespace ShuffleSlowdown
{

    [HarmonyPatch] // DO NOT REMOVE/CHANGE - This tells your plugin that this is part of the mod

    public class ShuffleSlowdownPatches
    {
        public static bool devMode = false; //DevMode.Value;
        public static bool bSelectingPerk = false;
        public static bool IsHost()
        {
            return GameManager.Instance.IsMultiplayer() && NetworkManager.Instance.IsMaster();
        }




        [HarmonyPrefix]
        [HarmonyPatch(typeof(CardPlayerManager), "MoveCo")]
        public static void MoveCo(ref CardPlayerManager __instance)
        {
            CardPlayerPackData _pack = Traverse.Create(__instance).Field("_pack").GetValue<CardPlayerPackData>();
            _pack.ModSpeed = ModSpeed.Value;
            _pack.ModIterations = ModIterations.Value;
            Traverse.Create(__instance).Field("_pack").SetValue(_pack);
        }



    }
}