using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TropasComGeneroMisto.Settings;

namespace TropasComGeneroMisto.Logic
{
    public static class TroopFilter
    {
        private static readonly Dictionary<string, bool> _cache = new Dictionary<string, bool>();

        public static void ClearCache()
        {
            _cache.Clear();
        }

        public static bool IsEligible(CharacterObject character)
        {
            if (character == null) return false;

            string id = character.StringId;
            if (_cache.TryGetValue(id, out bool cached)) return cached;

            bool result = EvaluateEligibility(character);
            _cache[id] = result;
            return result;
        }

        private static bool EvaluateEligibility(CharacterObject character)
        {
            var s = ModSettings.Instance;

            if (!s.Enabled) return false;

            if (character.IsHero) return false;
            if (character.IsPlayerCharacter) return false;
            if (character.IsFemale) return false;
            if (!character.IsBasicTroop && !character.IsSoldier) return false;

            string id = character.StringId;
            if (s.IncludedTroopIds != null && s.IncludedTroopIds.Count > 0)
            {
                return s.IncludedTroopIds.Contains(id);
            }

            if (s.ExcludedTroopIds != null && s.ExcludedTroopIds.Contains(id))
            {
                return false;
            }

            if (character.Tier < s.MinTroopTier) return false;
            if (character.Tier > s.MaxTroopTier) return false;
            if (s.ExcludeTier1 && character.Tier <= 1) return false;

            string cultureId = character.Culture?.StringId;
            if (!s.IsCultureEnabled(cultureId)) return false;

            if (!MatchesFormation(character, s)) return false;

            if (!MatchesTroopClass(character, s)) return false;

            return true;
        }

        private static bool MatchesFormation(CharacterObject character, ModSettings s)
        {
            var formation = character.DefaultFormationClass;
            switch (formation)
            {
                case FormationClass.Infantry:
                case FormationClass.HeavyInfantry:
                    return s.IncludeInfantry;
                case FormationClass.Ranged:
                    return s.IncludeArchers;
                case FormationClass.Cavalry:
                case FormationClass.LightCavalry:
                case FormationClass.HeavyCavalry:
                    return s.IncludeCavalry;
                case FormationClass.HorseArcher:
                    return s.IncludeHorseArchers;
                default:
                    return s.IncludeInfantry;
            }
        }

        private static bool MatchesTroopClass(CharacterObject character, ModSettings s)
        {
            string id = character.StringId?.ToLowerInvariant() ?? string.Empty;
            string occupation = character.Occupation.ToString().ToLowerInvariant();

            if (id.Contains("bandit") || id.Contains("looter") || id.Contains("brigand") ||
                occupation.Contains("bandit"))
            {
                return s.IncludeBandits;
            }

            if (id.Contains("militia") || id.Contains("volunteer") || id.Contains("recruit") ||
                id.Contains("levy") || id.Contains("peasant"))
            {
                return s.IncludeMilitia;
            }

            if (id.Contains("mercenary") || id.Contains("hired"))
            {
                return s.IncludeMercenaries;
            }

            if (IsNobleTroop(character))
            {
                return s.IncludeNobleTroops;
            }

            return s.IncludeRegularTroops;
        }

        private static bool IsNobleTroop(CharacterObject character)
        {
            string id = character.StringId?.ToLowerInvariant() ?? string.Empty;
            return id.Contains("noble") ||
                   id.Contains("vlandian_knight") ||
                   id.Contains("imperial_cataphract") ||
                   id.Contains("imperial_elite_cataphract") ||
                   id.Contains("aserai_mameluke") ||
                   id.Contains("sturgian_druzhinnik") ||
                   id.Contains("battanian_fian") ||
                   id.Contains("khuzait_khan");
        }
    }
}
