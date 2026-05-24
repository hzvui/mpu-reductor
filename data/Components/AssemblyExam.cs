using System.Collections;
using System.Collections.Generic;
using Unigine;
using System;

[Serializable]
public class AssemblyStepExam
{
	public ObjectMeshStatic SourceObject;
    public vec3 InitialPosition = vec3.ZERO;
	public vec3 TargetPosition = vec3.ZERO;
}

[Component(PropertyGuid = "0c4653fddf30573f7f0267c7f4a513efe924cfe3")]
public class AssemblyExam : Component
{
	[ShowInEditor]
    public AssemblyStepExam[] Steps = new AssemblyStepExam[0];
	void Init()
	{
		if (Steps == null || Steps.Length == 0)
        {
            Log.Warning("AssemblyGuide: No steps defined!");
            return;
        }
		// Инициализация объектов шагов
        foreach (var step in Steps)
        {
            if (step.SourceObject != null)
            {
				step.TargetPosition = step.SourceObject.WorldPosition;
                step.SourceObject.WorldPosition = step.InitialPosition;
                step.SourceObject.Enabled = true;
            }
        }
	}
	
	void Update()
	{
		// write here code to be called before updating each render frame
		
	}

	public void SetPosToClone(Node clone, Node selected)
	{
		foreach (var step in Steps)
		{
			if(selected == step.SourceObject)
				clone.WorldPosition = step.TargetPosition;
		}
	}
}