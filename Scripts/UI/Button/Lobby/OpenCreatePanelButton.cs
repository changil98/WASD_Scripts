using UnityEngine;

public class OpenCreatePanelButton : BaseButton
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject createPanel;

    protected override void OnClick()
    {
        mainPanel.SetActive(false);
        createPanel.SetActive(true);
    }
}