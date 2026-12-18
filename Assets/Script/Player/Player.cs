using System;
using System.Collections.Generic;
using System.Linq;
using NQTrung;
using UnityEngine;
using UnityEngine.UI;

public class Player : Character
{
    public float maxSpeed;
    public float velocityStart;
    // public bool canWASD = false;

    [HideInInspector]
    public bool isLock;
    private bool isMovingUp;
    private bool isMovingDown;
    private bool isMovingLeft;
    private bool isMovingRight;
    private float velocityMoveUp;
    private float velocityMoveDown;
    private float velocityMoveLeft;
    private float velocityMoveRight;
    private int baseUnit = 2;

    #region Buff Fields
    private float speedFactor = 1f;
    private float speedAmplification = 1f;
    private float atkAmplification = 1f;
    private float massGainAmplification = 0f;
    private int unitAmplification = 0;
    private int extraUnit = 0;
    
    public float MassGainAmplification => massGainAmplification;
    public float AtkAmplification => atkAmplification;
    public int TotalUnit => baseUnit + unitAmplification + extraUnit;

    private Dictionary<string, int> buffAbility = new Dictionary<string, int>();
    public Dictionary<string, int> BuffAbility => buffAbility;

    public SolarFlareEffect flareEffect;
    public bool massGainedLimit = false;
    public int TotalMass => (int)rb.mass;

    #endregion

    public Joystick joystick;
    [SerializeField] private Camera _camera;
    public Button TapBt;
    [SerializeField] private TapAbsoreLogic _tapLogic;
    [SerializeField] private GameObject Train;

    private readonly List<LineRenderer> _lstRenderLines = new List<LineRenderer>();

    [SerializeField]
    private UnityEngine.Object _lineRendererPrefab;

    // Orbit ring drawn for each satellite (centered on the player, passing through the satellite),
    // tinted by the satellite's tier (LevelStatIndex). Index 0 = tier 1.
    [SerializeField]
    private Color[] _satelliteTierColors =
    {
        new Color(0.85f, 0.85f, 0.85f, 1f), // Tier 1 - white/gray
        new Color(0.35f, 0.90f, 0.40f, 1f), // Tier 2 - green
        new Color(0.30f, 0.60f, 1.00f, 1f), // Tier 3 - blue
        new Color(0.75f, 0.40f, 1.00f, 1f), // Tier 4 - purple
        new Color(1.00f, 0.75f, 0.20f, 1f), // Tier 5 - gold
    };

    [SerializeField, Range(16, 128)]
    private int _orbitRingSegments = 64;

    private Vector3[] _orbitRingUnitCircle;
    private Vector3[] _orbitRingBuffer;

    public float maxSpeedInput = 3f;

    private int _lineCount = 0;
    private int controllabilityFactor = 100;
    private float satelliteHealthLossTimer;
    private const float SatelliteHealthLossInterval = 2f;
    // Each carried satellite slows the player by 1% (never below 0).
    private const float SpeedPenaltyPerSatellite = 0.01f;

    public readonly Dictionary<CharacterType, int> killCounter = new Dictionary<CharacterType, int>(2);

    private CharStats NextLevelStats()
    {
        return SpawnPlanets.instance.CharacterInfos[CharacterType.Star].statLevels[_levelStatIndex + 1];
    }

    protected override void Start()
    {
        base.Start();
        canControl = true;
        isLock = true;
        //TapBt.onClick.AddListener(OnTapBtClick);

        _lineRendererPrefab.CreatePool();
    }

    protected override void OnInit()
    {
        base.OnInit();
        velocityMoveUp = 0;
        velocityMoveDown = 0;
        velocityMoveLeft = 0;
        velocityMoveRight = 0;
        UpdateMoveSpeed();

        (int upgradeValue, _) = StatToUpgradeTypes.controllability.GetStatValue();
        if (upgradeValue != -1) controllabilityFactor = upgradeValue;

        (int moreUnitValue, _) = StatToUpgradeTypes.moreUnit.GetStatValue();
        if (moreUnitValue != -1) extraUnit = moreUnitValue;

        killCounter.Clear();
    }

    public void UpdateMoveSpeed()
    {
        (int statValue, _) = StatToUpgradeTypes.speed.GetStatValue(); // Get the stat upgrade value, ignore the upgrade price
        if (statValue != -1) speedFactor = statValue / 100f;

        maxSpeed = _levelStatIndex < 0 ? maxSpeedInput : stats.moveSpeed * speedFactor * speedAmplification;
        velocityStart = maxSpeed;
    }

    // private void Update()
    // {
    //     if (canWASD)
    //     {
    //         if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) || joystick.Vertical > 0.1f)
    //         {
    //             isMovingUp = true;
    //         } else { isMovingUp = false; }
    //
    //         if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) || joystick.Vertical < -0.1f)
    //         {
    //             isMovingDown = true;
    //         } else { isMovingDown = false; }
    //
    //         if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || joystick.Horizontal < -0.1f)
    //         {
    //             isMovingLeft = true;
    //         } else { isMovingLeft = false; }
    //
    //         if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || joystick.Horizontal > 0.1f)
    //         {
    //             isMovingRight = true;
    //         } else { isMovingRight = false; }
    //     }
    //
    // }

