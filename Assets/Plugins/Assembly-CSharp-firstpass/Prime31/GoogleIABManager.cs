using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Prime31
{
	public class GoogleIABManager : AbstractManager
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action billingSupportedEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string> billingNotSupportedEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<List<GooglePurchase>, List<GoogleSkuInfo>> queryInventorySucceededEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string> queryInventoryFailedEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string, string> purchaseCompleteAwaitingVerificationEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<GooglePurchase> purchaseSucceededEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string, int> purchaseFailedEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<GooglePurchase> consumePurchaseSucceededEvent__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string> consumePurchaseFailedEvent__BackingField;

		public static event Action billingSupportedEvent
		{
			add
			{
				Action action = billingSupportedEvent__BackingField;
				Action action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref billingSupportedEvent__BackingField, (Action)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action action = billingSupportedEvent__BackingField;
				Action action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref billingSupportedEvent__BackingField, (Action)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<string> billingNotSupportedEvent
		{
			add
			{
				Action<string> action = billingNotSupportedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref billingNotSupportedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<string> action = billingNotSupportedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref billingNotSupportedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<List<GooglePurchase>, List<GoogleSkuInfo>> queryInventorySucceededEvent
		{
			add
			{
				Action<List<GooglePurchase>, List<GoogleSkuInfo>> action = queryInventorySucceededEvent__BackingField;
				Action<List<GooglePurchase>, List<GoogleSkuInfo>> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref queryInventorySucceededEvent__BackingField, (Action<List<GooglePurchase>, List<GoogleSkuInfo>>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<List<GooglePurchase>, List<GoogleSkuInfo>> action = queryInventorySucceededEvent__BackingField;
				Action<List<GooglePurchase>, List<GoogleSkuInfo>> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref queryInventorySucceededEvent__BackingField, (Action<List<GooglePurchase>, List<GoogleSkuInfo>>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<string> queryInventoryFailedEvent
		{
			add
			{
				Action<string> action = queryInventoryFailedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref queryInventoryFailedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<string> action = queryInventoryFailedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref queryInventoryFailedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<string, string> purchaseCompleteAwaitingVerificationEvent
		{
			add
			{
				Action<string, string> action = purchaseCompleteAwaitingVerificationEvent__BackingField;
				Action<string, string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseCompleteAwaitingVerificationEvent__BackingField, (Action<string, string>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<string, string> action = purchaseCompleteAwaitingVerificationEvent__BackingField;
				Action<string, string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseCompleteAwaitingVerificationEvent__BackingField, (Action<string, string>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<GooglePurchase> purchaseSucceededEvent
		{
			add
			{
				Action<GooglePurchase> action = purchaseSucceededEvent__BackingField;
				Action<GooglePurchase> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseSucceededEvent__BackingField, (Action<GooglePurchase>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<GooglePurchase> action = purchaseSucceededEvent__BackingField;
				Action<GooglePurchase> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseSucceededEvent__BackingField, (Action<GooglePurchase>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<string, int> purchaseFailedEvent
		{
			add
			{
				Action<string, int> action = purchaseFailedEvent__BackingField;
				Action<string, int> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseFailedEvent__BackingField, (Action<string, int>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<string, int> action = purchaseFailedEvent__BackingField;
				Action<string, int> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref purchaseFailedEvent__BackingField, (Action<string, int>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<GooglePurchase> consumePurchaseSucceededEvent
		{
			add
			{
				Action<GooglePurchase> action = consumePurchaseSucceededEvent__BackingField;
				Action<GooglePurchase> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref consumePurchaseSucceededEvent__BackingField, (Action<GooglePurchase>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<GooglePurchase> action = consumePurchaseSucceededEvent__BackingField;
				Action<GooglePurchase> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref consumePurchaseSucceededEvent__BackingField, (Action<GooglePurchase>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public static event Action<string> consumePurchaseFailedEvent
		{
			add
			{
				Action<string> action = consumePurchaseFailedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref consumePurchaseFailedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action<string> action = consumePurchaseFailedEvent__BackingField;
				Action<string> action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref consumePurchaseFailedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		static GoogleIABManager()
		{
			AbstractManager.initialize(typeof(GoogleIABManager));
		}

		public void billingSupported(string empty)
		{
			billingSupportedEvent__BackingField.fire();
		}

		public void billingNotSupported(string error)
		{
			billingNotSupportedEvent__BackingField.fire(error);
		}

		public void queryInventorySucceeded(string json)
		{
			if (queryInventorySucceededEvent__BackingField != null)
			{
				Dictionary<string, object> dictionary = json.dictionaryFromJson();
				queryInventorySucceededEvent__BackingField(GooglePurchase.fromList(dictionary["purchases"] as List<object>), GoogleSkuInfo.fromList(dictionary["skus"] as List<object>));
			}
		}

		public void queryInventoryFailed(string error)
		{
			queryInventoryFailedEvent__BackingField.fire(error);
		}

		public void purchaseCompleteAwaitingVerification(string json)
		{
			if (purchaseCompleteAwaitingVerificationEvent__BackingField != null)
			{
				Dictionary<string, object> dictionary = json.dictionaryFromJson();
				string arg = dictionary["purchaseData"].ToString();
				string arg2 = dictionary["signature"].ToString();
				purchaseCompleteAwaitingVerificationEvent__BackingField(arg, arg2);
			}
		}

		public void purchaseSucceeded(string json)
		{
			purchaseSucceededEvent__BackingField.fire(new GooglePurchase(json.dictionaryFromJson()));
		}

		public void purchaseFailed(string json)
		{
			if (purchaseFailedEvent__BackingField != null)
			{
				Dictionary<string, object> dictionary = Json.decode<Dictionary<string, object>>(json);
				purchaseFailedEvent__BackingField(dictionary["result"].ToString(), int.Parse(dictionary["response"].ToString()));
			}
		}

		public void consumePurchaseSucceeded(string json)
		{
			if (consumePurchaseSucceededEvent__BackingField != null)
			{
				consumePurchaseSucceededEvent__BackingField.fire(new GooglePurchase(json.dictionaryFromJson()));
			}
		}

		public void consumePurchaseFailed(string error)
		{
			consumePurchaseFailedEvent__BackingField.fire(error);
		}
	}
}
