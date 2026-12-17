using System.Collections.Generic;
using System;


[System.Serializable]
public class SaveState
{
    [NonSerialized] private const int PLANET_COUNT = 8;

    // For unlock Planet
    public byte[] PlanetUnlockFlag { set; get; }
    public DateTime lastSaveDate { set; get; }
    public int LanguageCount { set; get; }
    public bool TheFirstTimePlayGame { set; get; }
    public bool DoneTutor123 { set; get; }
    public bool DoneTutor4 { set; get; }
    public bool DoneTutor5 { set; get; }
    public bool CanShowAd { set; get; }
    public int CountSession { set; get; }
    public int countPress { set; get; }
    public bool haveData { set; get; }

    public bool achivementDone { set; get; }

    public int achivementProgress { set; get; }

    // Player position
    public float playerPositionX { set; get; }
    public float playerPositionY { set; get; }
    public float playerPositionZ { set; get; }
    public float massPlayer { set; get; }

    // Satellites linked to the player when the run was saved. Optional so save files written before this field still load.
    [field: System.Runtime.Serialization.OptionalField]
    public List<SatelliteData> Satellites { get; set; }

    // For Pos Camera
    public float CamPosX { set; get; }
    public float CamPosY { set; get; }
    public float CamPosZ { set; get; }

    //Level save
    public int level { get; set; }
    public int currentProgress { get; set; }
    
    // Map level save
    public int mapLevelIndex { get; set; }
    public int mapIndex { get; set; }
    public int selectedLvIndex { get; set; }
    public List<int> mapLevelIndices = new List<int>();

    //AchivementSave
    public int SupremacyProgress { get; set; }
    public bool IsSupremacyDone { get; set; }
    public int BetrayalProgress { get; set; }
    public bool IsBetrayalDone { get; set; }
    public int TheSurvivalProgress { get; set; }
    public bool IsTheSurvivalDone { get; set; }
    public int SuperClockProgress { get; set; }
    public bool IsSuperClockDone { get; set; }
    public int EliteProgress { get; set; }
    public bool IsEliteDone { get; set; }
    public int TheElderProgress { get; set; }
    public bool IsTheElderDone { get; set; }
    public int GetlostProgress { get; set; }
    public bool IsGetlostDone { get; set; }
    public bool IsProfessionalDone { get; set; }

    // Currency save
    public int ownedDarkMatter { get; set; }

    // Upgrade save
    public int speedUpgradeLv { get; set; }
    public int controllabilityUpgradeLv { get; set; }
    public int massGainedUpgradeLv { get; set; }
    public int dmgResistanceUpgradeLv { get; set; }
    public int shieldPowerUpgradeLv { get; set; }
    public int shieldRecoverRateUpgradeLv { get; set; }
    public int technologyBoostUpgradeLv { get; set; }
    public int moreUnitUpgradeLv { get; set; }
    public int pointRateUpgradeLv { get; set; }
    public int SessonId = 0;


    public DateTime loginDay { set; get; }
    
    public QuestSavedData questSavedData { set; get; }
    // Best Times Dictionary

    public System.Collections.Generic.Dictionary<string, float> bestTimes = new System.Collections.Generic.Dictionary<string, float>();
    public float GetBestTime(string key)
    {
        // Kiểm tra nếu null thì khởi tạo ngay lập tức để tránh lỗi
        if (bestTimes == null) bestTimes = new System.Collections.Generic.Dictionary<string, float>();

        return bestTimes.ContainsKey(key) ? bestTimes[key] : 0;
    }

    public void SetBestTime(string key, float time)
    {
        if (bestTimes == null) bestTimes = new System.Collections.Generic.Dictionary<string, float>();

        bestTimes[key] = time;
    }
    public SaveState()
    {
        haveData = false;
        lastSaveDate = DateTime.Now;
        LanguageCount = 1;
        PlanetUnlockFlag = new byte[PLANET_COUNT];
        TheFirstTimePlayGame = false;
        DoneTutor123 = false;
        DoneTutor4 = false;
        DoneTutor5 = false;
        countPress = 0;
        CountSession = 0;
        CanShowAd = false;
        achivementDone = false;
        level = 1;
        currentProgress = 0;
        mapLevelIndex = 0;
        mapIndex = 0;
        selectedLvIndex = 0;
        mapLevelIndices = new List<int>();
        SupremacyProgress = 0;
        IsSupremacyDone = false;
        BetrayalProgress = 0;
        IsBetrayalDone = false;
        TheSurvivalProgress = 0;
        IsTheSurvivalDone = false;
        SuperClockProgress = 0;
        IsSuperClockDone = false;
        EliteProgress = 0;
        IsEliteDone = false;
        TheElderProgress = 0;
        IsTheElderDone = false;
        GetlostProgress = 0;
        IsGetlostDone = false;
        IsProfessionalDone = false;

        Satellites = new List<SatelliteData>();

        ownedDarkMatter = 0;

        speedUpgradeLv = 1;
        controllabilityUpgradeLv = 1;
        massGainedUpgradeLv = 1;
        dmgResistanceUpgradeLv = 1;
        shieldPowerUpgradeLv = 1;
        shieldRecoverRateUpgradeLv = 1;
        technologyBoostUpgradeLv = 1;
        moreUnitUpgradeLv = 1;
        pointRateUpgradeLv = 1;
        SessonId = 0;
    }
}

[System.Serializable]
public class SatelliteData
{
    public int Type { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float PositionZ { get; set; }
    public float Mass { get; set; }
}
