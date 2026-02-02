using TMPro;
using UnityEngine;

public class StateDisplayPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text stateText;

    public void Init(string content)
    {
        stateText.text = content;
    }
}