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

using Unigine;

[Component(PropertyGuid = "7d978265b6f1d0803c4989df0fe0cdb2b3305169")]
public class TeleportationMovement : VRBaseMovement
{
	[ShowInEditor]
	[ParameterMask(Title = "Ray Intersection Mask", Group = "Teleportation",
		MaskType = ParameterMaskAttribute.TYPE.INTERSECTION)]
	private int rayIntersectionMask = 1;

	[ShowInEditor]
	[ParameterMask(Title = "Teleportation Mask", Group = "Teleportation",
		MaskType = ParameterMaskAttribute.TYPE.INTERSECTION)]
	private int teleportationMask = 1;

	[ShowInEditor] [ParameterSlider(Title = "Max Distance", Group = "Teleportation", Min = 0.0f)]
	private float maxDistance = 10.0f;

	[ShowInEditor] [Parameter(Title = "Allowed Point", Group = "Teleportation")]
	private Node allowedPoint = null;

	[ShowInEditor] [Parameter(Title = "Forbidden Point", Group = "Teleportation")]
	private Node forbiddenPoint = null;

	[ShowInEditor] [ParameterMaterial(Title = "Allowed Material", Group = "Teleportation")]
	private Material allowedMaterial = null;

	[ShowInEditor] [ParameterMaterial(Title = "Forbidden Material", Group = "Teleportation")]
	private Material forbiddenMaterial = null;

	[ShowInEditor] [ParameterSlider(Title = "Ray Width", Group = "Teleportation", Min = 0.0f)]
	private float rayWidth = 0.025f;

	[ShowInEditor] [Parameter(Title = "Start Point Offset", Group = "Teleportation")]
	private vec3 startPoint = vec3.ZERO;

	public int RayIntersectionMask
	{
		get { return rayIntersectionMask; }
		set { rayIntersectionMask = value; }
	}

	public int TeleportationMask
	{
		get { return teleportationMask; }
		set { teleportationMask = value; }
	}

	public float MaxDistance
	{
		get { return maxDistance; }
		set { maxDistance = MathLib.Abs(value); }
	}

	public float RayWidth
	{
		get { return rayWidth; }
		set { rayWidth = MathLib.Abs(value); }
	}

	public vec3 StartPoint
	{
		get { return startPoint; }
		set { startPoint = value; }
	}

	private ObjectMeshDynamic teleportRay = null;

	private PhysicsIntersection intersection = new PhysicsIntersection();

	protected enum TELEPORT_SIDE
	{
		NONE,
		LEFT,
		RIGHT
	}

	private TELEPORT_SIDE currentTeleportSide = TELEPORT_SIDE.NONE;

	private void Init()
	{
		teleportRay = new ObjectMeshDynamic();
		for (int i = 0; i < teleportRay.NumSurfaces; i++)
		{
			teleportRay.SetCastShadow(false, i);
			teleportRay.SetCastWorldShadow(false, i);
			teleportRay.SetCollision(false, i);
			teleportRay.SetIntersection(false, i);
		}

		teleportRay.Position = Vec3.ZERO;
		teleportRay.SetRotation(quat.IDENTITY);

		allowedPoint.Enabled = false;
		forbiddenPoint.Enabled = false;
	}

	protected virtual bool IsTeleportActive(VRPlayer player)
	{
		switch (currentTeleportSide)
		{
			case TELEPORT_SIDE.LEFT:
				if (player.LeftController != null)
				{
					return InputSystem.IsLeftButtonPress(InputSystem.ControllerButtons.TELEPORTATION_BUTTON);
				}

				break;

			case TELEPORT_SIDE.RIGHT:
				if (player.RightController != null)
				{
					return InputSystem.IsRightButtonPress(InputSystem.ControllerButtons.TELEPORTATION_BUTTON);
				}

				break;
			default:
				return false;
		}

		return false;
	}

