using System;

namespace EleckTek.PauseTypes
{
	// Token: 0x0200000A RID: 10
	public enum ActiveFilterMask
	{
		// Token: 0x04000011 RID: 17
		LayerFilter = 1,
		// Token: 0x04000012 RID: 18
		TagsFilter,
		// Token: 0x04000013 RID: 19
		GameObjectsFilter = 4,
		// Token: 0x04000014 RID: 20
		BehaviourFilter = 8,
		// Token: 0x04000015 RID: 21
		CustomFilter = 16,
		// Token: 0x04000016 RID: 22
		AdvanceOptions = 32
	}
}
