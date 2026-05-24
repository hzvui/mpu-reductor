using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "7e09b59af107a7218170683a58e4113edbf8b218")]
public class TestRotation : Component
{
	void Init()
	{
		// write here code to be called on component initialization
		vec3 curRot = MathLib.DecomposeRotationXYZ(node.GetWorldRotation().Mat3);

		// 2. Меняем только X на 45°
		curRot.x += 45.0f;


		node.SetWorldRotation( new quat (MathLib.ComposeRotationXYZ(curRot)));
	}
	
	void Update()
	{
		// write here code to be called before updating each render frame
		Log.MessageLine(MathLib.DecomposeRotationXYZ(node.GetWorldRotation().Mat3));
	}
}