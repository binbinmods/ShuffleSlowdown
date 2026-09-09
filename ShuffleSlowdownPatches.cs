using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
// using static Obeliskial_Essentials.Essentials;
using System;
using static ShuffleSlowdown.Plugin;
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
using System.Collections;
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
            if (!EnableMod.Value)
            {
                return;
            }
            CardPlayerPackData _pack = Traverse.Create(__instance).Field("_pack").GetValue<CardPlayerPackData>();
            _pack.ModSpeed = ModSpeed.Value - 10;
            _pack.ModIterations = ModIterations.Value - 10;
            if (DisableShuffle.Value)
            {
                _pack.ModIterations = -100;
            }
            Traverse.Create(__instance).Field("_pack").SetValue(_pack);
        }

        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(CardPlayerPairsManager), "Move")]
        // public static bool MovePairs(CardPlayerPairsManager __instance, List<string> ___cardList, List<bool> ___moving)
        // {
        //     if (DisablePairsShuffle.Value)
        //     {
        //         EnableCards();
        //         return false;
        //     }
        //     return true;
        // }
        //     int objectToMove = 0;
        //     int lastObject = 0;
        //     int iterations = ModIterations.Value * 2;
        //     int speed = ModSpeed.Value;
        //     int speedIncrement = 5;
        //     int maxSpeed = 60;
        //     bool[] objMoved = new bool[___cardList.Count];

        //     for (int j = 0; j < objMoved.Length; j++)
        //     {
        //         objMoved[j] = false;
        //     }
        //     for (int i = 0; i < iterations; i++)
        //     {
        //         if (speed < maxSpeed)
        //         {
        //             speed += speedIncrement;
        //         }
        //         bool flag = false;
        //         while (!flag)
        //         {
        //             objectToMove = UnityEngine.Random.Range(0, objMoved.Length);
        //             if (objectToMove != lastObject)
        //             {
        //                 flag = true;
        //             }
        //         }
        //         int destineToMove;
        //         for (destineToMove = objectToMove; destineToMove == objectToMove; destineToMove = UnityEngine.Random.Range(0, objMoved.Length))
        //         {
        //         }
        //         // MonoBehaviour.StartCoroutine(MoveIndividualCo(objectToMove, destineToMove, speed));
        //         // yield return Globals.Instance.WaitForSeconds(0.01f);
        //         // MonoBehaviour.StartCoroutine(MoveIndividualCo(destineToMove, objectToMove, speed));
        //         lastObject = destineToMove;
        //         // while (___moving[destineToMove])
        //         // {
        //         //     yield return null;
        //         // }
        //         objMoved[objectToMove] = true;
        //         // yield return Globals.Instance.WaitForSeconds(0.05f - 0.04f * ((float)i / (float)iterations));
        //     }
        //     EnableCards();
        //     return false;
        // }

        // // [HarmonyReversePatch]
        // // [HarmonyPatch(typeof(CardPlayerPairsManager), "MoveIndividualCo")]
        // public static IEnumerator MoveIndividualCo(int sourceIndex, int targetIndex, float speed = 24f)
        // {
        //     return (IEnumerator)Traverse.Create(typeof(CardPlayerPairsManager)).Method("MoveIndividualCo").GetValue(sourceIndex, targetIndex, speed);
        // }

        // [HarmonyReversePatch]
        // [HarmonyPatch(typeof(CardPlayerPairsManager), "EnableCards")]
        // public static void EnableCards()
        // {

        // }
    }
}