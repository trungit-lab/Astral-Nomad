using System.Collections;
using UnityEngine;

public class ReSpawnPlayer : MonoBehaviour
{
    public static ReSpawnPlayer Instance;

    [SerializeField] private float distanceTele;
    public bool RespawnDone = true;

    private Character character;
    private Player player;
    private Vector2 currentPos;
    private bool resetVelocity = false;
    public int lifeCount = 2;

    private void Start()
    {
        Instance = this;
        character = GetComponent<Character>();
        player = GetComponent<Player>();
    }

    private void Update()
    {
        if (resetVelocity)
        {
            player.ResetVelocity();
            resetVelocity = false;
        }

    }

    private IEnumerator TeleNewPos()
    {
        yield return new WaitForSeconds(2f);
        GameManager.instance.ChangeGameState(GameState.GameOver);
    }

    public IEnumerator GoTele()
    {
        AchivementManager.instance.UpdateKillAchivement(player.Kill + player.KillPlanet);
        RespawnDone = false;
        character.AllWhenDie();
        player.PlayerNon();
        player.EvolutionDone = false;
        LogicUIPlayer.Instance.BgFadeOut(0.5f);
        yield return new WaitForSeconds(1.5f);
        LogicUIPlayer.Instance.LogicShowLife();
        RespawnPlace();
        player.Playerable();
        player.EvolutionDone = false;
        player.Kill = 0;
        resetVelocity = true;
        RespawnDone = true;
        if (player.characterType == CharacterType.Asteroid)
            player.rb.mass = 20f;
        LogicUIPlayer.Instance.BgFadeIn(1f);
        LogicSpawnArrow.instance.hasScaled = false;
        //LogicSpawnEntity.Instance.SetEntityDie();
        GameManager.instance.ChangeGameState(GameState.InGame);
        AudioManager.instance.PlayAlternatingMusic(Tags.IngameBG1, Tags.IngameBG2);
        
        player.isDead = false; 
    }

    private void RespawnPlace()
    {
        Vector2 newPos = new Vector2(0, 0);

        //newPos.x = (Random.value > 0.5f ? distanceTele : -distanceTele) + currentPos.x;
        //newPos.y = (Random.value > 0.5f ? distanceTele : -distanceTele) + currentPos.y;

        transform.position = newPos;
    }

    public void ResPlayer()
    {
        AchivementManager.instance.UpdateKillAchivement(player.Kill + player.KillPlanet);
        RespawnDone = false;
        LogicUIPlayer.Instance.BgFadeOut(0.5f);
        character.AllWhenDie();
        player.PlayerNon();
        player.EvolutionDone = false;
        currentPos = transform.position;
        if (gameObject.activeSelf)
            StartCoroutine(TeleNewPos());
    }
}
