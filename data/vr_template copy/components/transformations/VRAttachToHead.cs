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

[Component(PropertyGuid = "e3483b9f616254729b34a9299e82e07459d69143")]
public class VRAttachToHead : Component
{
	#region Parameters
	
	private Node targetNode = null;

	[ShowInEditor]
	[ParameterSlider(Title = "Distance Forward", Min = -2.0f, Max = 2.0f,  Group = "VR Attach To Head")]
	private Scalar distance = 0.35f;

	[ShowInEditor]
	[ParameterSlider(Title = "Offset Left", Min = -2.0f, Max = 2.0f,  Tooltip = "Negative = left, Positive = right", Group = "VR Attach To Head")]
	private Scalar offsetLeft = 0.0f;

	[ShowInEditor]
	[ParameterSlider(Title = "Offset Up", Min = -2.0f, Max = 2.0f,  Tooltip = "Negative = down, Positive = up", Group = "VR Attach To Head")]
	private Scalar offsetUp = 0.0f;

	[ShowInEditor]
	[ParameterSlider(Title = "Node Forward Direction Axis", Group = "VR Attach To Head")]
	private MathLib.AXIS nodeForwardDirectionAxis = MathLib.AXIS.Y;

	[ShowInEditor]
	[ParameterSlider(Title = "Fixed Position", Tooltip = "If true, direction is fixed at enable time", Group = "VR Attach To Head")]
	private bool fixedPosition = false;

	[ShowInEditor]
	[ParameterSlider(Title = "Update Position On Enable", Tooltip = "Move Node In Front Of Face On Enable", Group = "VR Attach To Head")]
	[ParameterCondition(nameof(fixedPosition), 1)]
	private bool updatePosition = false;
	#endregion

	private Vec3 fixedDirection;
	private Node resolvedTargetNode => targetNode ?? VRPlayer.LastPlayer?.HeadController?.node;

	[MethodInit(Order = 2)]
	private void Init()
	{
		var head = resolvedTargetNode;
		if (head == null)
		{
			Log.Error("[VRAttachToHead] Target node is not assigned and VRPlayer is not available!");
			return;
		}

		fixedDirection = head.GetWorldDirection(MathLib.AXIS.Y);
		UpdateNodePosition(head);
	}

	[MethodUpdate(Order = 1)]
	private void Update()
	{
		var head = resolvedTargetNode;
		if (head == null) return;

		UpdateNodePosition(head);
	}

	private void UpdateNodePosition(Node head)
	{
		// Базовое направление вперёд
		Vec3 forward = fixedPosition ? fixedDirection : head.GetWorldDirection(MathLib.AXIS.Y);
		
		// Локальные оси для смещений
		Vec3 right = head.GetWorldDirection(MathLib.AXIS.X);   // вправо
		Vec3 up = head.GetWorldDirection(MathLib.AXIS.Z);      // вверх (в Unigine Z — вверх)

		// Итоговая позиция: вперёд + влево + вверх
		Vec3 targetPosition = head.WorldPosition 
			+ forward * distance 
			+ right * (-offsetLeft)  // минус, потому что +X = вправо, а нам нужно влево
			+ up * offsetUp;

		node.WorldTransform = MathLib.SetTo(targetPosition, head.WorldPosition, vec3.UP, nodeForwardDirectionAxis);
	}

	protected override void OnEnable()
	{
		var head = resolvedTargetNode;
		if (head == null) return;

		if (updatePosition)
		{
			fixedDirection = head.GetWorldDirection(MathLib.AXIS.Y);
		}
	}
}