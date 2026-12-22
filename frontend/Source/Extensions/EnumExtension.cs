namespace Apta.WebUI.Extensions;

public static class EnumExtension
{
    public static string ToDisplayName(this Enum value) =>
        value.GetType().GetField(value.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();

    public static string ToDescription(this Enum value) =>
        value.GetType().GetField(value.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetDescription() ?? value.ToDisplayName();

    public static IReadOnlyCollection<TEnum> ToFlags<TEnum>(this TEnum value) where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>()
            .Where(flag => !flag.Equals(default(TEnum)) && value.HasFlag(flag))
            .ToArray();
}
