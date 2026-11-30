using System.Collections;
using UnityEngine;
using UnityEngine.Purchasing;

public sealed class IapTest : MonoBehaviour
{
    [SerializeField] string productId = "sdk_test_coin";
    [SerializeField] CanvasGroup demoControls;
    [SerializeField] GameObject iapSuccessNotification;
    [SerializeField] GameObject iapFailureNotification;

    bool purchaseReady;
    StoreController store;

    void Start() => InitializeStore();

    public void Purchase()
    {
        if (!purchaseReady)
            return;

        purchaseReady = false;
        HidePurchaseResult();
        demoControls.interactable = false;
        demoControls.blocksRaycasts = false;
        store.PurchaseProduct(productId);
    }

    void InitializeStore()
    {
        store = UnityIAPServices.StoreController("fake");
        store.OnStoreDisconnected += failure =>
        {
            purchaseReady = false;
            StartCoroutine(RestoreDemoInput());
            Debug.LogWarning(failure.message);
        };
        store.OnProductsFetchFailed += failure => Debug.LogWarning(failure.FailureReason.ToString());
        store.OnPurchasesFetchFailed += failure => Debug.LogWarning(failure.FailureReason.ToString());
        store.OnPurchasesFetched += _ => { };
        store.OnProductsFetched += _ =>
        {
            var product = store.GetProductById(productId);
            purchaseReady = product != null && product.availableToPurchase;
            store.FetchPurchases();
        };
        store.OnPurchasePending += store.ConfirmPurchase;
        store.OnPurchaseDeferred += _ =>
        {
            purchaseReady = true;
            StartCoroutine(RestoreDemoInput());
        };
        store.OnPurchaseFailed += order =>
        {
            purchaseReady = true;
            StartCoroutine(RestoreDemoInput());
            Debug.LogWarning($"Purchase failed: {order.FailureReason}");
            ShowPurchaseResult(false);
        };
        store.OnPurchaseConfirmed += order =>
        {
            purchaseReady = true;
            StartCoroutine(RestoreDemoInput());
            ShowPurchaseResult(order is ConfirmedOrder);
        };
        store.OnStoreConnected += FetchDemoProduct;
        _ = store.Connect();

        void FetchDemoProduct()
        {
            var product = new ProductDefinition(productId, ProductType.Consumable);
            store.FetchProducts(new() { product });
        }
    }

    IEnumerator RestoreDemoInput()
    {
        yield return null;
        demoControls.blocksRaycasts = true;
        demoControls.interactable = true;
    }

    void ShowPurchaseResult(bool success)
    {
        iapSuccessNotification.SetActive(success);
        iapFailureNotification.SetActive(!success);
        CancelInvoke(nameof(HidePurchaseResult));
        Invoke(nameof(HidePurchaseResult), 2f);
    }

    void HidePurchaseResult()
    {
        iapSuccessNotification.SetActive(false);
        iapFailureNotification.SetActive(false);
    }
}
