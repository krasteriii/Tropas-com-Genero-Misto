using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TropasComGeneroMisto.Logic;
using TropasComGeneroMisto.Settings;

namespace TropasComGeneroMisto
{
    public class SubModule : MBSubModuleBase
    {
        public const string ModuleId = "TropasComGeneroMisto";
        public const string DisplayName = "Tropas com Gênero Misto";
        public const string HarmonyId = "com.bannerlord.tropascomgeneromisto";

        private Harmony _harmony;
        private bool _patched;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                var _ = ModSettings.Instance;

                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll(typeof(SubModule).Assembly);
                _patched = true;
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    $"[{DisplayName}] Falha ao aplicar Harmony patches: {ex.Message}",
                    Colors.Red));
            }
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();
            try
            {
                if (_patched && _harmony != null)
                {
                    _harmony.UnpatchAll(HarmonyId);
                    _patched = false;
                }
            }
            catch { }
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            if (ModSettings.Instance.VerboseLogging)
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    $"[{DisplayName}] Carregado com sucesso. Proporção feminina: {ModSettings.Instance.FemaleRatio:P0}",
                    Color.FromUint(0xFFE94B6Au)));
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            GenderDecider.ResetCounters();
        }
    }
}
