using System;
using UnityEngine;

namespace NFLVSpaceplane
{
    /// <summary>
    /// Unified IScalarModule animated door and rear cargo ramp controller for NFLVSpaceplane bays.
    /// Integrates directly with stock ModuleCargoBay (DeployModuleIndex = 0, closedPosition = 0)
    /// and optionally interlocks cargo-door mounted ModuleActiveRadiator panels when closed.
    ///
    /// Modes:
    ///   - "clamshell": rotates DoorPivotL (+angle) and DoorPivotR (-angle) around local +Y (Unity LH)
    ///     so arched dorsal doors swing cleanly outward-port (-X) and outward-starboard (+X).
    ///   - "ramp": rotates RampPivot (rampOpenAngleDeg, default -38 deg around +X Unity LH -> lowers
    ///     aft ramp downward toward +Z runway) and TopDoorPivot (topDoorOpenAngleDeg, default +65 deg
    ///     around +X Unity LH -> swings upper rear door upward toward -Z sky).
    /// </summary>
    public class ModuleNFLVSpaceplaneDoors : PartModule, IScalarModule
    {
        [KSPField]
        public string doorMode = "clamshell";

        [KSPField]
        public string doorLeftTransformName = "DoorPivotL";

        [KSPField]
        public string doorRightTransformName = "DoorPivotR";

        [KSPField]
        public string rampTransformName = "RampPivot";

        [KSPField]
        public string topDoorTransformName = "TopDoorPivot";

        [KSPField]
        public float openAngleDeg = 130f;

        [KSPField]
        public float rampOpenAngleDeg = -38f;

        [KSPField]
        public float topDoorOpenAngleDeg = 65f;

        [KSPField]
        public float openDurationSeconds = 4.0f;

        [KSPField]
        public bool interlockRadiator = false;

        [KSPField]
        public string scalarModuleID = "nflvspDoors";

        [KSPField]
        public string openEventLabel = "Open Bay Doors";

        [KSPField]
        public string closeEventLabel = "Close Bay Doors";

        [KSPField(isPersistant = true)]
        public bool doorsOpen = false;

        [KSPField(isPersistant = true)]
        public float openFraction = 0f;

        [KSPField(isPersistant = true, guiActive = true, guiActiveEditor = true, guiName = "Deploy Limit",
            guiFormat = "F0", guiUnits = "%", groupName = "NFLVSpaceplaneBay", groupDisplayName = "Bay Doors")]
        [UI_FloatRange(minValue = 25f, maxValue = 100f, stepIncrement = 5f, scene = UI_Scene.All)]
        public float openLimitPct = 100f;

        private Transform _doorL;
        private Transform _doorR;
        private Transform _ramp;
        private Transform _topDoor;

        private Quaternion _baseRotL = Quaternion.identity;
        private Quaternion _baseRotR = Quaternion.identity;
        private Quaternion _baseRotRamp = Quaternion.identity;
        private Quaternion _baseRotTopDoor = Quaternion.identity;

        private bool _wasMoving;
        private bool _isRampMode;
        private ModuleActiveRadiator _radiator;

        private readonly EventData<float, float> _onMoving = new EventData<float, float>("NFLVSpaceplaneDoorsMoving");
        private readonly EventData<float> _onStop = new EventData<float>("NFLVSpaceplaneDoorsStop");

        public string ScalarModuleID => scalarModuleID;
        public float GetScalar => openFraction;
        public bool CanMove => true;
        public EventData<float, float> OnMoving => _onMoving;
        public EventData<float> OnStop => _onStop;

        public void SetScalar(float t)
        {
            openFraction = Mathf.Clamp01(t);
            doorsOpen = openFraction > 0.5f;
            ApplyTransforms();
            UpdateLabels();
            _onStop.Fire(openFraction);
        }

        public void SetUIRead(bool state)
        {
        }

        public void SetUIWrite(bool state)
        {
            BaseEvent ev = Events["ToggleDoorsEvent"];
            if (ev != null)
            {
                ev.active = state;
            }
        }

        public bool IsMoving()
        {
            float target = doorsOpen ? (openLimitPct * 0.01f) : 0f;
            return !Mathf.Approximately(openFraction, target);
        }

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            _isRampMode = string.Equals(doorMode, "ramp", StringComparison.OrdinalIgnoreCase);

