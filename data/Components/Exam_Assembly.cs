using System;
using Unigine;

#region Math Variables
#if UNIGINE_DOUBLE
	using Scalar = System.Double;
	using Vec3 = Unigine.dvec3;
#else
using Scalar = System.Single;
using Vec3 = Unigine.vec3;
#endif
#endregion

[Serializable]
public class PartData
{
	[ShowInEditor] public ObjectMeshStatic sourceObject;
	[ShowInEditor] public Vec3 initialPosition;
	[ShowInEditor] public Vec3 targetPosition;

	[ShowInEditor]
	[Parameter(Title = "Установка с помощью крана", Group = "Crane")]
	public bool isKran = false;

	[ShowInEditor]
	[Parameter(Title = "Магнитный кран", Group = "Crane")]
	[ParameterCondition(nameof(isKran), 1)]
	public Node craneModel;

	[ShowInEditor]
	[Parameter(Title = "Кнопка поднять кран", Group = "Crane")]
	[ParameterCondition(nameof(isKran), 1)]
	public Node buttonUp;

	[ShowInEditor]
	[Parameter(Title = "Кнопка опустить кран", Group = "Crane")]
	[ParameterCondition(nameof(isKran), 1)]
	public Node buttonDown;

	[ShowInEditor]
	[ParameterSlider(Title = "Порог нажатия кнопки", Group = "Crane", Min = -10.0f, Max = 10.0f)]
	[ParameterCondition(nameof(isKran), 1)]
	public float thresholdZ = 0.61f;

	[HideInEditor] public Vec3 craneOriginalPosition = Vec3.ZERO;
	[HideInEditor] public float buttonUpInitialZ = 0.0f;
	[HideInEditor] public float buttonDownInitialZ = 0.0f;
}

[Component(PropertyGuid = "81d74dcf2a4e6e0cf594249be25b54ec0e7d6612")]
public class Exam_Assembly : Component
{
	[ShowInEditor] public PartData[] parts = new PartData[0];
	[ShowInEditor] public float snapDistance = 0.15f;

	[ShowInEditor]
	[ParameterSlider(Title = "Скорость движения крана", Group = "Crane", Min = 0.1f, Max = 5.0f)]
	public float craneMoveSpeed = 1.0f;

	[ShowInEditor]
	[ParameterSlider(Title = "Подъем детали над посадочным местом", Group = "Crane", Min = 0.1f, Max = 2.0f)]
	public float craneLiftOffset = 0.75f;

	[ShowInEditor]
	[ParameterSlider(Title = "Чувствительность кнопки крана", Group = "Crane", Min = 0.001f, Max = 0.1f)]
	public float craneButtonPressDelta = 0.01f;

	private Unigine.Object[] markers;
	private Vec3[] originalPositions;
	private quat[] originalRotations; // исходные повороты
	private bool[] isFixed;
	private bool[] isCranePrepared;

	private int errorCount = 0; // счетчик ошибок
	private int currentGrabbedIndex = -1;
	private int currentStepIndex = 0; // индекс текущего шага

	private bool isCraneReturning = false;
	private int returningCraneIndex = -1;
	private int activeCraneIndex = -1;
	private VRObjectSwitch currentCraneSwitch = null;

	void Init()
	{
		if (parts == null || parts.Length == 0) return;

		markers = new Unigine.Object[parts.Length];
		originalPositions = new Vec3[parts.Length];
		originalRotations = new quat[parts.Length];
		isFixed = new bool[parts.Length];
		isCranePrepared = new bool[parts.Length];

		for (int i = 0; i < parts.Length; i++)
		{
			var p = parts[i];
			if (p == null || p.sourceObject == null) continue;

			// Запоминаем исходную позицию детали.
			originalPositions[i] = p.sourceObject.WorldPosition;
			originalRotations[i] = p.sourceObject.GetWorldRotation();

			if (p.isKran)
			{
				// Деталь с установкой краном появится на кране только на своем шаге.
				p.sourceObject.Enabled = false;

				var movable = p.sourceObject.GetComponent<VRTransformMovableObject>();
				if (movable != null) movable.Enabled = false;
			}
			else
			{
				// Обычная ручная установка, как в исходном экзамене.
				p.sourceObject.WorldPosition = p.initialPosition;
				p.sourceObject.SetWorldRotation(originalRotations[i]);
				p.sourceObject.Enabled = true;

				var movable = p.sourceObject.GetComponent<VRTransformMovableObject>();
				if (movable != null) movable.Enabled = true;
			}

			markers[i] = null;
			isFixed[i] = false;
			isCranePrepared[i] = false;
		}

		errorCount = 0;
		currentGrabbedIndex = -1;
		currentStepIndex = 0;
		isCraneReturning = false;
		returningCraneIndex = -1;
		activeCraneIndex = -1;
		currentCraneSwitch = null;
	}

