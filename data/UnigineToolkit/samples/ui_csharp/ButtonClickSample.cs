using System;
using System.Collections;
using System.Collections.Generic;
using Unigine;
using Unigine.Toolkit;
using Unigine.Toolkit.UI;

[Component(PropertyGuid = "c79e9ebbb8d38a9e3b5777905eabe905e07313b5")]
public class ButtonClickSample : Component
{
	public Node sprite_node;

	void Init()
	{
		Button b = CppComponentSystem.GetComponent<Button>(node);
		b.EventButtonClicked.Connect(() => {
			sprite_node.Enabled = !sprite_node.Enabled;
		});
	}
}