using DG.Tweening;
using UnityEngine;

public class MassGainUI : MonoBehaviour
{
    public static MassGainUI Instance;

    [SerializeField] RectTransform uiCoinTransform;
    [SerializeField] RectTransform[] imageTransforms;
    [SerializeField] float duration = 1f;
    [SerializeField] float delayBetweenImages = 0.2f;
    [SerializeField] Camera mainCamera;

    private Vector3[] originalLocalPositions;
    private Transform playerTransform;
    private bool isTweening = false;

    void Start()
    {
        Instance = this;
        GetPosImage();
    }

    void Update()
    {
        if (isTweening && playerTransform != null)
        {
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(playerTransform.position);

            for (int i = 0; i < imageTransforms.Length; i++)
            {
                imageTransforms[i].position = screenPosition;
            }
        }
    }

    public void StartTween(Transform playerTransform)
    {
        this.playerTransform = playerTransform;
        isTweening = true;

        Vector3 screenPosition = mainCamera.WorldToScreenPoint(playerTransform.position);

        for (int i = 0; i < imageTransforms.Length; i++)
        {
            int index = i;
            imageTransforms[index].position = screenPosition;
            imageTransforms[index].gameObject.SetActive(true);

            imageTransforms[index].DOMove(uiCoinTransform.position, duration)
                .SetDelay(i * delayBetweenImages)
                .OnComplete(() =>
                {
                    imageTransforms[index].gameObject.SetActive(false);
                    imageTransforms[index].localPosition = originalLocalPositions[index];

                    if (index == imageTransforms.Length - 1)
                    {
                        isTweening = false;
                        playerTransform = null;
                    }
                });
        }
    }

    private void GetPosImage()
    {
        originalLocalPositions = new Vector3[imageTransforms.Length];

        for (int i = 0; i < imageTransforms.Length; i++)
        {
            originalLocalPositions[i] = imageTransforms[i].localPosition;
        }
    }
}