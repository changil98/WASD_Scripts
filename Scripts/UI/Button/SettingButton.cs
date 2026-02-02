public class SettingButton : BaseButton
{
    protected override void OnClick()
    {
        GameManager.Instance.UIManager.OpenSetting();
    }
}