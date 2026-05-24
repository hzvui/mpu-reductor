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

using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "610a6b56cc20aabd4a93ecf81a94cbf7ca60b8ea")]
public class VRTransformMovableObject : VRBaseInteractable
{
	[ShowInEditor]
	[ParameterSlider(Title = "Linear Velocity Factor", Group = "VR Transform Movable Object", Min = 0.0f)]
	private float linearVelocityFactor = 1.0f;

	[ShowInEditor]
	[ParameterSlider(Title = "Angular Velocity Factor", Group = "VR Transform Movable Object", Min = 0.0f)]
	private float angularVelocityfactor = 1.0f;

	[ShowInEditor]
	[Parameter(Title = "Use Handy Transform", Group = "VR Transform Movable Object")]
	private bool useHandyTransform = false;

	[ShowInEditor]
	[Parameter(Title = "Left Hand Position", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 leftHandPosition = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Title = "Left Hand Rotation", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 leftHandRotation = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Title = "Right Hand Position", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 rightHandPosition = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Title = "Right Hand Rotation", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 rightHandRotation = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Title = "PC Hand Position", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 pcHandPosition = vec3.ZERO;

	[ShowInEditor]
	[Parameter(Title = "PC Hand Rotation", Group = "VR Transform Movable Object")]
	[ParameterCondition(nameof(useHandyTransform), 1)]
	private vec3 pcHandRotation = vec3.ZERO;

	private Object obj = null;
	private Body body = null;
	private BodyRigid bodyRigid = null;

	private HandController grabbedController = null;
	private PCHandController pcController = null;
	private Mat4 localTransform = Mat4.IDENTITY;
	private Mat4 leftHandyTransform = Mat4.IDENTITY;
	private Mat4 rightHandyTransform = Mat4.IDENTITY;
	private Mat4 pcHandyTransform = Mat4.IDENTITY;

	private DrugObject drugObject;
	private bool isRotating = false;

	private int accumulatingRotationX = 0;
	private int accumulatingRotationY = 0;
	private int accumulatingRotationZ = 0;
	string myaxis = "";

	protected override void OnReady()
	{
		obj = node as Object;
		if (obj == null)
		{
			Log.Error($"{nameof(VRPhysicMovableObject)} error: can't cast to object. Check \"{node.Name}\"" + "\n");
			Enabled = false;
			return;
		}

		body = obj.Body;
		if (body == null)
		{
			Log.Error($"{nameof(VRPhysicMovableObject)} error: can't find physic body. Check \"{node.Name}\"" + "\n");
			Enabled = false;
			return;
		}

		bodyRigid = obj.BodyRigid;

		if (useHandyTransform)
		{
			leftHandyTransform = new Mat4(MathLib.Rotate(new quat(leftHandRotation.x, leftHandRotation.y, leftHandRotation.z)));
			leftHandyTransform = new Mat4(MathLib.Translate(leftHandPosition)) * leftHandyTransform;

			rightHandyTransform = new Mat4(MathLib.Rotate(new quat(rightHandRotation.x, rightHandRotation.y, rightHandRotation.z)));
			rightHandyTransform = new Mat4(MathLib.Translate(rightHandPosition)) * rightHandyTransform;

			pcHandyTransform = new Mat4(MathLib.Rotate(new quat(pcHandRotation.x, pcHandRotation.y, pcHandRotation.z)));
			pcHandyTransform = new Mat4(MathLib.Translate(pcHandPosition)) * pcHandyTransform;
		}

		drugObject = FindComponentInWorld<DrugObject>();
	}


	private void Update()
	{
		if (VRInteractionManager.IsGrabbed(this) && grabbedController != null)
		{
			// Обновляем позицию объекта от контроллера
			node.WorldTransform = grabbedController.HandWorldTransform * localTransform;

			// Проверяем, удерживается ли клавиша X
			if (Input.IsKeyPressed(Input.KEY.X))
			{
				isRotating = true;
				myaxis="X";
			}
			else if (Input.IsKeyPressed(Input.KEY.Y))
			{
				isRotating = true;
				myaxis="Y";
			}
			else if (Input.IsKeyPressed(Input.KEY.Z))
			{
				isRotating = true;
				myaxis="Z";
			}
			else if (isRotating)
			{
				// Клавиша отпущена — останавливаем вращение
				isRotating = false;
			}

			// Если вращаемся — применяем поворот
			if (isRotating)
			{
				
				switch (myaxis)
				{
					case "X": 
					{
						accumulatingRotationX+=1;
						node.Rotate(accumulatingRotationX,0,0);
					}
					break;
					case "Y": 
					{
						accumulatingRotationY+=1;
						node.Rotate(0,accumulatingRotationY,0);
					}
					break;
					case "Z": 
					{
						accumulatingRotationZ+=1;
						node.Rotate(0,0,accumulatingRotationZ);
					}
					break;
					default:
					break;
				}			
			}
		}
		else
		{
			// Если объект не захвачен — сбрасываем флаг
			isRotating = false;
		}		
	}

	public override void OnGrabBegin(VRBaseInteraction interaction, VRBaseController controller)
	{
		if (controller is HandController handCtrl)
		{
			grabbedController = handCtrl;

			if (grabbedController.Device == InputSystem.VRDevice.PC_HAND)
			{
				pcController = grabbedController as PCHandController;
				pcController.Grabbed = true;
			}

			// Настройка коллизий
			for (int i = 0; i < body.NumShapes; i++)
			{
				Shape shape = body.GetShape(i);
				if ((shape.CollisionMask & VRInteractionManager.InteractionCollisionMask) == 0)
					shape.Enabled = false;
				else
				{
					shape.CollisionMask &= ~VRInteractionManager.InteractionCollisionMask;
					shape.CollisionMask |= VRInteractionManager.GrabCollisionMask;
				}
			}

			// if(Input.IsKeyPressed(Input.KEY.X))
			// 	obj.Rotate(1,0,0);
			// Расчёт трансформации
			if (useHandyTransform)
			{
				switch (grabbedController.Device)
				{
					case InputSystem.VRDevice.LEFT_CONTROLLER: localTransform = leftHandyTransform; break;
					case InputSystem.VRDevice.RIGHT_CONTROLLER: localTransform = rightHandyTransform; break;
					case InputSystem.VRDevice.PC_HAND: localTransform = pcHandyTransform; break;
				}
			}
			else
			{
				localTransform = grabbedController.HandIWorldTransform * node.WorldTransform;
			}

			// // === ВЫЗОВ КЛОНИРОВАНИЯ ===
			// CreateOrShowClone();
		}
	}

	public override void OnGrabEnd(VRBaseInteraction interaction, VRBaseController controller)
	{
		if (controller is HandController)
		{
			localTransform = Mat4.IDENTITY;

			for (int i = 0; i < body.NumShapes; i++)
			{
				Shape shape = body.GetShape(i);
				if ((shape.CollisionMask & VRInteractionManager.GrabCollisionMask) == 0)
					shape.Enabled = true;
				else
				{
					shape.CollisionMask &= ~VRInteractionManager.GrabCollisionMask;
					shape.CollisionMask |= VRInteractionManager.InteractionCollisionMask;
				}
			}

			if (bodyRigid != null)
			{
				quat rot = VRPlayer.LastPlayer.WorldTransform.GetRotate();
				if (InputSystem.CurrentName == "vr_input")
					rot = rot * new quat(vec3.RIGHT, -90.0f);

				bodyRigid.LinearVelocity = rot * grabbedController.RegressionLinearVelocity * linearVelocityFactor;
				bodyRigid.AngularVelocity = rot * grabbedController.RegressionAngularVelocity * angularVelocityfactor;
			}
			// TrySnapToClone();
			// HideClone();
			
			TryCompleteAssemblyStep();

			grabbedController = null;
			if (pcController != null)
			{
				pcController.Grabbed = false;
				pcController = null;
			}
		}
	}

	private void TryCompleteAssemblyStep()
	{
		// Находим AssemblyGuide в сцене
		var assemblyGuide = FindComponentInWorld<AssemblyGuide>();
		if (assemblyGuide == null) return;

		// Проверяем, является ли этот объект текущей целью
		if (obj is ObjectMeshStatic meshObj && assemblyGuide.IsObjectCurrentTarget(obj, out AssemblyStep step))
		{
			// Проверяем, в допуске ли позиция и ориентация
			if (assemblyGuide.IsStepCompletedAtPosition(meshObj, step))
			{
				Log.MessageLine($"[VRTransform] Step completed for {obj.Name} on release.");
				assemblyGuide.CompleteCurrentStep(meshObj);
			}
			else
			{
				Log.MessageLine($"[VRTransform] {obj.Name} released outside tolerance.");
			}
		}
	}

// 	private void CreateOrShowClone()
// 	{
// 		if (obj == null) return;

// 		string rootName = obj.RootNode?.Name ?? "";
// 		if (rootName == "static_content" || rootName == "toolsNode" || obj.Name == "TreeGui")
// 			return;

// 		int id = obj.ID;

// 		if (drugObject.cloneModels.TryGetValue(id, out Object existingClone))
// 		{
// 			existingClone.Enabled = true;
// 			return;
// 		}

// 		if (drugObject.cloneMaterial == null) return;

// 		Object clone = obj.Clone() as Object;
// 		if (clone == null) return;

// 		clone.SetMaterial(drugObject.cloneMaterial, 0);
// 		clone.SetIntersection(false, 0); // отключаем пересечения
// 		clone.Enabled = true;

// 		drugObject.cloneModels[id] = clone;
// 		Log.MessageLine($"[VRTransform] Clone created for {obj.Name}");
// 	}

// 	private void HideClone()
// 	{
// 		if (obj == null) return;

// 		if (drugObject.cloneModels.TryGetValue(obj.ID, out Object clone))
// 		{
// 			clone.Enabled = false;
// 		}
// 	}
// 	private void TrySnapToClone()
// {
//     if (obj == null || drugObject?.cloneModels == null) return;

//     if (!drugObject.cloneModels.TryGetValue(obj.ID, out Object clone))
//         return;

//     // Расстояние между оригиналом и клоном (в мировых координатах)
//     Vec3 originalPos = obj.WorldPosition;
//     Vec3 clonePos = clone.WorldPosition;
//     Scalar distance = (originalPos - clonePos).Length;

//     if (distance <= drugObject.snapDistance)
//     {
//         // Магнитим: копируем трансформацию клона в оригинал
//         obj.WorldTransform = clone.WorldTransform;
//         Log.MessageLine($"[VRTransform] Snapped {obj.Name} to clone position (dist: {distance:F3})");

//         // Опционально: обнуляем скорость, чтобы объект "прилип"
//         if (bodyRigid != null)
//         {
//             bodyRigid.LinearVelocity = Vec3.ZERO;
//             bodyRigid.AngularVelocity = Vec3.ZERO;
//         }
//     }
// }

}
