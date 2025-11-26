namespace WireFrame.UI.Overlays;

/// <summary>
/// Provides functionality for displaying various types of dialogs, such as alerts, confirmations, and prompts
/// </summary>
public class WfDialogService
{
    public event Action<DialogOptions>? OnShow;
    public event Action? OnHide;

    public void ShowDialog(DialogOptions options)
    {
        OnShow?.Invoke(options);
    }

    public void ShowConfirmation(string title, string message, Action onConfirm, Action? onCancel = null)
    {
        var options = new DialogOptions
        {
            Title = title,
            Message = message,
            Type = DialogType.Confirmation,
            OnConfirm = onConfirm,
            OnCancel = onCancel,
            ConfirmText = "Confirm",
            CancelText = "Cancel"
        };
        OnShow?.Invoke(options);
    }

    public void ShowAlert(string title, string message, DialogVariant variant = DialogVariant.Info)
    {
        var options = new DialogOptions
        {
            Title = title,
            Message = message,
            Type = DialogType.Alert,
            Variant = variant,
            ConfirmText = "OK"
        };
        OnShow?.Invoke(options);
    }

    public void ShowPrompt(string title, string message, Action<string> onConfirm, string? defaultValue = null)
    {
        var options = new DialogOptions
        {
            Title = title,
            Message = message,
            Type = DialogType.Prompt,
            OnConfirmWithInput = onConfirm,
            DefaultInputValue = defaultValue,
            ConfirmText = "Submit",
            CancelText = "Cancel"
        };
        OnShow?.Invoke(options);
    }

    public void HideDialog()
    {
        OnHide?.Invoke();
    }
}

/// <summary>
/// Represents the configuration options for a dialog, including its content, behavior, and appearance.
/// </summary>
public class DialogOptions
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DialogType Type { get; set; } = DialogType.Alert;
    public DialogVariant Variant { get; set; } = DialogVariant.Info;
    public Action? OnConfirm { get; set; }
    public Action? OnCancel { get; set; }
    public Action<string>? OnConfirmWithInput { get; set; }
    public string? DefaultInputValue { get; set; }
    public string ConfirmText { get; set; } = "OK";
    public string CancelText { get; set; } = "Cancel";
    public bool ShowCancelButton { get; set; } = true;
}

/// <summary>
/// Represents the type of dialog that can be displayed to the user.
/// </summary>
public enum DialogType
{
    Alert,
    Confirmation,
    Prompt
}

/// <summary>
/// Represents the different visual styles or themes that a dialog can use.
/// </summary>
public enum DialogVariant
{
    Info,
    Success,
    Warning,
    Error,
    Primary,
    Default
}
