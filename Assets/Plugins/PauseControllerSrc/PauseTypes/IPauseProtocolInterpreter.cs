using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000003 RID: 3
	public interface IPauseProtocolInterpreter
	{
		// Token: 0x06000005 RID: 5
		bool ShouldPause();

		// Token: 0x06000006 RID: 6
		void Pause();

		// Token: 0x06000007 RID: 7
		void Unpause();

		// Token: 0x06000008 RID: 8
		void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options);

		// Token: 0x06000009 RID: 9
		bool IsValid();

		// Token: 0x0600000A RID: 10
		string GetName();

		// Token: 0x0600000B RID: 11
		bool Equals(object obj);

		// Token: 0x0600000C RID: 12
		int GetHashCode();
	}
}
