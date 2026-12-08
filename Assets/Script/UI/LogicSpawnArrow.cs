using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicSpawnArrow : MonoBehaviour
{
    public static LogicSpawnArrow instance;

    [SerializeField] private ArrowFindNearest arrowLogic;
    [SerializeField] private CircleCollider2D circleCollider;
    [SerializeField] private Player player;
    [SerializeField] private float scaleSpeed = 1f;

    public List<GameObject> eligibleObjects = new List<GameObject>();
    public int scaleAttempt = 0;
    private const int maxScaleAttempts = 2;
    public bool targetLocked = false;
    private bool SeachForAsteroid = false;
    private bool SeachForAsteroid2 = false;
    public bool hasScaled = false;

    [Header("Distance Settings")]
    [SerializeField] private float minDistanceMeteoroid = 10f;
    [SerializeField] private float maxDistanceMeteoroid = 100f;
    [SerializeField] private float minDistanceAsteroid = 15f;
    [SerializeField] private float maxDistanceAsteroid = 150f;
    [SerializeField] private float minDistanceNeutronStar = 20f;

    private void Start()
    {
        instance = this;

    }

    private void Update()
    {
        if (SaveManager.Instance.save.countPress == 4 && player.characterType == CharacterType.Asteroid && !SeachForAsteroid)
        {
            SeachForAsteroid = true;
            scaleAttempt = 0;
            targetLocked = false;
            if (TutorialLogic.instance != null) TutorialLogic.instance.FindPlanet = true;
        }

        if (SaveManager.Instance.save.countPress == 7 && !SeachForAsteroid2)
        {
            SeachForAsteroid2 = true;
            scaleAttempt = 0;
            targetLocked = false;
            if (TutorialLogic.instance != null) TutorialLogic.instance.FindPlanet = true;
        }

        //if (TutorialLogic.instance.FindPlanet && !targetLocked)
        //    ScaleCollider();

        if (player.characterType >= CharacterType.NeutronStar && !hasScaled)
        {
            StartCoroutine(ScaleRadiusOverTime(0f, 30f, 1f));
            hasScaled = true;
        }

        if (player.characterType >= CharacterType.NeutronStar)
            circleCollider.radius = 35f;

        CheckEligibleObjects();

        if (SaveManager.Instance.save.DoneTutor5)
            targetLocked = false;
    }

    private IEnumerator ScaleRadiusOverTime(float startRadius, float endRadius, float duration)
    {
        float elapsed = 0f;
        circleCollider.radius = startRadius;

        while (elapsed < duration)
        {
            circleCollider.radius = Mathf.Lerp(startRadius, endRadius, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        circleCollider.radius = endRadius;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!targetLocked && collision.CompareTag(Tags.Planet))
        {
            Character target = collision.GetComponent<Character>();

            //if (TutorialLogic.instance.FindPlanet)
            //{
            //    if ((player.characterType == CharacterType.Meteoroid && target.characterType == CharacterType.Meteoroid)
            //        || ((player.characterType == CharacterType.Asteroid || player.characterType == CharacterType.Planet) && target.generalityType == GeneralityType.Asteroid && target.host == null))
            //    {
            //        arrowLogic.CreatePoint(collision.gameObject, Color.green);
            //        eligibleObjects.Add(collision.gameObject);
            //        targetLocked = true;
            //        circleCollider.radius = 2;
            //        TutorialLogic.instance.FindPlanet = false;
            //    }
            //}

            //if (player.characterType >= CharacterType.NeutronStar && target.generalityType == GeneralityType.BlackHole && target.rb.mass > player.rb.mass)
            //{
            //    arrowLogic.CreatePoint(collision.gameObject, Color.red);
            //    eligibleObjects.Add(collision.gameObject);
            //}
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Planet))
        {
            Character target = collision.GetComponent<Character>();

            //if (target.generalityType == GeneralityType.BlackHole)
            //{
            //    GameObject obj = target.gameObject;

            //    if (eligibleObjects.Contains(obj))
            //    {
            //        eligibleObjects.Remove(obj);
            //        arrowLogic.RemovePoint(obj);
            //    }
            //}
        }
    }

    private void ScaleCollider()
    {
        if (scaleAttempt < maxScaleAttempts)
        {
            circleCollider.radius += scaleSpeed * Time.deltaTime;
        }
    }

    private void ResetScale()
    {
        scaleAttempt++;

        if (scaleAttempt < maxScaleAttempts)
        {
            targetLocked = false;
            circleCollider.radius = 0;
            if (TutorialLogic.instance != null) TutorialLogic.instance.FindPlanet = true;
        }
    }

    private void CheckEligibleObjects()
    {
        for (int i = eligibleObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = eligibleObjects[i];

            if (obj == null || !obj.activeSelf || IsTooCloseOrTooFar(obj))
            {
                eligibleObjects.RemoveAt(i);
                arrowLogic.RemovePoint(obj);

                //if (player.generalityType != GeneralityType.BlackHole || player.characterType != CharacterType.NeutronStar)
                //    ResetScale();
            }
        }
    }

    private bool IsTooCloseOrTooFar(GameObject obj)
    {
        float distance = Vector3.Distance(player.transform.position, obj.transform.position);

        switch (player.characterType)
        {
            case CharacterType.Meteoroid:
                return distance < minDistanceMeteoroid || distance > maxDistanceMeteoroid;
            case CharacterType.Asteroid:
                return distance < minDistanceAsteroid || distance > maxDistanceAsteroid;
            case CharacterType.NeutronStar:
                return distance < minDistanceNeutronStar;
            case CharacterType.BlackHole:
                return distance < minDistanceNeutronStar;
            default:
                return false;
        }
    }
}
