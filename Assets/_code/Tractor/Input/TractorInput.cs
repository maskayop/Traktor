using UnityEngine;

namespace Tractor
{
    public class TractorInput : MonoBehaviour
    {
        public bool useKeyboard = true;

        [Header("Руль")]
        [SerializeField] string steerInputName;
        CustomInput steer_Input;

        [Header("Педали")]
        [SerializeField] string throttleInputName;
        CustomInput throttle_Input;

        [SerializeField] string brakeInputName;
        CustomInput brake_Input;

        [SerializeField] string clutchInputName;
        CustomInput clutch_Input;

        [Header("Ручник")]
        [SerializeField] string handbrakeInputName;
        CustomInput handbrake_Input;

        [Header("Передачи")]
        [SerializeField] string gearNInputName;
        CustomInput gearN_Input;
        [SerializeField] string gear1InputName;
        CustomInput gear1_Input;

        [SerializeField] string gear2InputName;
        CustomInput gear2_Input;

        [SerializeField] string gear3InputName;
        CustomInput gear3_Input;

        [SerializeField] string gear4InputName;
        CustomInput gear4_Input;

        [Header("Уровни")]
        [SerializeField] string level1InputName;
        CustomInput level1_Input;

        [SerializeField] string level2InputName;
        CustomInput level2_Input;

        [Header("Диапазоны")]
        [SerializeField] string range12InputName;
        CustomInput range12_Input;

        [SerializeField] string range34InputName;
        CustomInput range34_Input;

        [SerializeField] string rangeRInputName;
        CustomInput rangeR_Input;

        [Header("Зажигание")]

        [SerializeField] string massOnInputName;
        CustomInput massOn_Input;

        [SerializeField] string massOffInputName;
        CustomInput massOff_Input;

        [SerializeField] string starterOnInputName;
        CustomInput starterOn_Input;

        [SerializeField] string starterOffInputName;
        CustomInput starterOff_Input;

        [SerializeField] string ignitionInputName;
        CustomInput ignition_Input;

        [Header("Лампочки и фары")]
        [SerializeField] string turnLeftInputName;
        CustomInput turnLeft_Input;

        [SerializeField] string turnRightInputName;
        CustomInput turnRight_Input;

        [SerializeField] string alarmInputName;
        CustomInput alarm_Input;

        [SerializeField] string parkingLightOnInputName;
        CustomInput parkingLightOn_Input;

        [SerializeField] string parkingLightOffInputName;
        CustomInput parkingLightOff_Input;

        [SerializeField] string headLightOnInputName;
        CustomInput headLightOn_Input;

        [SerializeField] string headLightOffInputName;
        CustomInput headLightOff_Input;

        [SerializeField] string highBeamLightConstantInputName;
        CustomInput highBeamLightConstant_Input;

        [SerializeField] string highBeamLightInputName;
        CustomInput highBeamLight_Input;

        [Header("Звуки")]
        [SerializeField] string hornSignalInputName;
        CustomInput hornSignal_Input;

        [Header("Прицеп")]
        [SerializeField] string detachTrailerInputName;
        CustomInput detachTrailer_Input;

        [Header("Камеры")]
        [SerializeField] string setCamera1InputName;
        CustomInput setCamera1_Input;

        [SerializeField] string setCamera2InputName;
        CustomInput setCamera2_Input;

        [SerializeField] string setCamera3InputName;
        CustomInput setCamera3_Input;

        [SerializeField] string setCamera4InputName;
        CustomInput setCamera4_Input;

        [Header("Гидравлика — Правый задний")]
        [SerializeField] string hydroRightBackFInputName;
        CustomInput hydroRightBackF_Input;
        [SerializeField] string hydroRightBackBInputName;
        CustomInput hydroRightBackB_Input;

        [Header("Гидравлика — Правый боковой")]
        [SerializeField] string hydroRightSideFInputName;
        CustomInput hydroRightSideF_Input;
        [SerializeField] string hydroRightSideBInputName;
        CustomInput hydroRightSideB_Input;

