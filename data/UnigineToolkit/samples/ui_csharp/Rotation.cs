using System.Collections;
using System.Collections.Generic;
using Unigine;
using Unigine.Toolkit;
using Unigine.Toolkit.UI;

[Component(PropertyGuid = "a13b889d97ba664c8227712d7b00aa89dc2aa49d")]
public class Rotation : Component
{
	Sprite s;

	void Init()
	{
		s = CppComponentSystem.GetComponent<Sprite>(node);
	}
	
	void Update()
	{
		s.SetRotation(Game.Time * 45.0f);
	}
}