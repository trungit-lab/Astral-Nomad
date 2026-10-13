using System.Collections;
public interface IBossAbility
{
    void InitSpawner(Character spawner);
    IEnumerator DoAction();
}