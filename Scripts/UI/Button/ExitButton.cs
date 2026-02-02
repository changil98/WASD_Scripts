using UnityEditor;
using UnityEngine;

public class ExitButton : BaseButton
{
    protected override void OnClick()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}