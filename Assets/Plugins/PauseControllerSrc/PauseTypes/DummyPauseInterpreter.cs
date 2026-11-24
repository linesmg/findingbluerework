using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000004 RID: 4
	internal struct DummyPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		public bool IsValid()
		{
			return true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002053 File Offset: 0x00000253
		public string GetName()
		{
			return "Dummy";
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000205A File Offset: 0x0000025A
		public void Pause()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000205C File Offset: 0x0000025C
		public void Unpause()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000205E File Offset: 0x0000025E
		public bool ShouldPause()
		{
			return false;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002061 File Offset: 0x00000261
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002063 File Offset: 0x00000263
		public override bool Equals(object obj)
		{
			return obj != null && typeof(DummyPauseInterpreter) == obj.GetType();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002080 File Offset: 0x00000280
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
