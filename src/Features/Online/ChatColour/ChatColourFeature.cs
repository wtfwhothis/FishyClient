using System;
using System.Text;
using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Online.ChatColour
{
    public sealed class ChatColourFeature : Feature
    {
        private const string MarkupBegin = "</noparse>";
        private const string MarkupEnd = "<noparse>";

        public ChatColourFeature()
        {
            Colour = Register(new TextOption("colour"));
            Colour.Placeholder = "FF4C84";

            Bold = Register(new BoolOption("bold"));
            Italic = Register(new BoolOption("italic"));
        }

        public override string Id => "chatColour";

        public override FeatureCategory Category => FeatureCategory.Online;

        public TextOption Colour { get; }

        public BoolOption Bold { get; }

        public BoolOption Italic { get; }

        public string Format(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return message;
            }

            var hex = ResolveHex(Colour.Value);
            if (hex == null && !Bold.Value && !Italic.Value)
            {
                return message;
            }

            var builder = new StringBuilder(message.Length + 64);
            builder.Append(MarkupBegin);

            if (hex != null)
            {
                builder.Append("<color=#").Append(hex).Append('>');
            }

            if (Bold.Value)
            {
                builder.Append("<b>");
            }

            if (Italic.Value)
            {
                builder.Append("<i>");
            }

            builder.Append(MarkupEnd).Append(message).Append(MarkupBegin);

            if (Italic.Value)
            {
                builder.Append("</i>");
            }

            if (Bold.Value)
            {
                builder.Append("</b>");
            }

            if (hex != null)
            {
                builder.Append("</color>");
            }

            return builder.Append(MarkupEnd).ToString();
        }

        private static string ResolveHex(string value)
        {
            var candidate = value.Trim();
            if (candidate.Length > 0 && candidate[0] == '#')
            {
                candidate = candidate.Substring(1);
            }

            if (candidate.Length != 6 && candidate.Length != 8)
            {
                return null;
            }

            for (var index = 0; index < candidate.Length; index++)
            {
                if (!Uri.IsHexDigit(candidate[index]))
                {
                    return null;
                }
            }

            return candidate;
        }
    }
}
