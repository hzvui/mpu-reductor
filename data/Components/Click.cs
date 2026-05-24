using System.Collections;
using System.Collections.Generic;
using Unigine;
using System;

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

[Component(PropertyGuid = "4de6e7517aa0258fb9fdb88c1b0fe5800daca441")]
public class Click : Component
{
    public float distance = 100.0f; 
    [ParameterMask(MaskType = ParameterMaskAttribute.TYPE.INTERSECTION)]
    public int mask = 1;

    private WidgetLabel label = null;

    private AssemblyGuide assemblyGuide;

    private Unigine.Object grabbedObject = null; 
    private bool isObjectGrabbed = false; 
    private float grabDistance = 0.0f; 

    // Вращение
    private float rotationSpeed = 0.5f; 
    private ivec2 previousMousePosition; 

    void Init()
    {
        Input.MouseHandle = Input.MOUSE_HANDLE.SOFT;
        assemblyGuide = FindComponentInWorld<AssemblyGuide>();
        label = new WidgetLabel(Gui.GetCurrent());
        label.FontSize = 30;
        label.FontOutline = 1;
        Gui.GetCurrent().AddChild(label, Gui.ALIGN_OVERLAP);

        previousMousePosition = Input.MousePosition;
    }
    
    void Update()
    {
        Vec3 firstPoint = Game.Player.WorldPosition; 
        ivec2 mouse_coord = Input.MousePosition; 
        Vec3 secondPoint = firstPoint + Game.Player.GetDirectionFromMainWindow(mouse_coord.x, mouse_coord.y) * distance; 
        
        Unigine.Object hitObject = World.GetIntersection(firstPoint, secondPoint, mask);
        
        if (hitObject != null && hitObject.Name != "ground_plane")
        {
            label.Text = hitObject.Name; 	
        }
        else
        {
            label.Text = ""; 
        }	
		
        HandleGrabInteraction(hitObject);
		
        if (isObjectGrabbed && grabbedObject != null)
        {
            UpdateGrabbedObjectPosition();
        }
		
        if (Input.IsMouseButtonPressed(Input.MOUSE_BUTTON.RIGHT))
        {
            ivec2 currentMousePosition = Input.MousePosition;
            ivec2 delta = currentMousePosition - previousMousePosition;
            RotateObject(delta);
            previousMousePosition = currentMousePosition;		
        }
        else
        {
            previousMousePosition = Input.MousePosition;
        }

        label.SetPosition(WindowManager.MainWindow.Gui.MouseX + 25, WindowManager.MainWindow.Gui.MouseY + 25);
    }

    private void HandleGrabInteraction(Unigine.Object hitObject)
    {
    }

    private void GrabObject(Unigine.Object obj)
    {
        grabbedObject = obj;
        isObjectGrabbed = true;
        
        grabDistance = (float)(obj.WorldPosition - Game.Player.WorldPosition).Length;
        
        Body body = grabbedObject.ObjectBody;
        if (body != null)
        {
            body.Frozen = true;
        }
        
        Log.MessageLine($"Object grabbed: {grabbedObject.Name}");
    }

    private void ReleaseObject()
    {
        if (grabbedObject != null)
        {
            Body body = grabbedObject.ObjectBody;
            if (body != null)
            {
                body.Frozen = false;
            }

            Log.MessageLine($"Object released: {grabbedObject.Name}");
        }

        grabbedObject = null;
        isObjectGrabbed = false;
    }

    private void UpdateGrabbedObjectPosition()
    {
        if (grabbedObject == null) return;
        
        Vec3 cameraPos = Game.Player.WorldPosition;
        Vec3 cameraDir = Game.Player.GetDirection();
        
        Vec3 targetPosition = cameraPos + cameraDir * grabDistance;
        Vec3 currentPosition = grabbedObject.WorldPosition;
        Vec3 newPosition = currentPosition + (targetPosition - currentPosition) * 2.0f * Game.IFps;
        
        SnapAndAlign(grabbedObject, ref newPosition);

        grabbedObject.WorldPosition = newPosition;

        // Опционально: вывод координат
        if (Engine.Frame % 10 == 0)
        {
            Log.MessageLine($"{grabbedObject.Name} rotation: {grabbedObject.GetWorldRotation().Euler * 180/Math.PI}");
        }
    }

    private bool AreObjectsAligned(Unigine.Object a, Unigine.Object b, double angleThreshold = 0.1)
    {
// #if UNIGINE_DOUBLE
        dvec3 forwardA = (a.WorldTransform * new dvec4(0, 0, 1, 0)).xyz;
        dvec3 forwardB = (b.WorldTransform * new dvec4(0, 0, 1, 0)).xyz;
        forwardA.Normalize();
        forwardB.Normalize();
        double dot = forwardA.x * forwardB.x + forwardA.y * forwardB.y + forwardA.z * forwardB.z;
        return dot > Math.Cos(angleThreshold);
// #else
//         Vec3 forwardA = a.WorldTransform.TransformVector(new Vec3(0, 0, 1)).Normalize();
//         Vec3 forwardB = b.WorldTransform.TransformVector(new Vec3(0, 0, 1)).Normalize();
//         float dot = forwardA.x * forwardB.x + forwardA.y * forwardB.y + forwardA.z * forwardB.z;
//         return dot > Math.Cos(angleThreshold);
// #endif
    }

    private void SnapAndAlign(Unigine.Object obj, ref Vec3 newPosition)
    {
        float snapDistance = 0.5f;
        Vec3 snappedPosition = newPosition;

        World.FindNodes((node, level) =>
        {
            Unigine.Object other = node as Unigine.Object;
            if (other == null || other == obj) return;

#if UNIGINE_DOUBLE
            dvec3 delta = other.WorldPosition - (dvec3)snappedPosition;
            if (delta.Length < snapDistance && AreObjectsAligned(obj, other))
            {
                snappedPosition = (Vec3)other.WorldPosition;
                obj.WorldTransform = other.WorldTransform;
            }
#else
            Vec3 delta = other.WorldPosition - snappedPosition;
            if (delta.Length < snapDistance && AreObjectsAligned(obj, other))
            {
                snappedPosition = other.WorldPosition;
                obj.WorldTransform = other.WorldTransform;
            }
#endif
        });

        newPosition = snappedPosition;
    }

    private void RotateObject(ivec2 delta)
    {
        if (grabbedObject == null) return;

        float deltaYaw = -delta.x * rotationSpeed; 
        float deltaPitch = -delta.y * rotationSpeed; 

        grabbedObject.Rotate(0, 0, deltaYaw);  
        grabbedObject.Rotate(deltaPitch, 0, 0); 
    }

	public bool IsObjectGrabbed(Unigine.Object obj)
	{
		return isObjectGrabbed && grabbedObject == obj;
	}

	public void ForceReleaseObject()
	{
		if (isObjectGrabbed && grabbedObject != null)
		{
			ReleaseObject(); // вызывает внутренний Release
		}
	}
    
    void Shutdown()
    {
    }
}