	void Update()
	{
		if (parts == null || parts.Length == 0) return;

		if (isCraneReturning)
		{
			HandleCraneReturn();
			DeleteMarkersForFixedParts();
			return;
		}

		if (currentStepIndex >= 0 && currentStepIndex < parts.Length)
		{
			var currentPart = parts[currentStepIndex];
			if (currentPart != null && currentPart.isKran && !isFixed[currentStepIndex])
			{
				PrepareCraneStep(currentStepIndex);
				HandleCraneMovement(currentStepIndex);
				DeleteMarkersForFixedParts();
				return;
			}
		}

		// Проверяем все детали с обычной ручной установкой.
		for (int i = 0; i < parts.Length; i++)
		{
			if (isFixed[i]) continue;

			var p = parts[i];
			if (p == null || p.sourceObject == null) continue;

			// Крановые детали не берутся руками. Они обрабатываются только на своем шаге.
			if (p.isKran) continue;

			bool grabbed = IsGrabbed(p.sourceObject);

			if (grabbed)
			{
				if (currentGrabbedIndex == -1)
				{
					DeleteAllMarkers();
					markers[i] = CreateGhost(p.sourceObject, GetTargetPositionForPart(i), originalRotations[i]);
					currentGrabbedIndex = i;
				}
				else if (currentGrabbedIndex != i)
				{
					if (markers[i] != null)
					{
						markers[i].DeleteLater();
						markers[i] = null;
					}
				}
			}
			else
			{
				if (currentGrabbedIndex == i)
				{
					if (markers[i] != null)
					{
						float dist = (p.sourceObject.WorldPosition - markers[i].WorldPosition).Length;
						if (dist <= snapDistance)
						{
							if (i == currentStepIndex)
							{
								FixPart(i);
								currentStepIndex++;
							}
							else
							{
								ReturnPartToTable(i);
							}
						}
						else
						{
							markers[i].DeleteLater();
							markers[i] = null;
							currentGrabbedIndex = -1;
						}
					}
					else
					{
						currentGrabbedIndex = -1;
					}
				}
			}
		}

		DeleteMarkersForFixedParts();
	}

	private void PrepareCraneStep(int index)
	{
		if (index < 0 || index >= parts.Length || isCranePrepared[index]) return;

		var p = parts[index];
		if (p == null || p.sourceObject == null) return;

		DeleteAllMarkers();
		currentGrabbedIndex = -1;
		activeCraneIndex = index;

		Vec3 targetPosition = GetTargetPositionForPart(index);

		p.sourceObject.Enabled = true;
		p.sourceObject.WorldPosition = new Vec3(targetPosition.x, targetPosition.y, targetPosition.z + craneLiftOffset);
		p.sourceObject.SetWorldRotation(originalRotations[index]);

		var movable = p.sourceObject.GetComponent<VRTransformMovableObject>();
		if (movable != null) movable.Enabled = false;

		if (p.craneModel != null)
		{
			p.craneOriginalPosition = p.craneModel.WorldPosition;
		}

		p.buttonUpInitialZ = p.buttonUp != null ? p.buttonUp.Position.z : 0.0f;
		p.buttonDownInitialZ = p.buttonDown != null ? p.buttonDown.Position.z : 0.0f;

		currentCraneSwitch = p.buttonDown != null ? p.buttonDown.GetComponent<VRObjectSwitch>() : null;

		markers[index] = CreateGhost(p.sourceObject, targetPosition, originalRotations[index]);
		isCranePrepared[index] = true;
	}

