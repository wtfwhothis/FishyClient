using System.Collections.Generic;
using FishyClient.Localization;
using Steamworks;

namespace FishyClient.Features.Online.LobbyBrowser
{
    internal sealed class LobbyDirectory
    {
        private readonly List<LobbyEntry> _entries = new List<LobbyEntry>();
        private readonly List<string> _labels = new List<string>();

        private string _labelLocale = string.Empty;
        private bool _labelsDirty = true;

        public int Count => _entries.Count;

        public IReadOnlyList<string> Labels
        {
            get
            {
                if (_labelsDirty || _labelLocale != Strings.ActiveCode)
                {
                    RebuildLabels();
                }

                return _labels;
            }
        }

        public void Clear()
        {
            _entries.Clear();
            _labelsDirty = true;
        }

        public bool Add(CSteamID id, string name, int memberCount)
        {
            if (id == CSteamID.Nil || Contains(id))
            {
                return false;
            }

            _entries.Add(new LobbyEntry(id, name, memberCount));
            _labelsDirty = true;
            return true;
        }

        public bool TryGet(int index, out LobbyEntry entry)
        {
            if (index < 0 || index >= _entries.Count)
            {
                entry = null;
                return false;
            }

            entry = _entries[index];
            return true;
        }

        private bool Contains(CSteamID id)
        {
            for (var index = 0; index < _entries.Count; index++)
            {
                if (_entries[index].Id == id)
                {
                    return true;
                }
            }

            return false;
        }

        private void RebuildLabels()
        {
            _labelsDirty = false;
            _labelLocale = Strings.ActiveCode;
            _labels.Clear();

            if (_entries.Count == 0)
            {
                _labels.Add(Strings.Get("lobby.noneFound"));
                return;
            }

            for (var index = 0; index < _entries.Count; index++)
            {
                var entry = _entries[index];
                var name = string.IsNullOrEmpty(entry.Name) ? Strings.Get("lobby.unnamed") : entry.Name;
                _labels.Add(Strings.Format("lobby.entry", name, entry.MemberCount));
            }
        }
    }
}
