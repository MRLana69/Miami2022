using InApp;
using Kiloo.Common.Backend.PurchaseValidation;
namespace InAppPurchase.Internal
{
	/// <summary>Disables real-money transactions when the Android store SDK is not included.</summary>
	public sealed class DisabledPurchaseProvider : IPurchaseProvider
	{
		public bool IsValidationServerSpecified { get { return false; } }
		public void Init(IInAppManager inAppManager, IPurchaseValidationServer validationServer = null)
		{
			if (inAppManager != null) inAppManager.InitFinishedCallback(false);
		}
		public bool CanMakePurchases() { return false; }
		public void RequestProductInfo(string[] productIds) { }
		public bool StartPurchase(string productId) { return false; }
		public bool StartPurchase(string productId, string cookie) { return false; }
		public void FinishPurchase(string productId, string transactionId, string purchaseToken) { }
		public bool RestoreNonConsumablePurchases(string[] productIds) { return false; }
	}
}
