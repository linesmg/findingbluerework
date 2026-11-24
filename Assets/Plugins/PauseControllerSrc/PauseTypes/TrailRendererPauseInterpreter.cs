using System;
using UnityEngine;

namespace EleckTek.PauseTypes
{
	// Token: 0x02000006 RID: 6
	public struct TrailRendererPauseInterpreter : IPauseProtocolInterpreter
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002468 File Offset: 0x00000668
		public TrailRendererPauseInterpreter(TrailRenderer a_trail_renderer)
		{
			if (a_trail_renderer)
			{
				this.myTrailRenderer = a_trail_renderer;
				this.myOrginalTime = 0f;
				this.myName = a_trail_renderer.gameObject.name + " " + typeof(TrailRenderer).ToString();
			}
			else
			{
				this.myTrailRenderer = null;
				this.myOrginalTime = 0f;
				this.myName = "";
				Debug.LogWarning(" Trail Renderer is Invalid");
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000020F7 File Offset: 0x000002F7
		public string GetName()
		{
			return this.myName;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000024E8 File Offset: 0x000006E8
		public bool IsValid()
		{
			if (!this.myTrailRenderer)
			{
				Debug.LogWarning(this.myName + " Trailer Renderer missing");
				return false;
			}
			return true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000020FF File Offset: 0x000002FF
		public bool ShouldPause()
		{
			return true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002102 File Offset: 0x00000302
		public void Pause()
		{
			this.myOrginalTime = this.myTrailRenderer.time;
			this.myTrailRenderer.time = float.PositiveInfinity;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002125 File Offset: 0x00000325
		public void Unpause()
		{
			this.myTrailRenderer.time = this.myOrginalTime;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002520 File Offset: 0x00000720
		public override bool Equals(object obj)
		{
			return typeof(TrailRendererPauseInterpreter) == obj.GetType() && ((TrailRendererPauseInterpreter)obj).myTrailRenderer == this.myTrailRenderer;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002138 File Offset: 0x00000338
		public override int GetHashCode()
		{
			return this.myTrailRenderer.GetHashCode();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002145 File Offset: 0x00000345
		public void SendMessage(string message, PauseMessageParameter parameter, SendMessageOptions options)
		{
		}

		// Token: 0x04000003 RID: 3
		private TrailRenderer myTrailRenderer;

		// Token: 0x04000004 RID: 4
		private float myOrginalTime;

		// Token: 0x04000005 RID: 5
		private string myName;
	}
}
