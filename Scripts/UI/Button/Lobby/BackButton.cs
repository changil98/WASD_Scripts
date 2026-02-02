using UnityEngine;

public class BackButton : BaseButton
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject createPanel;
    [SerializeField] private GameObject joinPanel;

    protected override void OnClick()
    {
        createPanel.SetActive(false);
        joinPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}