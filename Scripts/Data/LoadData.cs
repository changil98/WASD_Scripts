using UnityEngine;
using UnityEngine.UI;

public class LoadData : MonoBehaviour
{
    private ToggleGroup toggleGroup;

    [SerializeField] private GameObject saveData;

    private void Awake()
    {
        toggleGroup = GetComponent<ToggleGroup>();
    }

    private void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            int slot = i + 1;

            var obj = Instantiate(saveData, gameObject.transform);
            obj.GetComponent<DataSlot>().Init(slot, toggleGroup);
        }
    }
}