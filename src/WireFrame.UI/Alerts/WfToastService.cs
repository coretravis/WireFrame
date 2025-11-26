namespace WireFrame.UI.Alerts;
/// <summary>
///  Toast notification service for managing toast messages in WireFrame UI.
/// </summary>
public class WfToastService
{
    private readonly List<ToastNotification> _toasts = new();
    public event Action? OnChange;

    public IReadOnlyList<ToastNotification> Toasts => _toasts.AsReadOnly();

    public void ShowToast(ToastNotification notification)
    {
        _toasts.Add(notification);
        OnChange?.Invoke();

        if (notification.AutoHideDuration > 0)
        {
            Task.Delay(notification.AutoHideDuration).ContinueWith(_ =>
            {
                RemoveToast(notification.Id);
            });
        }
    }

    public void ShowSuccess(string message, string? title = null, int autoHide = 5000)
    {
        ShowToast(new ToastNotification
        {
            Title = title ?? "Success",
            Message = message,
            Variant = ToastVariant.Success,
            AutoHideDuration = autoHide
        });
    }

    public void ShowError(string message, string? title = null, int autoHide = 5000)
    {
        ShowToast(new ToastNotification
        {
            Title = title ?? "Error",
            Message = message,
            Variant = ToastVariant.Error,
            AutoHideDuration = autoHide
        });
    }

    public void ShowWarning(string message, string? title = null, int autoHide = 5000)
    {
        ShowToast(new ToastNotification
        {
            Title = title ?? "Warning",
            Message = message,
            Variant = ToastVariant.Warning,
            AutoHideDuration = autoHide
        });
    }

    public void ShowInfo(string message, string? title = null, int autoHide = 5000)
    {
        ShowToast(new ToastNotification
        {
            Title = title ?? "Info",
            Message = message,
            Variant = ToastVariant.Info,
            AutoHideDuration = autoHide
        });
    }

    public void RemoveToast(Guid id)
    {
        var toast = _toasts.FirstOrDefault(t => t.Id == id);
        if (toast != null)
        {
            _toasts.Remove(toast);
            OnChange?.Invoke();
        }
    }

    public void ClearAll()
    {
        _toasts.Clear();
        OnChange?.Invoke();
    }
}

/// <summary>
/// Toast notification model representing individual toast messages.
/// </summary>
public class ToastNotification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ToastVariant Variant { get; set; } = ToastVariant.Info;
    public ToastPosition Position { get; set; } = ToastPosition.TopRight;
    public int AutoHideDuration { get; set; } = 5000;
    public bool Dismissible { get; set; } = true;
}

/// <summary>
/// Toast notification variants for styling purposes.
/// </summary>
public enum ToastVariant
{
    Primary,
    Success,
    Warning,
    Error,
    Info
}

/// <summary>
/// Toast notification positions on the screen.
/// </summary>
public enum ToastPosition
{
    TopLeft,
    TopCenter,
    TopRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}
