using System.Collections;
using UnityEngine;
using NQTrung;
using Random = UnityEngine.Random;
using UnityEngine.UI;
using TMPro;

public enum BossStates
{
    MoveToPlayer,
    DoAbility,
    Count,
}
[RequireComponent(typeof(Character))]
public abstract class BaseBoss : MonoBehaviour
{
    [Header("Ability Settings")]
    [SerializeField] protected float _minDelayAbility = 5f;
    [SerializeField] protected float _maxDelayAbility = 10f;
    [SerializeField] protected GameObject _bulletPrefab;
    [SerializeField] private Image fillBarHealth;
    [SerializeField] private TextMeshProUGUI healthTxt;

    [SerializeField] protected BossStates _state = BossStates.MoveToPlayer;

    protected Character _character;
    protected Player _player;
    protected IBossAbility[] _abilities;
    protected float _delayNextAbility;
    private Coroutine bossAudioStartup;

    protected virtual void Awake()
    {
        _character = GetComponent<Character>();
        _abilities = GetComponentsInChildren<IBossAbility>();
        if (_abilities == null)
            _abilities = System.Array.Empty<IBossAbility>();
        if(_character != null)
        {
            _character.rb.bodyType = RigidbodyType2D.Static;
        }
            
    }
    void OnEnable()
    {
        if(_character != null)
            _character.onHpChanged += UpdateHealthBar;

        bossAudioStartup = StartCoroutine(StartBossAudio());
    }

    private IEnumerator StartBossAudio()
    {
        // Pool prewarming activates and deactivates the prefab in the same frame.
        yield return null;
        bossAudioStartup = null;
        var audio = AudioManager.instance;
        audio?.PlayMusic(Tags.EntityBattle, gameObject);
        audio?.PlayLoopingSFX(Tags.EntitySound, gameObject);
    }

    public Character Character => _character;

    // Keep the boss inside the battle ring whatever moves it (chasing, dashes, knockback).
    protected virtual void FixedUpdate()
    {
        if (_character == null || _character.rb == null)
            return;
        var arena = StageSystem.ActiveArena;
        if (arena == null)
            return;

        Vector2 pos = _character.rb.position;
        Vector2 clamped = arena.ClampInside(pos, StageSystem.BodyRadius(_character));
        if (clamped == pos)
            return;

        _character.rb.position = clamped;
        _character.transform.position = new Vector3(clamped.x, clamped.y, _character.transform.position.z);

        // Drop the outward part of the motion so it does not keep pushing against the edge.
        Vector2 outward = (pos - arena.Center).normalized;
        _character.rb.linearVelocity = RemoveOutward(_character.rb.linearVelocity, outward);
        _character.velocity = RemoveOutward(_character.velocity, outward);
        _character.externalVelocity = RemoveOutward(_character.externalVelocity, outward);
    }

    private static Vector2 RemoveOutward(Vector2 v, Vector2 outward)
    {
        float d = Vector2.Dot(v, outward);
        return d > 0f ? v - outward * d : v;
    }

    protected virtual IEnumerator Start()
    {
        // Initialize bullet pool if prefab exists
        UpdateHealthBar(_character.CurrentHp,_character.MaxHp);
        if (_bulletPrefab != null)
        {
            UbhObjectPool.instance.CreatePool(_bulletPrefab, 8);
        }

        // Wait until player is found
        do
        {
            yield return null;
            var p = GameObject.FindGameObjectWithTag(Tags.Player);
            if (!p)
                continue;
            _player = p.GetComponent<Player>();
        } while (!_player);
        // Initialize boss
        InitializeBoss();
        yield return new WaitForSeconds(5f);
        _character.rb.bodyType = RigidbodyType2D.Dynamic;


        RandomDelayToNext();

        // Startup delay
        yield return new WaitForSeconds(_minDelayAbility);

        // Main loop
        while (_player && _player.isDead == false)
        {
            yield return null;

            if (_state == BossStates.MoveToPlayer)
            {
                MoveToPlayer();
            }

            _delayNextAbility -= Time.deltaTime;
            if (_delayNextAbility > 0)
                continue;

            RandomNextState();

            if (_state != BossStates.MoveToPlayer)
            {
                StopMoving();

                yield return DoRandomAbility();

                yield return new WaitForSeconds(1f);
            }

            RandomDelayToNext();
            _state = BossStates.MoveToPlayer;
        }

        StopMoving();
        gameObject.Recycle();
    }

    // Initialize boss-specific settings. Override for custom initialization.
    protected virtual void InitializeBoss()
    {
        _character.velocity = Vector2.zero;
        _character.externalVelocity = Vector2.zero;
        _state = BossStates.MoveToPlayer;
    }

    // Movement logic when state is MoveToPlayer. Override for custom movement.
    protected abstract void MoveToPlayer();

    protected void RandomDelayToNext()
    {
        // If HP < 50% base, reduce delay between abilities
        var scale = (_character.CurrentHp <= 0.5f * _character.stats.baseHp) ? 0.5f : 1f;
        _delayNextAbility += Random.Range(_minDelayAbility, _maxDelayAbility) * scale;
    }

    protected void RandomNextState()
    {
        _state = (BossStates)Random.Range(0, (int)BossStates.Count);
    }

    protected virtual void StopMoving()
    {
        _character.velocity = Vector2.zero;
        _character.externalVelocity = Vector2.zero;
        _character.mainVelocity = Vector2.zero;
        _character.rb.linearVelocity = Vector2.zero;

    }

    protected IEnumerator DoRandomAbility()
    {
        if (_abilities.Length < 1)
            yield break;

        var ability = _abilities[Random.Range(0, _abilities.Length)];
        ability.InitSpawner(_character);

        yield return ability.DoAction();
    }

    protected virtual void OnDisable()
    {
        if (bossAudioStartup != null)
        {
            StopCoroutine(bossAudioStartup);
            bossAudioStartup = null;
        }
        var audio = AudioManager.instance;
        audio?.StopLoopingSFX(gameObject);
        audio?.StopMusic(Tags.EntityBattle, gameObject);
        UbhObjectPool.instance?.RemoveAllPool();
        if(_character != null)
            _character.onHpChanged -= UpdateHealthBar;
    }
    public void UpdateHealthBar(float currentHp, float maxHp)
    {
        if(fillBarHealth == null || healthTxt == null) return;
        fillBarHealth.fillAmount = (float) (currentHp / maxHp);
        healthTxt.text = ((int)currentHp) + "/" + ((int)maxHp);
    }
}

