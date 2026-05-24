using System;
using Unigine;
using System.Collections.Generic;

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

[Serializable]
public class AssemblyStep
{
    public string Description = "Выполните действие";
    public ObjectMeshStatic SourceObject;
    public vec3 InitialPosition = vec3.ZERO;
    public quat InitialRotation = quat.ZERO;
    public vec3 TargetPosition = vec3.ZERO;
    public float PositionTolerance = 0.10f;

    [ShowInEditor]
    [ParameterSlider(Title = "Допуск по углу (рад)", Min = 0.01f, Max = 1.57f)]
    public float RotationTolerance = 0.1745f;

    [ShowInEditor]
    [ParameterFile]
    public string texturePath;

    [ShowInEditor]
    [Parameter(Title = "Ширина картинки шага", Group = "Изображение шага")]
    public int imageWidth = 400;

    [ShowInEditor]
    [Parameter(Title = "Высота картинки шага", Group = "Изображение шага")]
    public int imageHeight = 425;

    [ShowInEditor]
    [Parameter(Title = "Установка с помощью крана", Group = "VR Object Switch")]
    public bool isKran;

    [ShowInEditor]
    [Parameter(Title = "Магнитный кран", Group = "VR Object Switch")]
    [ParameterCondition(nameof(isKran), 1)]
    public Node CraneModel;

    [HideInEditor]
    public vec3 CraneInitialPosition = vec3.ZERO;

    [HideInEditor]
    public vec3 CraneOriginalPosition = vec3.ZERO;

    [HideInEditor]
    public vec3 CraneTargetPosition = vec3.ZERO;

    [ShowInEditor]
    [ParameterSlider(Title = "поднять кран", Group = "VR Object Switch")]
    [ParameterCondition(nameof(isKran), 1)]
    public Node buttonUp;

    [ShowInEditor]
    [ParameterSlider(Title = "опустить кран", Group = "VR Object Switch")]
    [ParameterCondition(nameof(isKran), 1)]
    public Node buttonDown;

    [ShowInEditor]
    [ParameterSlider(Title = "изначальное положение кнопки", Group = "VR Object Switch")]
    [ParameterCondition(nameof(isKran), 1)]
    public float ThresholdZ = 0.61f;

    [HideInEditor]
    public float ButtonUpInitialZ = 0.0f;

    [HideInEditor]
    public float ButtonDownInitialZ = 0.0f;

    [ShowInEditor]
    [Parameter(Title = "Пропуск шага", Group = "Skip Step")]
    public bool canBeSkipped = false;

    [ShowInEditor]
    [ParameterSlider(Title = "Перейти к шагу", Group = "Skip Step", Min = 0, Max = 100)]
    [ParameterCondition(nameof(canBeSkipped), 1)]
    public int skipToStepIndex = 0;

}

[Component(PropertyGuid = "29b31f7e73aeef3de90f401e9f0e44f33e490cf6")]
public class AssemblyGuide : Component
{
    [ShowInEditor]
    public AssemblyStep[] Steps = new AssemblyStep[0];

    public InfoWindow InfoWindowComponent;
    public TabletDisplay tabletDisplayComponent;
    private Test_key_j_and_k heightController;
    private VRObjectSwitch vRObjectSwitch;

    [ShowInEditor]
    private ObjectGui gui;

    [ShowInEditor]
    [Parameter(Title = "Ширина картинки по умолчанию", Group = "Изображение шага")]
    public int DefaultStepImageWidth = 400;

    [ShowInEditor]
    [Parameter(Title = "Высота картинки по умолчанию", Group = "Изображение шага")]
    public int DefaultStepImageHeight = 425;

    [ShowInEditor]
    [Parameter(Title = "Включить звук установки", Group = "Звук")]
    public bool EnableInstallSound = true;

    [ShowInEditor]
    [ParameterFile]
    public string InstallSoundPath = "Components/Sounds/install_sound.mp3";

    [ShowInEditor]
    [ParameterSlider(Title = "Громкость звука установки", Group = "Звук", Min = 0.0f, Max = 1.0f)]
    public float InstallSoundGain = 0.8f;

    public int currentStepIndex = -1;
    private Unigine.Object currentGhost = null;
    private vec4[] savedOriginalColors = null;
    private bool isFirstUpdate = true;

    [ShowInEditor]
    [ParameterSlider(Title = "Скорость опускания крана", Min = 0.1f, Max = 5.0f)]
    public float KranDescentSpeed = 1.0f;

    [ShowInEditor]
    [ParameterSlider(Title = "Подъем детали над посадочным местом", Min = 0.1f, Max = 2.0f)]
    public float CraneLiftOffset = 1f;

