using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ErrorPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private Button checkButton;

    private void Awake()
    {
        checkButton.onClick.AddListener(Check);   
    }

    public void Init(string reason)
    {
        contentText.text = reason;
    }

    private void Check()
    {
        gameObject.SetActive(false);
    }
}