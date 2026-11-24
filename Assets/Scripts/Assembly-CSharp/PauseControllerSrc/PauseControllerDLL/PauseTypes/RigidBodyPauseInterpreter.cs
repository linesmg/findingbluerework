using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000007 RID: 7
	internal struct RigidBodyPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002560 File Offset: 0x00000760
		public RigidBodyPauseInterpreter(Rigidbody a_rigidbody)
		{
			if (a_rigidbody)
			{
				this.myRigidbody = a_rigidbody;
				this.myVelocity = Vector3.zero;
				this.myAngleVelocity = Vector3.zero;
				this.myName = a_rigidbody.gameObject.name + " " + typeof(Rigidbody).ToString();
				this.orginalConstraints = RigidbodyConstraints.None;
				this.originalKinematic = false;
			}
			else
			{
				this.myRigidbody = null;
				this.myVelocity = Vector3.zero;
				this.myAngleVelocity = Vector3.zero;
				this.myName = "";
				this.orginalConstraints = RigidbodyConstraints.None;
				this.originalKinematic = false;
				Debug.LogWarning("PauseProtocolRigidBody, Rigidbody missing");
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002147 File Offset: 0x00000347
		public string GetName()
		{
			return this.myName;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002614 File Offset: 0x00000814
		public bool IsValid()
		{
			if (!this.myRigidbody)
			{
				Debug.LogWarning(this.GetName() + " rigidbody missing");
				return false;
			}
			return true;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000214F File Offset: 0x0000034F
		public bool ShouldPause()
		{
			return true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000264C File Offset: 0x0000084C
		public void Pause()
		{
			this.myVelocity = this.myRigidbody.velocity;
			this.myAngleVelocity = this.myRigidbody.angularVelocity;
			this.orginalConstraints = this.myRigidbody.constraints;
			this.myRigidbody.constraints = RigidbodyConstraints.FreezeAll;
			this.originalKinematic = this.myRigidbody.isKinematic;
			this.myRigidbody.isKinematic = true;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000026B8 File Offset: 0x000008B8
		public void Unpause()
		{
			this.myRigidbody.isKinematic = this.originalKinematic;
			if (!this.myRigidbody.isKinematic)
			{
				this.myRigidbody.velocity = this.myVelocity;
				this.myRigidbody.angularVelocity = this.myAngleVelocity;
			}
			this.myRigidbody.constraints = this.orginalConstraints;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000271C File Offset: 0x0000091C
		public override bool Equals(object obj)
		{
			return typeof(RigidBodyPauseInterpreter) == obj.GetType() && ((RigidBodyPauseInterpreter)obj).myRigidbody == this.myRigidbody;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002152 File Offset: 0x00000352
		public override int GetHashCode()
		{
			return this.myRigidbody.GetHashCode();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000215F File Offset: 0x0000035F
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
		}

		// Token: 0x04000006 RID: 6
		private Rigidbody myRigidbody;

		// Token: 0x04000007 RID: 7
		private Vector3 myVelocity;

		// Token: 0x04000008 RID: 8
		private Vector3 myAngleVelocity;

		// Token: 0x04000009 RID: 9
		private string myName;

		// Token: 0x0400000A RID: 10
		private bool originalKinematic;

		// Token: 0x0400000B RID: 11
		private RigidbodyConstraints orginalConstraints;
	}
}