    [ShowInEditor]
    [ParameterSlider(Title = "Чувствительность кнопки крана", Min = 0.001f, Max = 0.1f)]
    public float CraneButtonPressDelta = 0.01f;


    [HideInEditor]
    private bool isCraneMovingToStart = false;
    [HideInEditor]
    private Material redGhostMaterial;

    [HideInEditor]
    private bool isCraneReturning = false;

    [HideInEditor]
    private bool isCraneReadyForControl = false;

    [HideInEditor]
    private int pendingStepIndexAfterCraneReturn = -1;

    [HideInEditor]
    private AssemblyStep currentCraneStep = null;

    [ShowInEditor]
    private Material GreenMaterial;

    private Gui realGui;
    private WidgetSprite stepImageSprite;
    private Image currentStepImage = null;
    private int currentStepImageDisplayWidth = 367;
    private int currentStepImageDisplayHeight = 425;
    private readonly List<SoundSource> activeInstallSounds = new List<SoundSource>();
    private bool IsDescendantOf(Node child, Node potentialAncestor)
    {
        if (child == null || potentialAncestor == null)
            return false;

        Node current = child;
        while (current != null)
        {
            if (current == potentialAncestor)
                return true;
            current = current.Parent;
        }

        return false;
    }

    private bool IsAttachedCraneStep(AssemblyStep step)
    {
        return step != null && step.isKran && step.SourceObject != null && step.CraneModel != null && IsDescendantOf(step.SourceObject, step.CraneModel);
    }

    void Init()
    {
        Material meshBase = Materials.FindManualMaterial("Unigine::mesh_base");
        redGhostMaterial = meshBase.Inherit();
        redGhostMaterial.SetParameterFloat4("albedo_color", new vec4(1.0f, 0.0f, 0.0f, 0.5f));
        redGhostMaterial.SetState("blend", 1);
        redGhostMaterial.SetState("depth_test", 1);
        redGhostMaterial.SetState("depth_write", 0);

        EnsureSoundPlayer();

        if (heightController == null)
            heightController = FindComponentInWorld<Test_key_j_and_k>();

        if (tabletDisplayComponent == null)
            tabletDisplayComponent = FindComponentInWorld<TabletDisplay>();

        if (InfoWindowComponent == null)
            InfoWindowComponent = FindComponentInWorld<InfoWindow>();

        if (Steps == null || Steps.Length == 0)
        {
            Log.Warning("AssemblyGuide: No steps defined!");
            return;
        }

        if (gui != null)
        {
            realGui = gui.GetGui();
            stepImageSprite = new WidgetSprite(realGui);
            realGui.AddChild(stepImageSprite, Gui.ALIGN_OVERLAP | Gui.ALIGN_CENTER);
        }

        foreach (var step in Steps)
        {
            if (step.SourceObject == null)
                continue;

            bool isAttachedCraneStep = IsAttachedCraneStep(step);

            if (step.TargetPosition == vec3.ZERO)
            {
                if (!isAttachedCraneStep)
                {
                    step.TargetPosition = step.SourceObject.WorldPosition;
                }
                else
                {
                    Log.Warning($"[AssemblyGuide] Для шага с краном '{step.Description}' не задан TargetPosition. Укажите его вручную в Steps -> TargetPosition.\n");
                }
            }

            step.InitialRotation = step.SourceObject.GetWorldRotation();

            if (isAttachedCraneStep)
            {
                step.SourceObject.WorldPosition = new vec3(step.TargetPosition.x, step.TargetPosition.y, step.TargetPosition.z + CraneLiftOffset);
            }
            else
            {
                step.SourceObject.WorldPosition = step.InitialPosition;
            }

            step.SourceObject.Enabled = false;
        }
    }

