using System;
using EleckTek;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class PauseCustomFilter : MonoBehaviour
{
	// Token: 0x06000069 RID: 105 RVA: 0x00002375 File Offset: 0x00000575
	public virtual bool ShouldFilterThisObject(GameObject gameObj, PauseController pause_controller, UnityEngine.Object object_data)
	{
		return true;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00002378 File Offset: 0x00000578
	public virtual bool FilterBehaviour(Component component, PauseController pause_controller, UnityEngine.Object object_data)
	{
		return true;
	}
}