        [Header("Гидравлика — Левый")]
        [SerializeField] string hydroLeftFInputName;
        CustomInput hydroLeftF_Input;
        [SerializeField] string hydroLeftBInputName;
        CustomInput hydroLeftB_Input;

        // ---

        RCCP_CarController vehicle;
        public RCCP_CarController RCCP_Vehicle { get { return vehicle; } }

        RCCP_Input vehicleInput;

        InputController inputController;
        bool overrideInputs = false;

        TractorController tractorMain;
        TractorGearbox tractorGearbox;
        TractorEngine tractorEngine;
        TractorLights tractorLights;
        TractorAudio tractorAudio;
        TractorTrailer tractorTrailer;
        TractorCameraController tractorCameraController;

        GameController gameController;

        bool waitHandbrakeButtonRelease = false;
        bool waitAlarmButtonRelease = false;
        bool waitParkingLightsButtonRelease = false;
        bool waitHeadLightsButtonRelease = false;

        void Awake()
        {
#if UNITY_EDITOR
            useKeyboard = true;
#else
            useKeyboard = false;
#endif
        }

        void Start()
        {
            inputController = InputController.Instance;
            gameController = GameController.Instance;

            if (!inputController || !gameController)
                return;

            overrideInputs = inputController.overrideInputs;


            steer_Input = inputController?.GetInputByName(steerInputName);
            throttle_Input = inputController?.GetInputByName(throttleInputName);
            brake_Input = inputController?.GetInputByName(brakeInputName);
            clutch_Input = inputController?.GetInputByName(clutchInputName);
            handbrake_Input = inputController?.GetInputByName(handbrakeInputName);

            gearN_Input = inputController?.GetInputByName(gearNInputName);
            gear1_Input = inputController?.GetInputByName(gear1InputName);
            gear2_Input = inputController?.GetInputByName(gear2InputName);
            gear3_Input = inputController?.GetInputByName(gear3InputName);
            gear4_Input = inputController?.GetInputByName(gear4InputName);

            level1_Input = inputController?.GetInputByName(level1InputName);
            level2_Input = inputController?.GetInputByName(level2InputName);

            range12_Input = inputController?.GetInputByName(range12InputName);
            range34_Input = inputController?.GetInputByName(range34InputName);
            rangeR_Input = inputController?.GetInputByName(rangeRInputName);

            massOn_Input = inputController?.GetInputByName(massOnInputName);
            massOff_Input = inputController?.GetInputByName(massOffInputName);
            starterOn_Input = inputController?.GetInputByName(starterOnInputName);
            starterOff_Input = inputController?.GetInputByName(starterOffInputName);
            ignition_Input = inputController?.GetInputByName(ignitionInputName);

            turnLeft_Input = inputController?.GetInputByName(turnLeftInputName);
            turnRight_Input = inputController?.GetInputByName(turnRightInputName);
            alarm_Input = inputController?.GetInputByName(alarmInputName);
            parkingLightOn_Input = inputController?.GetInputByName(parkingLightOnInputName);
            parkingLightOff_Input = inputController?.GetInputByName(parkingLightOffInputName);
            headLightOn_Input = inputController?.GetInputByName(headLightOnInputName);
            headLightOff_Input = inputController?.GetInputByName(headLightOffInputName);
            highBeamLightConstant_Input = inputController?.GetInputByName(highBeamLightConstantInputName);
            highBeamLight_Input = inputController?.GetInputByName(highBeamLightInputName);

            hornSignal_Input = inputController?.GetInputByName(hornSignalInputName);

            detachTrailer_Input = inputController?.GetInputByName(detachTrailerInputName);

            setCamera1_Input = inputController?.GetInputByName(setCamera1InputName);
            setCamera2_Input = inputController?.GetInputByName(setCamera2InputName);
            setCamera3_Input = inputController?.GetInputByName(setCamera3InputName);
            setCamera4_Input = inputController?.GetInputByName(setCamera4InputName);

            hydroRightBackF_Input = inputController?.GetInputByName(hydroRightBackFInputName);
            hydroRightBackB_Input = inputController?.GetInputByName(hydroRightBackBInputName);
            hydroRightSideF_Input = inputController?.GetInputByName(hydroRightSideFInputName);
            hydroRightSideB_Input = inputController?.GetInputByName(hydroRightSideBInputName);
            hydroLeftF_Input = inputController?.GetInputByName(hydroLeftFInputName);
            hydroLeftB_Input = inputController?.GetInputByName(hydroLeftBInputName);
        }