    void Update()
    {
        if (isFirstUpdate)
        {
            isFirstUpdate = false;
            GoToStep(0);
            return;
        }

        if (isCraneReturning)
        {
            if (currentCraneStep != null)
            {
                HandleCraneReturnToInitial(currentCraneStep);
            }
            else
            {
                foreach (var step in Steps)
                {
                    if (step.isKran && step.CraneModel != null && step.SourceObject != null)
                    {
                        HandleCraneReturnToInitial(step);
                        break;
                    }
                }
            }
            return;
        }

        if (currentStepIndex >= 0 && currentStepIndex < Steps.Length && currentGhost != null)
        {
            var step = Steps[currentStepIndex];

            if (step.isKran)
            {
                if (isCraneMovingToStart)
                {
                    HandleCraneDescentToObject(step);
                }
                else if (step.SourceObject != null && step.SourceObject.Enabled && !isCraneReturning)
                {
                    HandleKranMovement(step);
                }
            }
            else if (step.SourceObject != null)
            {
                if (Input.IsKeyDown(Input.KEY.I))
                {
                    step.SourceObject.WorldPosition = step.InitialPosition;
                    step.SourceObject.SetWorldRotation(step.InitialRotation);
                }

                var movable = step.SourceObject.GetComponent<VRTransformMovableObject>();
                if (movable != null && VRInteractionManager.IsGrabbed(movable))
                {
                    float distance = (step.SourceObject.WorldPosition - currentGhost.WorldPosition).Length;
                    bool isClose = distance < step.PositionTolerance;

                    vec4 targetColor = isClose
                        ? new vec4(1.0f, 0.1f, 0.1f, 0.9f)
                        : new vec4(1.0f, 0.0f, 0.0f, 0.5f);

                    int enabledAux = isClose ? 1 : 0;

                    for (int i = 0; i < currentGhost.NumSurfaces; i++)
                    {
                        currentGhost.SetMaterialParameterFloat4("albedo_color", targetColor, i);
                        currentGhost.SetMaterialState("auxiliary", enabledAux, i);
                    }
                }
            }
        }
    }

    private void HandleCraneDescentToObject(AssemblyStep step)
    {
        if (!isCraneMovingToStart || step.CraneModel == null)
            return;

        vec3 currentCranePos = step.CraneModel.WorldPosition;
        vec3 targetPos = step.CraneTargetPosition;

        if (Math.Abs(currentCranePos.z - targetPos.z) <= 0.01f)
        {
            isCraneMovingToStart = false;

            if (step.SourceObject != null)
            {
                step.SourceObject.WorldPosition = new vec3(
                    step.SourceObject.WorldPosition.x,
                    step.SourceObject.WorldPosition.y,
                    targetPos.z);
            }

            isCraneReadyForControl = true;
            return;
        }

        float deltaZ = KranDescentSpeed * Game.IFps;
        float newZ;

        if (currentCranePos.z > targetPos.z)
        {
            newZ = Math.Max(currentCranePos.z - deltaZ, targetPos.z);
        }
        else
        {
            newZ = Math.Min(currentCranePos.z + deltaZ, targetPos.z);
        }

        step.CraneModel.WorldPosition = new vec3(currentCranePos.x, currentCranePos.y, newZ);
    }

    private void HandleCraneReturnToInitial(AssemblyStep step)
    {
        if (!isCraneReturning)
            return;

        if (step.CraneModel == null)
        {
            isCraneReturning = false;
            currentCraneStep = null;
            return;
        }

        vec3 currentCranePos = step.CraneModel.WorldPosition;
        vec3 originalPos = step.CraneOriginalPosition;

        if (Math.Abs(currentCranePos.z - originalPos.z) <= 0.01f)
        {
            isCraneReturning = false;
            currentCraneStep = null;
            step.CraneModel.WorldPosition = originalPos;

            if (pendingStepIndexAfterCraneReturn >= 0)
            {
                int nextIndex = pendingStepIndexAfterCraneReturn;
                pendingStepIndexAfterCraneReturn = -1;
                GoToStep(nextIndex);
            }
            return;
        }

        float deltaZ = KranDescentSpeed * Game.IFps;
        float newZ;

        if (currentCranePos.z < originalPos.z)
        {
            newZ = Math.Min(currentCranePos.z + deltaZ, originalPos.z);
        }
        else
        {
            newZ = Math.Max(currentCranePos.z - deltaZ, originalPos.z);
        }

        step.CraneModel.WorldPosition = new vec3(currentCranePos.x, currentCranePos.y, newZ);
    }

    private bool IsCraneButtonActive(Node button, float initialZ, float thresholdZ)
    {
        if (button == null)
            return false;

        float currentZ = button.Position.z;

        if (initialZ <= thresholdZ)
            return currentZ <= initialZ - CraneButtonPressDelta;

        return currentZ <= thresholdZ;
    }

