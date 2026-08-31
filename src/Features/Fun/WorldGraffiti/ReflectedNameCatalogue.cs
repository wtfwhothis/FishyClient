using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace FishyClient.Features.Fun.WorldGraffiti
{
    internal sealed class ReflectedNameCatalogue
    {
        private readonly FieldInfo _field;
        private readonly List<string> _names = new List<string>();

        private object _cachedSource;
        private int _cachedCount = -1;

        public ReflectedNameCatalogue(FieldInfo field)
        {
            _field = field;
        }

        public IReadOnlyList<string> Names()
        {
            var source = _field == null ? null : _field.GetValue(null) as IDictionary;
            var count = source == null ? -1 : source.Count;

            if (count == _cachedCount && ReferenceEquals(source, _cachedSource))
            {
                return _names;
            }

            _cachedSource = source;
            _cachedCount = count;
            _names.Clear();

            if (source == null)
            {
                return _names;
            }

            foreach (var key in source.Keys)
            {
                if (key is string name && !string.IsNullOrEmpty(name))
                {
                    _names.Add(name);
                }
            }

            return _names;
        }
    }
}
