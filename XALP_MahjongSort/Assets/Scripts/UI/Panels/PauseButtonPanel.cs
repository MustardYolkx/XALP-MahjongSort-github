using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class PauseButtonPanel : BasePanel
{

    public override UILayer Layer => UILayer.PopUp;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
}