    private void HandleKranMovement(AssemblyStep step)
    {
        if (isCraneMovingToStart || isCraneReturning || !isCraneReadyForControl)
            return;

        bool isUpActive = false;
        bool isDownActive = false;

        if (step.buttonDown != null && vRObjectSwitch == null)
            vRObjectSwitch = step.buttonDown.GetComponent<VRObjectSwitch>();

        if (step.buttonUp != null)
            isUpActive = IsCraneButtonActive(step.buttonUp, step.ButtonUpInitialZ, step.ThresholdZ);

        if (step.buttonDown != null)
            isDownActive = IsCraneButtonActive(step.buttonDown, step.ButtonDownInitialZ, step.ThresholdZ);

        if (step.SourceObject == null || step.CraneModel == null)
            return;

        if (IsAttachedCraneStep(step))
        {
            vec3 cranePosition = step.CraneModel.WorldPosition;
            Vec3 attachedTarget = GetAdjustedTargetPosition(step);
            float deltaZ = KranDescentSpeed * Game.IFps;

            if (isUpActive && !isDownActive)
            {
                step.CraneModel.WorldPosition = new vec3(cranePosition.x, cranePosition.y, cranePosition.z + deltaZ);
                step.SourceObject.WorldPosition = new vec3(attachedTarget.x, attachedTarget.y, step.SourceObject.WorldPosition.z + deltaZ);
                return;
            }

            if (isDownActive && !isUpActive)
            {
                float predictedObjectZ = step.SourceObject.WorldPosition.z - deltaZ;

                if (predictedObjectZ <= attachedTarget.z + 0.01f)
                {
                    PlaceAttachedCraneObject(step, attachedTarget);
                    vRObjectSwitch?.ResetToInitialState();
                    isCraneReadyForControl = false;
                    isCraneReturning = true;
                    currentCraneStep = step;

                    // Автоматический пропуск шагов
                    if (step.canBeSkipped && step.skipToStepIndex > currentStepIndex + 1)
                    {
                        int targetStep = Math.Clamp(step.skipToStepIndex, 0, Steps.Length);
                        for (int i = currentStepIndex + 1; i < targetStep && i < Steps.Length; i++)
                        {
                            var stepToSkip = Steps[i];
                            if (stepToSkip.SourceObject != null)
                            {
                                if (!stepToSkip.SourceObject.Enabled)
                                    stepToSkip.SourceObject.Enabled = true;
                                SnapObjectToTargetPosition(stepToSkip.SourceObject, stepToSkip);
                                if (!stepToSkip.isKran)
                                    FixObjectInPlace(stepToSkip.SourceObject);
                                RestoreObjectColor(stepToSkip.SourceObject);
                            }
                        }
                        pendingStepIndexAfterCraneReturn = targetStep;
                    }
                    else
                    {
                        pendingStepIndexAfterCraneReturn = currentStepIndex + 1;
                    }
                    return;
                }

                step.CraneModel.WorldPosition = new vec3(cranePosition.x, cranePosition.y, cranePosition.z - deltaZ);
                step.SourceObject.WorldPosition = new vec3(attachedTarget.x, attachedTarget.y, predictedObjectZ);
            }
            return;
        }

        // Обычный кран (не attached)
        vec3 currentPosition = step.SourceObject.WorldPosition;
        vec3 currentCranePosition = step.CraneModel.WorldPosition;
        Vec3 adjustedTarget = GetAdjustedTargetPosition(step);

        if (isUpActive && !isDownActive)
        {
            float deltaZ = KranDescentSpeed * Game.IFps;
            float newObjectZ = currentPosition.z + deltaZ;
            float newCraneZ = currentCranePosition.z + deltaZ;

            step.SourceObject.WorldPosition = new vec3(adjustedTarget.x, adjustedTarget.y, newObjectZ);
            step.CraneModel.WorldPosition = new vec3(currentCranePosition.x, currentCranePosition.y, newCraneZ);
        }
        else if (isDownActive && !isUpActive)
        {
            float deltaZ = KranDescentSpeed * Game.IFps;
            float newObjectZ = currentPosition.z - deltaZ;
            float newCraneZ = currentCranePosition.z - deltaZ;

            if (newObjectZ <= adjustedTarget.z)
            {
                float finalDeltaZ = adjustedTarget.z - currentPosition.z;

                step.SourceObject.WorldPosition = new vec3(adjustedTarget.x, adjustedTarget.y, adjustedTarget.z);
                step.CraneModel.WorldPosition = new vec3(
                    currentCranePosition.x,
                    currentCranePosition.y,
                    currentCranePosition.z + finalDeltaZ);

                SnapAndAlignToTarget(step.SourceObject, step);
                FixObjectInPlace(step.SourceObject);
                PlayInstallSound(step.SourceObject.WorldPosition);
                vRObjectSwitch?.ResetToInitialState();

                isCraneReadyForControl = false;
                isCraneReturning = true;
                currentCraneStep = step;

                // Автоматический пропуск шагов
                if (step.canBeSkipped && step.skipToStepIndex > currentStepIndex + 1)
                {
                    int targetStep = Math.Clamp(step.skipToStepIndex, 0, Steps.Length);
                    for (int i = currentStepIndex + 1; i < targetStep && i < Steps.Length; i++)
                    {
                        var stepToSkip = Steps[i];
                        if (stepToSkip.SourceObject != null)
                        {
                            if (!stepToSkip.SourceObject.Enabled)
                                stepToSkip.SourceObject.Enabled = true;
                            SnapObjectToTargetPosition(stepToSkip.SourceObject, stepToSkip);
                            if (!stepToSkip.isKran)
                                FixObjectInPlace(stepToSkip.SourceObject);
                            RestoreObjectColor(stepToSkip.SourceObject);
                        }
                    }
                    pendingStepIndexAfterCraneReturn = targetStep;
                }
                else
                {
                    pendingStepIndexAfterCraneReturn = currentStepIndex + 1;
                }
                return;
            }

            step.SourceObject.WorldPosition = new vec3(adjustedTarget.x, adjustedTarget.y, newObjectZ);
            step.CraneModel.WorldPosition = new vec3(currentCranePosition.x, currentCranePosition.y, newCraneZ);
        }
    }

