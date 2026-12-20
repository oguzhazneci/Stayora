using Microsoft.Extensions.Localization;

namespace Stayora.Localization;

public static class LocalizerExtensions
{
    public static LocalizedString Plural(this IStringLocalizer localizer, string key, long count) => localizer[count == 1 ? $"{key}.One" : $"{key}.Other", count];
}