        public void Init(TractorController INtractorMain, TractorGearbox INtractorGearbox, TractorEngine INtractorEngine,
            TractorLights INtractorLights, TractorAudio INtractorAudio, TractorTrailer INtractorTrailer, TractorCameraController INtractorCameraController)
        {
            if (INtractorMain == null || INtractorGearbox == null || INtractorEngine == null || INtractorLights == null ||
                INtractorAudio == null || INtractorCameraController == null)
                return;

            tractorMain = INtractorMain;
            tractorGearbox = INtractorGearbox;
            tractorEngine = INtractorEngine;
            tractorLights = INtractorLights;
            tractorAudio = INtractorAudio;
            tractorTrailer = INtractorTrailer;
            tractorCameraController = INtractorCameraController;

            FindVehicle();
            UseOverrides();
        }

        void Update()
        {
            if (!inputController || !gameController)
                return;

            overrideInputs = inputController.overrideInputs;

            if (!vehicleInput || !overrideInputs)
                return;

            if (gameController.gameState == GameController.GameState.Game)
                SetInputs();
        }

        void OnDisable()
        {
            if (vehicleInput)
                vehicleInput.overridePlayerInputs = false;

            if (vehicle)
                RCCP.SetExternalControl(vehicle, false);
        }

        void FindVehicle()
        {
            vehicle = FindAnyObjectByType<RCCP_CarController>();
            vehicleInput = vehicle.Inputs;
        }

        public void UseOverrides()
        {
            RCCP.SetExternalControl(vehicle, overrideInputs);
            vehicleInput.overridePlayerInputs = overrideInputs;
        }

        void SetInputs()
        {
            //Руль
            SetSteer();

            //Педали
            SetThrottle();
            SetBrake();
            SetClutch();

            //Ручник
            SetHandbrake();

            //Передачи
            SetGearLevel();
            SetGearRange();
            SetGear();

            //Зажигание
            SetMass();
            SetStarter();
            SetIgnition();

            //Лампочки
            SetTurnLights();
            SetAlarmLights();
            SetParkingLights();
            SetHeadLights();
            SetHighBeamLights();

            //Звуки
            SetHornSignal();

            //Прицеп
            SetTrailer();

            //Камеры
            SetCamera();

            //Гидравлика
            SetHydraulics();
        }

        void SetSteer()
        {
            if (steer_Input != null)
                vehicleInput.inputs.steerInput = steer_Input.inputValue;
        }

        void SetThrottle()
        {
            if (throttle_Input != null)
            {
                vehicleInput.inputs.throttleInput = throttle_Input.inputValue;
                tractorMain.throttle = throttle_Input.inputValue;
            }
        }

        void SetBrake()
        {
            if (brake_Input != null)
            {
                vehicleInput.inputs.brakeInput = brake_Input.inputValue;
                tractorMain.brake = brake_Input.inputValue;

                if (brake_Input.inputValue != 0)
                    tractorLights.ActivateBrakeLights(true);
                else
                    tractorLights.ActivateBrakeLights(false);
            }
        }

        void SetClutch()
        {
            if (clutch_Input != null)
            {
                tractorGearbox.SetClutch(clutch_Input.inputValue);
                tractorMain.clutch = clutch_Input.inputValue;
            }
        }

        void SetHandbrake()
        {
            if (handbrake_Input != null)
            {
                if (handbrake_Input.inputValue != 0)
                {
                    if (!waitHandbrakeButtonRelease)
                    {
                        tractorMain.SetHandbrake(!tractorMain.isHandbrake);
                        waitHandbrakeButtonRelease = true;
                    }
                }
                else
                    waitHandbrakeButtonRelease = false;
            }
        }