    private void GoToStep(int index)
    {
        if (currentStepIndex >= 0 && currentStepIndex < Steps.Length)
        {
            var prevStep = Steps[currentStepIndex];
            if (prevStep.SourceObject != null)
            {
                RestoreObjectColor(prevStep.SourceObject);
            }
        }

        if (currentGhost != null)
        {
            currentGhost.DeleteLater();
            currentGhost = null;
        }

        currentStepIndex = index;

        if (currentStepIndex >= Steps.Length)
        {
            SetInstructionText(" Сборка завершена!", "", DefaultStepImageWidth, DefaultStepImageHeight);
            if (currentStepImage != null)
            {
                currentStepImage.Dispose();
                currentStepImage = null;
            }
            stepImageSprite?.SetImage(null);
            return;
        }

        var currentStep = Steps[currentStepIndex];
        currentStepImageDisplayWidth = currentStep.imageWidth > 0
            ? currentStep.imageWidth
            : MathLib.Max(1, DefaultStepImageWidth);
        currentStepImageDisplayHeight = currentStep.imageHeight > 0
            ? currentStep.imageHeight
            : MathLib.Max(1, DefaultStepImageHeight);

        SetInstructionText(currentStep.Description, currentStep.texturePath, currentStepImageDisplayWidth, currentStepImageDisplayHeight);

        string stepImagePath = NormalizeAssetPath(currentStep.texturePath);

        if (!string.IsNullOrEmpty(stepImagePath))
        {
            try
            {
                if (currentStepImage != null)
                {
                    currentStepImage.Dispose();
                    currentStepImage = null;
                }

                currentStepImage = new Image(stepImagePath);
                stepImageSprite?.SetImage(currentStepImage);
                UpdateStepImageSpriteSize();
            }
            catch (Exception ex)
            {
                Log.Error($"AssemblyGuide: Failed to load image '{stepImagePath}': {ex.Message}");
                stepImageSprite?.SetImage(null);
            }
        }
        else
        {
            if (currentStepImage != null)
            {
                currentStepImage.Dispose();
                currentStepImage = null;
            }
            stepImageSprite?.SetImage(null);
        }

        if (currentStep.SourceObject == null)
            return;

        Vec3 adjustedTarget = GetAdjustedTargetPosition(currentStep);

        if (currentStep.isKran)
        {
            currentCraneStep = currentStep;
            currentStep.SourceObject.Enabled = true;

            if (currentStep.CraneModel != null)
            {
                currentStep.CraneOriginalPosition = currentStep.CraneModel.WorldPosition;
                currentStep.CraneInitialPosition = currentStep.CraneModel.WorldPosition;
            }

            currentStep.ButtonUpInitialZ = currentStep.buttonUp != null ? currentStep.buttonUp.Position.z : 0.0f;
            currentStep.ButtonDownInitialZ = currentStep.buttonDown != null ? currentStep.buttonDown.Position.z : 0.0f;

            var movable = currentStep.SourceObject.GetComponent<VRTransformMovableObject>();
            if (movable != null)
            {
                movable.Enabled = false;
            }

            if (IsAttachedCraneStep(currentStep))
            {
                currentStep.SourceObject.WorldPosition = new vec3(adjustedTarget.x, adjustedTarget.y, adjustedTarget.z + CraneLiftOffset);
                isCraneMovingToStart = false;
                isCraneReturning = false;
                isCraneReadyForControl = true;
            }
            else if (currentStep.CraneModel != null)
            {
                currentStep.CraneTargetPosition = currentStep.CraneModel.WorldPosition;
                currentStep.SourceObject.WorldPosition = new vec3(adjustedTarget.x, adjustedTarget.y, currentStep.InitialPosition.z);
                isCraneMovingToStart = false;
                isCraneReturning = false;
                isCraneReadyForControl = true;
            }
            else
            {
                currentStep.SourceObject.WorldPosition = currentStep.InitialPosition;
                isCraneMovingToStart = false;
                isCraneReturning = false;
                isCraneReadyForControl = true;
            }
        }
        else
        {
            currentStep.SourceObject.Enabled = true;
            currentStep.SourceObject.WorldPosition = currentStep.InitialPosition;
            MakeObjectGreen(currentStep.SourceObject);
            isCraneMovingToStart = false;
            isCraneReturning = false;
            isCraneReadyForControl = false;
        }

        CreateGhostObject(currentStep, adjustedTarget);
    }

