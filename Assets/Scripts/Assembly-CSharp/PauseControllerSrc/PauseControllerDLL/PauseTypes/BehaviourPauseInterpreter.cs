using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000005 RID: 5
	internal struct BehaviourPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002388 File Offset: 0x00000588
		public BehaviourPauseInterpreter(Behaviour a_behaviour)
		{
			if (a_behaviour)
			{
				this.myBehaviour = a_behaviour;
				this.myName = this.myBehaviour.gameObject.name + " " + a_behaviour.GetType().ToString();
			}
			else
			{
				this.myBehaviour = null;
				this.myName = null;
				Debug.LogWarning("Invalid, missing bahaviour");
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002092 File Offset: 0x00000292
		public string GetName()
		{
			return this.myName;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023F0 File Offset: 0x000005F0
		public bool IsValid()
		{
			if (!this.myBehaviour)
			{
				Debug.LogWarning(this.myName + " is invalid");
				return false;
			}
			return true;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000209A File Offset: 0x0000029A
		public bool ShouldPause()
		{
			return this.myBehaviour && this.myBehaviour.enabled;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020B9 File Offset: 0x000002B9
		public void Unpause()
		{
			this.myBehaviour.enabled = true;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020C7 File Offset: 0x000002C7
		public void Pause()
		{
			this.myBehaviour.enabled = false;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002428 File Offset: 0x00000628
		public override bool Equals(object obj)
		{
			return typeof(BehaviourPauseInterpreter) == obj.GetType() && ((BehaviourPauseInterpreter)obj).myBehaviour == this.myBehaviour;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000020D5 File Offset: 0x000002D5
		public override int GetHashCode()
		{
			return this.myBehaviour.GetHashCode();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000020E2 File Offset: 0x000002E2
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
			this.myBehaviour.SendMessage(message, parameter, options);
		}

		// Token: 0x04000001 RID: 1
		private Behaviour myBehaviour;

		// Token: 0x04000002 RID: 2
		private string myName;
	}
}
