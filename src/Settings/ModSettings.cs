using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TaleWorlds.Library;

namespace TropasComGeneroMisto.Settings
{
    public class ModSettings
    {
        private static ModSettings _instance;
        public static ModSettings Instance => _instance ?? (_instance = Load());

        public bool Enabled { get; set; } = true;

        public float FemaleRatio { get; set; } = 0.3f;

        public bool ApplyToAllCultures { get; set; } = true;

        public List<string> EnabledCultures { get; set; } = new List<string>
        {
            "empire", "sturgia", "aserai", "vlandia", "battania", "khuzait"
        };

        public bool IncludeInfantry { get; set; } = true;
        public bool IncludeArchers { get; set; } = true;
        public bool IncludeCavalry { get; set; } = true;
        public bool IncludeHorseArchers { get; set; } = true;

        public bool IncludeNobleTroops { get; set; } = true;
        public bool IncludeRegularTroops { get; set; } = true;
        public bool IncludeMilitia { get; set; } = true;
        public bool IncludeMercenaries { get; set; } = true;
        public bool IncludeBandits { get; set; } = false;

        public bool ExcludeTier1 { get; set; } = false;
        public int MaxTroopTier { get; set; } = 6;
        public int MinTroopTier { get; set; } = 1;

        public List<string> ExcludedTroopIds { get; set; } = new List<string>();

        public List<string> IncludedTroopIds { get; set; } = new List<string>();

        public bool VerboseLogging { get; set; } = false;

        public int RandomSeed { get; set; } = 42;

        private static string ConfigPath
        {
            get
            {
                string moduleFolder = Path.Combine(
                    BasePath.Name,
                    "Modules",
                    "Tropas-com-Genero-Misto",
                    "ModuleData"
                );
                if (!Directory.Exists(moduleFolder))
                {
                    Directory.CreateDirectory(moduleFolder);
                }
                return Path.Combine(moduleFolder, "settings.json");
            }
        }

        public static ModSettings Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath, Encoding.UTF8);
                    var loaded = JsonParser.Parse(json);
                    return loaded ?? new ModSettings();
                }
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    $"[Tropas Gênero Misto] Erro ao carregar configurações: {ex.Message}",
                    Colors.Red));
            }

            var fresh = new ModSettings();
            fresh.Save();
            return fresh;
        }

        public void Save()
        {
            try
            {
                string json = JsonParser.Serialize(this);
                File.WriteAllText(ConfigPath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    $"[Tropas Gênero Misto] Erro ao salvar configurações: {ex.Message}",
                    Colors.Red));
            }
        }

        public bool IsCultureEnabled(string cultureStringId)
        {
            if (ApplyToAllCultures) return true;
            if (string.IsNullOrEmpty(cultureStringId)) return false;
            return EnabledCultures.Contains(cultureStringId);
        }

        public void Reload()
        {
            _instance = Load();
            TropasComGeneroMisto.Logic.TroopFilter.ClearCache();
            TropasComGeneroMisto.Logic.GenderDecider.ResetCounters();
        }
    }
}
