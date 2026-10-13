using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UpdatePlanetQuantity : MonoBehaviour
{
    public Player player;
    
    [SerializeField]
    private List<AmountPlanetConfig> _planetConfigs = new List<AmountPlanetConfig>();
    
    public Dictionary<CharacterType, AmountPlanetData> amountPlanetConfigs = new Dictionary<CharacterType, AmountPlanetData>();
    
    private CharacterType _characterType = CharacterType.Asteroid;

    private void Start()
    {
        foreach (var planetConfig in _planetConfigs)
        {
            amountPlanetConfigs[planetConfig.configs.characterType] = planetConfig.configs;
        }

        UpdateConfig();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateConfig()
    {
        _characterType = player.characterType;
        var amountPlanetData = amountPlanetConfigs[_characterType];
        
        if (false == SaveManager.Instance.save.DoneTutor123 && _characterType == CharacterType.Asteroid)
            amountPlanetData.amountAsteroid = 0;

        // TODO: need reset for each types


        GameManager.instance.amountConfigData = amountPlanetData;

    }

    private void Update()
    {
        if(_characterType != player.characterType)
            UpdateConfig();
    }
}
