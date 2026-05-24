using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "b08d58bddeed6d5acd805747790b24c898fe8675")]
public class MouseHandler : Component
{
public string IsMousePressed()
	{
		if (Input.IsMouseButtonPressed(Input.MOUSE_BUTTON.LEFT))
			return "LeftPress";
		if (Input.IsMouseButtonDown(Input.MOUSE_BUTTON.LEFT))
			return "LeftDown";
		if (Input.IsMouseButtonUp(Input.MOUSE_BUTTON.LEFT))
			return "LeftUp";
		return "None";
	}
}