using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unigine;

[Component(PropertyGuid = "4431a30d66306908f88578c7d4c45f7a9b5c6891")]
public class VRNodeSwitchEnableByKey : VRBaseInteractable
{
	[ShowInEditor] private Node controllerNode;
	[ShowInEditor]
	[ParameterSlider(Title = "Node To Change World")] private Node WorldChanger;
	[ShowInEditor]
	[ParameterSlider(Title = "Node Tree")] private Node TreeNode;
	[ShowInEditor]
	[ParameterSlider(Title = "Node To Switch", Group = "VR Node Switch Enabled By Key")]
	private Node[] nodesToSwitch = null;

	enum NodeState
	{
		Enabled = 0,
		Disabled = 1,
	}

	HandController controller = null;

	[ShowInEditor]
	[ParameterSlider(Title = "Node To Switch", Group = "VR Node Switch Enabled By Key")]
	private NodeState defaultNodesState = NodeState.Disabled;

	protected override void OnReady()
	{
		if (nodesToSwitch != null)
		{

			for (int i = 0; i < nodesToSwitch.Length; i++)
				if (nodesToSwitch[i] != null)
					nodesToSwitch[i].Enabled = defaultNodesState == NodeState.Enabled;

			controller = GetComponent<HandController>(controllerNode);
		}
	}

	private void Update()
	{
		if (controller == null)
			return;

		if (!controller.Enabled || !controller.Active)
			return;

		if (!Enabled)
			return;

		bool buttonDownWorlds = false;
		bool buttonDownTree = false;

		switch (controller.Device)
		{
			case InputSystem.VRDevice.LEFT_CONTROLLER:
				buttonDownWorlds = InputSystem.IsLeftButtonDown(InputSystem.ControllerButtons.ACTION_BUTTON);
				buttonDownTree = Input.VRControllerLeft.IsButtonDown(Input.VR_BUTTON.X);
				break;
			case InputSystem.VRDevice.RIGHT_CONTROLLER:
				buttonDownWorlds = InputSystem.IsRightButtonDown(InputSystem.ControllerButtons.ACTION_BUTTON);
				buttonDownTree = Input.VRControllerRight.IsButtonDown(Input.VR_BUTTON.X);
				break;
			case InputSystem.VRDevice.PC_HAND:
				buttonDownWorlds = InputSystem.IsGeneralButtonDown(InputSystem.GeneralButtons.FIRE_4);
				buttonDownTree = Input.IsKeyDown(Input.KEY.T); // это работает.
				break;

			default: break;
		}

		if(buttonDownWorlds)
			for (int i = 0; i < nodesToSwitch.Length; i++)
				if (nodesToSwitch[i] != null && nodesToSwitch[i]==WorldChanger)
					nodesToSwitch[i].Enabled = !nodesToSwitch[i].Enabled;


		if(buttonDownTree)
			for (int i = 0; i < nodesToSwitch.Length; i++)
				if (nodesToSwitch[i] != null && nodesToSwitch[i]==TreeNode)
					nodesToSwitch[i].Enabled = !nodesToSwitch[i].Enabled;
	}
}
