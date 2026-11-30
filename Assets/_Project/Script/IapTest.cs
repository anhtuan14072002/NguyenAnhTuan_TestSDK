using System.Collections;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public sealed class IapTest : MonoBehaviour
{
    [SerializeField] string productId = "sdk_test_coin";
    [SerializeField] CanvasGroup demoControls;
    [SerializeField] Button purchaseButton;
    [SerializeField] GameObject iapSuccessNotification;
    [SerializeField] GameObject iapFailureNotification;

    bool purchaseReady;
    StoreController store;

    void Start() => InitializeStore();

    public void Purchase()
    {
        if (!purchaseReady)
            return;

        SetPurchaseReady(false);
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
            SetPurchaseReady(false);
            StartCoroutine(RestoreDemoInput());
            Debug.LogWarning(failure.message);
        };
        store.OnProductsFetchFailed += failure => Debug.LogWarning(failure.FailureReason.ToString());
        store.OnPurchasesFetchFailed += failure => Debug.LogWarning(failure.FailureReason.ToString());
        store.OnPurchasesFetched += _ => { };
        store.OnProductsFetched += _ =>
        {
            var product = store.GetProductById(productId);
            SetPurchaseReady(product != null && product.availableToPurchase);
            Debug.Log($"[IAP] Product ready: {purchaseReady} at {Time.realtimeSinceStartup:F2}s.");
            store.FetchPurchases();
        };
        store.OnPurchasePending += store.ConfirmPurchase;
        store.OnPurchaseDeferred += _ =>
        {
            SetPurchaseReady(true);
            StartCoroutine(RestoreDemoInput());
        };
        store.OnPurchaseFailed += order =>
        {
            SetPurchaseReady(true);
            StartCoroutine(RestoreDemoInput());
            Debug.LogWarning($"Purchase failed: {order.FailureReason}");
            ShowPurchaseResult(false);
        };
        store.OnPurchaseConfirmed += order =>
        {
            SetPurchaseReady(true);
            StartCoroutine(RestoreDemoInput());
            ShowPurchaseResult(order is ConfirmedOrder);
        };
        store.OnStoreConnected += FetchDemoProduct;
        Debug.Log($"[IAP] Connecting at {Time.realtimeSinceStartup:F2}s.");
        _ = store.Connect();

        void FetchDemoProduct()
        {
            var product = new ProductDefinition(productId, ProductType.Consumable);
            store.FetchProducts(new() { product });
        }
    }

    void SetPurchaseReady(bool ready)
    {
        purchaseReady = ready;
        purchaseButton.interactable = ready;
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
