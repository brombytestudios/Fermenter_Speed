// Fermenter Speed: Gaerfaesser (Fermenter) arbeiten schneller, Standard x5.
// Valheim 1.0.32: Fertig ist ein Fass, wenn Fermenter.GetStatus() die verstrichene Zeit (GetFermentationTime, aus dem
// ZDO) mit m_fermentationDuration vergleicht; andere Stellen lesen die Dauer nicht. Ein Postfix auf Fermenter.Awake
// teilt die Dauer jedes Fasses durch den Faktor (Prioritaet Last, damit andere Awake-Postfixe vorher laufen).
// Path of Valheiman teilt waehrend GetStatus zusaetzlich durch (1 + Baum-Bonus) und stellt danach den Wert des Fasses
// wieder her (Crafting.Fermenter_Status); beides wirkt also zusammen.
// Gehoert zu allen Spielern und auf den Server: GetStatus pruefen der Spieler beim Zapfen und der Besitzer des Fasses.
// Gebaut mit csc (.NET Framework 4, C# 5): Tools\FermenterSpeed\Build-FermenterSpeed.ps1
using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace Senfdeckel.FermenterSpeed
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class FermenterSpeedPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "senfdeckel.fermenterspeed";
        public const string PluginName = "Fermenter Speed";
        public const string PluginVersion = "1.0.0";

        static ManualLogSource log;
        static ConfigEntry<float> cfgFactor;
        static bool loggedOnce;
        static bool warnedError;

        void Awake()
        {
            log = Logger;
            cfgFactor = Config.Bind("Fermenter", "Speed factor", 5f,
                new ConfigDescription("So viel schneller gaert ein Fass. 1 = normal, 5 = fuenfmal so schnell. Gilt fuer neu geladene Faesser.",
                    new AcceptableValueRange<float>(1f, 100f)));

            var target = AccessTools.Method(typeof(Fermenter), "Awake");
            if (target == null)
            {
                Logger.LogWarning("Fermenter.Awake nicht gefunden (anderes Valheim-Update?). Faesser bleiben normal.");
                return;
            }
            var postfix = new HarmonyMethod(typeof(FermenterSpeedPlugin), "AwakePostfix");
            postfix.priority = Priority.Last;
            new Harmony(PluginGuid).Patch(target, null, postfix);
            Logger.LogInfo("Aktiv: Gaerfaesser " + cfgFactor.Value + "x so schnell");
        }

        static void AwakePostfix(Fermenter __instance)
        {
            try
            {
                if (__instance == null) return;
                float factor = Math.Max(1f, cfgFactor.Value);
                if (factor <= 1f) return;
                float before = __instance.m_fermentationDuration;
                __instance.m_fermentationDuration = before / factor;
                if (!loggedOnce)
                {
                    loggedOnce = true;
                    log.LogInfo("Gaerdauer " + before + " s -> " + __instance.m_fermentationDuration + " s (vor dem PoV-Bonus)");
                }
            }
            catch (Exception e)
            {
                if (!warnedError)
                {
                    warnedError = true;
                    log.LogWarning("Fehler beim Beschleunigen eines Fasses: " + e.GetType().Name + ": " + e.Message);
                }
            }
        }
    }
}
