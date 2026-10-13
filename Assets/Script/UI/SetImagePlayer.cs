using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SetImagePlayer : MonoBehaviour
{
    [SerializeField] private List<Sprite> playerImages;
    [SerializeField] private Image playerImage;
    [SerializeField] private float rotationSpeed = 50f;

    private void Start()
    {
        SetPlayerImageBasedOnMass();
    }

    private void Update()
    {
        playerImage.rectTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void SetPlayerImageBasedOnMass()
    {
        int mass = (int)SaveManager.Instance.save.massPlayer;
        int[] massThresholds = { 20, 60, 180, 360, 1500, 3000, 100000, 1000000 };

        for (int i = 0; i < massThresholds.Length; i++)
        {
            if (mass < massThresholds[i])
            {
                playerImage.sprite = playerImages[i];
                break;
            }
        }

        if (playerImage.sprite != null)
        {
            playerImage.gameObject.SetActive(true);
            playerImage.SetNativeSize();
        }
    }
}
