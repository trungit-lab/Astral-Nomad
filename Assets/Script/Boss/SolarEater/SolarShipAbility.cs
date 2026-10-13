using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SolarShipAbility : MonoBehaviour,IBossAbility
{
    [SerializeField] private GameObject solarShipPref;
    [SerializeField] private List<Transform> shootPoints;
    [SerializeField] private float spawnDelayTime = 1.0f;
    [SerializeField] private int _turnCount = 3;
    [SerializeField] private Transform root;

    private SolarEaterBoss _solarEaterBoss;
    private Character _owner;
    private Player _player;

    public void InitSpawner(Character spawner)
    {
        _owner = spawner;
        if (_player == null)
        {
            var pGo = GameObject.FindGameObjectWithTag(Tags.Player);
            _player = pGo ? pGo.GetComponent<Player>() : null;
        }
        _solarEaterBoss = _owner.GetComponent<SolarEaterBoss>();
    }

    public IEnumerator DoAction()
    {
        for (int turn = 0; turn < _turnCount; turn++)
        {
            _solarEaterBoss.ChangeState(AnimationState.Attack_2, false);
            yield return new WaitForSeconds(spawnDelayTime);
            foreach (var point in shootPoints)
            {
                if (point != null)
                {
                    var ship = Instantiate(solarShipPref, point.position, point.rotation);
                    AlienController alienController = ship.GetComponentInChildren<AlienController>();
                    if (alienController != null)
                    {
                        alienController.SetStartDirection((point.position - root.position).normalized);
                    }
                }
            }
            yield return new WaitForSeconds(1f - spawnDelayTime);
        }
        _solarEaterBoss.ChangeState(AnimationState.SolarEater_Rotate, true);
    }
}