        void SetGear()
        {
            if (gear1_Input != null)
                if (gear1_Input.inputValue != 0)
                    tractorGearbox.GearValue = 1;

            if (gear2_Input != null)
                if (gear2_Input.inputValue != 0)
                    tractorGearbox.GearValue = 2;

            if (gear3_Input != null)
                if (gear3_Input.inputValue != 0)
                    tractorGearbox.GearValue = 3;

            if (gear4_Input != null)
                if (gear4_Input.inputValue != 0)
                    tractorGearbox.GearValue = 4;

            if (gearN_Input != null)
                if (gearN_Input.inputValue != 0)
                    tractorGearbox.GearValue = 0;

            if (useKeyboard)
                return;

            if (gear1_Input != null && gear2_Input != null && gear3_Input != null && gear4_Input != null)
                if (gear1_Input.inputValue == 0 && gear2_Input.inputValue == 0 &&
                    gear3_Input.inputValue == 0 && gear4_Input.inputValue == 0)
                    tractorGearbox.GearValue = 0;
        }

        void SetGearLevel()
        {
            if (level1_Input != null)
                if (level1_Input.inputValue != 0)
                    tractorGearbox?.ChangeGearLevel(true);

            if (level2_Input != null)
                if (level2_Input.inputValue != 0)
                    tractorGearbox?.ChangeGearLevel(false);
        }

        void SetGearRange()
        {
            if (range12_Input != null)
                if (range12_Input.inputValue != 0)
                    tractorGearbox.RangeValue = 1;

            if (range34_Input != null)
                if (range34_Input.inputValue != 0)
                    tractorGearbox.RangeValue = 2;

            if (rangeR_Input != null)
                if (rangeR_Input.inputValue != 0)
                    tractorGearbox.RangeValue = -1;

            if (useKeyboard)
                return;

            if (range12_Input != null && range34_Input != null && rangeR_Input != null)
                if (range12_Input.inputValue == 0 && range34_Input.inputValue == 0 && rangeR_Input.inputValue == 0)
                    tractorGearbox.RangeValue = 0;
        }

        void SetMass()
        {
            if (massOn_Input != null)
                if (massOn_Input.inputValue != 0)
                    tractorEngine.MassTurnOn();

            if (massOff_Input != null)
                if (massOff_Input.inputValue != 0)
                    tractorEngine.MassTurnOff();

            if (useKeyboard)
                return;

            if (massOn_Input != null)
                if (massOn_Input.inputValue == 0)
                    tractorEngine.MassTurnOff();
        }

        void SetStarter()
        {
            if (starterOn_Input != null)
                if (starterOn_Input.inputValue != 0)
                    tractorEngine.Starter = true;

            if (starterOff_Input != null)
                if (starterOff_Input.inputValue != 0)
                    tractorEngine.StarterTurnOff();

            if (useKeyboard)
                return;

            if (starterOn_Input != null)
                if (starterOn_Input.inputValue == 0)
                    tractorEngine.StarterTurnOff();
        }

        void SetIgnition()
        {
            if (ignition_Input != null)
            {
                if (ignition_Input.inputValue != 0)
                    tractorEngine.StarterTurnOn();
                else
                    tractorEngine.Ignition = false;
            }
        }

        void SetTurnLights()
        {
            if (turnLeft_Input != null)
                if (turnLeft_Input.inputValue != 0)
                    tractorLights.TurnOnLeftTurnLight();

            if (turnRight_Input != null)
                if (turnRight_Input.inputValue != 0)
                    tractorLights.TurnOnRightTurnLight();

            if (turnLeft_Input != null && turnRight_Input != null)
                if (turnLeft_Input.inputValue == 0 && turnRight_Input.inputValue == 0)
                    tractorLights.TurnOffTurnLight();
        }

        void SetAlarmLights()
        {
            if (alarm_Input != null)
            {
                if (useKeyboard)
                {
                    if (alarm_Input.inputValue != 0)
                        tractorLights.ActivateAlarmLights(true);
                    else
                        tractorLights.ActivateAlarmLights(false);
                }
                else
                {
                    if (alarm_Input.inputValue != 0)
                    {
                        if (!waitAlarmButtonRelease)
                        {
                            tractorLights.ActivateAlarmLights(!tractorLights.alarmIsOn);
                            waitAlarmButtonRelease = true;
                        }
                    }
                    else
                        waitAlarmButtonRelease = false;
                }
            }
        }

