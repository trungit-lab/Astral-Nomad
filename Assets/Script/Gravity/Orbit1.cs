using DG.Tweening;
using UnityEngine;

public class Orbit1 : MonoBehaviour
{
    /*
    [Header("0:Planet / 1:Life / 2:Gas / 3:Star / 4:Neutron")]
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Character owner;
    [SerializeField] private CircleCollider2D colliderOrbit1;
    [SerializeField] private GameObject LineOrbit1;

    private float orbitRadius;
    private bool shouldEnableLine, playerRespawnDone;

    private void OnEnable()
    {
        orbitRadius = owner.transform.localScale.x * colliderOrbit1.radius;
        owner.radiusOrbit1 = orbitRadius;
    }

    private void Update()
    {
        orbitRadius = owner.transform.localScale.x * colliderOrbit1.radius;
        owner.radiusOrbit1 = orbitRadius;
        if (owner.isPlayer)
        {
            playerRespawnDone = ReSpawnPlayer.Instance.RespawnDone;
        }

        LogicOnOffLine();
        LogicShowSprite();
    }

    private void LogicShowSprite()
    {
        if (owner.characterType == CharacterType.Planet)
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = sprites[0];
        else if (owner.characterType == CharacterType.LifePlanet)
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = sprites[1];
        else if (owner.characterType == CharacterType.GasGiant)
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = sprites[2];
        else if (owner.characterType == CharacterType.Star)
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = sprites[3];
        else if (owner.characterType == CharacterType.NeutronStar)
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = sprites[4];
        else
            LineOrbit1.GetComponent<SpriteRenderer>().sprite = null;
    }

    private void LogicOnOffLine()
    {
        if (owner.isPlayer)
            shouldEnableLine = (owner.generalityType == GeneralityType.Planet ||
                                 owner.generalityType == GeneralityType.Star) && playerRespawnDone;

        if (!owner.isPlayer)
            shouldEnableLine = (owner.generalityType == GeneralityType.Planet ||
                        owner.generalityType == GeneralityType.Star);

        LineOrbit1.SetActive(shouldEnableLine);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.Planet))
        {
            Character target = Cache.GetCharacterCollider(collision);
            if (target != null 
                && owner != null 
                && owner.satellites1.Count < SpawnPlanets.instance.GetMaxOrbit1(owner.characterType) 
                && target.gameObject.activeSelf 
                && target.canCapture)
            {
                if (owner.isPlayer && playerRespawnDone)
                {
                    if (owner.generalityType == target.generalityType + 1 && target.host == null && !target.isPlayer)
                    {
                        if (owner.generalityType == GeneralityType.Star && target.characterType == CharacterType.GasGiant)
                            return;

                        BecomeSatellite(target);
                        owner.satellites1.Add(target);
                        AchivementManager.instance.UpdateSuperClockAChivement();
                        owner.AddToSatellitesList();
                        if (owner.satellites1.Count >= 2)
                            ArrangeSatellites();
                    }
                }
                if (!owner.isPlayer)
                {
                    if (owner.generalityType == target.generalityType + 1 && target.host == null && !target.isPlayer)
                    {
                        if (owner.generalityType == GeneralityType.Star && target.characterType == CharacterType.GasGiant)
                            return;

                        BecomeSatellite(target);
                        owner.satellites1.Add(target);
                        owner.AddToSatellitesList();
                        if (owner.satellites1.Count >= 2)
                            ArrangeSatellites();
                    }
                }
            }
        }
    }

    private void BecomeSatellite(Character character)
    {
        character.host = owner;
        SetSatellite(character);
        character.tf.SetParent(owner.tf);
    }

    private void SetSatellite(Character character)
    {
        character.radius = orbitRadius;
        character.isCapture = true;
        character.spinSpeed = owner.spinSpeedOrbit1;
        character.angle = Mathf.Atan2(character.tf.position.y - owner.tf.position.y, character.tf.position.x - owner.tf.position.x);
    }

    private void ArrangeSatellites()
    {
        int satelliteCount = owner.satellites1.Count;
        float angleIncrement = 6.28f / satelliteCount;
        float angleStart = Mathf.Atan2(owner.satellites1[satelliteCount - 1].tf.position.y - owner.tf.position.y, owner.satellites1[satelliteCount - 1].tf.position.x - owner.tf.position.x);
        SortSatellites(angleStart);
        for (int i = 0; i < satelliteCount; i++)
        {
            Character satellite = owner.satellites1[i];
            float newAngle = angleStart - (i * angleIncrement);
            satellite.angle = NormalizeAngle(satellite.angle);
            newAngle = NormalizeAngle(newAngle);
            float angleVariation = Mathf.Abs(satellite.angle - newAngle);
            if (angleVariation > 3.14f)
            {
                if (newAngle < satellite.angle)
                    satellite.angle -= 6.28f;
                else
                    newAngle -= 6.28f;
            }
            DOTween.To(() => satellite.angle, x => satellite.angle = x, newAngle, 1f);

        }
    }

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

    public void SortSatellites(float originalAngle)
    {
        for (int i = 0; i < owner.satellites1.Count - 1; i++)
        {
            for (int j = i + 1; j < owner.satellites1.Count; j++)
            {
                double angleDifference1 = NormalizeAngle(originalAngle) - NormalizeAngle(owner.satellites1[i].angle);
                double angleDifference2 = NormalizeAngle(originalAngle) - NormalizeAngle(owner.satellites1[j].angle);
                if (angleDifference1 < 0)
                    angleDifference1 += 6.28f;

                if (angleDifference2 < 0)
                    angleDifference2 += 6.28f;

                if (angleDifference1 > angleDifference2)
                {
                    (owner.satellites1[i], owner.satellites1[j]) = (owner.satellites1[j], owner.satellites1[i]);
                }
            }
        }
    }*/
}