	private void HandleCraneMovement(int index)
	{
		if (index < 0 || index >= parts.Length) return;

		var p = parts[index];
		if (p == null || p.sourceObject == null || p.craneModel == null) return;

		bool isUpActive = IsCraneButtonActive(p.buttonUp, p.buttonUpInitialZ, p.thresholdZ);
		bool isDownActive = IsCraneButtonActive(p.buttonDown, p.buttonDownInitialZ, p.thresholdZ);

		if (isUpActive == isDownActive) return;

		Vec3 targetPosition = GetTargetPositionForPart(index);
		Vec3 objectPosition = p.sourceObject.WorldPosition;
		Vec3 cranePosition = p.craneModel.WorldPosition;
		float deltaZ = craneMoveSpeed * Game.IFps;

		if (isUpActive)
		{
			p.sourceObject.WorldPosition = new Vec3(targetPosition.x, targetPosition.y, objectPosition.z + deltaZ);
			p.sourceObject.SetWorldRotation(originalRotations[index]);
			p.craneModel.WorldPosition = new Vec3(cranePosition.x, cranePosition.y, cranePosition.z + deltaZ);
			return;
		}

		if (isDownActive)
		{
			float newObjectZ = objectPosition.z - deltaZ;

			if (newObjectZ <= targetPosition.z)
			{
				float finalDeltaZ = targetPosition.z - objectPosition.z;

				p.craneModel.WorldPosition = new Vec3(cranePosition.x, cranePosition.y, cranePosition.z + finalDeltaZ);
				FixCranePart(index);

				currentCraneSwitch?.ResetToInitialState();
				isCraneReturning = true;
				returningCraneIndex = index;
				activeCraneIndex = -1;
				return;
			}

			p.sourceObject.WorldPosition = new Vec3(targetPosition.x, targetPosition.y, newObjectZ);
			p.sourceObject.SetWorldRotation(originalRotations[index]);
			p.craneModel.WorldPosition = new Vec3(cranePosition.x, cranePosition.y, cranePosition.z - deltaZ);
		}
	}

	private void FixCranePart(int index)
	{
		if (index < 0 || index >= parts.Length) return;

		var p = parts[index];
		if (p == null || p.sourceObject == null) return;

		Unigine.Object marker = markers[index];

		if (marker == null)
		{
			markers[index] = CreateGhost(p.sourceObject, GetTargetPositionForPart(index), originalRotations[index]);
			marker = markers[index];
		}

		if (marker != null)
		{
			// Если деталь была дочерним объектом крана, отсоединяем ее перед возвратом крана.
			if (IsAttachedToCrane(index))
			{
				p.sourceObject.Parent = marker.Parent;
			}

			p.sourceObject.WorldPosition = marker.WorldPosition;
			p.sourceObject.WorldTransform = marker.WorldTransform;
		}
		else
		{
			Vec3 targetPosition = GetTargetPositionForPart(index);
			p.sourceObject.WorldPosition = targetPosition;
			p.sourceObject.SetWorldRotation(originalRotations[index]);
		}

		DisableMovement(p.sourceObject);

		if (marker != null)
		{
			marker.Enabled = false;
			marker.DeleteLater();
			markers[index] = null;
		}

		isFixed[index] = true;
		currentGrabbedIndex = -1;
	}

	private void HandleCraneReturn()
	{
		if (returningCraneIndex < 0 || returningCraneIndex >= parts.Length)
		{
			isCraneReturning = false;
			returningCraneIndex = -1;
			return;
		}

		var p = parts[returningCraneIndex];
		if (p == null || p.craneModel == null)
		{
			FinishCraneReturn();
			return;
		}

		Vec3 cranePosition = p.craneModel.WorldPosition;
		Vec3 originalPosition = p.craneOriginalPosition;

		if (Math.Abs(cranePosition.z - originalPosition.z) <= 0.01f)
		{
			p.craneModel.WorldPosition = originalPosition;
			FinishCraneReturn();
			return;
		}

		float deltaZ = craneMoveSpeed * Game.IFps;
		float newZ;

		if (cranePosition.z < originalPosition.z)
			newZ = Math.Min(cranePosition.z + deltaZ, originalPosition.z);
		else
			newZ = Math.Max(cranePosition.z - deltaZ, originalPosition.z);

		p.craneModel.WorldPosition = new Vec3(cranePosition.x, cranePosition.y, newZ);
	}

	private void FinishCraneReturn()
	{
		int finishedIndex = returningCraneIndex;

		isCraneReturning = false;
		returningCraneIndex = -1;
		currentCraneSwitch = null;

		if (finishedIndex == currentStepIndex)
		{
			currentStepIndex++;
		}
	}

