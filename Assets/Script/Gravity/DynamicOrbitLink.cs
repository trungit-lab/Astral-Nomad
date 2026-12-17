using System.Collections;
using System.Collections.Generic;
using NQTrung;
using Solar;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DynamicOrbitLink : MonoBehaviour
{
    [SerializeField]
    private float _delayAbsorbOrbitTime = 1;

    private Player _player;
    private Collider2D _collider;

    private readonly HashSet<int> _listAbsorbQueue = new HashSet<int>();

    public bool IsReady => _player != null && _player.stats != null;

    public void Init(Character owner)
    {
        _player = GameManager.instance.Player;
        gameObject.SetActive(_player.stats.canAbsorbOthers);

        _collider = GetComponent<Collider2D>();
        ((CircleCollider2D)_collider).radius = _player.stats.absorbRadius;

        _collider.enabled = _player.stats.canAbsorbOthers;
        _collider.isTrigger = _player.stats.canAbsorbOthers;
    }

    private void OnDisable()
    {
        if (_collider)
            _collider.enabled = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Logs.Info($"{_owner.name}/ {other.gameObject.name} OnTriggerEnter2D");
        if (false == other.CompareTag(Tags.Planet) || _player == null || _player.isDead || _player.gameObject.activeSelf == false)
            return;

        var target = other.gameObject.GetComponent<Character>();
        var id = other.GetInstanceID();

        if (!target
            || target.isDead
            // || target.stats == null
            || target.stats.canBeAbsorbed == false
            || _listAbsorbQueue.Contains(id) // in queue
            || _player.listSatellites.Contains(target) // Current in lst satellites
            || target.isCapturing
            || target.isCapture
            || _player.listSatellites.Count >= _player.TotalUnit)
            return;

        target.isCapturing = true;
        _listAbsorbQueue.Add(id);
        StartCoroutine(StartOrbit(target, id));
    }

    private IEnumerator StartOrbit(Character absorbTarget, int id)
    {
        Logs.Info($"Start To Orbit {absorbTarget.name}");
        yield return new WaitForSeconds(_delayAbsorbOrbitTime);

        absorbTarget.isCapturing = false;
        _listAbsorbQueue.Remove(id);

        BecomeSatellite(absorbTarget);
    }

    // Re-links a satellite restored from the save file. Quest and stage counters are not counted again.
    public bool RestoreSatellite(Character satellite)
    {
        if (!IsReady || satellite == null || _player.listSatellites.Count >= _player.TotalUnit)
            return false;

        satellite.transform.position = _player.transform.position + Vector3.right * 0.5f;
        return BecomeSatellite(satellite, true);
    }

    private bool BecomeSatellite(Character absorbTarget, bool fromSave = false)
    {
        var pos = _player.transform.position;
        var dist = Vector2.Distance(absorbTarget.transform.position, pos);

        if (dist > _player.stats.absorbRadius || _player.listSatellites.Count >= _player.TotalUnit)
            return false;

        absorbTarget.rb.linearVelocity = Vector2.zero;
        absorbTarget.host = _player;
        // absorbTarget.tf.SetParent(_owner.tf);
        absorbTarget.radius = _player.stats.orbitConfigs[_player.listSatellites.Count].radiusLink;

        absorbTarget.isCapture = true;
        absorbTarget.spinSpeed = _player.stats.orbitConfigs[_player.listSatellites.Count].rotationSpeed;// _owner.stats.orbitRotationSpeed * _owner.stats.radiusLinks[0] / absorbTarget.radius;

        // absorbTarget.angle = Mathf.Atan2(absorbTarget.tf.position.y - _owner.tf.position.y, absorbTarget.tf.position.x - absorbTarget.tf.position.x);

        absorbTarget.satelliteIndex = -1;
        _player.listSatellites.Add(absorbTarget);
        var laser = absorbTarget.orbitalRailgun;
        if (laser != null && _player.BuffAbility.ContainsKey("buffOrbitalRailgun"))
        {
            laser.gameObject.SetActive(_player.BuffAbility["buffOrbitalRailgun"] > 0);
            laser.CaculateStatsByLevel(_player.BuffAbility["buffOrbitalRailgun"]);
        }

        _player.UpdatePlanetsUI(0);
        if (!fromSave)
        {
            QuestCounterIds.LinkPlanets.UpdateQuestData(1);
            StageDataTypes.MaxLinkPlanet.UpdateMaxData(_player.listSatellites.Count);
        }

        _player.SortSatellites();

        if (_player.isPlayer)
        {
            // Increase max shield for player
            // This is just a test code, in the future we will update player's max shield based on the level of the planet (sattelite upgrade function)
            _player.onSatteliteChange?.Invoke();

            var a = HUDSystem.Instance.GetActivePanel<InGamePanel>();
            a.UpdateListPlanet();
        }

        var b = absorbTarget.gameObject.GetComponent<LevelPlanet>();
        b.LinkPlanet();

        var tower = absorbTarget.GetComponent<Tower>();
        tower.StartScanAndFire();
        return true;
    }

}