    private void LateUpdate()
    {
        UpdateSatelliteHealthLoss();

        var satellitesCount = listSatellites.Count;
        var lineCount = _lstRenderLines.Count;

        while (satellitesCount < lineCount)
        {
            _lstRenderLines[^1].gameObject.Recycle();
            _lstRenderLines.RemoveAt(_lstRenderLines.Count - 1);
            lineCount--;
        }

        if (satellitesCount > lineCount)
            for (int i = lineCount; i < satellitesCount; i++)
            {
                _lineRendererPrefab.Use(out var go);

                var lineRenderer = go.GetComponent<LineRenderer>();
                lineRenderer.useWorldSpace = true;
                lineRenderer.loop = true;

                _lstRenderLines.Add(lineRenderer);
                lineCount++;
            }

        // tf.Rotate(Vector3.forward, _speedRotate * Time.deltaTime);

        if (satellitesCount == 0)
            return;

        EnsureOrbitRingBuffers();

        var center = tf.position;
        for (int i = 0; i < satellitesCount; i++)
        {
            var satellite = listSatellites[i];
            var ring = _lstRenderLines[i];

            if (satellite == null)
            {
                ring.positionCount = 0;
                continue;
            }

            var radius = Vector2.Distance(center, satellite.tf.position);
            for (int p = 0; p < _orbitRingBuffer.Length; p++)
                _orbitRingBuffer[p] = center + _orbitRingUnitCircle[p] * radius;

            ring.positionCount = _orbitRingBuffer.Length;
            ring.SetPositions(_orbitRingBuffer);

            var color = GetSatelliteTierColor(satellite.LevelStatIndex);
            ring.startColor = color;
            ring.endColor = color;
        }
    }

    private void EnsureOrbitRingBuffers()
    {
        int segments = Mathf.Max(16, _orbitRingSegments);
        if (_orbitRingUnitCircle != null && _orbitRingUnitCircle.Length == segments)
            return;

        _orbitRingUnitCircle = new Vector3[segments];
        _orbitRingBuffer = new Vector3[segments];
        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;
            _orbitRingUnitCircle[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
        }
    }

    private Color GetSatelliteTierColor(int tierIndex)
    {
        if (_satelliteTierColors == null || _satelliteTierColors.Length == 0)
            return Color.white;

        return _satelliteTierColors[Mathf.Clamp(tierIndex, 0, _satelliteTierColors.Length - 1)];
    }

    private float GetSatelliteSpeedMultiplier()
    {
        int count = 0;
        foreach (var satellite in listSatellites)
        {
            if (satellite != null && satellite.isActiveAndEnabled && !satellite.isDead)
                count++;
        }

        return Mathf.Max(0f, 1f - SpeedPenaltyPerSatellite * count);
    }

    private void UpdateSatelliteHealthLoss()
    {
        int healthLoss = 0;
        foreach (var satellite in listSatellites)
        {
            if (satellite != null && satellite.isActiveAndEnabled && !satellite.isDead)
                healthLoss += Mathf.Max(1, satellite.LevelStatIndex + 1);
        }

        if (isDead || !StageSystem.isGameRunning || healthLoss == 0)
        {
            satelliteHealthLossTimer = 0f;
            return;
        }

        satelliteHealthLossTimer += Time.deltaTime;
        while (satelliteHealthLossTimer >= SatelliteHealthLossInterval)
        {
            satelliteHealthLossTimer -= SatelliteHealthLossInterval;
            if (ApplyHealthLoss(healthLoss, false))
                return;
        }
    }

    private void OnDisable()
    {
        satelliteHealthLossTimer = 0f;
        for(int i = 0;i < _lstRenderLines.Count; i++)
        {
            if(_lstRenderLines[i] != null)
                _lstRenderLines[i].gameObject.SetActive(false);
        }    
    }

    protected override void FixedUpdate()
    {
        if (!canControl) return;

        Vector2 inputDirection = DemoAutopilot.Active ? DemoAutopilot.Direction : joystick.Direction; // Get joystick input (or the recorded-demo autopilot)

        // currently controllability has 6 level: 100, 105, 110, 115, 120, 125
        // that makes drive force to be:           2    4    6    8    10   12
        float driveForce = 0.4f * controllabilityFactor - 38;

        if (inputDirection.magnitude > 0.1f) // If the player is providing input  
        {
            // Smoothly adjust direction instead of instantly snapping to input 
            velocity = Vector2.Lerp(velocity, inputDirection * (maxSpeed * GetSatelliteSpeedMultiplier()), driveForce * Time.fixedDeltaTime);
        } else
        {
            // Apply gradual deceleration (momentum effect)
            velocity -= velocity * (driveForce * Time.fixedDeltaTime);

            // Stop completely when velocity is very low  
            if (velocity.magnitude < 0.05f)
                velocity = Vector2.zero;
        }

        rb.linearVelocity = velocity; // Apply velocity to Rigidbody  
    }


