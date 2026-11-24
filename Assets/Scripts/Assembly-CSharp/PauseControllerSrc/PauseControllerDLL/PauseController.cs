using System;
using System.Collections;
using System.Collections.Generic;
using EleckTek.PauseTypes;
using UnityEngine;

namespace EleckTek
{
	// Token: 0x02000013 RID: 19
	public class PauseController : MonoBehaviour
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002A90 File Offset: 0x00000C90
		private void Reset()
		{
			this.pauseActivatedWillPauseMessageCalls = new List<MessageAttributes>();
			this.pauseActivatedWillNotPauseMessageCalls = new List<MessageAttributes>();
			this.pauseDeactivatedMessageCalls = new List<MessageAttributes>();
			this.dontBlockComponentsMask = (DoNotBlockSpecialComponents)192;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002ACC File Offset: 0x00000CCC
		protected void Awake()
		{
			this.myPauseCreation = new Dictionary<Type, InterpreterCreationFunction>();
			this.myPauseTypeBlocker = new Dictionary<Type, Type>();
			this.myCurrentPauseListing = new List<PausingListing>();
			this.InsertPauseInterpreterSuccessful(typeof(Behaviour), new InterpreterCreationFunction(PauseController.CreateStandardBehaviour));
			this.InsertPauseInterpreterSuccessful(typeof(Rigidbody), new InterpreterCreationFunction(PauseController.CreateStandardRigidbody));
			this.InsertPauseInterpreterSuccessful(typeof(TrailRenderer), new InterpreterCreationFunction(PauseController.CreateStandardTrailRenderer));
			this.InsertPauseInterpreterSuccessful(typeof(ParticleSystem), new InterpreterCreationFunction(PauseController.CreateStandardParticleSystem));
			this.InsertPauseInterpreterSuccessful(typeof(ParticleEmitter), new InterpreterCreationFunction(PauseController.CreateStandardParticleEmitter));
			if (this.levelDestroySettings == LevelDestroySettings.DontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public IPauseProtocolInterpreter GetPauseIntepretor(Component component)
		{
			if (!component)
			{
				return default(DummyPauseInterpreter);
			}
			Type type = component.GetType();
			IPauseProtocolInterpreter result;
			if (this.myPauseTypeBlocker.ContainsKey(type))
			{
				result = default(DummyPauseInterpreter);
			}
			else if (this.myPauseCreation.ContainsKey(type))
			{
				result = this.myPauseCreation[type](component);
			}
			else if (typeof(Behaviour).IsInstanceOfType(component))
			{
				result = this.myPauseCreation[typeof(Behaviour)](component);
			}
			else
			{
				result = default(DummyPauseInterpreter);
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002C68 File Offset: 0x00000E68
		public List<IPauseProtocolInterpreter> GetPauseIntepretors(IEnumerable<Component> components)
		{
			List<IPauseProtocolInterpreter> list = new List<IPauseProtocolInterpreter>();
			foreach (Component component in components)
			{
				list.Add(this.GetPauseIntepretor(component));
			}
			return list;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002CDC File Offset: 0x00000EDC
		public List<IPauseProtocolInterpreter> GetPauseIntepretors(GameObject game_object)
		{
			Component[] components = game_object.GetComponents<Component>();
			return this.GetPauseIntepretors(components);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public PausingListing GetFilteredPauseProtocols(GameObject game_object)
		{
			DoNotBlockSpecialComponents doNotBlockSpecialComponents = this.dontBlockComponentsMask;
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.Camera) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(Camera));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.Light) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(Light));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.LensFlare) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(LensFlare));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.AudioListener) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(AudioListener));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.PauseController) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(PauseController));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.RigidBody) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(Rigidbody));
			}
			if ((doNotBlockSpecialComponents & DoNotBlockSpecialComponents.ParticleSystems) == (DoNotBlockSpecialComponents)0)
			{
				this.InsertTypePauseBlockerSuccessful(typeof(ParticleSystem));
				this.InsertTypePauseBlockerSuccessful(typeof(ParticleEmitter));
			}
			PausingListing result = new PausingListing(this);
			PauseController.FlagTest flagTest = default(PauseController.FlagTest);
			flagTest.mask_value = (int)this.activeFilterMask;
			if (flagTest.Has(1))
			{
				result.SetSelectedList(this.layerPausing);
				if (this.HasBitFlags(this.selectedLayers, 1 << game_object.layer))
				{
					result.SelectedList.AddRange(this.GetPauseIntepretors(game_object));
				}
			}
			if (flagTest.Has(2))
			{
				result.SetSelectedList(this.tagPausing);
				if (this.gameObjectTags.Contains(game_object.tag))
				{
					result.SelectedList.AddRange(this.GetPauseIntepretors(game_object));
				}
			}
			if (flagTest.Has(4))
			{
				result.SetSelectedList(this.gameObjectPausing);
				foreach (GameObjectAttributes gameObjectAttributes in this.gameObjectAttributes)
				{
					if (gameObjectAttributes.gameObject == game_object)
					{
						if (gameObjectAttributes.affects == GameObjectAttributes.PausingAffects.TheGameObject)
						{
							result.SelectedList.AddRange(this.GetPauseIntepretors(game_object));
						}
						else if (gameObjectAttributes.affects == GameObjectAttributes.PausingAffects.GameObjectAndChildren)
						{
							List<GameObject> allChildren = this.GetAllChildren(game_object);
							foreach (GameObject game_object2 in allChildren)
							{
								result.SelectedList.AddRange(this.GetPauseIntepretors(game_object2));
							}
						}
						else if (gameObjectAttributes.affects == GameObjectAttributes.PausingAffects.RootAndChildren)
						{
							List<GameObject> allChildren2 = this.GetAllChildren(game_object.transform.root.gameObject);
							foreach (GameObject game_object3 in allChildren2)
							{
								result.SelectedList.AddRange(this.GetPauseIntepretors(game_object3));
							}
						}
					}
				}
			}
			if (flagTest.Has(8))
			{
				result.SetSelectedList(this.behaviourPausing);
				foreach (TypeAttributes typeAttributes in this.selectedTypes)
				{
					if (typeAttributes.script)
					{
						Component component = game_object.GetComponent(typeAttributes.script.name);
						if (component)
						{
							if (typeAttributes.affects == TypeAttributes.PausingAffects.JustThisBehaviour)
							{
								result.SelectedList.Add(this.GetPauseIntepretor(component));
							}
							else if (typeAttributes.affects == TypeAttributes.PausingAffects.TheGameObject)
							{
								result.SelectedList.AddRange(this.GetPauseIntepretors(game_object));
							}
							else if (typeAttributes.affects == TypeAttributes.PausingAffects.GameObjectAndChildren)
							{
								List<GameObject> allChildren3 = this.GetAllChildren(game_object);
								foreach (GameObject game_object4 in allChildren3)
								{
									result.SelectedList.AddRange(this.GetPauseIntepretors(game_object4));
								}
							}
							else if (typeAttributes.affects == TypeAttributes.PausingAffects.RootAndChildren)
							{
								List<GameObject> allChildren4 = this.GetAllChildren(game_object.transform.root.gameObject);
								foreach (GameObject game_object5 in allChildren4)
								{
									result.SelectedList.AddRange(this.GetPauseIntepretors(game_object5));
								}
							}
						}
					}
				}
			}
			if (flagTest.Has(16))
			{
				result.SetSelectedList(this.customFilterPausing);
				foreach (PauseCustomFilter pauseCustomFilter in this.customFilters)
				{
					if (pauseCustomFilter)
					{
						if (pauseCustomFilter.ShouldFilterThisObject(game_object, this, this.generalData))
						{
							Component[] components = game_object.GetComponents<Component>();
							foreach (Component component2 in components)
							{
								if (pauseCustomFilter.FilterBehaviour(component2, this, this.generalData))
								{
									result.SelectedList.Add(this.GetPauseIntepretor(component2));
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003310 File Offset: 0x00001510
		public void PauseIndividualListing(PausingListing pausing_listing)
		{
			pausing_listing.RefreshPauseList();
			PauseController.FlagTest flagTest = default(PauseController.FlagTest);
			flagTest.mask_value = (int)this.activeFilterMask;
			bool flag = flagTest.Has(32);
			PauseMessageParameter parameter = new PauseMessageParameter(this, this.generalData);
			foreach (IPauseProtocolInterpreter pauseProtocolInterpreter in pausing_listing.nonPauseInterpreterList)
			{
				if (flag)
				{
					foreach (MessageAttributes messageAttributes in this.pauseActivatedWillNotPauseMessageCalls)
					{
						UnityEngine.Object objectData = this.generalData;
						if (messageAttributes.objectData)
						{
							objectData = messageAttributes.objectData;
						}
						PauseMessageParameter parameter2 = new PauseMessageParameter(this, objectData);
						pauseProtocolInterpreter.SendMessage(messageAttributes.messageCall, parameter2, SendMessageOptions.DontRequireReceiver);
					}
				}
				pauseProtocolInterpreter.SendMessage("PauseControllerWillNotPause", parameter, SendMessageOptions.DontRequireReceiver);
			}
			foreach (IPauseProtocolInterpreter pauseProtocolInterpreter2 in pausing_listing.currentlyPauseList)
			{
				if (flag)
				{
					foreach (MessageAttributes messageAttributes2 in this.pauseActivatedWillPauseMessageCalls)
					{
						UnityEngine.Object objectData2 = this.generalData;
						if (messageAttributes2.objectData)
						{
							objectData2 = messageAttributes2.objectData;
						}
						PauseMessageParameter parameter3 = new PauseMessageParameter(this, objectData2);
						pauseProtocolInterpreter2.SendMessage(messageAttributes2.messageCall, parameter3, SendMessageOptions.DontRequireReceiver);
					}
				}
				pauseProtocolInterpreter2.SendMessage("PauseControllerWillPause", parameter, SendMessageOptions.DontRequireReceiver);
				if (pauseProtocolInterpreter2.ShouldPause() && pauseProtocolInterpreter2.IsValid())
				{
					pauseProtocolInterpreter2.Pause();
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003564 File Offset: 0x00001764
		public void UnpauseIndividualListing(PausingListing pausing_listing)
		{
			foreach (IPauseProtocolInterpreter pauseProtocolInterpreter in pausing_listing.currentlyPauseList)
			{
				if (pauseProtocolInterpreter.IsValid())
				{
					pauseProtocolInterpreter.SendMessage("PauseControllerResuming", new PauseMessageParameter(this, this.generalData), SendMessageOptions.DontRequireReceiver);
					if ((this.activeFilterMask & ActiveFilterMask.AdvanceOptions) != (ActiveFilterMask)0)
					{
						foreach (MessageAttributes messageAttributes in this.pauseDeactivatedMessageCalls)
						{
							UnityEngine.Object objectData = this.generalData;
							if (messageAttributes.objectData)
							{
								objectData = messageAttributes.objectData;
							}
							pauseProtocolInterpreter.SendMessage(messageAttributes.messageCall, new PauseMessageParameter(this, objectData), SendMessageOptions.DontRequireReceiver);
						}
					}
					if (pauseProtocolInterpreter.IsValid())
					{
						pauseProtocolInterpreter.Unpause();
					}
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000022B7 File Offset: 0x000004B7
		private bool HasBitFlags(int mask_value, int target_flags)
		{
			return (mask_value & target_flags) != 0;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000022C2 File Offset: 0x000004C2
		private static IPauseProtocolInterpreter CreateStandardBehaviour(Component component)
		{
			return new BehaviourPauseInterpreter((Behaviour)component);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000022D4 File Offset: 0x000004D4
		private static IPauseProtocolInterpreter CreateStandardRigidbody(Component component)
		{
			return new RigidBodyPauseInterpreter((Rigidbody)component);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000022E6 File Offset: 0x000004E6
		private static IPauseProtocolInterpreter CreateStandardTrailRenderer(Component component)
		{
			return new TrailRendererPauseInterpreter((TrailRenderer)component);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000022F8 File Offset: 0x000004F8
		private static IPauseProtocolInterpreter CreateStandardParticleSystem(Component component)
		{
			return new ParticleSystemPauseInterpreter((ParticleSystem)component);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000230A File Offset: 0x0000050A
		private static IPauseProtocolInterpreter CreateStandardParticleEmitter(Component component)
		{
			return new ParticleEmitterPauseInterpreter((ParticleEmitter)component);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003698 File Offset: 0x00001898
		public bool InsertPauseInterpreterSuccessful(Type type, InterpreterCreationFunction create_funct, bool allow_replacing)
		{
			if (allow_replacing)
			{
				this.myPauseCreation[type] = create_funct;
			}
			else
			{
				if (this.myPauseCreation.ContainsKey(type))
				{
					return false;
				}
				this.myPauseCreation[type] = create_funct;
			}
			return true;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000231C File Offset: 0x0000051C
		public bool InsertPauseInterpreterSuccessful(Type type, InterpreterCreationFunction create_funct)
		{
			return this.InsertPauseInterpreterSuccessful(type, create_funct, false);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002327 File Offset: 0x00000527
		public bool InsertTypePauseBlockerSuccessful(Type type)
		{
			if (!this.myPauseTypeBlocker.ContainsKey(type))
			{
				this.myPauseTypeBlocker[type] = type;
				return true;
			}
			return false;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000234A File Offset: 0x0000054A
		public bool RemoveTypePauseBlockerSuccessful(Type type)
		{
			if (this.myPauseTypeBlocker.ContainsKey(type))
			{
				this.myPauseTypeBlocker.Remove(type);
				return true;
			}
			return false;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000036E4 File Offset: 0x000018E4
		protected void OnLevelWasLoaded()
		{
			if (this.levelDestroySettings == LevelDestroySettings.DestroyObjectOnNextScene)
			{
				UnityEngine.Object.DestroyObject(base.gameObject);
			}
			else if (this.levelDestroySettings == LevelDestroySettings.DestroyComponentOnNextScene)
			{
				UnityEngine.Object.DestroyObject(this);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003720 File Offset: 0x00001920
		protected List<GameObject> GetAllChildren(GameObject game_object)
		{
			List<GameObject> result = new List<GameObject>();
			if (game_object)
			{
				this.Traverse(ref result, game_object);
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003748 File Offset: 0x00001948
		protected void Traverse(ref List<GameObject> list, GameObject game_obj)
		{
			list.Add(game_obj);
			IEnumerator enumerator = game_obj.transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					this.Traverse(ref list, transform.gameObject);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000037CC File Offset: 0x000019CC
		protected void LateUpdate()
		{
			if (this.activatePause && !this.myPauseState)
			{
				this.ActivatePauseProtocol();
			}
			if (this.myPauseState && !this.activatePause)
			{
				this.DeactivatePauseProtocol();
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003814 File Offset: 0x00001A14
		public void ActivatePauseProtocol()
		{
			this.myPauseState = true;
			if (!this.activatePause)
			{
				this.activatePause = true;
			}
			this.myCurrentPauseListing.Clear();
			GameObject[] array = (GameObject[])UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
			foreach (GameObject game_object in array)
			{
				PausingListing filteredPauseProtocols = this.GetFilteredPauseProtocols(game_object);
				filteredPauseProtocols.Pause();
				this.myCurrentPauseListing.Add(filteredPauseProtocols);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003894 File Offset: 0x00001A94
		public void DeactivatePauseProtocol()
		{
			this.myPauseState = false;
			if (this.activatePause)
			{
				this.activatePause = false;
			}
			foreach (PausingListing pausingListing in this.myCurrentPauseListing)
			{
				pausingListing.Unpause();
			}
		}

		// Token: 0x04000035 RID: 53
		public string pauseName;

		// Token: 0x04000036 RID: 54
		public bool activatePause;

		// Token: 0x04000037 RID: 55
		private bool myPauseState;

		// Token: 0x04000038 RID: 56
		public ActiveFilterMask activeFilterMask;

		// Token: 0x04000039 RID: 57
		public PauseInclusion layerPausing;

		// Token: 0x0400003A RID: 58
		public LayerMask selectedLayers;

		// Token: 0x0400003B RID: 59
		public PauseInclusion behaviourPausing;

		// Token: 0x0400003C RID: 60
		public List<TypeAttributes> selectedTypes;

		// Token: 0x0400003D RID: 61
		public PauseInclusion tagPausing;

		// Token: 0x0400003E RID: 62
		public List<string> gameObjectTags;

		// Token: 0x0400003F RID: 63
		public PauseInclusion gameObjectPausing;

		// Token: 0x04000040 RID: 64
		public List<GameObjectAttributes> gameObjectAttributes;

		// Token: 0x04000041 RID: 65
		public PauseInclusion customFilterPausing;

		// Token: 0x04000042 RID: 66
		public List<PauseCustomFilter> customFilters;

		// Token: 0x04000043 RID: 67
		public DoNotBlockSpecialComponents dontBlockComponentsMask;

		// Token: 0x04000044 RID: 68
		public LevelDestroySettings levelDestroySettings;

		// Token: 0x04000045 RID: 69
		public UnityEngine.Object generalData;

		// Token: 0x04000046 RID: 70
		public List<MessageAttributes> pauseActivatedWillPauseMessageCalls;

		// Token: 0x04000047 RID: 71
		public List<MessageAttributes> pauseActivatedWillNotPauseMessageCalls;

		// Token: 0x04000048 RID: 72
		public List<MessageAttributes> pauseDeactivatedMessageCalls;

		// Token: 0x04000049 RID: 73
		public List<PausingListing> myCurrentPauseListing;

		// Token: 0x0400004A RID: 74
		private Dictionary<Type, InterpreterCreationFunction> myPauseCreation;

		// Token: 0x0400004B RID: 75
		private Dictionary<Type, Type> myPauseTypeBlocker;

		// Token: 0x02000017 RID: 23
		private struct FlagTest
		{
			// Token: 0x0600006B RID: 107 RVA: 0x0000237B File Offset: 0x0000057B
			public bool Has(int flags)
			{
				return (this.mask_value & flags) > 0;
			}

			// Token: 0x04000055 RID: 85
			public int mask_value;
		}
	}
}
