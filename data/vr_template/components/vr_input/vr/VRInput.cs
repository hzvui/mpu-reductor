#region Math Variables
#if UNIGINE_DOUBLE
using Scalar = System.Double;
using Vec2 = Unigine.dvec2;
using Vec3 = Unigine.dvec3;
using Vec4 = Unigine.dvec4;
using Mat4 = Unigine.dmat4;
#else
using Scalar = System.Single;
using Vec2 = Unigine.vec2;
using Vec3 = Unigine.vec3;
using Vec4 = Unigine.vec4;
using Mat4 = Unigine.mat4;
using WorldBoundBox = Unigine.BoundBox;
using WorldBoundSphere = Unigine.BoundSphere;
using WorldBoundFrustum = Unigine.BoundFrustum;
#endif
#endregion


using System;
using System.Collections;
using System.Collections.Generic;
using Unigine;


using System;
using System.Collections;
using System.Collections.Generic;
using Unigine;
using Unigine.Plugins;
using static Unigine.Input;
using static VRAttachToHand;
using static VRInput;

[Component(PropertyGuid = "21eef5e42ece47f3d44e6cb6e180fc9dbff75558")]
public sealed class VRInput : VRBaseInput
{
	public enum HandSide : byte
	{
		LEFT,
		RIGHT
	}

	[ShowInEditor]
	[Parameter(Group = "Input Presets")]
	private bool enableHandTracking = false;

	[ShowInEditor] [ParameterCondition(nameof(enableHandTracking), 1)]
	[Parameter(Group = "Input Presets")]
	private List<VRHandTrackingInput> leftHandTrackingControllerPresets = [];

	[ShowInEditor] [ParameterCondition(nameof(enableHandTracking), 1)]
	[Parameter(Group = "Input Presets")]
	private List<VRHandTrackingInput> rightHandTrackingControllerPresets = [];

