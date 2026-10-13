using Solar;
using UnityEngine;

public class TheWorld : MonoBehaviour
{
    public float radius = 1f;
    public int pointCount = 40;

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
}
