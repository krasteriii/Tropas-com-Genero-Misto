using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TropasComGeneroMisto.Settings;

namespace TropasComGeneroMisto.Logic
{
    public static class GenderDecider
    {
        private static readonly Dictionary<string, int> _spawnCounters = new Dictionary<string, int>();
        private static readonly object _lock = new object();

        public static void ResetCounters()
        {
            lock (_lock)
            {
                _spawnCounters.Clear();
            }
        }

        public static bool ShouldBeFemale(CharacterObject character)
        {
            if (character == null) return false;
            if (!TroopFilter.IsEligible(character)) return false;

            var settings = ModSettings.Instance;
            float ratio = Math.Max(0f, Math.Min(1f, settings.FemaleRatio));
            if (ratio <= 0f) return false;
            if (ratio >= 1f) return true;

            int index;
            string key = character.StringId ?? "unknown";
            lock (_lock)
            {
                if (!_spawnCounters.TryGetValue(key, out index)) index = 0;
                _spawnCounters[key] = index + 1;
            }

            int seed = settings.RandomSeed
                       ^ unchecked(key.GetHashCode() * 397)
                       ^ index;
            var rng = new Random(seed);
            double roll = rng.NextDouble();
            return roll < ratio;
        }
    }
}
