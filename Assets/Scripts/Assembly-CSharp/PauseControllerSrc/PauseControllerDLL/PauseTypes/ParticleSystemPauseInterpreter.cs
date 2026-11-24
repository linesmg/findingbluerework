using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000008 RID: 8
	public struct ParticleSystemPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x06000030 RID: 48 RVA: 0x0000275C File Offset: 0x0000095C
		public ParticleSystemPauseInterpreter(ParticleSystem component)
		{
			if (component)
			{
				this.myParticleSystem = component;
				this.myName = component.gameObject.name + " " + this.myParticleSystem.GetType().ToString();
			}
			else
			{
				this.myParticleSystem = null;
				this.myName = "";
				Debug.LogWarning("ParticleSystemPauseInterpreter, ParticleSystem missing");
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002161 File Offset: 0x00000361
		public string GetName()
		{
			return this.myName;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000027C8 File Offset: 0x000009C8
		public bool IsValid()
		{
			if (!this.myParticleSystem)
			{
				Debug.LogWarning(this.GetName() + " particle system missing");
				return false;
			}
			return true;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002169 File Offset: 0x00000369
		public bool ShouldPause()
		{
			return this.myParticleSystem.isPlaying;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002176 File Offset: 0x00000376
		public void Pause()
		{
			this.myParticleSystem.Pause();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002183 File Offset: 0x00000383
		public void Unpause()
		{
			this.myParticleSystem.Play();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002800 File Offset: 0x00000A00
		public override bool Equals(object obj)
		{
			if (typeof(ParticleSystemPauseInterpreter) == obj.GetType())
			{
				ParticleSystemPauseInterpreter particleSystemPauseInterpreter = (ParticleSystemPauseInterpreter)obj;
				return this.myParticleSystem == particleSystemPauseInterpreter.myParticleSystem;
			}
			return false;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002190 File Offset: 0x00000390
		public override int GetHashCode()
		{
			return this.myParticleSystem.GetHashCode();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000219D File Offset: 0x0000039D
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
		}

		// Token: 0x0400000C RID: 12
		private ParticleSystem myParticleSystem;

		// Token: 0x0400000D RID: 13
		private string myName;
	}
}