	[ShowInEditor]
	[Parameter(Group = "Velocity Input Settings")]
	private vec3 openXrVelocityDefaultRotation = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Group = "Velocity Input Settings")]
	private vec3 openVrVelocityDefaultRotation = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Group = "Velocity Input Settings")]
	private vec3 varjoVelocityDefaultRotation = vec3.ZERO;

	private mat4 velocityAdditionalTransform = mat4.IDENTITY;

	private InputSystem.InputPresets leftHandControllerPreset = InputSystem.InputPresets.PRESET_0;
	private InputSystem.InputPresets rightHandControllerPreset = InputSystem.InputPresets.PRESET_0;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Joystick Pressed Value", Group = "Axes Pressed Values")]
	private float joystickPressedValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "None Pressed Value", Group = "Axes Pressed Values")]
	private float nonePressedValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Trackpad Value", Group = "Axes Pressed Values")]
	private float trackpadPressedValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Trigger Pressed Value", Group = "Axes Pressed Values")]
	private float triggerPressedValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Joystick Release Value", Group = "Axes Release Values")]
	private float joystickReleaseValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "None Release Value", Group = "Axes Release Values")]
	private float noneReleaseValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Trackpad Release Value", Group = "Axes Release Values")]
	private float trackpadReleaseValue = 0.5f;

	[ShowInEditor]
	[ParameterSlider(Min = 0.0f, Max = 1.0f, Title = "Trigger Release Value", Group = "Axes Release Values")]
	private float triggerReleaseValue = 0.5f;

	public float JoystickPressedValue
	{
		get { return joystickPressedValue; }
		set { joystickPressedValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float NonePressedValue
	{
		get { return nonePressedValue; }
		set { nonePressedValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float TrackpadPressedValue
	{
		get { return trackpadPressedValue; }
		set { trackpadPressedValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float TriggerPressedValue
	{
		get { return triggerPressedValue; }
		set { triggerPressedValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float JoystickReleaseValue
	{
		get { return joystickReleaseValue; }
		set { joystickReleaseValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float NoneReleaseValue
	{
		get { return noneReleaseValue; }
		set { noneReleaseValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float TrackpadReleaseValue
	{
		get { return trackpadReleaseValue; }
		set { trackpadReleaseValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public float TriggerReleaseValue
	{
		get { return triggerReleaseValue; }
		set { triggerReleaseValue = MathLib.Clamp(value, 0.0f, 1.0f); }
	}

	public override bool HeadPositionLockInterface
	{
		get => HeadPositionLock;
		set => HeadPositionLock = value;
	}

	public override bool HeadRotationLockInterface
	{
		get => HeadRotationLock;
		set => HeadRotationLock = value;
	}

	public override InputSystem.Viewport ViewportModeInterface
	{
		get
		{
			switch (ViewportMode)
			{
				case VR.MIRROR_MODE.BLACK_SCREEN:
					return InputSystem.Viewport.BLACK_SCREEN;
				case VR.MIRROR_MODE.MONO_LEFT:
				case VR.MIRROR_MODE.MONO_RIGHT:
					return InputSystem.Viewport.MONO;
				case VR.MIRROR_MODE.STEREO:
					return InputSystem.Viewport.STEREO;
			}

			return InputSystem.Viewport.NONE;
		}

		set
		{
			switch (value)
			{
				case InputSystem.Viewport.BLACK_SCREEN: ViewportMode = VR.MIRROR_MODE.BLACK_SCREEN; break;
				case InputSystem.Viewport.MONO: ViewportMode = VR.MIRROR_MODE.MONO_LEFT; break;
				case InputSystem.Viewport.STEREO: ViewportMode = VR.MIRROR_MODE.STEREO; break;
				default: break;
			}
		}
	}

	[MethodInit]
	void InitVelocityRotation()
	{
		velocityAdditionalTransform = VR.ApiType switch
		{
			VR.API.VARJO => ConstructTransform(varjoVelocityDefaultRotation),
			VR.API.OPENVR => ConstructTransform(openVrVelocityDefaultRotation),
			VR.API.OPENXR => ConstructTransform(openXrVelocityDefaultRotation),
			_ => mat4.IDENTITY,
		};

		return;

		mat4 ConstructTransform(vec3 eulerAngles)
		{
			return MathLib.Rotate(new quat(eulerAngles.x, eulerAngles.y, eulerAngles.z));
		}
	}

	private bool IsHandTrackingAvailable(HandSide side)
	{
		if (!Unigine.VRHandTracking.IsAvailable)
			return false;

		var presets = side == HandSide.LEFT ? leftHandTrackingControllerPresets : rightHandTrackingControllerPresets;
		var presetIndex = side == HandSide.LEFT ? leftHandControllerPreset : rightHandControllerPreset;
		if (presets.Count <= (int)presetIndex)
			return false;

		var vrDeviceType = side == HandSide.LEFT
			? InputSystem.VRDevice.LEFT_CONTROLLER
			: InputSystem.VRDevice.RIGHT_CONTROLLER;

		if (!devicesId.ContainsKey(vrDeviceType))
			return false;


		var hand = side == HandSide.LEFT ? Unigine.VRHandTracking.HandLeft : Unigine.VRHandTracking.HandRight;
		return hand.IsTracking && !hand.IsHoldingController;
	}

	public override bool IsLeftButtonDown(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.LEFT))
			return leftHandTrackingControllerPresets[(int)leftHandControllerPreset].IsButtonDown(button);

		return base.IsLeftButtonDown(button);
	}

	public override bool IsLeftButtonPress(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.LEFT))
			return leftHandTrackingControllerPresets[(int)leftHandControllerPreset].IsButtonPress(button);

		return base.IsLeftButtonPress(button);
	}

	public override bool IsLeftButtonUp(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.LEFT))
			return leftHandTrackingControllerPresets[(int)leftHandControllerPreset].IsButtonUp(button);

		return base.IsLeftButtonUp(button);
	}

	public override float GetLeftAxis(InputSystem.ControllerAxes axis)
	{
		if (IsHandTrackingAvailable(HandSide.LEFT))
			return leftHandTrackingControllerPresets[(int)leftHandControllerPreset].GetAxis(axis);

		return base.GetLeftAxis(axis);
	}

	public override bool IsRightButtonDown(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.RIGHT))
			return rightHandTrackingControllerPresets[(int)rightHandControllerPreset].IsButtonDown(button);

		return base.IsRightButtonDown(button);
	}

	public override bool IsRightButtonPress(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.RIGHT))
			return rightHandTrackingControllerPresets[(int)rightHandControllerPreset].IsButtonPress(button);

		return base.IsRightButtonPress(button);
	}

	public override bool IsRightButtonUp(InputSystem.ControllerButtons button)
	{
		if (IsHandTrackingAvailable(HandSide.RIGHT))
			return rightHandTrackingControllerPresets[(int)rightHandControllerPreset].IsButtonUp(button);

		return base.IsRightButtonUp(button);
	}

	public override float GetRightAxis(InputSystem.ControllerAxes axis)
	{
		if (IsHandTrackingAvailable(HandSide.RIGHT))
			return rightHandTrackingControllerPresets[(int)rightHandControllerPreset].GetAxis(axis);

		return base.GetRightAxis(axis);
	}

	static private List<int> controllersId = null;
	static private List<int> genericTrackersId = null;
	static private List<int> trackingsId = null;
	static private int hmdId = -1;

	static private Dictionary<InputSystem.VRDevice, int> devicesId = null;

	static private bool[] leftButtonsDown = null;
	static private bool[] leftButtonsPress = null;
	static private bool[] leftButtonsUp = null;

	static private bool[] leftTouchesBegan = null;
	static private bool[] leftTouchesStationary = null;
	static private bool[] leftTouchesEnded = null;

	static private bool[] leftAxesDown = null;
	static private bool[] leftAxesPress = null;
	static private bool[] leftAxesUp = null;

	static private bool[] rightButtonsDown = null;
	static private bool[] rightButtonsPress = null;
	static private bool[] rightButtonsUp = null;

	static private bool[] rightTouchesBegan = null;
	static private bool[] rightTouchesStationary = null;
	static private bool[] rightTouchesEnded = null;

	static private bool[] rightAxesDown = null;
	static private bool[] rightAxesPress = null;
	static private bool[] rightAxesUp = null;

	static private bool firstInstance = true;

	static public bool HeadPositionLock
	{
		get
		{
			if (IsLoaded)
			{
				var hmd = Input.VRHead;
				if (hmd)
					return !hmd.TrackingPositionEnabled; // because lock == not enabled

				return false;
			}
			return false;
		}

		set
		{
			if (IsLoaded)
			{
				var hmd = Input.VRHead;
				if (hmd)
					hmd.TrackingPositionEnabled = !value; // because lock == not enabled
			}
		}
	}

	static public bool HeadRotationLock
	{
		get
		{
			if (IsLoaded)
			{
				var hmd = Input.VRHead;
				if (hmd)
					return !hmd.TrackingRotationEnabled; // because lock == not enabled

				return false;
			}
			return false;
		}

		set
		{
			if (IsLoaded)
			{
				var hmd = Input.VRHead;
				if (hmd)
					hmd.TrackingRotationEnabled = !value; // because lock == not enabled
			}
		}
	}

	static public bool IsLoaded => VR.ApiType != VR.API.NULL;

	static public VR.MIRROR_MODE ViewportMode
	{
		get
		{
			if (IsLoaded)
				return VR.MirrorMode;
			return VR.MIRROR_MODE.BLACK_SCREEN;
		}

		set
		{
			if (IsLoaded)
				VR.MirrorMode = value;
		}
	}

	public VRInput() : base()
	{
		if (!firstInstance)
			return;

		firstInstance = false;

		if (!IsLoaded)
			return;

		leftButtonsDown = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		leftButtonsPress = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		leftButtonsUp = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];

		leftTouchesBegan = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		leftTouchesStationary = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		leftTouchesEnded = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];

		leftAxesDown = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];
		leftAxesPress = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];
		leftAxesUp = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];

		rightButtonsDown = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		rightButtonsPress = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		rightButtonsUp = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];

		rightTouchesBegan = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		rightTouchesStationary = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];
		rightTouchesEnded = new bool[(int)Input.VR_BUTTON.NUM_VR_BUTTONS];

		rightAxesDown = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];
		rightAxesPress = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];
		rightAxesUp = new bool[(int)InputVRController.AXIS_TYPE.NUM_AXIS_TYPES];

		controllersId = new List<int>();
		devicesId = new Dictionary<InputSystem.VRDevice, int>();
		genericTrackersId = new List<int>();
		trackingsId = new List<int>();

		int count = Input.NumVRDevices;
		for (int i = 0; i < count; i++)
		{
			InputVRDevice device= Input.GetVRDevice(i);
			switch (device.Type)
			{
				case InputVRDevice.TYPE.INPUT_VR_CONTROLLER: controllersId.Add(i); break;
				case InputVRDevice.TYPE.INPUT_VR_TRACKER: genericTrackersId.Add(i); break;
				case InputVRDevice.TYPE.INPUT_VR_HEAD: hmdId = i; break;
				case InputVRDevice.TYPE.INPUT_VR_BASE_STATION: trackingsId.Add(i); break;
				default: break;
			}
		}

		foreach (int i in controllersId)
		{
			InputVRController controller = Input.GetVRDevice(i) as InputVRController;

			if (!controller)
				continue;

			switch (controller.ControllerType)
			{
				case InputVRController.CONTROLLER_TYPE.HAND_LEFT:
					if (devicesId.ContainsKey(InputSystem.VRDevice.LEFT_CONTROLLER))
						devicesId[InputSystem.VRDevice.LEFT_CONTROLLER] = i;
					else
						devicesId.Add(InputSystem.VRDevice.LEFT_CONTROLLER, i);
					break;

				case InputVRController.CONTROLLER_TYPE.HAND_RIGHT:
					if (devicesId.ContainsKey(InputSystem.VRDevice.RIGHT_CONTROLLER))
						devicesId[InputSystem.VRDevice.RIGHT_CONTROLLER] = i;
					else
						devicesId.Add(InputSystem.VRDevice.RIGHT_CONTROLLER, i);
					break;

				case InputVRController.CONTROLLER_TYPE.TREADMILL:
					if (devicesId.ContainsKey(InputSystem.VRDevice.TREADMILL))
						devicesId[InputSystem.VRDevice.TREADMILL] = i;
					else
						devicesId.Add(InputSystem.VRDevice.TREADMILL, i);
					break;

				default: break;
			}
		}

		if (hmdId != -1)
			devicesId.Add(InputSystem.VRDevice.HMD, hmdId);

		if (trackingsId.Count > 0)
			devicesId.Add(InputSystem.VRDevice.BASESTATION_0, trackingsId[0]);

		if (trackingsId.Count > 1)
			devicesId.Add(InputSystem.VRDevice.BASESTATION_1, trackingsId[1]);

		if (trackingsId.Count > 2)
			devicesId.Add(InputSystem.VRDevice.BASESTATION_2, trackingsId[2]);

		if (trackingsId.Count > 3)
			devicesId.Add(InputSystem.VRDevice.BASESTATION_3, trackingsId[3]);

		if (genericTrackersId.Count > 0)
			devicesId.Add(InputSystem.VRDevice.GENERIC_TRACKER_0, genericTrackersId[0]);

		if (genericTrackersId.Count > 1)
			devicesId.Add(InputSystem.VRDevice.GENERIC_TRACKER_1, genericTrackersId[1]);

		if (genericTrackersId.Count > 2)
			devicesId.Add(InputSystem.VRDevice.GENERIC_TRACKER_2, genericTrackersId[2]);

		if (genericTrackersId.Count > 3)
			devicesId.Add(InputSystem.VRDevice.GENERIC_TRACKER_3, genericTrackersId[3]);
	}

	[MethodUpdate]
	private void ControllersDevicesUpdate()
	{
		if (!IsLoaded)
			return;

		if (devicesId.ContainsKey(InputSystem.VRDevice.LEFT_CONTROLLER) &&
			devicesId.ContainsKey(InputSystem.VRDevice.RIGHT_CONTROLLER))
			return;

		int count = Input.NumVRDevices;
		for (int i = 0; i < count; i++)
		{
			InputVRController controller = Input.GetVRDevice(i) as InputVRController;

			if (controller)
			{
				if (!controllersId.Contains(i))
					controllersId.Add(i);
			}
		}

		foreach (int i in controllersId)
		{
			InputVRController controller = Input.GetVRDevice(i) as InputVRController;

			if (!controller)
				continue;

			switch (controller.ControllerType)
			{
				case InputVRController.CONTROLLER_TYPE.HAND_LEFT:
					if (devicesId.ContainsKey(InputSystem.VRDevice.LEFT_CONTROLLER))
						devicesId[InputSystem.VRDevice.LEFT_CONTROLLER] = i;
					else
						devicesId.Add(InputSystem.VRDevice.LEFT_CONTROLLER, i);
					break;

				case InputVRController.CONTROLLER_TYPE.HAND_RIGHT:
					if (devicesId.ContainsKey(InputSystem.VRDevice.RIGHT_CONTROLLER))
						devicesId[InputSystem.VRDevice.RIGHT_CONTROLLER] = i;
					else
						devicesId.Add(InputSystem.VRDevice.RIGHT_CONTROLLER, i);
					break;

				default: break;
			}
		}
	}

	private void Update()
	{
		if (!IsLoaded)
			return;

		for (int i = 0; i < (int)Input.VR_BUTTON.NUM_VR_BUTTONS; i++)
		{
			Input.VR_BUTTON vr_button = (Input.VR_BUTTON)i;

			bool oldValue = leftButtonsPress[i];
			bool newValue = GetButton(InputSystem.VRDevice.LEFT_CONTROLLER, vr_button);

			leftButtonsDown[i] = newValue && (newValue != oldValue);
			leftButtonsPress[i] = newValue;
			leftButtonsUp[i] = oldValue && (newValue != oldValue);

			oldValue = rightButtonsPress[i];
			newValue = GetButton(InputSystem.VRDevice.RIGHT_CONTROLLER, vr_button);

			rightButtonsDown[i] = newValue && (newValue != oldValue);
			rightButtonsPress[i] = newValue;
			rightButtonsUp[i] = oldValue && (newValue != oldValue);
		}

		for (int i = 0; i < (int)Input.VR_BUTTON.NUM_VR_BUTTONS; i++)
		{
			bool oldValue = leftTouchesStationary[i];
			bool newValue = GetTouch(InputSystem.VRDevice.LEFT_CONTROLLER, (Input.VR_BUTTON)i);

			leftTouchesBegan[i] = newValue && (newValue != oldValue);
			leftTouchesStationary[i] = newValue;
			leftTouchesEnded[i] = oldValue && (newValue != oldValue);

			oldValue = rightTouchesStationary[i];
			newValue = GetTouch(InputSystem.VRDevice.RIGHT_CONTROLLER, (Input.VR_BUTTON)i);

			rightTouchesBegan[i] = newValue && (newValue != oldValue);
			rightTouchesStationary[i] = newValue;
			rightTouchesEnded[i] = oldValue && (newValue != oldValue);
		}

		for (InputVRController.AXIS_TYPE axis = InputVRController.AXIS_TYPE.TRACKPAD_X; axis <= InputVRController.AXIS_TYPE.JOYSTICK_FORCE; axis++)
			UpdateAxisState(axis, JoystickPressedValue, JoystickReleaseValue);

		for (InputVRController.AXIS_TYPE axis = InputVRController.AXIS_TYPE.TRIGGER_VALUE; axis <= InputVRController.AXIS_TYPE.TRIGGER_SLIDE_FORCE; axis++)
			UpdateAxisState(axis, TriggerPressedValue, TriggerReleaseValue);
	}

	static public bool IsButtonDown(HandSide side, Input.VR_BUTTON button)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftButtonsDown != null) ? leftButtonsDown[(int)button] : false;
			case HandSide.RIGHT:
				return (rightButtonsDown != null) ? rightButtonsDown[(int)button] : false;
		}

		return false;
	}

	static public bool IsButtonPress(HandSide side, Input.VR_BUTTON button)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftButtonsPress != null) ? leftButtonsPress[(int)button] : false;
			case HandSide.RIGHT:
				return (rightButtonsPress != null) ? rightButtonsPress[(int)button] : false;
		}

		return false;
	}

	static public bool IsButtonUp(HandSide side, Input.VR_BUTTON button)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftButtonsUp != null) ? leftButtonsUp[(int)button] : false;
			case HandSide.RIGHT:
				return (rightButtonsUp != null) ? rightButtonsUp[(int)button] : false;
		}

		return false;
	}

	static public bool IsTouchBegan(HandSide side, Input.VR_BUTTON touch)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftTouchesBegan != null) ? leftTouchesBegan[(int)touch] : false;
			case HandSide.RIGHT:
				return (rightTouchesBegan != null) ? rightTouchesBegan[(int)touch] : false;
		}

		return false;
	}

	static public bool IsTouchStationary(HandSide side, Input.VR_BUTTON touch)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftTouchesStationary != null) ? leftTouchesStationary[(int)touch] : false;
			case HandSide.RIGHT:
				return (rightTouchesStationary != null) ? rightTouchesStationary[(int)touch] : false;
		}

		return false;
	}

	static public bool IsTouchEnded(HandSide side, Input.VR_BUTTON touch)
	{
		switch (side)
		{
			case HandSide.LEFT:
				return (leftTouchesEnded != null) ? leftTouchesEnded[(int)touch] : false;
			case HandSide.RIGHT:
				return (rightTouchesEnded != null) ? rightTouchesEnded[(int)touch] : false;
		}

		return false;
	}

	static public bool IsAxisDown(InputSystem.VRDevice device, InputVRController.AXIS_TYPE axis)
	{
		if (leftAxesDown == null || rightAxesDown == null)
			return false;

		switch (device)
		{
			case InputSystem.VRDevice.LEFT_CONTROLLER: return leftAxesDown[(int)axis];
			case InputSystem.VRDevice.RIGHT_CONTROLLER: return rightAxesDown[(int)axis];
			default: return false;
		}
	}

	static public bool IsAxisPress(InputSystem.VRDevice device, InputVRController.AXIS_TYPE axis)
	{
		if (leftAxesPress == null || rightAxesPress == null)
			return false;

		switch (device)
		{
			case InputSystem.VRDevice.LEFT_CONTROLLER: return leftAxesPress[(int)axis];
			case InputSystem.VRDevice.RIGHT_CONTROLLER: return rightAxesPress[(int)axis];
			default: return false;
		}
	}

	static public bool IsAxisUp(InputSystem.VRDevice device, InputVRController.AXIS_TYPE axis)
	{
		if (leftAxesUp == null || rightAxesUp == null)
			return false;

		switch (device)
		{
			case InputSystem.VRDevice.LEFT_CONTROLLER: return leftAxesUp[(int)axis];
			case InputSystem.VRDevice.RIGHT_CONTROLLER: return rightAxesUp[(int)axis];
			default: return false;
		}
	}
	static public vec3 GetAngularVelocity(InputSystem.VRDevice device)
	{
		InputVRDevice vr_device = GetVRDevice(device);
		if (!vr_device)
			return vec3.ZERO;

		return vr_device.GetAngularVelocity();
	}

	static public mat4 GetTransform(InputSystem.VRDevice device)
	{
		InputVRDevice vr_device = GetVRDevice(device);
		if (!vr_device)
			return mat4.ZERO;

		return vr_device.GetTransform();
	}

	static public vec3 GetLinearVelocity(InputSystem.VRDevice device)
	{
		InputVRDevice vr_device = GetVRDevice(device);
		if (!vr_device)
			return vec3.ZERO;

		return vr_device.GetLinearVelocity();
	}

	static public bool IsDeviceConnected(InputSystem.VRDevice device)
	{
		InputVRDevice vr_device = GetVRDevice(device);
		if (!vr_device)
			return false;

		return vr_device.IsAvailable;
	}

	static public bool IsTransformValid(InputSystem.VRDevice device)
	{
		InputVRDevice vr_device = GetVRDevice(device);
		if (!vr_device)
			return false;

		return vr_device.IsTransformValid();
	}

	static public void SetControllerVibration(InputSystem.VRDevice device, ushort duration)
	{
		InputVRController vr_controller = GetVRDevice(device) as InputVRController;
		if (!vr_controller)
			return;

		vr_controller.ApplyHaptic(1, 1, duration);
	}

	static public bool GetButton(InputSystem.VRDevice device, Input.VR_BUTTON button)
	{
		InputVRController vr_controller = GetVRDevice(device) as InputVRController;

		if (!vr_controller)
			return false;

		int x_axis_index = vr_controller.FindAxisByType(InputVRController.AXIS_TYPE.TRACKPAD_X);
		if(x_axis_index == -1)
			x_axis_index = vr_controller.FindAxisByType(InputVRController.AXIS_TYPE.JOYSTICK_X);

		int y_axis_index = vr_controller.FindAxisByType(InputVRController.AXIS_TYPE.TRACKPAD_Y);
		if (y_axis_index == -1)
			y_axis_index = vr_controller.FindAxisByType(InputVRController.AXIS_TYPE.JOYSTICK_Y);

		switch (button)
		{
			case Input.VR_BUTTON.DPAD_LEFT:
				return x_axis_index != -1 && -vr_controller.GetAxis(x_axis_index) >= 0.7f;
			case Input.VR_BUTTON.DPAD_RIGHT:
				return x_axis_index != -1 && vr_controller.GetAxis(x_axis_index) >= 0.7f;
			case Input.VR_BUTTON.DPAD_UP:
				return y_axis_index != -1 && vr_controller.GetAxis(y_axis_index) >= 0.7f;
			case Input.VR_BUTTON.DPAD_DOWN:
				return y_axis_index != -1 && -vr_controller.GetAxis(y_axis_index) >= 0.7f;
			case Input.VR_BUTTON.DPAD_CENTER:
				{
					if (x_axis_index != -1)
						return vr_controller.IsButtonPressed(Input.VR_BUTTON.AXIS_0 + x_axis_index);
					else
						return vr_controller.IsButtonPressed(button);
				}
			default:
				return vr_controller.IsButtonPressed(button);
		}
	}

	static public bool GetTouch(InputSystem.VRDevice device, Input.VR_BUTTON button)
	{
		InputVRController vr_controller = GetVRDevice(device) as InputVRController;

		if (!vr_controller)
			return false;

		return vr_controller.IsButtonTouchPressed(button);
	}

	static public float GetAxis(InputSystem.VRDevice device, InputVRController.AXIS_TYPE axis)
	{
		InputVRController vr_controller = GetVRDevice(device) as InputVRController;

		if (!vr_controller)
			return 0.0f;

		return vr_controller.GetAxisByType(axis);
	}

	static public InputVRDevice GetVRDevice(InputSystem.VRDevice device)
	{
		if (!IsLoaded)
			return null;

		if (!devicesId.ContainsKey(device))
			return null;

		return Input.GetVRDevice(devicesId[device]);
	}

	public override mat4 GetTransformInterface(InputSystem.VRDevice device)
	{
		return GetTransform(device);
	}

	public override bool IsDeviceConnectedInterface(InputSystem.VRDevice device)
	{
		return IsDeviceConnected(device);
	}

	public override bool IsTransformValidInterface(InputSystem.VRDevice device)
	{
		return IsTransformValid(device);
	}

	public override vec3 GetLinearVelocityInterface(InputSystem.VRDevice device)
	{
		return velocityAdditionalTransform * GetLinearVelocity(device);
	}

	public override vec3 GetAngularVelocityInterface(InputSystem.VRDevice device)
	{
		return velocityAdditionalTransform * GetAngularVelocity(device);
	}

	public override void SetControllerVibrationInterface(InputSystem.VRDevice device, ushort duration, float amplitude)
	{
		InputVRController vr_controller = GetVRDevice(device) as InputVRController;

		if (!vr_controller)
			return;

		vr_controller.ApplyHaptic(1, 1, duration);
	}

	public override bool IsLoadedInterface => VR.ApiType != VR.API.NULL;

	private void UpdateAxisState(InputVRController.AXIS_TYPE axis, float pressedValue, float releaseValue)
	{
		bool newValue = GetAxis(InputSystem.VRDevice.LEFT_CONTROLLER, axis) > (leftAxesPress[(int)axis] ? releaseValue : pressedValue);
		bool oldValue = leftAxesPress[(int)axis];

		leftAxesDown[(int)axis] = newValue && (newValue != oldValue);
		leftAxesPress[(int)axis] = newValue;
		leftAxesUp[(int)axis] = oldValue && (newValue != oldValue);

		newValue = GetAxis(InputSystem.VRDevice.RIGHT_CONTROLLER, axis) > (rightAxesPress[(int)axis] ? releaseValue : pressedValue);
		oldValue = rightAxesPress[(int)axis];

		rightAxesDown[(int)axis] = newValue && (newValue != oldValue);
		rightAxesPress[(int)axis] = newValue;
		rightAxesUp[(int)axis] = oldValue && (newValue != oldValue);
	}
}
