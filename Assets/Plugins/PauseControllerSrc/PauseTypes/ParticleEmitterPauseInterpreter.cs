using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000009 RID: 9
	public struct ParticleEmitterPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002840 File Offset: 0x00000A40
		public ParticleEmitterPauseInterpreter(ParticleEmitter component)
		{
			if (component)
			{
				this.myParticleSystem = component;
				this.myName = component.gameObject.name + " " + typeof(ParticleEmitter).ToString();
			}
			else
			{
				this.myParticleSystem = null;
				this.myName = "";
				Debug.LogWarning("ParticleEmitterPauseInterpreter, ParticleEmitter missing");
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000219F File Offset: 0x0000039F
		public string GetName()
		{
			return this.myName;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000028AC File Offset: 0x00000AAC
		public bool IsValid()
		{
			if (!this.myParticleSystem)
			{
				Debug.LogWarning(this.GetName() + " particle emitter missing");
				return false;
			}
			return true;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000021A7 File Offset: 0x000003A7
		public bool ShouldPause()
		{
			return this.myParticleSystem.enabled;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000021B4 File Offset: 0x000003B4
		public void Pause()
		{
			this.myParticleSystem.enabled = false;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000021C2 File Offset: 0x000003C2
		public void Unpause()
		{
			this.myParticleSystem.enabled = true;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000028E4 File Offset: 0x00000AE4
		public override bool Equals(object obj)
		{
			return typeof(ParticleEmitterPauseInterpreter) == obj.GetType() && ((ParticleEmitterPauseInterpreter)obj).myParticleSystem == this.myParticleSystem;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000021D0 File Offset: 0x000003D0
		public override int GetHashCode()
		{
			return this.myParticleSystem.GetHashCode();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000021DD File Offset: 0x000003DD
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
		}

		// Token: 0x0400000E RID: 14
		private ParticleEmitter myParticleSystem;

		// Token: 0x0400000F RID: 15
		private string myName;
	}
}
