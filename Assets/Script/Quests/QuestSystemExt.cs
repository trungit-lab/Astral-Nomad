using System.Runtime.CompilerServices;

public static class QuestSystemExt
{
    private static QuestSystem _questSystem;

    public static void InitExt(this QuestSystem questSystem)
        => _questSystem = questSystem;


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void UpdateQuestData(this QuestData questData)
        => _questSystem?.UpdateQuestData(questData);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void UpdateQuestData(this QuestCounterIds questCounterId, int bonusAmount)
        => new QuestData() { counterId = questCounterId, questAmount = bonusAmount, maximumAmount = bonusAmount }.UpdateQuestData();

    public static QuestData GetQuestData(this QuestCounterIds questCounterId) => _questSystem?.GetQuestData(questCounterId) ?? default;

    public static void ResetQuestAmountData(this QuestCounterIds questCounterId)
        => _questSystem?.ResetQuestAmountData(questCounterId);

    public static void OnStartPlay() => _questSystem?.OnStartPlay();

    public static bool CanClaimRewards(this QuestDataEntity questDataEntity)
        => _questSystem && _questSystem.CanClaimRewards(questDataEntity);

    public static (int, int) GetQuestProgress(this QuestDataEntity questDataEntity)
        => _questSystem ? _questSystem.GetQuestProgress(questDataEntity) : (0, 0);

    public static bool IsDailyQuest(this QuestTypes questType)
        => (questType & QuestTypes.Daily) == QuestTypes.Daily;

    public static bool IsAllDailyQuestCompleted()
        => _questSystem && _questSystem.IsAllDailyQuestCompleted();

    public static bool IsQuestCompleted(this QuestDataEntity questDataEntity)
        => _questSystem && _questSystem.IsQuestCompleted(questDataEntity);
}