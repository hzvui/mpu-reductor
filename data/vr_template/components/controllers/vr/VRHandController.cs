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
using Unigine;
using System.Collections.Generic;
using System.Linq;
using Object = Unigine.Object;

[Component(PropertyGuid = "5f66e994e52dc7e3a2918be62506b20d2bfc2c08")]
public class VRHandController : HandController
{
	private InputVRController controllerDevice = null;
	private List<Object> controllerObjects = new List<Object>();
	private List<Mesh> controllerMeshes = new List<Mesh>();
	private List<Texture> controllerTextures = new List<Texture>();
	private bool controllerLoaded = false;
	private float controllerLoadingTime = 0.0f;
	private float maxControllerLoadingTime = 2.0f;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 openXrDefaultControllerAdditionalTranslation;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 openXrDefaultControllerAdditionalRotation;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 openVrDefaultControllerAdditionalTranslation;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 openVrDefaultControllerAdditionalRotation;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 varjoDefaultControllerAdditionalTranslation;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private vec3 varjoDefaultControllerAdditionalRotation;

	private Vec3 defaultControllerTranslation
	{
		get
		{
			return VR.ApiType switch
			{
				VR.API.VARJO => varjoDefaultControllerAdditionalTranslation,
				VR.API.OPENVR => openVrDefaultControllerAdditionalTranslation,
				VR.API.OPENXR => openXrDefaultControllerAdditionalTranslation,
				_ => Vec3.ZERO,
			};
		}
	}

	private vec3 defaultControllerRotation
	{
		get
		{
			return VR.ApiType switch
			{
				VR.API.VARJO => varjoDefaultControllerAdditionalRotation,
				VR.API.OPENVR => openVrDefaultControllerAdditionalRotation,
				VR.API.OPENXR => openXrDefaultControllerAdditionalRotation,
				_ => vec3.ZERO,
			};
		}
	}

	private Mat4 defaultControllerAdditionalTransform = Mat4.IDENTITY;

	private Mat4 controllerAdditionalTransform = Mat4.IDENTITY;

	[ShowInEditor] [Parameter(Group = "VR Hand Controller")]
	private Object defaultControllerObject = null;

	protected override void OnEnable()
	{
		Visible = true;
		foreach (var controllerObject in controllerObjects.Where(obj => obj != null))
		{
			for (int i = 0; i < controllerObject.NumSurfaces; ++i)
			{
				controllerObject.SetEnabled(true, i);
			}

			controllerObject.Enabled = true;
		}

		base.OnEnable();
	}

	protected override void OnDisable()
	{
		Visible = false;
		foreach (var controllerObject in controllerObjects.Where(obj => obj != null))
		{
			for (int i = 0; i < controllerObject.NumSurfaces; ++i)
			{
				controllerObject.SetEnabled(false, i);
			}

			controllerObject.Enabled = false;
		}

		base.OnDisable();
	}

	protected override bool Visible
	{
		get { return isVisible; }

		set
		{
			if ((!isVisible && value) || (isVisible && !value))
			{
				for (int i = 0; i < node.NumChildren; i++)
				{
					Object childObj = node.GetChild(i) as Object;
					if (childObj)
						for (int j = 0; j < childObj.NumSurfaces; j++)
							childObj.SetEnabled(value, j);
				}

				Object obj = node as Object;
				if (obj)
					for (int i = 0; i < obj.NumSurfaces; i++)
						obj.SetEnabled(value, i);
			}

			isVisible = value;
		}
	}

	private Mat4 ApplyAdditionalTransform(Mat4 transform)
	{
		return transform * MathLib.Translate(defaultControllerTranslation) *
		       MathLib.Rotate(
			       new quat(
				       defaultControllerRotation.x,
				       defaultControllerRotation.y,
				       defaultControllerRotation.z
			       ));
	}

	protected override bool ControllerInit()
	{
		if (InputSystem.CurrentName.CompareTo("vr_input") != 0)
			node.Enabled = false;

		if (!defaultControllerObject)
		{
			node.Enabled = false;
			return false;
		}

		defaultControllerAdditionalTransform =
			ConstructTransform(defaultControllerTranslation, defaultControllerTranslation);
		return (VRInput.IsLoaded) && node.Enabled;

		Mat4 ConstructTransform(Vec3 translate, Vec3 rotation) =>
			MathLib.Rotate(new quat((float)rotation.x, (float)rotation.y, (float)rotation.z)) *
			MathLib.Translate(new Vec3(translate));
	}

