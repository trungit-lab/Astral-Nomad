using UnityEngine;


public enum AchivementType
{
    Supremacy,
    Betrayal,
    TheSurvival,
    SuperClock,
    Elite,
    TheElder,
    Getlost,
    Professional
}
[CreateAssetMenu(fileName = "Achievement", menuName = "Scriptable Objects/Achievement")]
public class Achievemnet : ScriptableObject
{
    public Sprite Icon;
    public string Name;
    public AchivementType type;
    public bool isLimit;
    public string Info;
    public int goal;
    public int progress;
    public bool isDone;

    public void UpdateProgress(int amount)
    {
        if(!isDone)
        {
            progress += amount;
            if(progress >= goal)
            {
                progress = goal;
                isDone = true;
                SaveAchivement(type,progress,isDone);
            }
            else
            {
                isDone = false;
                SaveAchivement(type, progress, isDone);
            }
        }
    }

    private void SaveAchivement(AchivementType type, int progress,bool IdDone)
    {
        switch (type)
        {
            case AchivementType.Supremacy:
                {
                    SaveManager.Instance.save.SupremacyProgress = progress;
                    SaveManager.Instance.save.IsSupremacyDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.Betrayal:
                {
                    SaveManager.Instance.save.BetrayalProgress = progress;
                    SaveManager.Instance.save.IsBetrayalDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.TheSurvival:
                {
                    SaveManager.Instance.save.TheSurvivalProgress = progress;
                    SaveManager.Instance.save.IsTheSurvivalDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.SuperClock:
                {
                    SaveManager.Instance.save.SuperClockProgress = progress;
                    SaveManager.Instance.save.IsSuperClockDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.Elite:
                {
                    SaveManager.Instance.save.EliteProgress = progress;
                    SaveManager.Instance.save.IsEliteDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.TheElder:
                {
                    SaveManager.Instance.save.TheElderProgress = progress;
                    SaveManager.Instance.save.IsTheElderDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.Getlost:
                {
                    SaveManager.Instance.save.GetlostProgress = progress;
                    SaveManager.Instance.save.IsGetlostDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
            case AchivementType.Professional:
                {
                    SaveManager.Instance.save.IsProfessionalDone = IdDone;
                    SaveManager.Instance.Save();
                    break;
                }
        }
    }
}