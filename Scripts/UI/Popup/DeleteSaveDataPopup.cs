using UnityEngine;
using UnityEngine.UI;

public class DeleteSaveDataPopup : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private DataSlot dataSlot;

    private void Awake()
    {
        yesButton.onClick.AddListener(Yes);
        noButton.onClick.AddListener(No);
    }

    public void Init(DataSlot slot)
    {
        dataSlot = slot;
    }

    private void Yes()
    {
        dataSlot.DeleteSaveData();
        gameObject.SetActive(false);
    }

    private void No()
    {
        gameObject.SetActive(false);
    }
}