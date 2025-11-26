namespace WireFrame.UI.Helpers;

public static class CssBuilder
{
    /// <summary>
    /// Combines component classes with user-provided classes safely.
    /// </summary>
    /// <param name="componentClasses">Default classes from the component</param>
    /// <param name="additionalAttributes">AdditionalAttributes from the component</param>
    /// <returns>Merged class string</returns>
    public static string MergeClasses(string componentClasses, Dictionary<string, object>? additionalAttributes)
    {
        if (additionalAttributes != null && additionalAttributes.TryGetValue("class", out var userClass))
        {
            var userClassStr = userClass?.ToString();
            if (!string.IsNullOrWhiteSpace(userClassStr))
                return $"{componentClasses} {userClassStr}";
        }

        return componentClasses;
    }

    /// <summary>
    /// Returns AdditionalAttributes without the class to avoid duplication.
    /// </summary>
    public static Dictionary<string, object>? RemoveClass(Dictionary<string, object>? additionalAttributes)
    {
        return additionalAttributes?
            .Where(kv => kv.Key != "class")
            .ToDictionary(kv => kv.Key, kv => kv.Value);
    }
}


