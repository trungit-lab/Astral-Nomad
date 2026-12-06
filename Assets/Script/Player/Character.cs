using NQTrung;
using Solar;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Character : MonoBehaviour
{
    public CharacterType characterType => _characterInfo ? _characterInfo.characterType : CharacterType.Asteroid;
    //public GeneralityType generalityType => _characterInfo ? _characterInfo.generalityType : GeneralityType.Asteroid;
    public Rigidbody2D rb;
    public Transform tf;

    public CircleCollider2D circleCollider2D;
    // public CircleCollider2D orbit1Collider;
    // public CircleCollider2D orbit2Collider;

    public CircleCollider2D attractCollier;

    private DynamicOrbitLink _dynamicOrbitLink;

    public Vector2 velocity;
    public Vector2 externalVelocity = Vector2.zero;
    public Vector2 mainVelocity;

    public bool isPlayer;
    [NonSerialized]
    public bool isDead = true;
    public bool canControl;
    public bool isBasicReSpawn;
    public SpriteRenderer spriteRenderer;
    // public List<Character> satellites1;
    // public float radiusOrbit1;
    // public float spinSpeedOrbit1;
    // public List<Character> satellites2;
    // public float radiusOrbit2;
    // public float spinSpeedOrbit2;
    // public List<CharacterType> TypeList;

    public System.Action<float, float> onHpChanged; // <CurrentHP, MaxHP> -> UI "Health Bar Planet"
    public bool isBoss => characterType == CharacterType.Boss;

    [Header("========= Orbit =========")]
    public Character host;
    public float radius; // Bán kính quỹ đạo
    public float spinSpeed; // Tốc độ quay
    public float angle;
    public bool isCapture;
    public bool canCapture;

    [Header("======= Other =======")]
    public int Kill;
    public int KillPlanet;
    public bool EvolutionDone = false;
    public Character myFamily;
    public bool isSetup;

    [Header("======= HP System =======")]
    [SerializeField] public float currentHp;
    public float maxHp;
    
    // Public properties for HP access
    public float CurrentHp => currentHp;
    public float MaxHp => maxHp;
    private float x, y;
    private Vector2 direction, tmp, dirVeloc;
    private Vector3 contactPoint;

    protected float _speedRotate;
    public bool CanTaptoAbsore = true;

    // actor
    public System.Action increaseRank;
    public System.Action decreaseRank;

    public System.Action changeGener;
    public System.Action onSatteliteChange;

    private CharacterInfo _characterInfo;
    protected int _levelStatIndex = -1;
    public CharStats stats;

    // private bool _initialized;

    // public List<Character> listSatellites = new List<Character>();

    // public bool isCapturing;
    public int LevelStatIndex => _levelStatIndex;
    private UpdateStatusCharacter updateStatusCharacter;

    // private bool _initialized;

    public List<Character> listSatellites = new List<Character>();

    public bool isCapturing;
    public int satelliteIndex = -1;

    private bool _rotation;
    private int darkMatterGiveAmount = 0;

    public int consumeCounter;

    private Tower _tower;
    // New collision bounce
    public bool canRotate {get; set;}
    float collisionCooldown = 1f;
    float collisionTimer;

    public int VisualIndex;

    public OrbitalRailgunEffect orbitalRailgun;
    [SerializeField] private Transform model;
    public Transform Model => model;

    private void Awake()
    {
        _tower = GetComponent<Tower>();
    }


    protected virtual void Start()
    {
        _speedRotate = GenerateRandomValue();
        canRotate = true;
        // if (isPlayer)
        // {
        //     TypeList.Add(this.characterType);
        // }

    }

    private void OnDisable()
    {
        if (!host)
            return;

        satelliteIndex = -1;
        host.listSatellites.Remove(this);

        if (host.isPlayer) host.onSatteliteChange?.Invoke();


        isDead = true;
    }

    public void Init(CharacterType charType)
    {
        // Logs.Info($"Init Character Stats: {name}");
        _characterInfo = SpawnPlanets.instance.CharacterInfos[charType];
        _levelStatIndex = (_characterInfo != null && _characterInfo.statLevels is { Count: > 0 }) ? 0 : -1;

        if (_levelStatIndex < 0)
        {
            Logs.Error($"Dont Support Stats Type: {charType}");
            return;
        }

        stats = _characterInfo.statLevels[_levelStatIndex];
        if(charType != CharacterType.EnemyChaser && charType != CharacterType.EnemyShooter)
        {
            spriteRenderer.sprite = stats.sprite;
        }
        
        // Set mass for physics (keep it constant, don't use as HP)
        rb.mass = stats.baseHp;
        if (isPlayer && StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial) rb.mass = 190;
        
        // Initialize HP system (separate from mass)
        maxHp = stats.baseHp;
        currentHp = maxHp;
        
        darkMatterGiveAmount = stats.darkMatterGiveAmount;
        _dynamicOrbitLink = GetComponentInChildren<DynamicOrbitLink>();
        _dynamicOrbitLink?.Init(this);

        if (!updateStatusCharacter)
            updateStatusCharacter = gameObject.GetComponent<UpdateStatusCharacter>();

        updateStatusCharacter?.Init();

        // GetComponentInChildren<CharacterTrail>()?.InitTrail();

        circleCollider2D.radius = stats.collisionRadius;
        attractCollier.radius = stats.absorbRadius;

        _speedRotate = stats.rotationSpeed;

        isDead = false;
        consumeCounter = 0;

        if (_tower)
            _tower.StartScanAndFire();

        if (isPlayer)
            HUDSystem.Instance.Show<InGamePanel>().UpdateListPlanet();
    }

    public void UpdateStats()
    {
        updateStatusCharacter?.UpdateStat();
    }
    public bool TakeDamage(float damage)
    {
        if (isDead) return false;
        
        if(isPlayer && StageSystem.instance.currentGameStageType == GameStageTypes.Tutorial)
        {
            damage = MathF.Max(0, 5);
        }
        return ApplyHealthLoss(damage, true);
    }

    protected bool ApplyHealthLoss(float damage, bool playHitSound)
    {
        if (isDead)
            return false;

        currentHp -= damage;
        currentHp = Mathf.Max(0, currentHp);
        onHpChanged?.Invoke(currentHp, maxHp);//Kích hoạt sự kiện để UI cập nhật
        if (playHitSound)
        {
            if (isPlayer) UpdatePlanetsUI();
            else if (host != null && host.isPlayer) host.UpdatePlanetsUI();
        }
        if (currentHp <= 0 && !isDead)
        {
            isDead = true;
            updateStatusCharacter?.HandleDeath();
            return true;
        }
        if (isPlayer && playHitSound && damage > 0f)
            AudioManager.instance?.RandomPlayHit(gameObject);
        return false;
    }

    public void RestoreFullHp()
    {
        currentHp = maxHp;
    }
    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHp = Mathf.Min(maxHp, currentHp + amount);
        onHpChanged?.Invoke(currentHp, maxHp);
    }
    // public void SetMaxHp(float newMaxHp)
    // {
    //     float hpRatio = maxHp > 0 ? currentHp / maxHp : 1f;
    //     maxHp = newMaxHp;
    //     currentHp = maxHp * hpRatio;
    //     onHpChanged?.Invoke(currentHp, maxHp);
    // }

    private void OnEnable()
    {
        isCapturing = false;
        circleCollider2D.enabled = true;
        // orbit1Collider.enabled = true;
        // orbit2Collider.enabled = true;
        // spinSpeedOrbit1 = .6f;
        // spinSpeedOrbit2 = -.4f;
        if (!isSetup)
            OnInit();
    }

    protected virtual void OnInit()
    {
        AllWhenDie();
        myFamily = this;
        isCapture = false;
        host = null;
        canCapture = true;
    }

    private void Update()
    {
        if (_rotation && host)
        {

            x = Mathf.Cos(angle) * radius;
            y = Mathf.Sin(angle) * radius;

            // Cập nhật vị trí của đối tượng
            tf.position = host.tf.position + new Vector3(x, y, 0f);

            angle += spinSpeed * Time.deltaTime;
        }

        if (host != null && tf != null)
        {
            myFamily = host.myFamily;
            // if (host.listSatellites.Contains(this))
            //     radius = host.radiusOrbit1;
            // if (host.satellites2.Contains(this))
            //     radius = host.radiusOrbit2;
        }
        if (canRotate)
        {
            if(model == null)
                tf.Rotate(Vector3.forward, _speedRotate * Time.deltaTime);
            else
                model.Rotate(Vector3.forward, _speedRotate * Time.deltaTime);

        }
    }

    protected virtual void FixedUpdate()
    {
        /* if (!this.isPlayer)
         {
             externalVelocity.x -= externalVelocity.x * GameManager.instance.status.deceleration * Time.fixedDeltaTime;
             externalVelocity.y -= externalVelocity.y * GameManager.instance.status.deceleration * Time.fixedDeltaTime;
             externalVelocity = new Vector2(externalVelocity.x, externalVelocity.y);
         }*/
        // if (this.isPlayer)
        // {
        //     velocity.x -= velocity.x * GameManager.instance.status.deceleration * Time.fixedDeltaTime;
        //     velocity.y -= velocity.y * GameManager.instance.status.deceleration * Time.fixedDeltaTime;
        //     velocity = new Vector2(velocity.x, velocity.y);
        // }
        mainVelocity = velocity + externalVelocity;
        if(rb.bodyType == RigidbodyType2D.Static) return;

        if (this.host == null)
            if (float.IsNaN(mainVelocity.x) || float.IsNaN(mainVelocity.y))
            {
                // Nếu tính toán bị lỗi (NaN), reset về 0 để không crash game
                mainVelocity = Vector2.zero;
                velocity = Vector2.zero;
                externalVelocity = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.linearVelocity = mainVelocity;
            }
        else
        {
            // rb.velocity = Vector2.zero;
            direction = host.tf.position - tf.position;

            if (spinSpeed >= 0f)
            {
                if (tf.position.y >= host.tf.position.y)
                    tmp = new Vector2(-spinSpeed, 0);
                else
                    tmp = new Vector2(spinSpeed, 0);
            } else
            {
                if (tf.position.y >= host.tf.position.y)
                    tmp = new Vector2(spinSpeed, 0);
                else
                    tmp = new Vector2(-spinSpeed, 0);
            }

            dirVeloc = CalculateProjection(tmp, direction);
            velocity = dirVeloc.normalized * (spinSpeed * GameManager.instance.status.coefficientGravitational * 3);
        }

        if (characterType != CharacterType.LifePlanet || !gameObject.activeSelf)
        {
            EvolutionDone = false;
        }
    }

    //=================================== VA CHAM DAN HOI ============================================ 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Player) || collision.gameObject.CompareTag(Tags.Planet))
        {
            contactPoint = collision.GetContact(0).point;
            Character character = collision.gameObject.GetComponent<Character>();
            if (character == null)
                return;

            if (!character.gameObject.activeSelf || !gameObject.activeSelf)
                return;

            if (character == host || listSatellites.Contains(character)) // || satellites2.Contains(character))
                return;

            // Logs.Info($"{gameObject.name} Character OnCollision with other: {collision.gameObject.name}");
            HandleCollision(character);
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(Tags.Player) &&
            !collision.gameObject.CompareTag(Tags.Planet))
            return;

        collisionTimer -= Time.deltaTime;
        if (collisionTimer > 0f)
            return;

        Character character = collision.gameObject.GetComponent<Character>();
        if (character == null)
            return;

        if (!character.gameObject.activeSelf || !gameObject.activeSelf)
            return;

        if (character == host || listSatellites.Contains(character))
            return;

        contactPoint = collision.GetContact(0).point;

        HandleCollision(character);
        collisionTimer = collisionCooldown;
    }

    public void ClearSatellites()
    {
        foreach (var satellite in listSatellites)
        {
            satellite.satelliteIndex = -1;
            satellite.host = null;
        }

        listSatellites.Clear();

        if (isPlayer) onSatteliteChange?.Invoke();
    }

    public void HandleCollision(Character character)
    {
        float gravitational = (mainVelocity - character.mainVelocity).magnitude;

        if (host)
        {
            // StartCoroutine(WaitOrbit());
            if (host.listSatellites.Contains(this))
            {
                satelliteIndex = -1;
                //host.listSatellites.Remove(this);
                //this.transform.SetParent(null);

                //if (host.isPlayer)
                //{
                //    var a = HUDSystem.Instance.GetActivePanel<InGamePanel>();
                //    a.SetDataForListPlanet(this);
                //}

                //var b = gameObject.GetComponent<LevelPlanet>();
                //b.UnlinkPlanet();

                //host.AddToSatellitesList();
            }
            //host.onSatteliteChange?.Invoke();
            //host = null;
            //isCapture = false;
        }

        #region OLD CODE

        //}

        //========================================================= logic asteroid
        //if (generalityType == GeneralityType.Asteroid)
        //{
        //    if (character.generalityType == GeneralityType.Asteroid)
        //    {
        //        if (characterType == character.characterType)
        //        {
        //            //if (isPlayer && characterType == CharacterType.Meteoroid && !TutorialLogic.instance.Phase3Active)
        //            //    TutorialLogic.instance.Phase3Active = true;


        //            if (gravitational <= GameManager.instance.status.minimumMergeForce)
        //            {
        //                Vector2 velocity = (2 * rb.mass * mainVelocity + (character.rb.mass - rb.mass) * character.mainVelocity) / (rb.mass + character.rb.mass);
        //                character.velocity = new Vector2(velocity.x, velocity.y);
        //                character.ResetExternalVelocity();
        //                AudioManager.instance.RandomPlayHit(character.gameObject);
        //                VfxManager.instance.CrashVfx(contactPoint, transform.rotation);
        //            } else
        //            {
        //                if (this.isPlayer)
        //                {
        //                    MergeCharacter(this, character);
        //                    Vector2 velocityS = (character.rb.mass * character.velocity + rb.mass * velocity) / (rb.mass + character.rb.mass);
        //                    velocity = new Vector2(velocityS.x, velocityS.y);
        //                } else if (this.GetInstanceID() > character.GetInstanceID())
        //                {
        //                    MergeCharacter(this, character);
        //                    Vector2 velocityS = (character.rb.mass * character.velocity + rb.mass * velocity) / (rb.mass + character.rb.mass);
        //                    velocity = new Vector2(velocityS.x, velocityS.y);
        //                }
        //            }
        //        } else if (characterType > character.characterType)
        //        {
        //            MergeCharacter(this, character);
        //            Vector2 velocityS = (character.rb.mass * character.velocity + rb.mass * velocity) / (rb.mass + character.rb.mass);
        //            velocity = new Vector2(velocityS.x, velocityS.y);
        //            SpawnPlanets.instance.DeActiveCharacter(character);
        //        }
        //    } else
        //    {
        //        if (character.characterType == CharacterType.BlackHole)
        //            return;
        //        LogicMassDamage.instance.OnDamage(character, this);
        //        //SpawnPlanets.instance.DeActiveCharacter(this);
        //        if (characterType == CharacterType.Asteroid)
        //            VfxManager.instance.PlanetDestroyVfx(character.tf.position, character.tf.rotation, 0);
        //    }
        //    return;
        //}

        //========================================================== logic BlackHole
        //if (generalityType == GeneralityType.BlackHole)
        //{
        //    if (character.generalityType == GeneralityType.BlackHole)
        //    {
        //        if (this.rb.mass > character.rb.mass)
        //            MergeCharacter(this, character);
        //    } else
        //        MergeCharacter(this, character);
        //    return;
        //}

        //================================================================== other logic
        //if (generalityType != GeneralityType.BlackHole)
        //{
        //    if (character.characterType == CharacterType.BlackHole)
        //        return;

        #endregion

        LogicMassDamage.instance.OnDamage(character, this);
        VfxManager.instance.CrashVfx(contactPoint, transform.rotation);

        //if (gameObject.GetInstanceID() > character.gameObject.GetInstanceID())
        //{
        //    if (this.rb.mass >= SpawnPlanets.instance.CharacterInfos[this.characterType].requiredMass
        //        && character.rb.mass >= SpawnPlanets.instance.CharacterInfos[character.characterType].requiredMass)
        //    {
        //        //VfxManager.instance.CrashVfx(contactPoint, transform.rotation);
        //        //AudioManager.instance.RandomPlayHit(character.gameObject);
        //    }
        //}
        Vector2 v = (2 * rb.mass * mainVelocity + (character.rb.mass - rb.mass) * character.mainVelocity) / (rb.mass + character.rb.mass);
        character.velocity = new Vector2(v.x, v.y);
        character.ResetExternalVelocity();

        //SpecialCollision(character);
        //}
    }

    private void SpecialCollision(Character character)
    {
        if (character.isPlayer)
        {
            switch (this.characterType)
            {
                case CharacterType.MeteoroidGolden: CollectedResourcesManager.instance.CollectingDarkMatter(darkMatterGiveAmount); break;
            }
        }
    }

    //public void MergeCharacter(Character c1, Character c2)
    //{
    //    AudioManager.instance.PlaySFX(Tags.Eat, c1.gameObject);
    //    LogicPointAbsore.instance.AddPoint(c1, c2);
    //    //SpawnPlanets.instance.ActiveCharacter(c2, c2.characterType);
    //    //SpawnPlanets.instance.DeActiveCharacter(c2);
    //    if (!c2.isPlayer)
    //    {
    //        c2.AllWhenDie();
    //        c2.EvolutionDone = false;
    //        c2.circleCollider2D.enabled = false;
    //        c2.velocity = Vector2.zero;
    //        c2.externalVelocity = Vector2.zero;
    //        c2.tf.DOScale(Vector3.zero, 0.7f)
    //            .OnComplete(() =>
    //            {
    //                c2.tf.DOScale(new Vector3(1f, 1f, 1f), 0);
    //                c2.gameObject.SetActive(false);
    //            });
    //    } else
    //    {
    //        if (ReSpawnPlayer.Instance.lifeCount > 1)
    //            StartCoroutine(ReSpawnPlayer.Instance.GoTele());
    //        else
    //            ReSpawnPlayer.Instance.ResPlayer();

    //        if (c2.characterType == CharacterType.Meteoroid)
    //            c2.rb.mass = 1f;
    //    }
    //}

    protected virtual void ResetExternalVelocity()
    {
        externalVelocity = Vector2.zero;
    }

    private Vector2 CalculateProjection(Vector2 v1, Vector2 v2)
    {
        // Tính phép chiếu vector v1 lên v2
        Vector2 projV1OnV2 = Vector2.Dot(v1, v2.normalized) * v2.normalized;

        // Tính vector vuông góc với v2
        Vector2 orthogonalV2 = new Vector2(-v2.y, v2.x);

        // Tính phép chiếu vector v1 lên vector vuông góc với v2
        Vector2 projV1OnOrthogonalV2 = Vector2.Dot(v1, orthogonalV2.normalized) * orthogonalV2.normalized;

        return projV1OnOrthogonalV2;
    }

    public void AllWhenDie()
    {
        foreach (Character t in listSatellites)
        {
            if (t != null)
            {
                t.host = null;
                t.isCapture = false;
                t.myFamily = t;
                //t.tf.SetParent(SpawnPlanets.instance.tfPooling);
            }
        }
        // foreach (Character t in satellites2)
        // {
        //     if (t != null)
        //     {
        //         t.host = null;
        //         t.isCapture = false;
        //         t.myFamily = t;
        //         t.tf.SetParent(SpawnPlanets.instance.tfPooling);
        //     }
        // }
        if (host)
        {
            if (host.listSatellites.Contains(this))
            {
                host.listSatellites.Remove(this);
                // host.AddToSatellitesList();
                // if (host.listSatellites.Count >= 2)
                // {
                //     float angleStart = Mathf.Atan2(this.tf.position.y - host.tf.position.y, this.tf.position.x - host.tf.position.x);
                //     SortSatellites(host.listSatellites, angleStart);
                //     host.ResetAnglelistSatellites();
                // }

                host.SortSatellites();

            }
            // if (host.satellites2.Contains(this))
            // {
            //     host.satellites2.Remove(this);
            //     host.AddToSatellitesList();
            //     if (host.satellites2.Count >= 2)
            //     {
            //         float angleStart = Mathf.Atan2(this.tf.position.y - host.tf.position.y, this.tf.position.x - host.tf.position.x);
            //         SortSatellites(host.satellites2, angleStart);
            //         host.ResetAngleSatellites2();
            //     }
            // }
        }
        host = null;
        isCapture = false;
        //if (!isPlayer)
        //    tf.SetParent(SpawnPlanets.instance.tfPooling);
        listSatellites.Clear();
        onSatteliteChange?.Invoke();
        // satellites2.Clear();
    }

    public int GenerateRandomValue()
    {
        int randomValue = Random.Range(80, 111);
        int sign = Random.Range(0, 2) * 2 - 1;
        return randomValue * sign;
    }

    // public void ResetAnglelistSatellites()
    // {
    //     if (listSatellites.Count > 1)
    //     {
    //         int satelliteCount = listSatellites.Count;
    //         float angleIncrement = 6.28f / satelliteCount;
    //         float angleStart = Mathf.Atan2(listSatellites[0].tf.position.y - this.tf.position.y, listSatellites[0].tf.position.x - this.tf.position.x);
    //         for (int i = 0; i < satelliteCount; i++)
    //         {
    //             Character satellite = listSatellites[i];
    //             float newAngle = angleStart - i * angleIncrement;
    //             satellite.angle = NormalizeAngle(satellite.angle);
    //             newAngle = NormalizeAngle(newAngle);
    //             float angleVariation = Mathf.Abs(satellite.angle - newAngle);
    //             if (angleVariation > 3.14f)
    //             {
    //                 if (newAngle < satellite.angle)
    //                     satellite.angle -= 6.28f;
    //                 else
    //                     newAngle -= 6.28f;
    //             }
    //             DOTween.To(() => satellite.angle, x => satellite.angle = x, newAngle, 1f);
    //
    //         }
    //     }
    // }

    // public void ResetAngleSatellites2()
    // {
    //     if (satellites2.Count > 1)
    //     {
    //         int satelliteCount = satellites2.Count;
    //         float angleIncrement = 6.28f / satelliteCount;
    //         float angleStart = Mathf.Atan2(satellites2[0].tf.position.y - this.tf.position.y, satellites2[0].tf.position.x - this.tf.position.x);
    //         for (int i = 0; i < satelliteCount; i++)
    //         {
    //             Character satellite = satellites2[i];
    //             float newAngle = angleStart - i * angleIncrement;
    //             satellite.angle = NormalizeAngle(satellite.angle);
    //             newAngle = NormalizeAngle(newAngle);
    //             float angleVariation = Mathf.Abs(satellite.angle - newAngle);
    //             if (angleVariation > 3.14f)
    //             {
    //                 if (newAngle < satellite.angle)
    //                     satellite.angle -= 6.28f;
    //                 else
    //                     newAngle -= 6.28f;
    //             }
    //             DOTween.To(() => satellite.angle, x => satellite.angle = x, newAngle, 2f);
    //
    //         }
    //     }
    // }

    /// <summary>
    /// Sort with new link radius
    /// </summary>
    public void SortSatellites()
    {
        for (int i = 0; i < listSatellites.Count; i++)
        {
            var satellite = listSatellites[i];

            if (!satellite || listSatellites[i].gameObject.activeSelf == false)
            {
                listSatellites.RemoveAt(i);
                --i;
                if (satellite)
                    satellite.satelliteIndex = -1;
                continue;
            }

            if (satellite.satelliteIndex == i)
                continue;

            satellite.satelliteIndex = i;
            satellite.radius = stats.orbitConfigs[satellite.satelliteIndex].radiusLink;
            satellite.spinSpeed = stats.orbitConfigs[satellite.satelliteIndex].rotationSpeed; //stats.orbitRotationSpeed * stats.radiusLinks[0] /  satellite.radius;
            StartCoroutine(satellite.MoveToRadiusLink());
        }
    }

    IEnumerator MoveToRadiusLink()
    {
        tf.SetParent(null);

        if (!host)
            yield break;

        // tf.SetParent(host.tf);
        _rotation = false;

        var speed = host.stats.moveSpeed * 1.2f;
        var dir = (Vector2)(tf.position - host.tf.position).normalized * radius;

        while (host && host.isDead == false)
        {
            var targetPosition = (Vector2)host.tf.position + dir;
            rb.linearVelocity = (targetPosition - rb.position).normalized * speed;

            var dist = Vector2.Distance(rb.position, targetPosition);

            if (dist <= speed * Time.deltaTime || dist < 0.1f)
            {
                OnReachOrbit(dir);
                break;
            }

            yield return null;
        }

        tf.SetParent(host ? host.tf : null);
        _rotation = true;
    }

    private void OnReachOrbit(Vector2 dir)
    {
        tf.position = (Vector2)host.tf.position + dir;
        rb.linearVelocity = Vector2.zero;
        angle = Mathf.Atan2(dir.y, dir.x);
    }

    // public void SortSatellites(List<Character> satellites, float originalAngle)
    // {
    //     if (satellites.Count <= 1)
    //         return;
    //     for (int i = 0; i < satellites.Count - 1; i++)
    //     {
    //         for (int j = i + 1; j < satellites.Count; j++)
    //         {
    //             double angleDifference1 = NormalizeAngle(originalAngle) - NormalizeAngle(satellites[i].angle);
    //             double angleDifference2 = NormalizeAngle(originalAngle) - NormalizeAngle(satellites[j].angle);
    //             if (angleDifference1 < 0)
    //                 angleDifference1 += 6.28f;
    //
    //             if (angleDifference2 < 0)
    //                 angleDifference2 += 6.28f;
    //
    //             if (angleDifference1 > angleDifference2)
    //             {
    //                 // Swap elements
    //                 (satellites[i], satellites[j]) = (satellites[j], satellites[i]);
    //             }
    //         }
    //     }
    // }

    public float NormalizeAngle(float angle)
    {
        while (angle > 6.28f)
        {
            angle -= 6.28f;
        }
        while (angle < 0)
        {
            angle += 6.28f;
        }
        return angle;
    }

    public int GetAllKillPlanet()
    {
        int count = 0;
        switch (characterType)
        {
            case CharacterType.GasGiant:
                // foreach (Character c in satellites2)
                // {
                //     if (c.characterType == CharacterType.LifePlanet)
                //     {
                //         count += c.KillPlanet;
                //     }
                // }
                break;

            case CharacterType.NeutronStar:
                foreach (Character c in listSatellites)
                {
                    if (c.characterType == CharacterType.LifePlanet)
                    {
                        count += c.KillPlanet;
                    }
                }
                break;

            default:
                count = KillPlanet;
                break;
        }
        return count;
    }

    public int GetAllKillAlien()
    {
        int count = 0;
        switch (characterType)
        {
            case CharacterType.GasGiant:
                // foreach (Character c in satellites2)
                // {
                //     if (c.characterType == CharacterType.LifePlanet)
                //     {
                //         count += c.Kill;
                //     }
                // }
                break;

            case CharacterType.NeutronStar:
                foreach (Character c in listSatellites)
                {
                    if (c.characterType == CharacterType.LifePlanet)
                    {
                        count += c.Kill;
                    }
                }
                break;

            default:
                count = Kill;
                break;
        }
        return count;
    }

    // private IEnumerator WaitOrbit()
    // {
    //     canCapture = false;
    //     yield return new WaitForSeconds(3.5f);
    //     canCapture = true;
    // }


    // public void AddToSatellitesList()
    // {
    //     // TypeList.Clear();
    //     // if (isPlayer)
    //     // {
    //     //     TypeList.Add(this.characterType);
    //     // }
    //     // foreach (var satellites in listSatellites)
    //     // {
    //     //     TypeList.Add(satellites.characterType);
    //     //     TypeList.AddRange(satellites.TypeList);
    //     // }
    //     // foreach (var satellites in satellites2)
    //     // {
    //     //     TypeList.Add(satellites.characterType);
    //     //     TypeList.AddRange(satellites.TypeList);
    //     // }
    // }

    #region Other

    public void InvokeIncreaseType()
    {
        increaseRank?.Invoke();
    }

    public void InvokeDecreaseType()
    {
        decreaseRank?.Invoke();
    }

    public void InvokeChangeGener()
    {
        changeGener?.Invoke();
    }

    internal void UpdateNewStat(int newLevel, CharStats charStats)
    {
        stats = charStats;
        _levelStatIndex = newLevel;
        
        // Update HP when stats change
        float hpRatio = maxHp > 0 ? currentHp / maxHp : 1f;
        maxHp = stats.baseHp;
        currentHp = maxHp * hpRatio;
    }

    internal void UpdateSprite(CharStats charStats)
    {
        spriteRenderer.sprite = charStats.sprite;
    }

    public void SetLevelStatIndex(int index)
    {
        _levelStatIndex = index;
    }

    public void UpdatePlanetsUI(int newExp = 0)
    {
        var panel = HUDSystem.Instance.GetActivePanel<InGamePanel>();
        if (panel == null) return;

        if(listSatellites != null && listSatellites.Count > 0)
        {
            for (int i = 0; i < listSatellites.Count; i++)
            {
                if (!listSatellites[i].TryGetComponent<LevelPlanet>(out var planet) || planet == null) continue;
                planet.AddExp(newExp);
                panel.UpdatePlanetsUI(i, listSatellites[i].currentHp, listSatellites[i].maxHp, planet.currentExp, planet.maxExp);
            }
        }
    }

    #endregion

}