            if (_isRampMode)
            {
                _ramp = part.FindModelTransform(rampTransformName);
                _topDoor = part.FindModelTransform(topDoorTransformName);
                if (_ramp != null) _baseRotRamp = _ramp.localRotation;
                if (_topDoor != null) _baseRotTopDoor = _topDoor.localRotation;
            }
            else
            {
                _doorL = part.FindModelTransform(doorLeftTransformName);
                _doorR = part.FindModelTransform(doorRightTransformName);
                if (_doorL != null) _baseRotL = _doorL.localRotation;
                if (_doorR != null) _baseRotR = _doorR.localRotation;
            }

            if (interlockRadiator)
            {
                _radiator = part.FindModuleImplementing<ModuleActiveRadiator>();
            }

            openFraction = doorsOpen ? (openLimitPct * 0.01f) : 0f;
            ApplyTransforms();
            UpdateLabels();
        }

        [KSPEvent(guiActive = true, guiActiveEditor = true, guiName = "Open Bay Doors",
            groupName = "NFLVSpaceplaneBay", groupDisplayName = "Bay Doors")]
        public void ToggleDoorsEvent()
        {
            float prev = openFraction;
            doorsOpen = !doorsOpen;
            float target = doorsOpen ? (openLimitPct * 0.01f) : 0f;
            _onMoving.Fire(prev, target);
            _wasMoving = true;
            UpdateLabels();
        }

        [KSPAction("Toggle Bay Doors / Ramp")]
        public void ToggleDoorsAction(KSPActionParam param)
        {
            ToggleDoorsEvent();
        }

        [KSPAction("Open Bay Doors / Ramp")]
        public void OpenDoorsAction(KSPActionParam param)
        {
            if (!doorsOpen)
            {
                ToggleDoorsEvent();
            }
        }

        [KSPAction("Close Bay Doors / Ramp")]
        public void CloseDoorsAction(KSPActionParam param)
        {
            if (doorsOpen)
            {
                ToggleDoorsEvent();
            }
        }

        public void Update()
        {
            float target = doorsOpen ? (openLimitPct * 0.01f) : 0f;
            float speed = 1f / Mathf.Max(0.5f, openDurationSeconds);

            if (!Mathf.Approximately(openFraction, target))
            {
                openFraction = Mathf.MoveTowards(openFraction, target, speed * Time.deltaTime);
                ApplyTransforms();
                _wasMoving = true;
            }
            else if (_wasMoving)
            {
                _wasMoving = false;
                _onStop.Fire(openFraction);
            }

            if (interlockRadiator && HighLogic.LoadedSceneIsFlight && _radiator != null)
            {
                if (openFraction < 0.70f && _radiator.IsCooling)
                {
                    _radiator.Shutdown();
                }
            }
        }

        private void ApplyTransforms()
        {
            float smooth = Mathf.SmoothStep(0f, 1f, openFraction);
            if (_isRampMode)
            {
                if (_ramp != null)
                {
                    _ramp.localRotation = _baseRotRamp * Quaternion.AngleAxis(rampOpenAngleDeg * smooth, Vector3.right);
                }
                if (_topDoor != null)
                {
                    _topDoor.localRotation = _baseRotTopDoor * Quaternion.AngleAxis(topDoorOpenAngleDeg * smooth, Vector3.right);
                }
            }
            else
            {
                float angle = openAngleDeg * smooth;
                // Unity LH around +Y: +angle swings DoorPivotL (-X edge) outward port; -angle swings DoorPivotR (+X edge) outward starboard.
                if (_doorL != null)
                {
                    _doorL.localRotation = _baseRotL * Quaternion.AngleAxis(angle, Vector3.up);
                }
                if (_doorR != null)
                {
                    _doorR.localRotation = _baseRotR * Quaternion.AngleAxis(-angle, Vector3.up);
                }
            }
        }

        private void UpdateLabels()
        {
            BaseEvent ev = Events["ToggleDoorsEvent"];
            if (ev != null)
            {
                ev.guiName = doorsOpen ? closeEventLabel : openEventLabel;
            }
        }
    }
}
