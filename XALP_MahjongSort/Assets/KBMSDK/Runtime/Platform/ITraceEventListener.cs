using System;
using System.Collections.Generic;
using UnityEngine;

public enum ESLGResourcePointType
{
    Unknown,
    Local,
    Share,
}

public abstract class ITraceEventListener
{
    public void Init()
    {
        OnInit();
    }
    
    public virtual void OnInit()
    {
        
    }

    public void Dispose()
    {
        OnDispose();
    }
    
    public virtual void OnDispose()
    {
           
    }

    public virtual Dictionary<string, object> GetDynamicSuperProperties()
    {
        return new Dictionary<string, object>();
    }
    
    public void Update()
    {
        OnUpdate();
    }
    
    public virtual void OnUpdate()
    {
        
    }
}
