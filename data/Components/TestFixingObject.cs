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
#endif
#endregion

using Unigine;

[Component(PropertyGuid = "5c48c4299d1a1ab57cc4753b203ce1166e385b0c")]
public class TestFixingObject : Component
{
	[ShowInEditor]
	[Parameter(Title = "Target Position", Group = "Settings")]
	private vec3 targetPosition = vec3.ZERO;
	
	[ShowInEditor]
	[Parameter(Title = "Target Rotation", Group = "Settings")]
	private vec3 targetRotation = vec3.ZERO;
	
	private VRTransformMovableObject movableComponent = null;
	private bool isMoved = false;
	
	void Init()
	{
		movableComponent = node.GetComponent<VRTransformMovableObject>();
		if (movableComponent == null)
		{
			Log.Error("VRTransformMovableObject not found!\n");
			Enabled = false;
		}
	}
	
	void Update()
	{
		if (isMoved) return;
		
		bool isGrabbed = VRInteractionManager.IsGrabbed(movableComponent);
		
		if (isGrabbed && Input.IsKeyDown(Input.KEY.P))
		{

			if (movableComponent != null)
			{
				movableComponent.Enabled = false;
			}
			
			Mat4 targetTransform = new Mat4(MathLib.Translate(targetPosition)) * 
								  new Mat4(MathLib.Rotate(new quat(targetRotation.x, targetRotation.y, targetRotation.z)));
			node.WorldTransform = targetTransform;
			
			isMoved = true;
			
			Log.Message($"Object {node.Name} fixed at {targetPosition} while grabbed!\n");
		}
	}
}