	private bool IsCraneButtonActive(Node button, float initialZ, float thresholdZ)
	{
		if (button == null) return false;

		float currentZ = button.Position.z;

		if (initialZ <= thresholdZ)
			return currentZ <= initialZ - craneButtonPressDelta;

		return currentZ <= thresholdZ;
	}

	private bool IsAttachedToCrane(int index)
	{
		if (index < 0 || index >= parts.Length) return false;

		var p = parts[index];
		if (p == null || p.sourceObject == null || p.craneModel == null) return false;

		return IsDescendantOf(p.sourceObject, p.craneModel);
	}

	private bool IsDescendantOf(Node child, Node potentialAncestor)
	{
		if (child == null || potentialAncestor == null) return false;

		Node current = child;
		while (current != null)
		{
			if (current == potentialAncestor)
				return true;

			current = current.Parent;
		}

		return false;
	}

	private Vec3 GetTargetPositionForPart(int index)
	{
		var p = parts[index];
		Vec3 targetPos = p.targetPosition;
		if (targetPos == Vec3.ZERO)
			targetPos = originalPositions[index];
		return targetPos;
	}

	private void DeleteAllMarkers()
	{
		if (markers == null) return;

		for (int i = 0; i < markers.Length; i++)
		{
			if (markers[i] != null)
			{
				markers[i].DeleteLater();
				markers[i] = null;
			}
		}
	}

	private void DeleteMarkersForFixedParts()
	{
		if (markers == null || isFixed == null) return;

		for (int i = 0; i < parts.Length; i++)
		{
			if (isFixed[i] && markers[i] != null)
			{
				markers[i].DeleteLater();
				markers[i] = null;
			}
		}
	}

	private void ReturnPartToTable(int index)
	{
		var p = parts[index];
		if (p.sourceObject == null) return;

		p.sourceObject.WorldPosition = p.initialPosition;
		p.sourceObject.SetWorldRotation(originalRotations[index]);

		if (markers[index] != null)
		{
			markers[index].DeleteLater();
			markers[index] = null;
		}

		errorCount++;
		Log.Message($"Ошибок допущено: {errorCount}\n");

		currentGrabbedIndex = -1;
	}

	private void FixPart(int index)
	{
		var p = parts[index];
		var marker = markers[index];

		if (marker == null) return;

		p.sourceObject.WorldPosition = marker.WorldPosition;
		p.sourceObject.WorldTransform = marker.WorldTransform;

		DisableMovement(p.sourceObject);

		marker.Enabled = false;
		marker.DeleteLater();
		markers[index] = null;

		isFixed[index] = true;
		currentGrabbedIndex = -1;
	}

	private bool IsGrabbed(ObjectMeshStatic obj)
	{
		var movable = obj.GetComponent<VRTransformMovableObject>();
		if (movable == null) return false;

		try
		{
			return VRInteractionManager.IsGrabbed(movable);
		}
		catch
		{
			return Input.IsMouseButtonDown(Input.MOUSE_BUTTON.LEFT);
		}
	}

	private void DisableMovement(ObjectMeshStatic obj)
	{
		var movable = obj.GetComponent<VRTransformMovableObject>();
		if (movable != null) movable.Enabled = false;

		var body = obj.ObjectBody;
		if (body != null) body.Enabled = false;

		var rigid = obj.BodyRigid;
		if (rigid != null)
		{
			rigid.LinearVelocity = Vec3.ZERO;
			rigid.AngularVelocity = Vec3.ZERO;
		}
	}

	private Unigine.Object CreateGhost(ObjectMeshStatic source, Vec3 worldPos, quat worldRot)
	{
		if (source == null) return null;

		Node cloned = source.Clone();
		var ghost = cloned as Unigine.Object;
		if (ghost == null) return null;

		ghost.Parent = source.Parent;
		ghost.WorldPosition = worldPos;
		ghost.SetWorldRotation(worldRot);
		ghost.Enabled = true;
		ghost.Name = source.Name + "_Marker";

		// Маркер остается невидимым, но используется как эталон позиции и поворота.
		ghost.Enabled = false;

		var body = ghost.ObjectBody;
		if (body != null) body.Enabled = false;
		for (int i = 0; i < ghost.NumSurfaces; i++)
			ghost.SetCollision(false, i);

		return ghost;
	}

	void Shutdown()
	{
		if (markers != null)
		{
			foreach (var m in markers)
				m?.DeleteLater();
		}
	}
}
