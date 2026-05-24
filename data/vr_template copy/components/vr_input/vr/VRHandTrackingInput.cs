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

[Component(PropertyGuid = "2e68005a926ea66677b5ca857b4ead6e17b6b113")]
public class VRHandTrackingInput : VRBaseControllerInput
{
	enum Side { Left, Right }

	[ShowInEditor] private Side side;

	enum ButtonGesture
	{
		HoldWrist
	}

	enum AxisGesture
	{
		Grab,
		Pinch
	}

	enum BindType
	{
		Axis,
		Button,
	}

	private struct Bind
	{
		public Bind() { }

		[Parameter(Title = "Bind Type")] public BindType bindType;

		[ParameterCondition(nameof(bindType), (int)BindType.Button)]
		public ButtonGesture ButtonGesture;

		[ShowInEditor]
		[ParameterSlider(Max = 5, Min = 0, Title = "Button Radius")]
		[ParameterCondition(nameof(bindType), (int)BindType.Button)]
		private float buttonHandRadius = 0.08f;

		private float holdWristDelayCurrent = 0;
		private const float HoldWristDelayMax = 0.8f;


		[ParameterCondition(nameof(bindType), (int)BindType.Axis)]
		public AxisGesture AxisGesture;

		[ShowInEditor]
		[ParameterSlider(Max = 1, Min = 0, Title = "Axis Interval Min")]
		[ParameterCondition(nameof(bindType), (int)BindType.Axis)]
		private float axisIntervalMin = 0;

		[ShowInEditor]
		[ParameterSlider(Max = 1, Min = 0, Title = "Axis Interval Max")]
		[ParameterCondition(nameof(bindType), (int)BindType.Axis)]
		private float axisIntervalMax = 1;

		private bool oldValue = false;
		private bool pressed = false;
		private bool up = false;
		private bool down = false;

		public bool IsDown(VRHand hand)
		{
			return down;
		}

		public bool IsPress(VRHand hand)
		{
			return pressed;
		}

		public bool IsUp(VRHand hand)
		{
			return up;
		}

		public void Update(VRHand hand)
		{
			var currentValue = GetButton(hand);

			up = false;
			down = false;
			pressed = false;

			if (currentValue && currentValue != oldValue)
			{
				down = true;
				pressed = true;
			}

			if (!currentValue && currentValue != oldValue)
			{
				pressed = false;
				up = true;
			}

			if (currentValue && currentValue == oldValue)
			{
				pressed = true;
			}

			oldValue = currentValue;
		}

		public float GetAxis(VRHand hand)
		{
			return bindType switch
			{
				BindType.Axis =>
					AxisGesture switch
					{
						AxisGesture.Pinch => GetPinchStrength(hand),
						AxisGesture.Grab => GetGrabStrength(hand),
						_ => 0,
					},

				BindType.Button => ButtonGesture switch
				{
					ButtonGesture.HoldWrist => IsGestureTouchWrist(hand) ? 1 : 0,
					_ => 0,
				},
				_ => 0
			};
		}

		private bool GetButton(VRHand hand)
		{
			return bindType switch
			{
				BindType.Axis =>
					AxisGesture switch
					{
						AxisGesture.Pinch => GetPinchStrength(hand) >= axisIntervalMin &&
						                     GetPinchStrength(hand) <= axisIntervalMax,
						AxisGesture.Grab => GetGrabStrength(hand) >= axisIntervalMin &&
						                    GetGrabStrength(hand) <= axisIntervalMax,
						_ => false,
					},
				BindType.Button =>
					ButtonGesture switch
					{
						ButtonGesture.HoldWrist => IsGestureTouchWrist(hand),
						_ => false
					},
				_ => false
			};
		}

		private bool IsGestureTouchWrist(VRHand hand)
		{
			var otherHand = hand.Type == VRHand.TYPE.LEFT
				? Unigine.VRHandTracking.HandRight
				: Unigine.VRHandTracking.HandLeft;

			if (!hand.IsTracking || !otherHand.IsTracking) return false;

			bool buttonDown = false;

			vec3 buttonPosition = (vec3)hand.GetBone(VRBone.TYPE.WRIST).WorldTransform.Translate +
			                      (vec3)hand.GetBone(VRBone.TYPE.WRIST).WorldTransform.AxisY * 0.1f;

			BoundSphere bs = new BoundSphere(buttonPosition, buttonHandRadius);

			bool gestureActivate =
				bs.Inside((vec3)otherHand.GetBone(VRBone.TYPE.INDEX_DISTAL).WorldTransform.Translate);

			if (gestureActivate)
			{
				holdWristDelayCurrent += Game.IFps;
				if (holdWristDelayCurrent > 0)
				{
					Visualizer.RenderSolidSphere(buttonHandRadius,
						MathLib.Translate(buttonPosition),
						MathLib.Lerp(new vec4(0, 1, 0, 0), new vec4(0, 1, 0, 1),
							holdWristDelayCurrent / HoldWristDelayMax));
					Visualizer.RenderSolidSphere(0.005f,
						MathLib.Translate(otherHand.GetBone(VRBone.TYPE.INDEX_DISTAL).WorldTransform.Translate),
						vec4.BLUE);
				}

				if (holdWristDelayCurrent > HoldWristDelayMax)
				{
					buttonDown = true;
					holdWristDelayCurrent = -HoldWristDelayMax;
				}
			}
			else
			{
				holdWristDelayCurrent = 0;
			}

			return buttonDown;
		}

