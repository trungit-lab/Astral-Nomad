using System;
using System.Collections;
using NQTrung;
using UnityEngine;
using Random = UnityEngine.Random;
public class RandomShootAbility : MonoBehaviour, IBossAbility
{
    [SerializeField]
    private float _delayAfterShoot = 2;

    private UbhShotCtrl[] _shotCtrls;

    private UbhShotCtrl _shooter;
    private Character _spawner;

    public void InitSpawner(Character spawner)
    {
        _spawner = spawner;
    }

    private void Awake()
    {
        _shotCtrls = GetComponentsInChildren<UbhShotCtrl>();
    }

    private void OnEnable()
    {
        RandomSpiral();
    }

    public IEnumerator DoAction()
    {
        Logs.Info("Shooting with Starting Spiral");
        _shooter.gameObject.SetActive(true);

        InitShootStat();

        _shooter.StartShotRoutine();

        yield return new WaitForSeconds(2f);

        while (_shooter.shooting)
        {
            yield return null;
        }

        _shooter.StopShotRoutine();
        yield return null;

        RandomSpiral();

        yield return new WaitForSeconds(_delayAfterShoot);
    }

    private void InitShootStat()
    {
        if (_shooter.m_shotList == null || _shooter.m_shotList.Count < 1)
            return;

        for (int i = _shooter.m_shotList.Count - 1; i >= 0; i--)
        {
            var shot = _shooter.m_shotList[i];

            shot.m_shotObj.m_bulletSpeed = _spawner.stats.bulletSpeed;
            shot.m_shotObj.m_maxSpeed = _spawner.stats.bulletSpeed;
            var bullet =  shot.m_shotObj.m_bulletPrefab.GetComponent<Bullet>();
            bullet.damage = Mathf.FloorToInt(_spawner.stats.bulletDamage);
            bullet.speed = _spawner.stats.bulletSpeed;
            bullet.characterOwner = _spawner;
        }
    }

    private void RandomSpiral()
    {
        _shooter = _shotCtrls[Random.Range(0, _shotCtrls.Length)];
    }
}