    private void CreateGhostObject(AssemblyStep step, vec3 worldTargetPosition)
    {
        try
        {
            ObjectMeshStatic originalObject = step?.SourceObject;
            if (originalObject == null) return;

            Node clonedNode = originalObject.Clone();
            currentGhost = clonedNode as Unigine.Object;

            if (currentGhost != null)
            {
                Node parent = IsAttachedCraneStep(step) ? step.CraneModel?.Parent : originalObject.Parent;
                currentGhost.Parent = parent;

                vec3 localTargetPosition;
                if (parent == null)
                    localTargetPosition = worldTargetPosition;
                else
                    localTargetPosition = WorldToLocalPosition(parent.WorldTransform, worldTargetPosition);

                currentGhost.Enabled = true;
                currentGhost.Position = localTargetPosition;
                currentGhost.Name = $"{originalObject.Name}_TargetGhost";

                for (int i = 0; i < currentGhost.NumSurfaces; i++)
                {
                    currentGhost.SetMaterial(redGhostMaterial, i);
                }

                // Отключаем физику и коллизию
                Body body = currentGhost.ObjectBody;
                if (body != null)
                    body.Enabled = false;

                for (int i = 0; i < currentGhost.NumSurfaces; i++)
                    currentGhost.SetCollision(false, i);
            }
        }
        catch (Exception ex)
        {
            Log.ErrorLine($"AssemblyGuide: Error creating ghost object: {ex.Message}");
        }
    }
    private void PlaceAttachedCraneObject(AssemblyStep step, vec3 adjustedTarget)
    {
        if (step == null || step.SourceObject == null)
            return;

        try
        {
            Node clonedNode = step.SourceObject.Clone();
            Unigine.Object placedObject = clonedNode as Unigine.Object;
            if (placedObject != null)
            {
                Node staticParent = currentGhost != null ? currentGhost.Parent : step.CraneModel?.Parent;
                placedObject.Parent = staticParent;

                if (currentGhost != null)
                {
                    placedObject.WorldTransform = currentGhost.WorldTransform;
                }
                else
                {
                    placedObject.WorldPosition = adjustedTarget;
                }

                ObjectMeshStatic placedMesh = placedObject as ObjectMeshStatic;
                if (placedMesh != null)
                {
                    FixObjectInPlace(placedMesh);
                }

                PlayInstallSound(placedObject.WorldPosition);
            }

            step.SourceObject.Enabled = false;
        }
        catch (Exception ex)
        {
            Log.ErrorLine($"AssemblyGuide: Error placing crane object: {ex.Message}");
        }
    }

#if UNIGINE_DOUBLE
private vec3 WorldToLocalPosition(dmat4 parentWorldTransform, vec3 worldPos)
{
    dmat4 inv = MathLib.Invert(parentWorldTransform);
    dvec4 local = inv * new dvec4(worldPos, 1.0);
    return (vec3)local;
}
#else
    private vec3 WorldToLocalPosition(mat4 parentWorldTransform, vec3 worldPos)
    {
        mat4 inv = MathLib.Inverse(parentWorldTransform);
        vec4 local = inv * new vec4(worldPos, 1.0f);
        return local.xyz;
    }
#endif

    private void EnsureSoundPlayer()
    {
        if (Game.Player != null)
            return;

        PlayerSpectator player = new PlayerSpectator();
        player.Position = new vec3(0.0f, 0.0f, 2.0f);
        Game.Player = player;
        Log.Message("[AssemblyGuide] Player created for sound playback\n");
    }

    private string NormalizeAssetPath(string path)
    {
        if (string.IsNullOrEmpty(path))
            return "";

        string normalized = path.Replace('\\', '/');
        if (normalized.StartsWith("data/"))
            normalized = normalized.Substring(5);

        return normalized;
    }

