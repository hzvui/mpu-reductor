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

[Component(PropertyGuid = "6ac197414916b2a76b5a6548d2a99250c5ca99d4")]
public class Scaling : Component
{
	private Node mainObject;
	private InputVRController rightController;
	private InputVRController leftController;
	private Node rightControllerNode;
	private Node leftControllerNode;
	private float baseDistance = 1.0f;
	private float scaleFactor = 3f;
	private bool first = true;
	private vec3 initialScale;
	private vec3 scale;

	void Init()
	{
		leftController = Input.VRControllerLeft;
		rightController = Input.VRControllerRight;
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

		if (leftController.IsButtonUp(Input.VR_BUTTON.GRIP))
		{
			initialScale = initialScale + scale;
		}

		if (leftController.IsButtonUp(Input.VR_BUTTON.GRIP) &&
			rightController.IsButtonUp(Input.VR_BUTTON.GRIP))
		{
			first = true;
			mainObject = null;
			Log.Message($"Resetting object\n");

			// initialScale = mainObject.Scale;
		}

		if (CameraCast.GetDrugged() &&
			leftController.IsButtonPressed(Input.VR_BUTTON.GRIP))
		{
			if (first)
			{
				mainObject = CameraCast.GetObject();
				initialScale = mainObject.Scale;

				baseDistance = GetDistanceByControllers();
				Log.Message($"Base distance: {baseDistance}\n");
				first = false;
			}
			float distance = GetDistanceByControllers() - baseDistance;
			// Log.Message($"Distasnce: {distance}\n");
			float scaling = distance * scaleFactor;
			scale = new(scaling, scaling, scaling);
			Log.Message($"Scale Object\n");
		}

		if (leftController.IsButtonPressed(Input.VR_BUTTON.GRIP) ||
			rightController.IsButtonPressed(Input.VR_BUTTON.GRIP))
		{
			mainObject.Scale = initialScale + scale;
		}
	}

	private Node GetNode()
	{
		Object mainObject = CameraCast.GetObject();
		return mainObject as Node;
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