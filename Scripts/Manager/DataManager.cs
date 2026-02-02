using ExitGames.Client.Photon;
using Photon.Pun;
using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public SaveData saveData = new SaveData();
    public int nowSlot = 1;

    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
    }

    private string PathForSlot(int slot)
       => Path.Combine(Application.persistentDataPath, $"SaveData_{slot}.json");

    public void Save()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        string data = JsonUtility.ToJson(saveData);
        File.WriteAllText(PathForSlot(nowSlot), data);

        if (!PhotonNetwork.InRoom || PhotonNetwork.CurrentRoom == null) return;

        var props = new Hashtable
        {
            { "Stage",  saveData.stage },
            { "Death",  saveData.death },
            { "Hour",   saveData.hour },
            { "Minute", saveData.minute },
            { "Second", saveData.second },
            { "Slot",   nowSlot }
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
    }

    public SaveData ReadDataToSlot(int slot)
    {
        var path = PathForSlot(slot);

        if (!File.Exists(path))
        {
            return new SaveData();
        }

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public bool HasData(int slot)
    {
        return File.Exists(PathForSlot(slot));
    }

    public void DeleteSaveData(int slot)
    {
        var path = PathForSlot(slot);
        if (File.Exists(path)) File.Delete(path);

        if (nowSlot == slot)
            saveData = new SaveData();
    }

    public void SelectSlot(int slot)
    {
        nowSlot = slot;
        saveData = ReadDataToSlot(slot);
    }
}