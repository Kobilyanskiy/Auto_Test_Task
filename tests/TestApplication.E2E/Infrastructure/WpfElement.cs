using FlaUI.Core.AutomationElements;

namespace TestApplication.E2E.Infrastructure;

public sealed class WpfElement
{
    private readonly AutomationElement _element;

    public WpfElement(AutomationElement element) => _element = element;
    public string Text => _element.Name;
    public bool IsVisible => !_element.IsOffscreen;
    public AutomationElement Raw => _element;

    public void Click() => _element.AsButton().Invoke();
    public void Type(string text) => _element.AsTextBox().Enter(text);
    public void SelectComboBoxItem(string text)
    {
        var combo = _element.AsComboBox();
        combo.Expand();
        combo.Items.First(i => i.Text == text).Select();
    }
    public void SetChecked(bool value) => _element.AsCheckBox().IsChecked = value;
}
