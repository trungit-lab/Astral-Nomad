using Solar;
using UnityEngine;

public class TheWorld : MonoBehaviour
{
    public float radius = 1f;
    public int pointCount = 40;

    public Vector2 Center => transform.position;

    // World-space radius of the inner face of the ring wall: the edge collider is drawn at
    // `radius` in local space and has a thickness of edgeRadius, both scaled by the transform.
    public float InnerRadius
    {
        get
        {
            var scale = transform.lossyScale;
            float s = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
            var edge = GetComponent<EdgeCollider2D>();
            float thickness = edge ? edge.edgeRadius : 0f;
            return Mathf.Max(0f, (radius - thickness) * s);
        }
    }

    // Keeps a circle of `bodyRadius` (world units) fully inside the ring.
    public Vector2 ClampInside(Vector2 position, float bodyRadius, float margin = 0.25f)
    {
        float limit = Mathf.Max(0f, InnerRadius - bodyRadius - margin);
        Vector2 offset = position - Center;
        if (offset.sqrMagnitude <= limit * limit)
            return position;
        return Center + Vector2.ClampMagnitude(offset, limit);
    }

    private void OnValidate()
    {
        GenerateCollider();
    }

    [ContextMenu("Generate circle")]
    public void GenerateCollider()
    {
        EdgeCollider2D collider = GetComponent<EdgeCollider2D>();


        Vector2[] points = new Vector2[pointCount + 1];

        for (int i = 0; i <= pointCount; i++)
        {
            float angle = i * Mathf.PI * 2f / pointCount;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            points[i] = new Vector2(x, y);
        }

        collider.points = points;
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        //MissileEntity missileEntity = collision.GetComponent<MissileEntity>();

        //if (missileEntity != null)
        //{
        //    missileEntity.parentMissileEntity.gameObject.SetActive(false);
        //    return;
        //}

        //if (collision.CompareTag(Tags.Player))
        //{
        //    if (GameManager.instance.gameCurrentState != GameState.InGame) return;
        //    HUDSystem.Instance.HideAll();
        //    HUDSystem.Instance.Show<LosePanel>();
        //}

        if (collision.CompareTag(Tags.AirSpace1) || (collision.CompareTag(Tags.Alien)))
            collision.gameObject.SetActive(false);
    }

    // Ring wall damage: while the player presses against the ring wall it keeps losing HP.
    [Header("Wall contact damage")]
    [Tooltip("Fraction of the player's max HP lost per tick while touching the ring wall.")]
    [SerializeField, Range(0f, 1f)] private float wallDamageFraction = 0.05f;
    [Tooltip("Seconds between two damage ticks while the contact lasts.")]
    [SerializeField, Min(0.05f)] private float wallDamageInterval = 0.5f;

    private float _nextWallDamageTime;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // The first touch hurts right away (if the last tick was long enough ago);
        // the interval also covers contacts that flicker on and off at the wall.
        TryWallDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryWallDamage(collision);
    }

    private void TryWallDamage(Collision2D collision)
    {
        if (wallDamageFraction <= 0f || Time.time < _nextWallDamageTime)
            return;

        var character = collision.gameObject.GetComponent<Character>();
        if (character == null)
            character = collision.gameObject.GetComponentInParent<Character>();
        if (character == null || !character.isPlayer || character.isDead || !character.gameObject.activeInHierarchy)
            return;

        _nextWallDamageTime = Time.time + wallDamageInterval;
        character.TakeDamage(character.maxHp * wallDamageFraction);
    }
}
