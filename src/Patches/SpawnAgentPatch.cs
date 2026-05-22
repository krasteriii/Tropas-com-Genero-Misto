using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TropasComGeneroMisto.Logic;
using TropasComGeneroMisto.Settings;

namespace TropasComGeneroMisto.Patches
{
    [HarmonyPatch(typeof(Mission), "SpawnAgent")]
    public static class SpawnAgentPatch
    {
        private static void Prefix(ref AgentBuildData agentBuildData, bool spawnFromAgentVisuals)
        {
            try
            {
                if (agentBuildData == null) return;
                if (!ModSettings.Instance.Enabled) return;

                var bcChar = agentBuildData.AgentCharacter;
                if (bcChar == null) return;
                if (bcChar.IsFemale) return;

                var character = bcChar as CharacterObject;
                if (character == null) return;

                if (!GenderDecider.ShouldBeFemale(character)) return;

                agentBuildData.IsFemale(true);

                var femaleProps = TryBuildFemaleBodyProperties(character);
                if (femaleProps.HasValue)
                {
                    agentBuildData.BodyProperties(femaleProps.Value);
                }

                if (ModSettings.Instance.VerboseLogging)
                {
                    InformationManager.DisplayMessage(new InformationMessage(
                        $"[Tropas Gênero Misto] Spawnado feminino: {character.StringId}",
                        Color.FromUint(0xFFE94B6Au)));
                }
            }
            catch (Exception ex)
            {
                if (ModSettings.Instance.VerboseLogging)
                {
                    InformationManager.DisplayMessage(new InformationMessage(
                        $"[Tropas Gênero Misto] SpawnAgent Prefix erro: {ex.Message}",
                        Colors.Red));
                }
            }
        }

        private static BodyProperties? TryBuildFemaleBodyProperties(CharacterObject character)
        {
            int seed = unchecked((character.StringId?.GetHashCode() ?? 0) * 397
                                 ^ ModSettings.Instance.RandomSeed
                                 ^ MBRandom.RandomInt());
            return BodyPropertiesHelper.GetFemaleBodyProperties(character, seed);
        }
    }
}