	protected virtual bool CheckTeleportCompleteCondition(VRPlayer player)
	{
		switch (currentTeleportSide)
		{
			case TELEPORT_SIDE.LEFT:
				if (player.LeftController != null)
				{
					return InputSystem.IsLeftButtonUp(InputSystem.ControllerButtons.TELEPORTATION_BUTTON);
				}

				break;

			case TELEPORT_SIDE.RIGHT:
				if (player.RightController != null)
				{
					return InputSystem.IsRightButtonUp(InputSystem.ControllerButtons.TELEPORTATION_BUTTON);
				}

				break;
			case TELEPORT_SIDE.NONE:
			default:
				return false;
		}

		return false;
	}

	protected virtual void UpdateCurrentTeleportSide(VRPlayer player)
	{
		if (!player.LeftController || !player.RightController)
			return;

		if (!player.LeftController.Active && !player.RightController.Active)
		{
			currentTeleportSide = TELEPORT_SIDE.NONE;
			return;
		}

		if (currentTeleportSide == TELEPORT_SIDE.NONE)
		{
			if (InputSystem.IsLeftButtonPress(InputSystem.ControllerButtons.TELEPORTATION_BUTTON))
				currentTeleportSide = TELEPORT_SIDE.LEFT;

			if (InputSystem.IsRightButtonPress(InputSystem.ControllerButtons.TELEPORTATION_BUTTON))
				currentTeleportSide = TELEPORT_SIDE.RIGHT;
		}
	}

	protected virtual void ResetCurrentTeleportSide()
	{
		currentTeleportSide = TELEPORT_SIDE.NONE;
	}

	protected virtual Vec3 GetTeleportStartPos(VRPlayer player)
	{
		switch (currentTeleportSide)
		{
			case TELEPORT_SIDE.LEFT:
				if (player.LeftController != null)
				{
					return player.LeftController.WorldTransform * new Vec3(StartPoint);
				}

				break;

			case TELEPORT_SIDE.RIGHT:
				if (player.RightController != null)
				{
					return player.RightController.WorldTransform * new Vec3(StartPoint);
				}

				break;

			case TELEPORT_SIDE.NONE:
			default: break;
		}

		return Vec3.ZERO;
	}

	protected virtual bool GetControllerActive(VRPlayer player)
	{
		return currentTeleportSide switch
		{
			TELEPORT_SIDE.LEFT =>
				player.LeftController.Active,
			TELEPORT_SIDE.RIGHT =>
				player.RightController.Active,
			_ => false,
		};
	}

	protected virtual Vec3 GetTeleportEndPos(VRPlayer player)
	{
		Vec3 start = GetTeleportStartPos(player);
		switch (currentTeleportSide)
		{
			case TELEPORT_SIDE.LEFT:
				if (player.LeftController != null)
				{
					return start + player.LeftController.WorldAxisY * MaxDistance;
				}

				break;

			case TELEPORT_SIDE.RIGHT:
				if (player.RightController != null)
				{
					return start + player.RightController.WorldAxisY * MaxDistance;
				}

				break;

			case TELEPORT_SIDE.NONE:
			default: break;
		}

		return Vec3.ZERO;
	}

