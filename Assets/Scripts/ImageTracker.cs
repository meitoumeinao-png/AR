using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    [SerializeField] private Vector3 prefabOffset;
    [SerializeField] private GameObject Q1;
    private bool isinstantiated = false;
    private ARTrackedImageManager imageManager;

    private void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }
    private void OnEnable()
    {
        // To listen when image enters camera fov
        if (imageManager == null) return;
        imageManager.trackablesChanged.AddListener(OnQ1Hit);
    }
    private void OnDisable()
    {
        if (imageManager == null) return;
        imageManager.trackablesChanged.RemoveListener(OnQ1Hit);
        // When object not active,it is deactivated
    }

    private void OnQ1Hit(ARTrackablesChangedEventArgs<ARTrackedImage> obj)
    {
        if (isinstantiated) return;

        foreach (ARTrackedImage image in obj.added)
        {
            if (image.referenceImage.name != "Q1") continue;

            if (Q1 == null)
            {
                Debug.LogWarning("Q1 prefab reference is not assigned.");
                return;
            }
            // This is intended for Q1 to appear when player see the image and to then start the AR experience.However, It refuses to work.
            Q1.transform.SetParent(image.transform);
            Q1.transform.localPosition = prefabOffset;
            Q1.transform.localRotation = Quaternion.identity;
            Q1.SetActive(true);

            isinstantiated = true;

        }
    }
}

