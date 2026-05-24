using System.Collections;
using System.Collections.Generic;
using Unigine;

#if UNIGINE_DOUBLE
using Vec3 = Unigine.dvec3;
using Mat4 = Unigine.dmat4;
using Scalar = System.Double;
#else
	using Vec3 = Unigine.vec3;
	using Mat4 = Unigine.mat4;
	using Scalar = System.Single;
#endif


[Component(PropertyGuid = "6f2c314e1c51603b54d32cb008fbf8a853d29be3")]
public class DrugRotation : Component
{


	private Object mainObject;
	private InputVRController controllerRight;
	private InputVRController controllerLeft;
	private Node rightControllerNode;
	private Node leftControllerNode;
	private float baseDistance = 1.0f;
	private float scaleFactor = 3f;
	private bool first = true;
	private vec3 initialScale;
	private vec3 scale;

	void Init()
	{
		controllerLeft = Input.VRControllerLeft;
		controllerRight = Input.VRControllerRight;
		rightControllerNode = World.GetNodeByName("right_controller");
		leftControllerNode = World.GetNodeByName("left_controller");
		first = true;
	}

	void Update()
	{
		// if (cameraCast.GetDrugged() && controllerLeft.IsButtonDown(Input.VR_BUTTON.GRIP) && controllerRight.IsButtonDown(Input.VR_BUTTON.GRIP))
		// {
		// 	baseDistance = GetDistanceByControllers();
		// 	initialScale = cameraCast.GetObject().Scale;
		// 	Log.Message($"Base distance: {baseDistance}\n");
		// }

		if (controllerLeft.IsButtonUp(Input.VR_BUTTON.GRIP) &&
			controllerRight.IsButtonUp(Input.VR_BUTTON.GRIP))
		{
			first = true;
			mainObject = null;
			Log.Message($"Resetting object\n");
		}

		if (CameraCast.GetDrugged() &&
			controllerLeft.IsButtonPressed(Input.VR_BUTTON.GRIP))
		{
			if (first)
			{
				baseDistance = GetDistanceByControllers();
				mainObject = CameraCast.GetObject();
				initialScale = mainObject.Scale;
				Log.Message($"Base distance: {baseDistance}\n");
				first = false;
			}
			float distance = GetDistanceByControllers() - baseDistance;
			// Log.Message($"Distasnce: {distance}\n");
			float scaling = distance * scaleFactor;
			scale = new(scaling, scaling, scaling);
			Log.Message($"Scale Object\n");
		}

		if (controllerLeft.IsButtonPressed(Input.VR_BUTTON.GRIP) ||
			controllerRight.IsButtonPressed(Input.VR_BUTTON.GRIP))
		{
			mainObject.Scale = initialScale + scale;
		}
	}

	private float GetDistanceByControllers()
	{
		Vec3 leftControllerPos = leftControllerNode.WorldPosition;
		Vec3 rightControllerPos = rightControllerNode.WorldPosition;
		Vec3 distanceVector = rightControllerPos - leftControllerPos;
		float distance = MathLib.Abs((float)distanceVector.Length);
		return distance;
	}
}