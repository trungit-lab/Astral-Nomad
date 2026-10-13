using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AchivementManager : FastSingleton<AchivementManager>
{
    [SerializeField] private List<Achievemnet> achivementinfo;
    [SerializeField] private GameObject achivementPrefab;
    [SerializeField] private GameObject achiveLayout;
    private Player player => GameManager.instance.Player;

    [Space]
    public bool isEneterAchive;

    private void Start()
    {
        SetProgressAchiveMent(AchivementType.Professional, SaveManager.Instance.save.level,SaveManager.Instance.save.IsProfessionalDone);
        SetProgressAchiveMent(AchivementType.Supremacy, SaveManager.Instance.save.SupremacyProgress, SaveManager.Instance.save.IsSupremacyDone);
        SetProgressAchiveMent(AchivementType.Betrayal, SaveManager.Instance.save.BetrayalProgress, SaveManager.Instance.save.IsBetrayalDone);
        SetProgressAchiveMent(AchivementType.Elite, SaveManager.Instance.save.EliteProgress, SaveManager.Instance.save.IsEliteDone);
        SetProgressAchiveMent(AchivementType.Getlost, SaveManager.Instance.save.GetlostProgress, SaveManager.Instance.save.IsGetlostDone);
        SetProgressAchiveMent(AchivementType.SuperClock, SaveManager.Instance.save.SuperClockProgress, SaveManager.Instance.save.IsSuperClockDone);
        SetProgressAchiveMent(AchivementType.TheElder, SaveManager.Instance.save.TheElderProgress, SaveManager.Instance.save.IsTheElderDone);
        SetProgressAchiveMent(AchivementType.TheSurvival, SaveManager.Instance.save.TheSurvivalProgress, SaveManager.Instance.save.IsTheSurvivalDone);
    }
    private void Update()
    {
        UpdateEliteAchivement();
    }


    public void SetProgressAchiveMent(AchivementType type, int progress,bool isDone)
    {
        foreach (var archivement in achivementinfo)
        {
            if (archivement.type == type)
            {
                archivement.progress = progress;
                archivement.isDone = isDone;
                break;
            }
        }
    }
    public void UpdateProgress(AchivementType achive,int amount)
    {
        foreach(var archivement in achivementinfo)
        {
            if(archivement.type == achive && archivement.isDone == false)
            {
                archivement.UpdateProgress(amount);
                break;
            }
        }
    }

    public void DisplayallAchive()
    {
        foreach (Transform child in achiveLayout.transform)
        {
            Destroy(child.gameObject);
        }
        for (int i = 0; i < achivementinfo.Count;i++)
        {
            GameObject achivePre = Instantiate(achivementPrefab, achiveLayout.transform);
            var achiveInfo = achivePre.GetComponent<DisplayAchivementInfo>();
            achiveInfo.DisplayInfo(achivementinfo[i]);
        }
    }

    public void OnStartAChivement(Character player)
    {
        if(player.isPlayer)
        {
            isEneterAchive = true;
        }
    }

    public void UpdateEliteAchivement()
    {
        if (player.isPlayer)
        {
            // int count = player.TypeList.Distinct().Count();
            // if (count >= 6)
            // {
            //     AchivementManager.instance.UpdateProgress(AchivementType.Elite, 1);
            //     Debug.Log("Complete Achivement Elite");
            // }
        }
    }

    public void UpdateSuperClockAChivement()
    {
        if (player.isPlayer)
        {
            int total = player.listSatellites.Count;// + player.satellites2.Count;
            if (total >= 10)
            {
                AchivementManager.instance.UpdateProgress(AchivementType.SuperClock, 10);
                Debug.Log("You have unlock Super Clock Achivement");
            }
        }
    }

    public void UpdateKillAchivement(int kill)
    {
        if (player.isPlayer)
        {
            if (player.characterType + 1 == CharacterType.LifePlanet)
            {
                AchivementManager.instance.UpdateProgress(AchivementType.Supremacy, kill);
            }
        }
    }
}
