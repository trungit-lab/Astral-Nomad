using UnityEngine;

public class BulletEnemy : Bullet
{
    [SerializeField] private SpriteRenderer sr;
    private int visualIndex = -1;
    public NewEnemyInfo enemyInfo;
    public bool useRigidbodyMovement = false;
    private void Update()
    {
        base.Update();
        if (!useRigidbodyMovement)
        {
            //transform.Translate(Vector2.right * speed * Time.deltaTime);
        }

    }
    public void InitEnemyBullet(Character owner, int index)
    {
        characterOwner = owner;
        visualIndex = index;
        //enemyInfo = owner.characterInfo as NewEnemyInfo;

        ApplyEnemyVisual();
    }

    private void ApplyEnemyVisual()
    {
        if (enemyInfo == null) return;

        if (visualIndex >= 0 && visualIndex < enemyInfo.listBullet.Count)
        {
            sr.sprite = enemyInfo.listBullet[visualIndex];
        }
    }


}
