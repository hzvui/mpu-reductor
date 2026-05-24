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

[Component(PropertyGuid = "80b27f08041d334cda7055997f00f74ee74f2a02")]
public class VRHandTrackingTeleportMovement : TeleportationMovement
{
	private bool teleportActive = false;

	[ShowInEditor] [Parameter(Tooltip = "Determines which hand is responsible for teleport", Group = "Teleportation")]
	private TELEPORT_SIDE side = TELEPORT_SIDE.NONE;

	protected override bool CheckTeleportCompleteCondition(VRPlayer player)
	{
		return side switch
		{
			TELEPORT_SIDE.LEFT => teleportActive &&
			                      InputSystem.IsLeftButtonDown(InputSystem.ControllerButtons.TELEPORTATION_BUTTON),
			TELEPORT_SIDE.RIGHT => teleportActive &&
			                       InputSystem.IsRightButtonDown(InputSystem.ControllerButtons.TELEPORTATION_BUTTON),
			_ => false
		};
	}

	protected override bool IsTeleportActive(VRPlayer player)
	{
		return teleportActive;
	}

	protected override void UpdateCurrentTeleportSide(VRPlayer player)
	{
	}

	protected override void ResetCurrentTeleportSide()
	{
	}

	protected override bool GetControllerActive(VRPlayer player)
	{
		if (!player.LeftHandTracking || !player.RightHandTracking)
			return false;

		return side switch
		{
			TELEPORT_SIDE.LEFT => player.LeftHandTracking.Active,
			TELEPORT_SIDE.RIGHT => player.RightHandTracking.Active,
			_ => false,
		};
	}

	protected override Vec3 GetTeleportStartPos(VRPlayer player)
	{
		return side switch
		{
			TELEPORT_SIDE.RIGHT => player.RightHandTracking.VrHand.GetBone(VRBone.TYPE.PALM).WorldTransform.Translate,
			TELEPORT_SIDE.LEFT => player.LeftHandTracking.VrHand.GetBone(VRBone.TYPE.PALM).WorldTransform.Translate,
			_ => Vec3.ZERO,
		};
	}

	protected override Vec3 GetTeleportEndPos(VRPlayer player)
	{
		Vec3 start = GetTeleportStartPos(player);
		var hand = side switch
		{
			TELEPORT_SIDE.LEFT => player.LeftHandTracking.VrHand,
			TELEPORT_SIDE.RIGHT => player.RightHandTracking.VrHand,
			_ => null,
		};
		if (hand == null)
			return Vec3.ZERO;
		Vec3 dir = -1 * new Vec3(hand.GetBone(VRBone.TYPE.PALM).WorldTransform.AxisZ);
		return start + dir * MaxDistance;
	}

	[MethodUpdate]
	void Update()
	{
		var buttonDown = side switch
		{
			TELEPORT_SIDE.LEFT => InputSystem.IsLeftButtonDown(InputSystem.ControllerButtons.ACTION_BUTTON),
			TELEPORT_SIDE.RIGHT => InputSystem.IsRightButtonDown(InputSystem.ControllerButtons.ACTION_BUTTON),
			_ => false
		};

		if (buttonDown)
		{
			teleportActive = !teleportActive;
		}
	}
}
