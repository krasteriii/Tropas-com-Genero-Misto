using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace TropasComGeneroMisto.Logic
{
    internal static class BodyPropertiesHelper
    {
        public static BodyProperties? GetFemaleBodyProperties(CharacterObject character, int seed)
        {
            if (character == null) return null;

            try
            {
                BodyProperties minProps = character.GetBodyPropertiesMin(false);
                BodyProperties maxProps = character.GetBodyPropertiesMax(false);

                return BodyProperties.GetRandomBodyProperties(
                    character.Race,
                    true,
                    minProps,
                    maxProps,
                    0,
                    seed,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    1f);
            }
            catch
            {
                return null;
            }
        }
    }
}
