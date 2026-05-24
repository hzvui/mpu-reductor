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
using System.Collections;
using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "ca2d39d48695fe3a4463a06462e7de03ae3bbf2a")]
public class Test_key_j_and_k : Component
{
    [ShowInEditor]
    [ParameterSlider(Title = "Elevator Node", Group = "VR Object Switch")]
    public Node elevator;

    [ShowInEditor]
    [ParameterSlider(Title = "Верхняя позиция элеватора (Z)", Group = "VR Object Switch", Min = -10.0f, Max = 10.0f)]
    public float maxZ = 5.0f;

    [ShowInEditor]
    [ParameterSlider(Title = "Нижняя позиция элеватора (Z)", Group = "VR Object Switch", Min = -10.0f, Max = 10.0f)]
    public float minZ = 0.0f;

    [ShowInEditor]
    [ParameterSlider(Title = "поднять конструкцию", Group = "VR Object Switch")]
    public Node buttonUp;

    [ShowInEditor]
    [ParameterSlider(Title = "опустить конструкцию", Group = "VR Object Switch")]
    public Node buttonDown;

    [ShowInEditor]
    [Parameter(Title = "Крутить по часовой", Group = "Rotation Control")]
    public Node buttonRotateClockwise;

    [ShowInEditor]
    [Parameter(Title = "Крутить против часовой", Group = "Rotation Control")]
    public Node buttonRotateCounterClockwise;

    [ShowInEditor]
    [Parameter(Title = "Нода для вращения", Group = "Rotation Control")]
    public Node rotationNode;

    [ShowInEditor]
    [ParameterSlider(Title = "Скорость вращения (град/с)", Group = "Rotation Control", Min = 1.0f, Max = 180.0f)]
    private Scalar rotationSpeed = 45.0f;

    [ShowInEditor]
    [ParameterSlider(Title = "изначальное положение кнопки", Group = "VR Object Switch")]
    public float ThresholdZ = 0.61f;

    [ShowInEditor]
    [ParameterSlider(Title = "Move Speed", Group = "Height Control", Min = 0.1f)]
    private Scalar moveSpeed = 2.0f;

    [ShowInEditor]
    [ParameterSlider(Title = "Move Smoothness", Group = "Height Control", Min = 0.0f, Max = 1.0f)]
    private Scalar smoothness = 0.1f;

    private Vec3 targetPosition;
    private bool isMoving = false;

    [ShowInEditor]
    public Scalar DeltaZ { get; private set; } = 0;
    private Vec3 initialPosition;

    private AssemblyGuide assemblyGuide;

    protected override void OnReady()
    {
        initialPosition = node.Position;
        targetPosition = node.Position;
        DeltaZ = 0;

        if (maxZ <= minZ)
        {
            maxZ = initialPosition.z + 2.0f;
            minZ = initialPosition.z - 0.5f;
            Log.MessageLine("Test_key_j_and_k: Height limits auto-set to [{0}, {1}]", minZ, maxZ);
        }
    }

    private void Update()
    {
        assemblyGuide = FindComponentInWorld<AssemblyGuide>();
        if (assemblyGuide == null)
        {
            Log.Warning("Test_key_j_and_k: AssemblyGuide not found!");
        }

        HandleButtonInput();
        SmoothMove();
        DeltaZ = node.Position.z - initialPosition.z;
    }

    private void HandleButtonInput()
    {
        bool isUpActive = IsButtonPressed(buttonUp);
        bool isDownActive = IsButtonPressed(buttonDown);
        bool isRotateClockwiseActive = IsButtonPressed(buttonRotateClockwise);
        bool isRotateCounterClockwiseActive = IsButtonPressed(buttonRotateCounterClockwise);

        if (isUpActive && !isDownActive)
        {
            Scalar proposedZ = targetPosition.z + moveSpeed * Game.IFps;
            if (proposedZ <= maxZ)
            {
                targetPosition.z = proposedZ;
                ResetCurrentStepObjectToInitial();
                isMoving = true;
            }
        }
        else if (isDownActive && !isUpActive)
        {
            Scalar proposedZ = targetPosition.z - moveSpeed * Game.IFps;
            if (proposedZ >= minZ)
            {
                targetPosition.z = proposedZ;
                ResetCurrentStepObjectToInitial();
                isMoving = true;
            }
        }

        if (isRotateClockwiseActive && !isRotateCounterClockwiseActive)
        {
            RotateTarget(-(float)rotationSpeed * Game.IFps);
        }
        else if (isRotateCounterClockwiseActive && !isRotateClockwiseActive)
        {
            RotateTarget((float)rotationSpeed * Game.IFps);
        }
    }

    private bool IsButtonPressed(Node button)
    {
        return button != null && button.Position.z <= ThresholdZ;
    }

    private void ResetCurrentStepObjectToInitial()
    {
        if (assemblyGuide == null)
            return;

        if (assemblyGuide.currentStepIndex < 0 || assemblyGuide.currentStepIndex >= assemblyGuide.Steps.Length)
            return;

        var currentStep = assemblyGuide.Steps[assemblyGuide.currentStepIndex];
        if (currentStep != null && currentStep.SourceObject != null)
        {
            currentStep.SourceObject.WorldPosition = currentStep.InitialPosition;
        }
    }

    private void RotateTarget(float deltaAngleDegrees)
    {
        Node target = rotationNode ?? node;
        if (target == null)
            return;

        target.Rotate(0.0f, 0.0f, deltaAngleDegrees);
    }

    private void SmoothMove()
    {
        if (!isMoving)
            return;

        Vec3 currentPos = node.Position;
        Scalar newZ = MathLib.Lerp(currentPos.z, targetPosition.z, smoothness);
        node.Position = new Vec3(currentPos.x, currentPos.y, newZ);

        if (elevator != null)
        {
            Vec3 elevatorCurrentPos = elevator.Position;
            Scalar targetElevatorZ = targetPosition.z - 0.15f;
            Scalar clampedElevatorZ = MathLib.Clamp(targetElevatorZ, minZ - 0.15f, maxZ - 0.15f);
            Scalar elevatorNewZ = MathLib.Lerp(elevatorCurrentPos.z, clampedElevatorZ, smoothness);
            elevator.Position = new Vec3(elevatorCurrentPos.x, elevatorCurrentPos.y, elevatorNewZ);
        }

        if (Math.Abs(node.Position.z - targetPosition.z) < 0.001f)
        {
            node.Position = new Vec3(node.Position.x, node.Position.y, targetPosition.z);

            if (elevator != null)
            {
                Vec3 elevatorPos = elevator.Position;
                Scalar clampedElevatorZ = MathLib.Clamp(targetPosition.z - 0.15f, minZ - 0.15f, maxZ - 0.15f);
                elevator.Position = new Vec3(elevatorPos.x, elevatorPos.y, clampedElevatorZ);
            }

            isMoving = false;
        }
    }
}
