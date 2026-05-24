using System;
using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "966f78f019b7b78faadd3fa247d7ba990fad6324")]
public class VRControllerInput : VRBaseControllerInput
{
	public enum BindType : byte
	{
		NONE,
		BUTTON,
		TOUCH,
		CLICK_ON_AXIS
	}

	public struct Bind
	{
		[Parameter(Title = "Bind Type")]
		public BindType bindType;

		[ParameterCondition(nameof(bindType), (int)BindType.BUTTON)]
		public Input.VR_BUTTON button;

		[ParameterCondition(nameof(bindType), (int)BindType.TOUCH)]
		public Input.VR_BUTTON touch;

		[Parameter(Title = "Clickable Axis")]
		[ParameterCondition(nameof(bindType), (int)BindType.CLICK_ON_AXIS)]
		public InputVRController.AXIS_TYPE clickableAxis;

		[Parameter(Title = "Clickable Axis")]
		[ParameterCondition(nameof(bindType), (int)BindType.CLICK_ON_AXIS)]
		public bool negative;

		public bool IsDown(VRInput.HandSide side)
		{
			InputSystem.VRDevice device = ((side == VRInput.HandSide.LEFT) ? InputSystem.VRDevice.LEFT_CONTROLLER : InputSystem.VRDevice.RIGHT_CONTROLLER);

			switch (bindType)
			{
				case BindType.BUTTON: return VRInput.IsButtonDown(side, button);
				case BindType.TOUCH: return VRInput.IsTouchBegan(side, touch);
				case BindType.CLICK_ON_AXIS: return VRInput.IsAxisDown(device, clickableAxis);
				default: return false;
			}
		}

		public bool IsPress(VRInput.HandSide side)
		{
			InputSystem.VRDevice device = ((side == VRInput.HandSide.LEFT) ? InputSystem.VRDevice.LEFT_CONTROLLER : InputSystem.VRDevice.RIGHT_CONTROLLER);

			switch (bindType)
			{
				case BindType.BUTTON: return VRInput.IsButtonPress(side, button);
				case BindType.TOUCH: return VRInput.IsTouchStationary(side, touch);
				case BindType.CLICK_ON_AXIS: return VRInput.IsAxisPress(device, clickableAxis);
				default: return false;
			}
		}

		public bool IsUp(VRInput.HandSide side)
		{
			InputSystem.VRDevice device = ((side == VRInput.HandSide.LEFT) ? InputSystem.VRDevice.LEFT_CONTROLLER : InputSystem.VRDevice.RIGHT_CONTROLLER);

			switch (bindType)
			{
				case BindType.BUTTON: return VRInput.IsButtonUp(side, button);
				case BindType.TOUCH: return VRInput.IsTouchEnded(side, touch);
				case BindType.CLICK_ON_AXIS: return VRInput.IsAxisUp(device, clickableAxis);
				default: return false;
			}
		}
	}

	[ShowInEditor]
	[Parameter(Group = "Bind")]
	private VRInput.HandSide side = VRInput.HandSide.LEFT;

	[ShowInEditor]
	[Parameter(Title = "Grab Button", Group = "Bind")]
	private Bind grabButton;

	[ShowInEditor]
	[Parameter(Title = "Use Button", Group = "Bind")]
	private Bind useButton;

	[ShowInEditor]
	[Parameter(Title = "Teleportation Button", Group = "Bind")]
	private Bind teleportationButton;

	[ShowInEditor]
	[Parameter(Title = "Action Button", Group = "Bind")]
	private Bind actionButton;

	[ShowInEditor]
	[Parameter(Title = "Additional Action Button", Group = "Bind")]
	private Bind additionalActionButton;

	[ShowInEditor]
	[Parameter(Title = "Trigger Axis", Group = "Bind")]
	private InputVRController.AXIS_TYPE triggerAxis = InputVRController.AXIS_TYPE.TRIGGER_VALUE;

	[ShowInEditor]
	[Parameter(Title = "Grab Axis", Group = "Bind")]
	private InputVRController.AXIS_TYPE grabAxis = InputVRController.AXIS_TYPE.GRIP_VALUE;

	public override bool IsButtonDown(InputSystem.ControllerButtons button)
	{
		switch (button)
		{
			case InputSystem.ControllerButtons.GRAB_BUTTON: return grabButton.IsDown(side);
			case InputSystem.ControllerButtons.TELEPORTATION_BUTTON: return teleportationButton.IsDown(side);
			case InputSystem.ControllerButtons.USE_BUTTON: return useButton.IsDown(side);
			case InputSystem.ControllerButtons.ACTION_BUTTON: return actionButton.IsDown(side) || additionalActionButton.IsDown(side);
			default: return false;
		}
	}

	public override bool IsButtonPress(InputSystem.ControllerButtons button)
	{
		switch (button)
		{
			case InputSystem.ControllerButtons.GRAB_BUTTON: return grabButton.IsPress(side);
			case InputSystem.ControllerButtons.TELEPORTATION_BUTTON: return teleportationButton.IsPress(side);
			case InputSystem.ControllerButtons.USE_BUTTON: return useButton.IsPress(side);
			case InputSystem.ControllerButtons.ACTION_BUTTON: return actionButton.IsPress(side) || additionalActionButton.IsDown(side);
			default: return false;
		}
	}

	public override bool IsButtonUp(InputSystem.ControllerButtons button)
	{
		switch (button)
		{
			case InputSystem.ControllerButtons.GRAB_BUTTON: return grabButton.IsUp(side);
			case InputSystem.ControllerButtons.TELEPORTATION_BUTTON: return teleportationButton.IsUp(side);
			case InputSystem.ControllerButtons.USE_BUTTON: return useButton.IsUp(side);
			case InputSystem.ControllerButtons.ACTION_BUTTON: return actionButton.IsUp(side) || additionalActionButton.IsDown(side);
			default: return false;
		}
	}

	public override float GetAxis(InputSystem.ControllerAxes axis)
	{
		InputSystem.VRDevice device = ((side == VRInput.HandSide.LEFT) ? InputSystem.VRDevice.LEFT_CONTROLLER : InputSystem.VRDevice.RIGHT_CONTROLLER);

		switch (axis)
		{
			case InputSystem.ControllerAxes.GRAB_AXIS: return VRInput.GetAxis(device, grabAxis);
			case InputSystem.ControllerAxes.TRIGGER_AXIS: return VRInput.GetAxis(device, triggerAxis);
		}

		return 0.0f;
	}
}