    private void PlayInstallSound(Vec3 position)
    {
        if (!EnableInstallSound)
            return;

        EnsureSoundPlayer();

        string soundPath = NormalizeAssetPath(InstallSoundPath);
        if (string.IsNullOrEmpty(soundPath))
            return;

        try
        {
            SoundSource sound = new SoundSource(soundPath);
            if (sound == null)
            {
                Log.Warning("[AssemblyGuide] Failed to create SoundSource for install sound: {0}\n", soundPath);
                return;
            }

            sound.WorldPosition = position;
            sound.Gain = MathLib.Max(0.0f, InstallSoundGain);
            sound.Loop = 0;
            sound.SourceMask = 1;
            sound.MinDistance = 0.5f;
            sound.MaxDistance = 10.0f;

            activeInstallSounds.Add(sound);

            sound.Stop();
            Sound.RenderWorld(1);
            sound.Play();

            Log.Message("[AssemblyGuide] Install sound played: {0} at {1}\n", soundPath, position);
        }
        catch (Exception ex)
        {
            Log.Error("[AssemblyGuide] Install sound error: {0}\n", ex.Message);
        }
    }

    private void UpdateStepImageSpriteSize()
    {
        if (stepImageSprite == null)
            return;

        stepImageSprite.Width = MathLib.Max(1, currentStepImageDisplayWidth);
        stepImageSprite.Height = MathLib.Max(1, currentStepImageDisplayHeight);
    }

    private void MakeObjectGreen(ObjectMeshStatic obj)
    {
        int num = obj.NumSurfaces;
        savedOriginalColors = new vec4[num];

        for (int i = 0; i < num; i++)
        {
            try
            {
                savedOriginalColors[i] = obj.GetMaterialParameterFloat4("albedo_color", i);
                obj.SetMaterial(GreenMaterial, i);
            }
            catch
            {
                savedOriginalColors[i] = new vec4(1.0f, 1.0f, 1.0f, 1.0f);
            }
        }
    }

    private void RestoreObjectColor(ObjectMeshStatic obj)
    {
        if (savedOriginalColors == null || obj == null)
            return;

        int num = Math.Min(savedOriginalColors.Length, obj.NumSurfaces);
        for (int i = 0; i < num; i++)
        {
            try
            {
                obj.SetMaterialParameterFloat4("albedo_color", savedOriginalColors[i], i);
            }
            catch { }
        }

        savedOriginalColors = null;
    }

    private void SetInstructionText(string text, string imagePath = "", int imageWidth = -1, int imageHeight = -1)
    {
        InfoWindowComponent?.SetInstruction(text, imagePath, imageWidth, imageHeight, -1);
        tabletDisplayComponent?.SetInstructionText(text);
    }

    public bool IsObjectCurrentTarget(Unigine.Object obj, out AssemblyStep step)
    {
        step = null;
        if (currentStepIndex >= 0 && currentStepIndex < Steps.Length)
        {
            step = Steps[currentStepIndex];
            return step.SourceObject == obj;
        }
        return false;
    }

    public bool IsStepCompletedAtPosition(ObjectMeshStatic obj, AssemblyStep step)
    {
        if (obj == null || step == null || currentGhost == null || step.isKran)
            return false;

        float dist = (obj.WorldPosition - currentGhost.WorldPosition).Length;
        bool posOK = dist <= step.PositionTolerance;
        bool rotOK = AreObjectsAligned(obj, currentGhost, step.RotationTolerance);

        return posOK && rotOK;
    }

#if UNIGINE_DOUBLE
private bool AreLocalOrientationsAligned(Unigine.Object a, Unigine.Object b, double angleThresholdRadians = 0.1)
#else
    private bool AreLocalOrientationsAligned(Unigine.Object a, Unigine.Object b, float angleThresholdRadians = 0.1f)
#endif
    {
        if (a == null || b == null) return false;

        vec3 forwardA = (a.Transform * new vec4(0, 0, 1, 0)).xyz;
        vec3 forwardB = (b.Transform * new vec4(0, 0, 1, 0)).xyz;

        forwardA = MathLib.Normalize(forwardA);
        forwardB = MathLib.Normalize(forwardB);

        float dot = forwardA.x * forwardB.x + forwardA.y * forwardB.y + forwardA.z * forwardB.z;
        return dot >= Math.Cos(angleThresholdRadians);
    }

#if UNIGINE_DOUBLE
    private bool AreObjectsAligned(Unigine.Object a, Unigine.Object b, double angleThresholdRadians = 0.1)
    {
        if (a == null || b == null) return false;
        dvec3 forwardA = (a.WorldTransform * new dvec4(0, 0, 1, 0)).xyz;
        dvec3 forwardB = (b.WorldTransform * new dvec4(0, 0, 1, 0)).xyz;
        forwardA = MathLib.Normalize(forwardA);
        forwardB = MathLib.Normalize(forwardB);
        double dot = dvec3.Dot(forwardA, forwardB);
        return dot >= Math.Cos(angleThresholdRadians);
    }
#else
    private bool AreObjectsAligned(Unigine.Object a, Unigine.Object b, float angleThresholdRadians = 0.1f)
    {
        if (a == null || b == null) return false;
        vec3 forwardA = (a.WorldTransform * new vec4(0, 0, 1, 0)).xyz;
        vec3 forwardB = (b.WorldTransform * new vec4(0, 0, 1, 0)).xyz;
        forwardA = MathLib.Normalize(forwardA);
        forwardB = MathLib.Normalize(forwardB);
        float dot = forwardA.x * forwardB.x + forwardA.y * forwardB.y + forwardA.z * forwardB.z;
        return dot >= Math.Cos(angleThresholdRadians);
    }
#endif

