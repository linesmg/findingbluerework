using System;
using System.Collections.Generic;

namespace EleckTek.PauseTypes
{
	// Token: 0x0200000B RID: 11
	public struct PausingListing
	{
		// Token: 0x06000042 RID: 66 RVA: 0x000021DF File Offset: 0x000003DF
		public PausingListing(PauseController pause_controller)
		{
			this.pauseInterpreterList = new List<IPauseProtocolInterpreter>();
			this.nonPauseInterpreterList = new List<IPauseProtocolInterpreter>();
			this.currentlyPauseList = new List<IPauseProtocolInterpreter>();
			this.currentInterpreterList = null;
			this.myPauseController = pause_controller;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002924 File Offset: 0x00000B24
		public bool IsValid()
		{
			foreach (IPauseProtocolInterpreter pauseProtocolInterpreter in this.pauseInterpreterList)
			{
				if (!pauseProtocolInterpreter.IsValid())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002210 File Offset: 0x00000410
		public List<IPauseProtocolInterpreter> SetSelectedList(PauseInclusion inclusion)
		{
			this.currentInterpreterList = null;
			if (inclusion == PauseInclusion.Pause)
			{
				this.currentInterpreterList = this.pauseInterpreterList;
			}
			else if (inclusion == PauseInclusion.DontPause)
			{
				this.currentInterpreterList = this.nonPauseInterpreterList;
			}
			return this.currentInterpreterList;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002249 File Offset: 0x00000449
		public List<IPauseProtocolInterpreter> SelectedList
		{
			get
			{
				return this.currentInterpreterList;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000029A0 File Offset: 0x00000BA0
		public void RefreshPauseList()
		{
			this.currentlyPauseList.Clear();
			foreach (IPauseProtocolInterpreter pauseProtocolInterpreter in this.pauseInterpreterList)
			{
				if (pauseProtocolInterpreter.ShouldPause() && pauseProtocolInterpreter.IsValid())
				{
					this.currentlyPauseList.Add(pauseProtocolInterpreter);
				}
			}
			foreach (IPauseProtocolInterpreter item in this.nonPauseInterpreterList)
			{
				this.currentlyPauseList.Remove(item);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002251 File Offset: 0x00000451
		public void Pause()
		{
			this.myPauseController.PauseIndividualListing(this);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002264 File Offset: 0x00000464
		public void Unpause()
		{
			this.myPauseController.UnpauseIndividualListing(this);
		}

		// Token: 0x04000017 RID: 23
		public List<IPauseProtocolInterpreter> pauseInterpreterList;

		// Token: 0x04000018 RID: 24
		public List<IPauseProtocolInterpreter> nonPauseInterpreterList;

		// Token: 0x04000019 RID: 25
		public List<IPauseProtocolInterpreter> currentlyPauseList;

		// Token: 0x0400001A RID: 26
		public List<IPauseProtocolInterpreter> currentInterpreterList;

		// Token: 0x0400001B RID: 27
		private PauseController myPauseController;
	}
}
