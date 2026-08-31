using System.Collections.Generic;

namespace FishyClient.Localization
{
    public interface ILocale
    {
        string Code { get; }

        IReadOnlyDictionary<string, string> Entries { get; }
    }
}
