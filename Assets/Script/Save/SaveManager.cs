using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get { return instance; } }
    private static SaveManager instance;
    public bool reseted = false;

    // Fields
    public SaveState save;
    private const string saveFileName = "/data.json";

    // Replace: lists/dictionaries created by the SaveState constructor are overwritten by the file's values, not appended to
    private static readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
    {
        ObjectCreationHandling = ObjectCreationHandling.Replace,
        Formatting = Formatting.Indented
    };

    // Actions
    public Action<SaveState> OnLoad;
    public Action<SaveState> OnSave;

    private void Awake()
    {
        instance = this;

        // Try and load the previous save state
        Load();
    }

    private void Update()
    {
        if (reseted)
        {
            DeleteSaveFile();
            reseted = false;
        }
    }

    public void Load()
    {
        try
        {
            string filePath = Application.persistentDataPath + saveFileName;
            Debug.Log("Loading from: " + filePath);

            save = JsonConvert.DeserializeObject<SaveState>(File.ReadAllText(filePath), jsonSettings);
            if (save == null)
                throw new InvalidDataException("Empty save file");

            HandleObsoleteData();

            Save();
            OnLoad?.Invoke(save);
        }
        catch
        {
            Debug.Log("Save file not found or unreadable, let's create a new one!");
            save = null;
            Save();
        }
    }

    public void Save()
    {
        // If theres no previous state found, create a new one!
        if (save == null)
            save = new SaveState();

        // Set the time at which we've tried saving
        save.lastSaveDate = DateTime.Now;

        // Open a file on our system, and write to it
        File.WriteAllText(Application.persistentDataPath + saveFileName, JsonConvert.SerializeObject(save, jsonSettings));

        OnSave?.Invoke(save);
    }

    private void HandleObsoleteData()
    {
        save.speedUpgradeLv = Mathf.Max(save.speedUpgradeLv, 1);
        save.controllabilityUpgradeLv = Mathf.Max(save.controllabilityUpgradeLv, 1);
        save.massGainedUpgradeLv = Mathf.Max(save.massGainedUpgradeLv, 1);
        save.dmgResistanceUpgradeLv = Mathf.Max(save.dmgResistanceUpgradeLv, 1);
        save.shieldPowerUpgradeLv = Mathf.Max(save.shieldPowerUpgradeLv, 1);
        save.shieldRecoverRateUpgradeLv = Mathf.Max(save.shieldRecoverRateUpgradeLv, 1);
        save.technologyBoostUpgradeLv = Mathf.Max(save.technologyBoostUpgradeLv, 1);
        save.moreUnitUpgradeLv = Mathf.Max(save.moreUnitUpgradeLv, 1);
        save.pointRateUpgradeLv = Mathf.Max(save.pointRateUpgradeLv, 1);
        if (save.bestTimes == null)
            save.bestTimes = new System.Collections.Generic.Dictionary<string, float>();

        
    }

    [ContextMenu("Delete Save File")]
    public void DeleteSaveFile()
    {
        string filePath = Application.persistentDataPath + saveFileName;

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log("Save file deleted: " + filePath);
        }
        else
        {
            Debug.Log("No save file found to delete.");
        }
    }

    public void SavePlayerPosition(Character player, Camera _cam)
    {
        save.playerPositionX = player.gameObject.transform.position.x;
        save.playerPositionY = player.gameObject.transform.position.y;
        save.playerPositionZ = player.gameObject.transform.position.z;
        save.massPlayer = player.rb.mass;

        save.CamPosX = _cam.transform.position.x;
        save.CamPosY = _cam.transform.position.y;
        save.CamPosZ = _cam.transform.position.z;

        Save();
    }

    public void LoadPlayerPosition(Character player, Camera _cam)
    {
        if (save != null)
        {
            player.gameObject.transform.position = new Vector3(save.playerPositionX, save.playerPositionY, save.playerPositionZ);
            player.rb.mass = save.massPlayer;
            player.isBasicReSpawn = true;
            player.isSetup = true;
            _cam.gameObject.transform.position = new Vector3(save.CamPosX, save.CamPosY, save.CamPosZ);
        }
    }

    public void SaveSatellites(Character player)
    {
        // save.Satellite1.Clear();
        // save.Satellite2.Clear();
        // foreach (var satellite in player.listSatellites)
        // {
        //     save.Satellite1.Add(new SatelliteData
        //     {
        //         PositionX = satellite.transform.position.x,
        //         PositionY = satellite.transform.position.y,
        //         PositionZ = satellite.transform.position.z,
        //         Mass = satellite.rb.mass
        //     });
        // }

        // foreach (var satellite in player.satellites2)
        // {
        //     save.Satellite2.Add(new SatelliteData
        //     {
        //         PositionX = satellite.transform.position.x,
        //         PositionY = satellite.transform.position.y,
        //         PositionZ = satellite.transform.position.z,
        //         Mass = satellite.rb.mass
        //     });
        // }

        Save();
    }

    public void LoadSatellites(Character player)
    {
        if (save != null)
        {
            // player.listSatellites.Clear();
            //
            // foreach (var satelliteData in save.Satellite1)
            // {
            //     Character satellite = PoolingCharacter.instance.GetCharacterFromPool();
            //     satellite.tf.position = new Vector3(satelliteData.PositionX, satelliteData.PositionY, satelliteData.PositionZ);
            //     satellite.rb.mass = satelliteData.Mass;
            // }

            // player.satellites2.Clear();
            // foreach (var satelliteData in save.Satellite2)
            // {
            //     Character satellite = PoolingCharacter.instance.GetCharacterFromPool();
            //     satellite.tf.position = new Vector3(satelliteData.PositionX, satelliteData.PositionY, satelliteData.PositionZ);
            //     satellite.rb.mass = satelliteData.Mass;
            // }
        }
    }
}
