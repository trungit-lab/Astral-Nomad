using UnityEngine;

public class ClearCharacter : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        Character target = collision.gameObject.GetComponent<Character>();

        if (target != null && !target.CompareTag(Tags.Player))
        {
            if (target.myFamily != null && !target.myFamily.CompareTag(Tags.Player))
            {
                target.gameObject.SetActive(false);
            }
        }
    }
}
