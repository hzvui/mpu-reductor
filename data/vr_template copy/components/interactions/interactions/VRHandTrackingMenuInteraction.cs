using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "49a664b94fecc499f48636cac52333b1d98447f9")]
public class VRHandTrackingMenuInteraction : VRHandMenuInteraction
{
	private VRHandTracking handTrackingController = null;
	public override VRBaseController Controller => handTrackingController;

	private bool isInit = false;


	protected override void OnReady()
	{
		handTrackingController = GetComponent<VRHandTracking>(node);
		if (handTrackingController == null)
		{
			isInit = false;
			Enabled = false;
			return;
		}

		base.OnReady();
	}

	public override void Interact(VRInteractionManager.InteractablesState interactablesState, float ifps)
	{
		if (!handTrackingController) return;

		if (!handTrackingController.Enabled || !handTrackingController.Active)
			return;


		var distalIndexBone = handTrackingController.VrHand.GetBone(VRBone.TYPE.INDEX_DISTAL);
		var tipIndexBone = handTrackingController.VrHand.GetBone(VRBone.TYPE.INDEX_TIP);

		var dir = tipIndexBone.WorldTransform.Translate - distalIndexBone.WorldTransform.Translate;

		var lengthTip = dir.Length;
		dir.Normalize();

		var p0 = distalIndexBone.WorldTransform.Translate;
		var p1 = p0 + new vec3(dir * maxDistance);
		var hitObj = World.GetIntersection(p0, p1, 1, intersection);
		if (hitObj == null) return;
		var gui = hitObj as ObjectGui;
		if (gui == null) return;
		var p1End = intersection.Point;
		bool pressed = MathLib.Length(p1End - p0) < lengthTip;

		Visualizer.RenderSolidSphere(0.005f, MathLib.Translate(p1End), vec4.GREEN);
		if (pressed)
		{
			Visualizer.RenderCircle(0.0175f,
				MathLib.SetTo(p1End, p1End + new vec3(intersection.Normal), vec3.UP), vec4.RED);
			Visualizer.RenderCircle(0.0075f,
				MathLib.SetTo(p1End, p1End + new vec3(intersection.Normal), vec3.UP), vec4.RED);
			Visualizer.RenderCircle(0.0125f,
				MathLib.SetTo(p1End, p1End + new vec3(intersection.Normal), vec3.UP), vec4.RED);
		}

		gui.SetMouse(p0, p1, pressed ? 1 : 0, false);
	}
}