	public override void Move(VRPlayer player, float ifps)
	{
		if (player == null)
			return;

		UpdateCurrentTeleportSide(player);

		bool controllerActive = GetControllerActive(player);

		if (!controllerActive)
		{
			teleportRay.Enabled = false;
			allowedPoint.Enabled = false;
			forbiddenPoint.Enabled = false;
			return;
		}

		bool teleportActive = IsTeleportActive(player);
		bool teleportCompleteCondition = CheckTeleportCompleteCondition(player);

		Vec3 startPos = GetTeleportStartPos(player);
		Vec3 endPos = GetTeleportEndPos(player);

		if (teleportActive || teleportCompleteCondition)
		{
			Object hitObj = Physics.GetIntersection(startPos, endPos, RayIntersectionMask, intersection);

			if (hitObj)
			{
				var currentPhysicsMask = 0;
				if (intersection.Shape) currentPhysicsMask = intersection.Shape.PhysicsIntersectionMask;
				else if (intersection.Surface >= 0)
					currentPhysicsMask = hitObj.GetPhysicsIntersectionMask(intersection.Surface);

				if ((currentPhysicsMask & TeleportationMask) != 0)
				{
					// show marker
					if (teleportActive)
					{
						endPos = intersection.Point + new Vec3(0, 0, 0.05f);
						allowedPoint.WorldPosition = endPos;
						allowedPoint.Enabled = true;

						teleportRay.SetMaterial(allowedMaterial, "*");

						forbiddenPoint.Enabled = false;
					}

					// teleport!
					if (teleportCompleteCondition)
					{
						player.LandTo(intersection.Point, true);
						allowedPoint.Enabled = false;
						forbiddenPoint.Enabled = false;
					}
				}
				else
				{
					allowedPoint.Enabled = false;

					endPos = intersection.Point + new Vec3(0, 0, 0.05f);
					forbiddenPoint.WorldPosition = endPos;
					forbiddenPoint.Enabled = true;

					teleportRay.SetMaterial(forbiddenMaterial, "*");
				}
			}
			else
			{
				allowedPoint.Enabled = false;
				forbiddenPoint.Enabled = false;

				teleportRay.SetMaterial(forbiddenMaterial, "*");
			}
		}

		// show ray
		if (teleportActive)
		{
			teleportRay.ClearVertex();
			teleportRay.ClearIndices();

			int num = 30; // num of quads
			float inum = 1.0f / num;

			Vec3 lastP = startPos;
			for (int i = 1; i <= num; i++)
			{
				Vec3 p = GetHermiteSpline(startPos, startPos, endPos, endPos + new Vec3(0, 0, -2.0f), inum * i);
				AddLineSegment(teleportRay, lastP, p, RayWidth);
				lastP = p;
			}

			teleportRay.UpdateBounds();
			teleportRay.UpdateTangents();
			teleportRay.FlushVertex();
			teleportRay.FlushIndices();

			teleportRay.Enabled = true;
		}
		else
		{
			teleportRay.Enabled = false;
			allowedPoint.Enabled = false;
			forbiddenPoint.Enabled = false;
		}

		if (teleportCompleteCondition || !teleportActive)
			ResetCurrentTeleportSide();
	}

	private Vec3 GetHermiteSpline(Vec3 p0, Vec3 p1, Vec3 p2, Vec3 p3, float t)
	{
		float t2 = t * t;
		float t3 = t2 * t;

		float tension = 0.5f; // 0.5 equivale a catmull-rom

		Vec3 pp1 = (p2 - p0) * tension;
		Vec3 pp2 = (p3 - p1) * tension;

		float blend1 = 2.0f * t3 - 3.0f * t2 + 1.0f;
		float blend2 = -2.0f * t3 + 3.0f * t2;
		float blend3 = t3 - 2.0f * t2 + t;
		float blend4 = t3 - t2;

		return p1 * blend1 + p2 * blend2 + pp1 * blend3 + pp2 * blend4;
	}

	private void AddLineSegment(ObjectMeshDynamic mesh, Vec3 from, Vec3 to, Vec3 fromForward, float width)
	{
		Vec3 up = new Vec3(0, 0, 1);
		Vec3 toForward = MathLib.Normalize(to - from);
		Vec3 toRight = MathLib.Normalize(MathLib.Cross(toForward, up));
		Vec3 fromRight = MathLib.Normalize(MathLib.Cross(fromForward, up));

		mesh.AddTriangleQuads(1);
		Vec3 p0 = from - fromRight * width * 0.5f; // 0, 0
		Vec3 p1 = from + fromRight * width * 0.5f; // 1, 0
		Vec3 p2 = to + toRight * width * 0.5f; // 1, 1
		Vec3 p3 = to - toRight * width * 0.5f; // 0, 1
		mesh.AddVertex(new vec3(p0)); mesh.AddTexCoord(new vec4(0, 0, 0, 0));
		mesh.AddVertex(new vec3(p1)); mesh.AddTexCoord(new vec4(1, 0, 0, 0));
		mesh.AddVertex(new vec3(p2)); mesh.AddTexCoord(new vec4(1, 1, 0, 0));
		mesh.AddVertex(new vec3(p3)); mesh.AddTexCoord(new vec4(0, 1, 0, 0));
	}

	private void AddLineSegment(ObjectMeshDynamic mesh, Vec3 from, Vec3 to, float width)
	{
		Vec3 fromForward = MathLib.Normalize(to - from);
		AddLineSegment(mesh, from, to, fromForward, width);
	}
}
