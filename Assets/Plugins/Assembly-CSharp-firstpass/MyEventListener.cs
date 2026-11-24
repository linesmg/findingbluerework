using System;
using System.Collections.Generic;
using Prime31;
using UnityEngine;

public class MyEventListener : MonoBehaviour
{
	public shopcontrol1 ttx;

	private int moneyT1;

	private bool cckk;

	private void Start()
	{
	}

	private void OnEnable()
	{
		GoogleIABManager.billingSupportedEvent += billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent += billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent += queryInventorySucceededEvent;
		GoogleIABManager.queryInventoryFailedEvent += queryInventoryFailedEvent;
		GoogleIABManager.purchaseCompleteAwaitingVerificationEvent += purchaseCompleteAwaitingVerificationEvent;
		GoogleIABManager.purchaseSucceededEvent += purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent += purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent += consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent += consumePurchaseFailedEvent;
	}

	private void OnDisable()
	{
		GoogleIABManager.billingSupportedEvent -= billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent -= billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent -= queryInventorySucceededEvent;
		GoogleIABManager.queryInventoryFailedEvent -= queryInventoryFailedEvent;
		GoogleIABManager.purchaseCompleteAwaitingVerificationEvent += purchaseCompleteAwaitingVerificationEvent;
		GoogleIABManager.purchaseSucceededEvent -= purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent -= purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent -= consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent -= consumePurchaseFailedEvent;
	}

	private void billingSupportedEvent()
	{
		Debug.Log("billingSupportedEvent");
		string[] skus = new string[3] { "com.bigair.fbengolden1", "com.bigair.fbengolden2", "com.bigair.fbengolden3" };
		GoogleIAB.queryInventory(skus);
	}

	private void billingNotSupportedEvent(string error)
	{
		Debug.Log("billingNotSupportedEvent: " + error);
	}

	private void queryInventorySucceededEvent(List<GooglePurchase> purchases, List<GoogleSkuInfo> skus)
	{
		Debug.Log(string.Format("queryInventorySucceededEvent. total purchases: {0}, total skus: {1}", purchases.Count, skus.Count));
		Utils.logObject(purchases);
		Utils.logObject(skus);
		foreach (GooglePurchase purchase in purchases)
		{
			if (purchase.productId == "com.bigair.fbengolden1")
			{
				GoogleIAB.consumeProduct("com.bigair.fbengolden1");
			}
			if (purchase.productId == "com.bigair.fbengolden2")
			{
				GoogleIAB.consumeProduct("com.bigair.fbengolden2");
			}
			if (purchase.productId == "com.bigair.fbengolden3")
			{
				GoogleIAB.consumeProduct("com.bigair.fbengolden3");
			}
		}
	}

	private void queryInventoryFailedEvent(string error)
	{
		Debug.Log("queryInventoryFailedEvent: " + error);
	}

	private void purchaseCompleteAwaitingVerificationEvent(string purchaseData, string signature)
	{
		Debug.Log("purchaseCompleteAwaitingVerificationEvent. purchaseData: " + purchaseData + ", signature: " + signature);
	}

	private void purchaseSucceededEvent(GooglePurchase purchase)
	{
		if (!cckk)
		{
			if (ttx.standBy == 1)
			{
				moneyT1 = ttx.moneyC + 1000;
				ES2.Save(moneyT1, "file.es?encrypt=true&password=enMoney");
				GoogleIAB.consumeProduct("com.bigair.fbengolden1");
				ttx.standBy = 0;
			}
			if (ttx.standBy == 2)
			{
				moneyT1 = ttx.moneyC + 3000;
				ES2.Save(moneyT1, "file.es?encrypt=true&password=enMoney");
				GoogleIAB.consumeProduct("com.bigair.fbengolden2");
				ttx.standBy = 0;
			}
			if (ttx.standBy == 3)
			{
				moneyT1 = ttx.moneyC + 4000;
				ES2.Save(moneyT1, "file.es?encrypt=true&password=enMoney");
				GoogleIAB.consumeProduct("com.bigair.fbengolden3");
				ttx.standBy = 0;
			}
		}
	}

	private void purchaseFailedEvent(string error, int response)
	{
		ttx.standBy = 0;
	}

	private void consumePurchaseSucceededEvent(GooglePurchase purchase)
	{
		Debug.Log("consumePurchaseSucceededEvent: " + purchase);
	}

	private void consumePurchaseFailedEvent(string error)
	{
		Debug.Log("consumePurchaseFailedEvent: " + error);
	}

	private void checkApp()
	{
		if (CheckInstalledPackage("com.android.vending.billing.InAppBillingService.LUCK"))
		{
			cckk = true;
		}
		if (CheckInstalledPackage("com.forpda.lp"))
		{
			cckk = true;
		}
	}

	private bool CheckInstalledPackage(string packageName)
	{
		bool result = false;
		AndroidJNI.AttachCurrentThread();
		AndroidJNI.PushLocalFrame(0);
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					using (AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", new object[0]))
					{
						using (AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getInstalledApplications", new object[1] { 0 }))
						{
							int num = androidJavaObject3.Call<int>("size", new object[0]);
							for (int i = 0; i < num; i++)
							{
								string packageName2 = GetPackageName(androidJavaObject3, i);
								if (!string.IsNullOrEmpty(packageName2) && packageName.Equals(packageName2))
								{
									result = true;
									break;
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Log(ex.Message);
		}
		finally
		{
			AndroidJNI.PopLocalFrame(IntPtr.Zero);
		}
		return result;
	}

	private string GetPackageName(AndroidJavaObject joApplicationInfoList, int index)
	{
		string empty = string.Empty;
		AndroidJNI.AttachCurrentThread();
		AndroidJNI.PushLocalFrame(0);
		try
		{
			using (AndroidJavaObject androidJavaObject = joApplicationInfoList.Call<AndroidJavaObject>("get", new object[1] { index }))
			{
				return androidJavaObject.Get<string>("packageName");
			}
		}
		catch (Exception)
		{
			return string.Empty;
		}
		finally
		{
			AndroidJNI.PopLocalFrame(IntPtr.Zero);
		}
	}
}
