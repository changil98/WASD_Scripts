using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Transform uiRoot;

    [SerializeField] private GameObject deletePopup;
    [SerializeField] private GameObject disconnectedPopup;
    [SerializeField] private GameObject resultPopup;
    [SerializeField] private GameObject errorPopup;
    [SerializeField] private GameObject settingPopup;
    [SerializeField] private GameObject stateDisplayPopup;

    private GameObject deleteInstance;
    private GameObject disconnectedInstance;
    private GameObject resultInstance;
    private GameObject errorInstance;
    private GameObject settingInstance;
    private GameObject stateInstance;

    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
    }

    public void DeletePopup(DataSlot data)
    {
        if (deleteInstance == null)
            deleteInstance = Instantiate(deletePopup, uiRoot);

        var popup = deleteInstance.GetComponent<DeleteSaveDataPopup>();
        popup.Init(data);

        deleteInstance.SetActive(true);
    }

    public void DisconnectedPopup(string cause)
    {
        if (disconnectedInstance == null)
            disconnectedInstance = Instantiate(disconnectedPopup, uiRoot);

        var popup = disconnectedInstance.GetComponent<PlayerDisconnectedPopup>();
        popup.Init(cause);
        disconnectedInstance.SetActive(true);
    }

    public void GameClear()
    {
        if (resultInstance == null)
            resultInstance = Instantiate(resultPopup, uiRoot);

        resultInstance.SetActive(true);
    }

    public void CheckError(string cause)
    {
        if (errorInstance == null)
            errorInstance = Instantiate(errorPopup, uiRoot);

        var popup = errorInstance.GetComponent<ErrorPopup>();
        popup.Init(cause);
        errorInstance.SetActive(true);
    }

    public void OpenSetting()
    {
        if (settingInstance == null)
            settingInstance = Instantiate(settingPopup, uiRoot);

        settingInstance.SetActive(true);
    }

    public void OpenStateDisplay(string cause)
    {
        if (stateInstance == null)
            stateInstance = Instantiate(stateDisplayPopup, uiRoot);

        var popup = stateInstance.GetComponent<StateDisplayPopup>();
        popup.Init(cause);
        stateInstance.SetActive(true);
    }

    public void CloseStateDisplay()
    {
        if (stateInstance != null)
            stateInstance.SetActive(false);
    }
}