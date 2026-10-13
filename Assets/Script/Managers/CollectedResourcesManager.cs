using System;

public class CollectedResourcesManager : FastSingleton<CollectedResourcesManager>
{
    public int CollectedDarkMatter => collectedDarkMatter;
    public static event Action<int> OnDarkMatterAmountChange;

    int collectedDarkMatter = 0;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        collectedDarkMatter = 0;
    }

    public void CollectingDarkMatter(int value)
    {
        collectedDarkMatter += value;
        OnDarkMatterAmountChange?.Invoke(collectedDarkMatter);
        //SaveCollectedCurrency();
    }

    public void ResetCollectedCurrencyAmount()
    {
        collectedDarkMatter = 0;
        OnDarkMatterAmountChange?.Invoke(collectedDarkMatter);
    }

    public void SaveCollectedCurrency(bool isWin)
    {
        collectedDarkMatter = GameManager.instance.Player.TotalMass;
        if (isWin)
            collectedDarkMatter = collectedDarkMatter / 10;
        else
            collectedDarkMatter = collectedDarkMatter / 20;
        SaveManager.Instance.save.ownedDarkMatter += collectedDarkMatter;
        collectedDarkMatter = 0;
        SaveManager.Instance.Save();
    }
}