        void SetParkingLights()
        {
            if (parkingLightOn_Input != null)
            {
                if (useKeyboard)
                {
                    if (parkingLightOn_Input.inputValue != 0)
                        tractorLights.TurnOnParkingLights();
                }
                else
                {
                    if (parkingLightOn_Input.inputValue != 0)
                    {
                        if (!waitParkingLightsButtonRelease)
                        {
                            if (!tractorLights.parkingIsOn)
                                tractorLights.TurnOnParkingLights();
                            else
                                tractorLights.TurnOffParkingLights();

                            waitParkingLightsButtonRelease = true;
                        }
                    }
                    else
                        waitParkingLightsButtonRelease = false;
                }
            }

            if (parkingLightOff_Input != null)
                if (parkingLightOff_Input.inputValue != 0)
                    tractorLights.TurnOffParkingLights();
        }

        void SetHeadLights()
        {
            if (headLightOn_Input != null)
            {
                if (useKeyboard)
                {
                    if (headLightOn_Input.inputValue != 0)
                        tractorLights.TurnOnHeadLights();
                }
                else
                {
                    if (headLightOn_Input.inputValue != 0)
                    {
                        if (!waitHeadLightsButtonRelease)
                        {
                            if (!tractorLights.headIsOn)
                                tractorLights.TurnOnHeadLights();
                            else
                                tractorLights.TurnOffHeadLights();

                            waitHeadLightsButtonRelease = true;
                        }
                    }
                    else
                        waitHeadLightsButtonRelease = false;
                }
            }

            if (headLightOff_Input != null)
                if (headLightOff_Input.inputValue != 0)
                    tractorLights.TurnOffHeadLights();
        }

        void SetHighBeamLights()
        {
            if (highBeamLight_Input != null)
            {
                if (highBeamLight_Input.inputValue != 0)
                    tractorLights.TurnOnHighBeamLights();
                else
                    tractorLights.TurnOffHighBeamLights();
            }
        }

        void SetHornSignal()
        {
            if (hornSignal_Input != null)
            {
                if (hornSignal_Input.inputValue != 0)
                    tractorAudio.ActivateHornSignal(true);
                else
                    tractorAudio.ActivateHornSignal(false);
            }
        }

        void SetTrailer()
        {
            if (detachTrailer_Input != null)
                if (detachTrailer_Input.inputValue != 0)
                    tractorTrailer.DetachTrailer();
        }

        void SetCamera()
        {
            if (setCamera1_Input != null)
                if (setCamera1_Input.inputValue != 0)
                    tractorCameraController?.SetGameCameraContainer(0);

            if (setCamera2_Input != null)
                if (setCamera2_Input.inputValue != 0)
                    tractorCameraController?.SetGameCameraContainer(1);

            if (setCamera3_Input != null)
                if (setCamera3_Input.inputValue != 0)
                    tractorCameraController?.SetGameCameraContainer(2);

            if (setCamera4_Input != null)
                if (setCamera4_Input.inputValue != 0)
                    tractorCameraController?.SetGameCameraContainer(3);
        }

        void SetHydraulics()
        {
            if (tractorTrailer == null) return;

            // Правый задний
            tractorTrailer.SetHydraulicInput("hydroRightBack",
                hydroRightBackF_Input != null ? hydroRightBackF_Input.inputValue : 0f,
                hydroRightBackB_Input != null ? hydroRightBackB_Input.inputValue : 0f);

            // Правый боковой
            tractorTrailer.SetHydraulicInput("hydroRightSide",
                hydroRightSideF_Input != null ? hydroRightSideF_Input.inputValue : 0f,
                hydroRightSideB_Input != null ? hydroRightSideB_Input.inputValue : 0f);

            // Левый
            tractorTrailer.SetHydraulicInput("hydroLeft",
                hydroLeftF_Input != null ? hydroLeftF_Input.inputValue : 0f,
                hydroLeftB_Input != null ? hydroLeftB_Input.inputValue : 0f);
        }
    }
}
