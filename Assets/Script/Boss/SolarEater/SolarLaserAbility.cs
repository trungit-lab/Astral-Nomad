using System.Collections;
using UnityEngine;

public class SolarLaserAbility : MonoBehaviour, IBossAbility
{
    [SerializeField] private float _duration = 5.0f;
    [SerializeField] private float _rotateSpeed = 90f; 

    [SerializeField] private SolarLaserBullet[] solarLaserPrefab;
    private Character _owner;
    private SolarEaterBoss _solarEaterBoss;
    private Player _player;
    private bool _lasersActive;

    private void Awake()
    {
        foreach (var laser in solarLaserPrefab)
        {
            laser.gameObject.SetActive(false);
        }
    }

    public void InitSpawner(Character owner)
    {
        _owner = owner;
        _solarEaterBoss = _owner.GetComponent<SolarEaterBoss>();

        if (_player == null)
        {
            var pGo = GameObject.FindGameObjectWithTag(Tags.Player);
            if (pGo != null)
                _player = pGo.GetComponent<Player>();
        }
    }

    public IEnumerator DoAction()
    {
        if (_solarEaterBoss == null || solarLaserPrefab == null || solarLaserPrefab.Length == 0)
            yield break;

        _lasersActive = false;
        // play start attack anim    
        _solarEaterBoss.ChangeState(AnimationState.SolarEater_StartAtk, false, LoopLaser);

        float waitTime = 0f;
        while (!_lasersActive && waitTime < 1f)
        {
            waitTime += Time.deltaTime;
            yield return null;
        }

        // laser duration rotate
        float elapsed = 0f;
        while (elapsed < _duration)
        {
            if (_player != null)
            {
                // Vector3 playerPos = _player.tf.position;
                // Vector3 ownerPos = _owner.transform.position;
                // Vector3 dir = (playerPos - ownerPos).normalized;
                // _owner.transform.position += dir * _followSpeed * Time.deltaTime;

                _owner.Model.transform.Rotate(Vector3.forward, _rotateSpeed * Time.deltaTime);

            }

            elapsed += Time.deltaTime;
            yield return null;
        }
        _solarEaterBoss.ChangeState(AnimationState.SolarEater_EndAtk, false, EndLaser);
    }

    private void LoopLaser()
    {
        _solarEaterBoss.ChangeState(AnimationState.SolarEater_LoopAtk, true);
        AudioManager.instance?.PlaySFX(Tags.EntityLaser, _owner.gameObject);

        foreach (var laser in solarLaserPrefab)
        {
            if (laser != null)
                laser.gameObject.SetActive(true);
        }

        _lasersActive = true;
    }
    void EndLaser()
    {
        foreach (var laser in solarLaserPrefab)
        {
            if (laser != null)
                laser.gameObject.SetActive(false);
        }
        _solarEaterBoss.ChangeState(AnimationState.SolarEater_Rotate, true);

    }
}

