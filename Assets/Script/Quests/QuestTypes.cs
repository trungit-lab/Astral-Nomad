[System.Flags]
public enum QuestTypes : byte
{
    None = 0,
    Daily = 1,
    SingleGame = 1 << 1
}