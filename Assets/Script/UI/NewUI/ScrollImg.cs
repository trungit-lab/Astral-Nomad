using UnityEngine;
using UnityEngine.UI;

public class ScrollImg : MonoBehaviour
{
    [SerializeField] RawImage rawImg;
    [SerializeField] float speed = 0.2f;

    void Update()
    {
        Rect r = rawImg.uvRect;
        r.x += speed * Time.deltaTime;
        rawImg.uvRect = r;
    }
}