		public static float GetGrabStrength(VRHand vrHand)
		{
			float indexAngle = 0.0f;
			indexAngle += GetAngle(VRBone.TYPE.INDEX_METACARPAL, VRBone.TYPE.INDEX_PROXIMAL);
			indexAngle += GetAngle(VRBone.TYPE.INDEX_PROXIMAL, VRBone.TYPE.INDEX_INTERMEDIATE);
			indexAngle += GetAngle(VRBone.TYPE.INDEX_INTERMEDIATE, VRBone.TYPE.INDEX_DISTAL);


			float middleAngle = 0.0f;
			middleAngle += GetAngle(VRBone.TYPE.MIDDLE_METACARPAL, VRBone.TYPE.MIDDLE_PROXIMAL);
			middleAngle += GetAngle(VRBone.TYPE.MIDDLE_PROXIMAL, VRBone.TYPE.MIDDLE_INTERMEDIATE);
			middleAngle += GetAngle(VRBone.TYPE.MIDDLE_INTERMEDIATE, VRBone.TYPE.MIDDLE_DISTAL);

			float ringAngle = 0.0f;
			ringAngle += GetAngle(VRBone.TYPE.RING_METACARPAL, VRBone.TYPE.RING_PROXIMAL);
			ringAngle += GetAngle(VRBone.TYPE.RING_PROXIMAL, VRBone.TYPE.RING_INTERMEDIATE);
			ringAngle += GetAngle(VRBone.TYPE.RING_INTERMEDIATE, VRBone.TYPE.RING_DISTAL);

			float littleAngle = 0.0f;
			littleAngle += GetAngle(VRBone.TYPE.LITTLE_METACARPAL, VRBone.TYPE.LITTLE_PROXIMAL);
			littleAngle += GetAngle(VRBone.TYPE.LITTLE_PROXIMAL, VRBone.TYPE.LITTLE_INTERMEDIATE);
			littleAngle += GetAngle(VRBone.TYPE.LITTLE_INTERMEDIATE, VRBone.TYPE.LITTLE_DISTAL);

			float meanAngle = (indexAngle + middleAngle + ringAngle + littleAngle) / 4.0f;

			const float gripPoseAngleNormalizationMin = 15;
			const float gripPoseAngleNormalizationMax = 180;

			// Clamp the computed mean angle within the configured normalization bounds
			meanAngle = MathLib.Clamp(meanAngle, gripPoseAngleNormalizationMin, gripPoseAngleNormalizationMax);

			// Normalize the angle to a [0;1] range using inverse linear interpolation
			return MathLib.InverseLerp(15.0f, 180.0f, meanAngle);

			float GetAngle(VRBone.TYPE t1, VRBone.TYPE t2)
			{
				var bone1 = vrHand.GetBone(t1);
				var bone2 = vrHand.GetBone(t2);

				vec3 bone1Forward = new vec3(bone1.WorldTransform.AxisY);
				vec3 bone2Forward = new vec3(bone2.WorldTransform.AxisY);

				return MathLib.Angle(bone1Forward, bone2Forward);
			}
		}