    private void SnapAndAlignToTarget(ObjectMeshStatic obj, AssemblyStep step)
    {
        if (obj == null || currentGhost == null)
            return;

        obj.WorldTransform = currentGhost.WorldTransform;
    }

    public void CompleteCurrentStep(ObjectMeshStatic obj)
    {
        if (currentStepIndex < 0 || currentStepIndex >= Steps.Length)
            return;

        var step = Steps[currentStepIndex];
        if (step.SourceObject != obj || step.isKran)
            return;

        SnapAndAlignToTarget(obj, step);
        FixObjectInPlace(obj);
        PlayInstallSound(obj.WorldPosition);

        if (step.canBeSkipped && step.skipToStepIndex > currentStepIndex + 1)
        {
            int targetStep = Math.Clamp(step.skipToStepIndex, 0, Steps.Length);

            for (int i = currentStepIndex + 1; i < targetStep && i < Steps.Length; i++)
            {
                var stepToSkip = Steps[i];
                if (stepToSkip.SourceObject != null)
                {
                    if (!stepToSkip.SourceObject.Enabled)
                        stepToSkip.SourceObject.Enabled = true;

                    SnapObjectToTargetPosition(stepToSkip.SourceObject, stepToSkip);

                    if (!stepToSkip.isKran)
                        FixObjectInPlace(stepToSkip.SourceObject);

                    RestoreObjectColor(stepToSkip.SourceObject);
                }
            }

            GoToStep(targetStep);
        }
        else
        {
            GoToStep(currentStepIndex + 1);
        }
    }

    private void FixObjectInPlace(ObjectMeshStatic obj)
    {
        if (obj == null)
            return;

        var movable = obj.GetComponent<VRTransformMovableObject>();
        if (movable != null)
        {
            movable.Enabled = false;
        }

        var body = obj.ObjectBody;
        if (body != null)
        {
            body.Enabled = false;
        }

        var bodyRigid = obj.BodyRigid;
        if (bodyRigid != null)
        {
            bodyRigid.LinearVelocity = vec3.ZERO;
            bodyRigid.AngularVelocity = vec3.ZERO;
        }

        Log.MessageLine($"Object '{obj.Name}' fixed in place.");
    }

    private Vec3 GetAdjustedTargetPosition(AssemblyStep step)
    {
        Vec3 adjusted = step.TargetPosition;

        if (heightController != null)
        {
            adjusted.z += (Scalar)heightController.DeltaZ;
            Log.Message($"[DEBUG] Adjusting target Z: {step.TargetPosition.z} + {heightController.DeltaZ} = {adjusted.z}");
        }
        return adjusted;
    }

    void Shutdown()
    {
        if (currentGhost != null)
        {
            currentGhost.DeleteLater();
            currentGhost = null;
        }

        if (currentStepImage != null)
        {
            try
            {
                currentStepImage.Dispose();
            }
            catch { }
            currentStepImage = null;
        }

        if (stepImageSprite != null && realGui != null && !realGui.IsDeleted)
        {
            stepImageSprite.DeleteLater();
        }
        stepImageSprite = null;
    }

    private void SnapObjectToTargetPosition(ObjectMeshStatic obj, AssemblyStep step)
    {
        if (obj == null) return;

        Vec3 targetWorldPos = GetAdjustedTargetPosition(step);
        obj.WorldPosition = targetWorldPos;

        try
        {
            Node clonedNode = obj.Clone();
            Unigine.Object tempGhost = clonedNode as Unigine.Object;
            if (tempGhost != null)
            {
                tempGhost.WorldPosition = targetWorldPos;
                obj.WorldTransform = tempGhost.WorldTransform;
                tempGhost.DeleteLater();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"SnapObjectToTargetPosition ошибка: {ex.Message}");
        }
    }


}
