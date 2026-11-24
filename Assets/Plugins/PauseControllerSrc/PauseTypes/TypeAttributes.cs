using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class TypeAttributes
	{
		// Token: 0x04000031 RID: 49
		public UnityEngine.Object script;

		// Token: 0x04000032 RID: 50
		public TypeAttributes.PausingAffects affects;

		// Token: 0x02000016 RID: 22
		public enum PausingAffects
		{
			// Token: 0x04000051 RID: 81
			JustThisBehaviour,
			// Token: 0x04000052 RID: 82
			TheGameObject,
			// Token: 0x04000053 RID: 83
			GameObjectAndChildren,
			// Token: 0x04000054 RID: 84
			RootAndChildren
		}
	}
}
