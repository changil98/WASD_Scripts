using UnityEngine;

public class OpenJoinPanelButton : BaseButton
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject joinPanel;

    protected override void OnClick()
    {
        mainPanel.SetActive(false);
        joinPanel.SetActive(true);
    }
}