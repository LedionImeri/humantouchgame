using System;
using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>All story flag names in one place, so typos become compile errors.</summary>
    public static class Flags
    {
        public const string IntroDone = "intro_done";
        public const string ZaxAwake = "zax_awake";
        public const string Talk1 = "talk1";
        public const string RouteZax = "route_zax";       // medical bay protected, Storage B powered
        public const string MedbayCut = "medbay_cut";     // Dr. F's route: life support cut
        public const string HasTool = "has_tool";
        public const string VentOpen = "vent_open";
        public const string VentExit = "vent_exit";
        public const string EgressOpen = "egress_open";
        public const string SawGuard = "saw_guard";
        public const string Talk2 = "talk2";
        public const string HasHack = "has_hack";
        public const string SecHacked = "sec_hacked";
        public const string ProtocolOff = "protocol_off";
        public const string GuardSpared = "guard_spared";
        public const string GuardKilled = "guard_killed";
        public const string HasKeycard = "has_keycard";
        public const string ServerOpen = "server_open";
        public const string EnteredLab = "entered_lab";
        public const string EndingStarted = "ending_started";
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public List<string> flags = new List<string>();
        public string objective = "";
        public string checkpoint = "cp_medbay";
    }

    /// <summary>
    /// The whole game's progression lives in a set of string flags plus the current
    /// objective and checkpoint. Every system rebuilds its state from these, which keeps
    /// save/load and restarts consistent.
    /// </summary>
    public static class GameState
    {
        private static readonly HashSet<string> flags = new HashSet<string>();

        public static string Objective = "";
        public static string Checkpoint = "cp_medbay";

        public static event Action<string> FlagSet;

        public static bool Has(string flag) => !string.IsNullOrEmpty(flag) && flags.Contains(flag);

        public static void Set(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            if (flags.Add(flag)) FlagSet?.Invoke(flag);
        }

        public static void Clear(string flag) => flags.Remove(flag);

        /// <summary>The impostor wins if a human life was sacrificed.</summary>
        public static bool BadPath => Has(Flags.GuardKilled) || Has(Flags.MedbayCut);

        public static void Reset()
        {
            flags.Clear();
            Objective = "";
            Checkpoint = "cp_medbay";
        }

        public static SaveData ToSave()
        {
            var d = new SaveData { objective = Objective, checkpoint = Checkpoint };
            d.flags.AddRange(flags);
            return d;
        }

        public static void FromSave(SaveData d)
        {
            Reset();
            if (d == null) return;
            if (d.flags != null) foreach (var f in d.flags) flags.Add(f);
            Objective = d.objective ?? "";
            Checkpoint = string.IsNullOrEmpty(d.checkpoint) ? "cp_medbay" : d.checkpoint;
        }
    }

    /// <summary>Checkpoint saves stored as JSON in PlayerPrefs.</summary>
    public static class SaveSystem
    {
        private const string Key = "HT_SAVE_V1";

        public static bool HasSave => PlayerPrefs.HasKey(Key);

        public static void Save(string checkpoint)
        {
            if (!string.IsNullOrEmpty(checkpoint)) GameState.Checkpoint = checkpoint;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(GameState.ToSave()));
            PlayerPrefs.Save();
            HUD.Instance?.ShowSaving();
        }

        public static bool Load()
        {
            if (!HasSave) return false;
            try
            {
                var d = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
                if (d == null) return false;
                GameState.FromSave(d);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[HumanTouch] Save file unreadable, ignoring: " + e.Message);
                return false;
            }
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