	[MethodUpdate]
	private void Render()
	{
		if (VRInput.IsLoaded)
		{
			switch (device)
			{
				case InputSystem.VRDevice.LEFT_CONTROLLER:
					controllerDevice = Input.VRControllerLeft;
					break;
				case InputSystem.VRDevice.RIGHT_CONTROLLER:
					controllerDevice = Input.VRControllerRight;
					break;
			}

			if (controllerDevice == null || !controllerDevice.IsTransformValid())
				return;

			if (controllerObjects.Count == 0)
			{
				int num = controllerDevice.NumModels;
				if (num == 0)
				{
					controllerObjects.Add(null);
					controllerMeshes.Add(null);
					controllerTextures.Add(null);
				}
				else
				{
					for (int i = 0; i < num; i++)
					{
						controllerObjects.Add(null);
						controllerMeshes.Add(null);
						controllerTextures.Add(null);
					}
				}
			}

			node.WorldTransform = controllerDevice.GetWorldTransform() * MathLib.RotateX(-90.0f);

			bool visible = (VR.IsSteamVRDashboardActive == false);
			int num_components = controllerDevice.NumModels;

			var load_glove = () =>
			{
				if (defaultControllerObject != null)
				{
					controllerObjects[0] = defaultControllerObject;
				}

				for (int j = 0; j < controllerObjects[0].NumSurfaces; j++)
				{
					controllerObjects[0].SetCastWorldShadow(false, j);
					controllerObjects[0].SetCastShadow(false, j);
					controllerObjects[0].SetCastEnvProbeShadow(false, j);
				}

				controllerObjects[0].Transform = Mat4.IDENTITY;
				controllerAdditionalTransform = defaultControllerAdditionalTransform;
			};

			var load_mesh_combined = () =>
			{
				if ((controllerMeshes[0] = controllerDevice.CombinedModelMesh) &&
				    (controllerTextures[0] = controllerDevice.CombinedModelTexture))
				{
					var controllerObject = new ObjectMeshSkinned();
					for (int i = 0; i < controllerObject.NumSurfaces; i++)
						controllerObject.SetIntersectionMask(0, i);
					controllerObject.Parent = node;
					controllerObject.MeshProceduralMode = true;
					controllerObject.ApplyMeshProcedural(controllerMeshes[0]);
					var material = Materials.FindMaterialByPath("vr_template/shaders/vr_controller.mgraph");
					if (material != null)
					{
						controllerObject.SetMaterial(material, "*");
						Material mat = controllerObject.GetMaterialInherit(0);

						mat.SetTexture("albedo", controllerTextures[0]);
					}

					for (int j = 0; j < controllerObject.NumSurfaces; j++)
					{
						controllerObject.SetCastWorldShadow(false, j);
						controllerObject.SetCastShadow(false, j);
						controllerObject.SetCastEnvProbeShadow(false, j);
					}

					controllerObjects[0] = controllerObject;

					return true;
				}

				return false;
			};

			var load_mesh_components = () =>
			{
				int idx = 0;
				bool loaded = true;

				for (int i = 0; i < num_components; i++)
				{
					string str = controllerDevice.GetModelName(i);
					if (str == "base" || str == "status")
						continue;

					if (controllerObjects[idx] == null)
					{
						if ((controllerMeshes[idx] = controllerDevice.GetModelMesh(i)) &&
						    (controllerTextures[idx] = controllerDevice.GetModelTexture(i)))
						{
							var controllerObject = new ObjectMeshSkinned();
							for (int j = 0; j < controllerObject.NumSurfaces; j++)
								controllerObject.SetIntersectionMask(0, j);
							controllerObject.Parent = node;
							controllerObject.MeshProceduralMode = true;
							controllerObject.ApplyMeshProcedural(controllerMeshes[idx]);
							var material = Materials.FindMaterialByPath("vr_template/shaders/vr_controller.mgraph");
							if (material)
							{
								controllerObject.SetMaterial(material, "*");
								Material mat = controllerObject.GetMaterialInherit(0);

								mat.SetTexture("albedo", controllerTextures[idx]);
							}

							for (int j = 0; j < controllerObject.NumSurfaces; j++)
							{
								controllerObject.SetCastWorldShadow(false, j);
								controllerObject.SetCastShadow(false, j);
								controllerObject.SetCastEnvProbeShadow(false, j);
							}

							controllerObjects[idx] = controllerObject;
						}
						else
							loaded = false;
					}
					else
					{
						controllerObjects[idx].WorldTransform = controllerDevice.GetModelWorldTransform(i);
						controllerObjects[idx].Enabled = visible;
					}

					++idx;
				}

				return loaded;
			};

			if (controllerLoaded)
			{
				if (num_components == 0)
				{
					controllerObjects[0].WorldTransform =
						ApplyAdditionalTransform(controllerDevice.GetWorldTransform());
					controllerObjects[0].Enabled = visible;
				}
				else
				{
					int idx = 0;

					for (int i = 0; i < num_components; i++)
					{
						string str = controllerDevice.GetModelName(i);
						if (str == "base" || str == "status")
							continue;

						if (controllerObjects[idx] != null)
						{
							controllerObjects[idx].WorldTransform =
								ApplyAdditionalTransform(controllerDevice.GetModelWorldTransform(i));
							controllerObjects[idx].Enabled = visible;
						}

						idx++;
					}
				}
			}
			else
			{
				controllerLoadingTime += Game.IFps;
				if (controllerLoadingTime > maxControllerLoadingTime)
				{
					if (controllerObjects[0] == null)
						load_glove();

					controllerLoaded = true;
				}
				else
				{
					if (num_components == 0)
						controllerLoaded = load_mesh_combined();
					else
						controllerLoaded = load_mesh_components();
				}
			}
		}
	}

	public void SetOutline(int enabled)
	{
		for (int i = 0; i < controllerObjects.Count; i++)
			if (controllerObjects[i] != null)
				for (int k = 0; k < controllerObjects[i].NumSurfaces; k++)
					controllerObjects[i].SetMaterialParameterInt("auxiliary_enabled", enabled, k);
	}
}
