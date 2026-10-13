using System.Collections;
using System.Collections.Generic;

public static class GameData
{
    public static readonly Dictionary<CharacterType, CharacterInfo> lstCharacters = new (2); 

    public static bool InGame = false;
    public static int selectedLvIndex = 0;
    public static int selectedMapIndex = 0;
}
