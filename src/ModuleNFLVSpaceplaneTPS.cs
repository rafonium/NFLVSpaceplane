using System;
using UnityEngine;

namespace NFLVSpaceplane
{
    /// <summary>
    /// Thermal Protection System (TPS) physics module calibrated to Mk3ShuttleTPS Space Shuttle
    /// HRSI / RCC standards for NFLV 5m and 7.5m flat-bottom arch spaceplane parts.
    /// Driven by ModuleB9PartSwitch (moduleID = thermalProtection) via MODULE { DATA { ... } }.
    /// </summary>
    public class ModuleNFLVSpaceplaneTPS : PartModule
    {
        [KSPField(isPersistant = true)]
        public bool tpsActive = true;

        [KSPField]
        public string tpsClass = "HRSI";

        [KSPField]
        public double tpsEmissiveConstant = 0.92;

        [KSPField]
        public double tpsSkinInternalConductionMult = 0.20;

        [KSPField]
        public double tpsSkinThermalMassModifier = 1.50;

        [KSPField]
        public double standardEmissiveConstant = 0.60;

        [KSPField]
        public double standardSkinInternalConductionMult = 0.50;

        [KSPField]
        public double standardSkinThermalMassModifier = 1.00;

        [KSPField]
        public float tpsShieldedArea = 0f;

        public override void OnAwake()
        {
            base.OnAwake();
            ApplyThermalProperties();
        }

        public override void OnLoad(ConfigNode node)
        {
            base.OnLoad(node);
            ApplyThermalProperties();
        }

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            ApplyThermalProperties();
        }

        public override void OnStartFinished(StartState state)
        {
            base.OnStartFinished(state);
            ApplyThermalProperties();
        }

        /// <summary>
        /// Automatically called by B9PartSwitch when the thermalProtection subtype changes.
        /// </summary>
        [KSPEvent(guiActive = false, guiActiveEditor = false, active = true)]
        public void ModuleDataChanged(BaseEventDetails details)
        {
            ApplyThermalProperties();
        }

        private void ApplyThermalProperties()
        {
            if (part == null)
            {
                return;
            }

            if (tpsActive)
            {
                part.emissiveConstant = tpsEmissiveConstant;
                part.skinInternalConductionMult = tpsSkinInternalConductionMult;
                part.skinThermalMassModifier = tpsSkinThermalMassModifier;
            }
            else
            {
                part.emissiveConstant = standardEmissiveConstant;
                part.skinInternalConductionMult = standardSkinInternalConductionMult;
                part.skinThermalMassModifier = standardSkinThermalMassModifier;
            }
        }

        public override string GetInfo()
        {
            string classLabel = string.Equals(tpsClass, "HRSI_RCC", StringComparison.OrdinalIgnoreCase)
                ? "Shuttle TPS (HRSI + RCC)"
                : "Shuttle TPS (HRSI)";

            string areaLine = tpsShieldedArea > 0.05f
                ? "\nShielded Area: " + tpsShieldedArea.ToString("F1") + " m\u00B2"
                : string.Empty;

            return "<b>" + classLabel + "</b>"
                + areaLine
                + "\nRadiative Emissivity: " + tpsEmissiveConstant.ToString("F2")
                + "\nSkin Conduction: " + tpsSkinInternalConductionMult.ToString("F2") + "x"
                + "\nSkin Thermal Mass: " + tpsSkinThermalMassModifier.ToString("F2") + "x";
        }
    }
}
