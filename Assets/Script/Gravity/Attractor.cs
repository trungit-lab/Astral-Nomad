using System;
using UnityEngine;

public class Attractor : MonoBehaviour
{
    float G = 0;
    public Character owner;
    Character otherAttractor;
    private int coefficient;
    private Vector2 direction, force;
    private float distance, forceMagnitude;

    private void OnEnable()
    {
        InitAttractor();
    }

    public void InitAttractor()
    {
        GetComponent<Collider2D>().enabled = !owner.host;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (owner.host)
        {
            InitAttractor();
            return;
        }
        
        if (owner.tf.parent != null)
            owner.tf.SetParent(null);

        //if (owner.generalityType == GeneralityType.BlackHole)
        //    G = 2f;
        //else
        //{
            if (owner.isPlayer)
                G = 0.12f;
            else
                G = 0.08f;
        //}

        if (collision.CompareTag(Tags.Planet) || collision.CompareTag(Tags.Player))
        {
            otherAttractor = Cache.GetCharacterCollider(collision);
            if (otherAttractor != null && owner != null)
            {
                if (!otherAttractor.gameObject.activeSelf || !owner.gameObject.activeSelf)
                    return;

                if (owner.isPlayer)
                {
                    if (ReSpawnPlayer.Instance.RespawnDone)
                        Attract(owner, otherAttractor);
                } else
                {
                    if (otherAttractor.isPlayer)
                    {
                        if (ReSpawnPlayer.Instance.RespawnDone)
                            Attract(owner, otherAttractor);
                    } else
                        Attract(owner, otherAttractor);
                }
            }
        }


        if (owner.characterType != CharacterType.BlackHole)
            return;

        if (collision.CompareTag(Tags.AirSpace1) || collision.CompareTag(Tags.Alien))
        {
            ShootTarget target = collision.gameObject.GetComponent<ShootTarget>();
            if (target != null)
                AttractAirPlant(owner, target);
        }


        if (collision.CompareTag(Tags.Bullet))
        {
            Missile missile = collision.gameObject.GetComponent<Missile>();
            if (missile != null)
                AttractBullet(owner, missile);
        }
    }

    private void Attract(Character attractor, Character target)
    {
        if (target.host == null) // target.host == null && attractor.generalityType != GeneralityType.Asteroid
        {
            /*if (attractor.characterType - target.characterType >= 0)
                coefficient = attractor.characterType - target.characterType;
            else
                coefficient = 0;

            if (attractor.characterType == target.characterType && attractor.characterType == CharacterType.BlackHole)
            {
                if (attractor.rb.mass > target.rb.mass)
                    coefficient = 1;
            }*/
            //if (!attractor.isPlayer && attractor.generalityType != GeneralityType.BlackHole && target.generalityType == GeneralityType.BlackHole)
            //    return;

            direction = attractor.tf.position - target.tf.position;
            if ((attractor.characterType <= CharacterType.Planet && direction.sqrMagnitude <= 0.09f))
                //|| (attractor.generalityType > GeneralityType.Planet && distance <= 1.3f))
            {
                return;
            }

            distance = Mathf.Max(direction.magnitude, 0.01f);
            //forceMagnitude = (G * GameManager.instance.status.coefficientGravitational * coefficient) / Mathf.Pow(distance, 2);
            forceMagnitude = (G * GameManager.instance.status.coefficientGravitational) / Mathf.Pow(distance, 2);
            force = direction.normalized * forceMagnitude;

            if (target.isPlayer)
            {
                //if (attractor.generalityType == GeneralityType.BlackHole)
                //    target.velocity += 3 * force;
                //else
                    target.velocity += force;
            } else
                target.externalVelocity += force;
        }

    }

    private void AttractAirPlant(Character attractor, ShootTarget airPlanet)
    {
        direction = attractor.tf.position - airPlanet.transform.position;
        distance = Mathf.Max(direction.magnitude, 0.01f);

        forceMagnitude = (G * 4) / Mathf.Pow(distance, 2);
        force = direction.normalized * forceMagnitude;

        AlienController alienController = airPlanet.GetComponentInChildren<AlienController>();
        RandomMovement randomMovementScript = airPlanet.gameObject.GetComponent<RandomMovement>();
        AttackTarget attackTarget = airPlanet.gameObject.GetComponent<AttackTarget>();

        if (alienController != null)
            alienController.externalVelocity += force;

        if (randomMovementScript != null)
            randomMovementScript.externalVelocity += force;

        if (attackTarget != null)
            attackTarget.externalVelocity += (Vector2)force;
    }

    private void AttractBullet(Character attractor, Missile missile)
    {
        direction = attractor.tf.position - missile.transform.position;
        distance = Mathf.Max(direction.magnitude, 0.01f);

        forceMagnitude = (G * 4) / Mathf.Pow(distance, 2);
        force = direction.normalized * forceMagnitude;

        if (missile != null)
            missile.externalVelocity += force;
    }

}