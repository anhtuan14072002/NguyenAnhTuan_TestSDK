using Firebase;
using Firebase.Analytics;
using TMPro;
using UnityEngine;

public sealed class FirebaseTest : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI firebaseStatus;

    bool firebaseReady;

    void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        InitializeFirebase();
#else
        SetStatus("Use an Android build for Analytics.");
#endif
    }

    public void SendFirebaseEvent()
    {
        if (!firebaseReady)
            return;

        FirebaseAnalytics.LogEvent("sdk_test");
        SetStatus("Sent sdk_test. Check Firebase DebugView.");
    }

    async void InitializeFirebase()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        firebaseReady = dependencyStatus == DependencyStatus.Available;
        SetStatus(firebaseReady ? "Ready" : dependencyStatus.ToString());
    }

    void SetStatus(string message)
    {
        if (firebaseStatus)
            firebaseStatus.text = message;
        Debug.Log($"[SDK Demo] {message}");
    }
}
