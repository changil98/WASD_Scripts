using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataSlot : MonoBehaviour
{
    private GameManager gameManager;

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private TMP_Text deathCountText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Button deleteButton;
    [SerializeField] private Toggle toggle;

    private Color onColor = Color.gray;
    private Color offColor = Color.white;

    private int dataIndex;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        deleteButton.onClick.AddListener(OpenDeletePopup);
        toggle.onValueChanged.AddListener(SelectSaveData);
    }

    public void Init(int index, ToggleGroup toggleGroup)
    {
        dataIndex = index;
        toggle.group = toggleGroup;
        if (dataIndex == 1)
        {
            toggle.SetIsOnWithoutNotify(true);
            SelectSaveData(true);
        }
        else
        {
            toggle.SetIsOnWithoutNotify(false);
            SelectSaveData(false);
        }

        Load();
    }

    private void Load()
    {
        var data = gameManager.DataManager.ReadDataToSlot(dataIndex);

        titleText.text = $"SaveData {dataIndex}";
        stageText.text = $"Stage :\n{data.stage}";
        deathCountText.text = $"Death :\n{data.death}";
        timeText.text = $"Time :\n{data.hour:00} : {data.minute:00} : {data.second:00}";
    }

    private void OpenDeletePopup()
    {
        if (!gameManager.DataManager.HasData(dataIndex)) return;

        gameManager.UIManager.DeletePopup(this);
    }

    public void DeleteSaveData()
    {
        gameManager.DataManager.DeleteSaveData(dataIndex);
        Load();
    }

    private void SelectSaveData(bool isOn)
    {
        ApplyColor(toggle.isOn);

        if (isOn)
            gameManager.DataManager.SelectSlot(dataIndex);
    }

    private void ApplyColor(bool isOn)
    {
        toggle.targetGraphic.color = isOn ? onColor : offColor;
    }
}