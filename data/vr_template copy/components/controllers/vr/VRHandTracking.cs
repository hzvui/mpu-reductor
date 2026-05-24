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

[Component(PropertyGuid = "6f8269d69082c65f6c4a6723abb9166306be5a9f")]
public class VRHandTracking : HandController
{
	struct Finger
	{
		[ShowInEditor] public string tipName;
		[ShowInEditor] public string distalName;
		[ShowInEditor] public string intermediateName;
		[ShowInEditor] public string proximalName;
		[ShowInEditor] public string metacarpalName;
	}

	private struct ThumbFinger
	{
		[ShowInEditor] public string tipName;
		[ShowInEditor] public string distalName;
		[ShowInEditor] public string proximalName;
		[ShowInEditor] public string metacarpalName;
	}

	private struct HandBones
	{
		[ShowInEditor] public Finger littleFinger;
		[ShowInEditor] public Finger ringFinger;
		[ShowInEditor] public Finger middleFinger;
		[ShowInEditor] public Finger indexFinger;
		[ShowInEditor] public ThumbFinger thumbFinger;
		[ShowInEditor] public string wristName;
		[ShowInEditor] public string palmName;
	}

	private struct Hand
	{
		[ShowInEditor] public ObjectMeshSkinned ObjectMesh;
		[ShowInEditor] public bool UseOpenXrNames;

		[ShowInEditor] [ParameterCondition(nameof(UseOpenXrNames), 0)]
		public readonly HandBones BoneNames;
	}

	private Dictionary<VRBone.TYPE, int?> bones = new();

	[ShowInEditor] private readonly Hand hand = new Hand();

	public VRHand VrHand { get; private set; } = null;

	private bool isTracking;

	public bool IsTracking
	{
		get
		{
			return VrHand != null && isTracking;
		}
	}

	protected override bool Visible
	{
		get { return isVisible; }

		set
		{
			isVisible = value;
		}
	}

	[MethodInit]
	void Init()
	{
		base.Init();

		for (int i = 0; i < (int)VRBone.TYPE.NUM_TYPES; ++i)
		{
			InitBone((VRBone.TYPE)i, VrHand, hand.ObjectMesh);
		}

		UpdateHand();

		return;


		void InitBone(VRBone.TYPE type, VRHand vrHand, ObjectMeshSkinned obj)
		{
			string name = "";
			if (hand.UseOpenXrNames)
			{
				var bone = vrHand.GetBone(type);
				name = bone.Name;
			}
			else
			{
				name = type switch
				{
					VRBone.TYPE.PALM => hand.BoneNames.palmName,
					VRBone.TYPE.WRIST => hand.BoneNames.wristName,
					VRBone.TYPE.THUMB_METACARPAL => hand.BoneNames.thumbFinger.metacarpalName,
					VRBone.TYPE.THUMB_PROXIMAL => hand.BoneNames.thumbFinger.proximalName,
					VRBone.TYPE.THUMB_DISTAL => hand.BoneNames.thumbFinger.distalName,
					VRBone.TYPE.THUMB_TIP => hand.BoneNames.thumbFinger.tipName,
					VRBone.TYPE.INDEX_METACARPAL => hand.BoneNames.indexFinger.metacarpalName,
					VRBone.TYPE.INDEX_PROXIMAL => hand.BoneNames.indexFinger.proximalName,
					VRBone.TYPE.INDEX_INTERMEDIATE => hand.BoneNames.indexFinger.intermediateName,
					VRBone.TYPE.INDEX_DISTAL => hand.BoneNames.indexFinger.distalName,
					VRBone.TYPE.INDEX_TIP => hand.BoneNames.indexFinger.tipName,
					VRBone.TYPE.MIDDLE_METACARPAL => hand.BoneNames.middleFinger.metacarpalName,
					VRBone.TYPE.MIDDLE_PROXIMAL => hand.BoneNames.middleFinger.proximalName,
					VRBone.TYPE.MIDDLE_INTERMEDIATE => hand.BoneNames.middleFinger.intermediateName,
					VRBone.TYPE.MIDDLE_DISTAL => hand.BoneNames.middleFinger.distalName,
					VRBone.TYPE.MIDDLE_TIP => hand.BoneNames.middleFinger.tipName,
					VRBone.TYPE.RING_METACARPAL => hand.BoneNames.ringFinger.metacarpalName,
					VRBone.TYPE.RING_PROXIMAL => hand.BoneNames.ringFinger.proximalName,
					VRBone.TYPE.RING_INTERMEDIATE => hand.BoneNames.ringFinger.intermediateName,
					VRBone.TYPE.RING_DISTAL => hand.BoneNames.ringFinger.distalName,
					VRBone.TYPE.RING_TIP => hand.BoneNames.ringFinger.tipName,
					VRBone.TYPE.LITTLE_METACARPAL => hand.BoneNames.littleFinger.metacarpalName,
					VRBone.TYPE.LITTLE_PROXIMAL => hand.BoneNames.littleFinger.proximalName,
					VRBone.TYPE.LITTLE_INTERMEDIATE => hand.BoneNames.littleFinger.intermediateName,
					VRBone.TYPE.LITTLE_DISTAL => hand.BoneNames.littleFinger.distalName,
					VRBone.TYPE.LITTLE_TIP => hand.BoneNames.littleFinger.tipName,
					_ => "",
				};
			}

			int index = obj.FindBone(name);
			if (index == -1)
				bones.Add(type, null);
			else
				bones.Add(type, index);
		}
	}

	protected override bool ControllerInit()
	{
		VrHand = device switch
		{
			InputSystem.VRDevice.LEFT_CONTROLLER => Unigine.VRHandTracking.HandLeft,
			InputSystem.VRDevice.RIGHT_CONTROLLER => Unigine.VRHandTracking.HandRight,
			_ => null
		};

		if (InputSystem.CurrentName != "vr_input")
		{
			hand.ObjectMesh.Enabled = false;
			return false;
		}

		hand.ObjectMesh.Parent = null;
		return Unigine.VRHandTracking.IsAvailable && VRInput.IsLoaded && node.Enabled && VrHand != null;
	}

	[MethodUpdate]
	private void UpdateHand()
	{
		if (hand.ObjectMesh == null)
		{
			Visible = false;
			return;
		}

		isTracking = VrHand.IsTracking && !VrHand.IsHoldingController;

		if (!isTracking)
		{
			// Visible = false;
			hand.ObjectMesh.Enabled = false;
			return;
		}

		hand.ObjectMesh.Enabled = true;

		for (int i = 0; i < (int)VRBone.TYPE.NUM_TYPES; ++i)
		{
			if ((VRBone.TYPE)i == VRBone.TYPE.PALM)
				continue;

			TransformBone(hand.ObjectMesh, VrHand, (VRBone.TYPE)i);
		}
	}

	private void TransformBone(ObjectMeshSkinned objectSkinned, VRHand hand, VRBone.TYPE type)
	{
		if (objectSkinned == null)
			return;

		var bone = hand.GetBone(type);

		int boneIndex = -1;
		var boneSearchResult = bones[type];
		if (boneSearchResult.HasValue)
		{
			boneIndex = boneSearchResult.Value;
		}

		if (boneIndex == -1)
		{
			return;
		}

		objectSkinned.SetLayerBoneTransform(0, boneIndex, bone.Transform);
		if (type == VRBone.TYPE.WRIST)
		{
			objectSkinned.WorldTransform = hand.GetBone(VRBone.TYPE.PALM).WorldTransform;
		}
	}
}
