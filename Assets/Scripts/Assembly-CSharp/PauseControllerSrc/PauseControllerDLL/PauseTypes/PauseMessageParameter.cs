using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x0200000F RID: 15
	public struct PauseMessageParameter
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00002277 File Offset: 0x00000477
		public PauseMessageParameter(PauseController pause, UnityEngine.Object the_object_data)
		{
			this.pause_controller = pause;
			this.object_data = the_object_data;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002287 File Offset: 0x00000487
		public PauseController PauseController
		{
			get
			{
				return this.pause_controller;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000228F File Offset: 0x0000048F
		public UnityEngine.Object ObjectData
		{
			get
			{
				return this.object_data;
			}
		}

		// Token: 0x0400002D RID: 45
		private PauseController pause_controller;

		// Token: 0x0400002E RID: 46
		private UnityEngine.Object object_data;
	}
}
