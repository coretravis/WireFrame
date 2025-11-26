namespace WireFrame.UI;

using Microsoft.AspNetCore.Components;

public abstract class BaseComponent : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    /// Child components override this to provide their default CSS classes.
    /// </summary>
    protected virtual string GetCssClass() => string.Empty;

    /// <summary>
    /// Merges default classes with any user-supplied classes.
    /// </summary>
    protected string CssClass => MergeClasses(GetCssClass(), AdditionalAttributes);

    /// <summary>
    /// Returns AdditionalAttributes without the class to avoid duplication.
    /// </summary>
    protected Dictionary<string, object>? FilteredAttributes =>
        AdditionalAttributes?.Where(kv => kv.Key != "class")
                             .ToDictionary(kv => kv.Key, kv => kv.Value);

    private static string MergeClasses(string componentClasses, Dictionary<string, object>? additionalAttributes)
    {
        if (additionalAttributes != null && additionalAttributes.TryGetValue("class", out var userClass))
        {
            var userClassStr = userClass?.ToString();
            if (!string.IsNullOrWhiteSpace(userClassStr))
                return $"{componentClasses} {userClassStr}";
        }

        return componentClasses;
    }
}