    private void ManageVelocity(ref float velocity, bool isMoving, bool isLocked)
    {
        if (isMoving)
        {
            if (!isLocked)
            {
                velocity += velocityStart * 0.1f * GameManager.instance.status.acceleration * Time.fixedDeltaTime;
                velocity = Mathf.Clamp(velocity, 0, maxSpeed);
            } else
            {
                velocity = maxSpeed;
            }
        } else
        {
            if (!isLocked)
            {
                velocity -= velocity * GameManager.instance.status.deceleration * Time.fixedDeltaTime;
                if (Mathf.Abs(velocity) < 0.01f)
                {
                    velocity = 0f;
                }
            } else
            {
                velocity = 0;
            }
        }
    }

    protected override void ResetExternalVelocity()
    {
        //base.ResetExternalVelocity();
        velocityMoveUp = 0;
        velocityMoveDown = 0;
        velocityMoveLeft = 0;
        velocityMoveRight = 0;
    }

    public void ResetVelocity()
    {
        velocityMoveUp = 0;
        velocityMoveDown = 0;
        velocityMoveLeft = 0;
        velocityMoveRight = 0;
        velocity = Vector2.zero;
        externalVelocity = Vector2.zero;
    }

    public void AbsorbCharacterMin()
    {
        // _tapLogic.AbsorbMin();
        _tapLogic.AbsorbMinSatellites();
    }

    public void OnTapBtClick()
    {
        /*if (CanTaptoAbsore)
        {
            Vector2 rayOrigin = _camera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, Vector2.zero);

            bool hitSomething = false;

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider != null)
                {
                    Character targetCharacter = Cache.GetCharacterCollider(hit.collider);

                    if (targetCharacter != null && targetCharacter.myFamily == myFamily && targetCharacter != this)
                    {
                        CanTaptoAbsore = false;
                        TryAbsorbCharacter(targetCharacter);
                        hitSomething = true;
                        break;
                    }
                }
            }

            if (!hitSomething && (satellites1.Count > 0 || satellites2.Count > 0))
            {
                CanTaptoAbsore = false;
                AbsorbCharacterMin();
            }
        }*/
        if (listSatellites.Count > 0) // || satellites2.Count > 0)
        {
            AbsorbCharacterMin();
        }
    }

    public void PlayerNon()
    {
        // canWASD = false;
        foreach (var line in _lstRenderLines)
        {
            line.gameObject.Recycle();
        }
        _lstRenderLines.Clear();

        canControl = false;
        circleCollider2D.enabled = false;
        Train.SetActive(false);
        ResetVelocity();

        if (_levelStatIndex > -1)
            _levelStatIndex = 0;
    }

    public void Playerable()
    {
        // canWASD = true;
        canControl = true;
        circleCollider2D.enabled = true;
        Train.SetActive(true);
        spriteRenderer.enabled = true;
    }

    public int GetNumberSpace()
    {
        int totalCount = 0;

        for (int i = listSatellites.Count - 1; i > -1; i--)
        {
            var airSpace = listSatellites[i].GetComponent<SpawnAirSpace>();

            //if(!airSpace)
            //    listSatellites.RemoveAt(i);
            //else
            //    totalCount++;

            totalCount += airSpace.spawnedAirSpaces.Count;
        }

        //
        // foreach (var a in listSatellites)
        // {
        //     var b = a.GetComponent<SpawnAirSpace>();
        //     if (b != null)
        //     {
        //         totalCount += b.spawnedAirSpaces.Count;
        //     }
        // }

        return totalCount;
    }

    public void GainNewMass(int newMass)
    {
        rb.mass += newMass;
        //if (!massGainedLimit) rb.mass += newMass;
        //else
        //{
        //    float maxAllowedMass = NextLevelStats().massRequired * 0.8f;

        //    float currentMass = rb.mass;
        //    float targetMass = currentMass + newMass;

        //    rb.mass = Mathf.Min(targetMass, maxAllowedMass);
        //}
    }

    #region Buff
    public void BuffHP(float percent)
    {
        maxHp += maxHp * percent;
        currentHp += currentHp * percent;
    }

    public void BuffMassGain(float percent)
    {
        massGainAmplification = percent;
    }

    public void BuffATK(float percent)
    {
        atkAmplification += percent;
    }

    public void BuffSpeed(float percent)
    {
        speedAmplification += percent;
    }

    public void BuffUnit(int unitBonus)
    {
        unitAmplification += unitBonus;
        onSatteliteChange?.Invoke();
    }

    public void AddAbility(string abilityType, int level)
    {
        if (!buffAbility.ContainsKey(abilityType)) buffAbility.Add(abilityType, level);
        else buffAbility[abilityType] += level;
    }

    #endregion
}
