using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class GameObjectAttributes
	{
		// Token: 0x0400002F RID: 47
		public GameObject gameObject;

		// Token: 0x04000030 RID: 48
		public GameObjectAttributes.PausingAffects affects;

		// Token: 0x02000015 RID: 21
		public enum PausingAffects
		{
			// Token: 0x0400004D RID: 77
			TheGameObject,
			// Token: 0x0400004E RID: 78
			GameObjectAndChildren,
			// Token: 0x0400004F RID: 79
			RootAndChildren
		}
	}
}