		private static float GetPinchStrength(VRHand vrHand)
		{
			float indexLength = 0;
			indexLength += vrHand.GetBone(VRBone.TYPE.INDEX_TIP).Radius;
			indexLength += vrHand.GetBone(VRBone.TYPE.INDEX_DISTAL).Radius;
			indexLength += vrHand.GetBone(VRBone.TYPE.INDEX_PROXIMAL).Radius;
			indexLength += vrHand.GetBone(VRBone.TYPE.INDEX_METACARPAL).Radius;
			indexLength += vrHand.GetBone(VRBone.TYPE.INDEX_INTERMEDIATE).Radius;

			float thumbLength = 0;
			thumbLength += vrHand.GetBone(VRBone.TYPE.THUMB_TIP).Radius;
			thumbLength += vrHand.GetBone(VRBone.TYPE.THUMB_DISTAL).Radius;
			thumbLength += vrHand.GetBone(VRBone.TYPE.THUMB_PROXIMAL).Radius;
			thumbLength += vrHand.GetBone(VRBone.TYPE.THUMB_METACARPAL).Radius;
			float thumbToIndexDistBaseDistance = MathLib.Sqrt(
				indexLength * indexLength + thumbLength * thumbLength);

			// Retrieve the world-space position of the distal (tip) bone for the thumb and index finger
			Vec3 thumbTipPos = vrHand.GetBone(VRBone.TYPE.THUMB_TIP).WorldTransform.Translate;
			Vec3 indexTipPos = vrHand.GetBone(VRBone.TYPE.INDEX_TIP).WorldTransform.Translate;

			// Compute the adjusted distance between the thumb and index fingertips.
			// The raw distance includes the radii of the tip bones, so we subtract them to obtain
			// the approximate surface-to-surface distance (i.e., distance between the outer edges).
			Scalar distanceThumbIndex = MathLib.Distance(thumbTipPos, indexTipPos)
			                            - vrHand.GetBone(VRBone.TYPE.THUMB_TIP).Radius
			                            - vrHand.GetBone(VRBone.TYPE.INDEX_TIP).Radius;

			float strength = MathLib.Lerp(1.0f, 0.0f, (float)distanceThumbIndex / thumbToIndexDistBaseDistance);
			return MathLib.Clamp(strength, 0.0f, 1.0f);
		}
	}

	private VRHand hand = null;

	[ShowInEditor] private Bind useBind;
	[ShowInEditor] private Bind grabBind;
	[ShowInEditor] private Bind teleportationBind;
	[ShowInEditor] private Bind actionBind;
	[ShowInEditor] private Bind additionalActionBind;

	[MethodInit]
	void Init()
	{
		hand = side == Side.Left ? Unigine.VRHandTracking.HandLeft : Unigine.VRHandTracking.HandRight;
	}

	[MethodUpdate]
	void Update()
	{
		if (!hand.IsTracking || hand.IsHoldingController) return;

		grabBind.Update(hand);
		teleportationBind.Update(hand);
		actionBind.Update(hand);
		additionalActionBind.Update(hand);
	}

	public override bool IsButtonDown(InputSystem.ControllerButtons button)
	{
		return button switch
		{
			InputSystem.ControllerButtons.GRAB_BUTTON => grabBind.IsDown(hand),
			InputSystem.ControllerButtons.TELEPORTATION_BUTTON => teleportationBind.IsDown(hand),
			InputSystem.ControllerButtons.USE_BUTTON => useBind.IsDown(hand),
			InputSystem.ControllerButtons.ACTION_BUTTON => actionBind.IsDown(hand),
			_ => false
		};
	}

	public override bool IsButtonPress(InputSystem.ControllerButtons button)
	{
		return button switch
		{
			InputSystem.ControllerButtons.GRAB_BUTTON => grabBind.IsPress(hand),
			InputSystem.ControllerButtons.TELEPORTATION_BUTTON => teleportationBind.IsPress(hand),
			InputSystem.ControllerButtons.USE_BUTTON => useBind.IsPress(hand),
			InputSystem.ControllerButtons.ACTION_BUTTON => actionBind.IsPress(hand),
			_ => false
		};
	}

	public override bool IsButtonUp(InputSystem.ControllerButtons button)
	{
		return button switch
		{
			InputSystem.ControllerButtons.GRAB_BUTTON => grabBind.IsUp(hand),
			InputSystem.ControllerButtons.TELEPORTATION_BUTTON => teleportationBind.IsUp(hand),
			InputSystem.ControllerButtons.USE_BUTTON => useBind.IsUp(hand),
			InputSystem.ControllerButtons.ACTION_BUTTON => actionBind.IsUp(hand),
			_ => false
		};
	}

	public override float GetAxis(InputSystem.ControllerAxes axis)
	{
		return axis switch
		{
			InputSystem.ControllerAxes.GRAB_AXIS => grabBind.GetAxis(hand),
			InputSystem.ControllerAxes.TRIGGER_AXIS => 0,
			_ => 0.0f
		};
	}

	public vec3 GetLinearVelocity()
	{
		if (!hand) return vec3.ZERO;
		return hand.GetBone(VRBone.TYPE.PALM).WorldLinearVelocity;
	}

	public vec3 GetAngularVelocity()
	{
		if (!hand) return vec3.ZERO;
		return hand.GetBone(VRBone.TYPE.PALM).WorldAngularVelocity;
	}
}
