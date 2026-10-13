using DG.Tweening;
using System.Collections;
using UnityEngine;

public class SpotlightEffect : MonoBehaviour
{
    [SerializeField] private Animator _idicatorAnim;
    [SerializeField] private Player _player;

    private void Awake()
    {
        _player = GameManager.instance.Player;
    }

    public void ShowSpotlight(Vector2 target, float spotScale = 0.3f)
    {
        this.gameObject.SetActive(true);
        _player.joystick.gameObject.SetActive(false);

        transform.localScale = Vector3.one * 10;
        transform.DOMove(target, 1).SetUpdate(true);
        transform.DOScale(Vector3.one * spotScale, 1).SetUpdate(true).OnComplete(() =>
        {
            StopAllCoroutines();
            StartCoroutine(OffSpotlight());
        });
    }

    IEnumerator OffSpotlight()
    {
        _idicatorAnim.Play("Indicated");

        yield return new WaitForSeconds(2);

        _player.joystick.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
