using System;
using System.Globalization;
using System.Text;
using FishyClient.Core;
using FishyClient.Options;
using Steamworks;

namespace FishyClient.Features.Visuals.ChatRestyle
{
    public sealed class ChatRestyleFeature : Feature
    {
        private const string OwnColourFallback = "F0A830";
        private const string OtherColourFallback = "E2ECEA";
        private const string NoParseBegin = "<noparse>";
        private const string NoParseEnd = "</noparse>";
        private const string TimeFormat = "HH:mm";

        public ChatRestyleFeature()
        {
            OwnColour = Register(new TextOption("ownColour"));
            OwnColour.Placeholder = OwnColourFallback;

            OtherColour = Register(new TextOption("otherColour"));
            OtherColour.Placeholder = OtherColourFallback;

            Timestamps = Register(new BoolOption("timestamps"));
        }

        public override string Id => "chatRestyle";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public TextOption OwnColour { get; }

        public TextOption OtherColour { get; }

        public BoolOption Timestamps { get; }

        public string Compose(CSteamID from, string message)
        {
            var local = GameState.LocalPlayer;
            var isOwn = local != null && local.SteamID == from.m_SteamID;
            var hex = isOwn
                ? ResolveHex(OwnColour.Value, OwnColourFallback)
                : ResolveHex(OtherColour.Value, OtherColourFallback);

            var builder = new StringBuilder(64);

            if (Timestamps.Value)
            {
                builder.Append('[')
                    .Append(DateTime.Now.ToString(TimeFormat, CultureInfo.InvariantCulture))
                    .Append("] ");
            }

            return builder.Append("[<color=#")
                .Append(hex)
                .Append('>')
                .Append(SteamFriends.GetFriendPersonaName(from))
                .Append("</color>] ")
                .Append(NoParseBegin)
                .Append(message)
                .Append(NoParseEnd)
                .ToString();
        }

        private static string ResolveHex(string value, string fallback)
        {
            var candidate = value.Trim();
            if (candidate.Length > 0 && candidate[0] == '#')
            {
                candidate = candidate.Substring(1);
            }

            if (candidate.Length != 6 && candidate.Length != 8)
            {
                return fallback;
            }

            for (var index = 0; index < candidate.Length; index++)
            {
                if (!Uri.IsHexDigit(candidate[index]))
                {
                    return fallback;
                }
            }

            return candidate;
        }
    }
}
