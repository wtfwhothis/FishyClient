using System;
using System.Text;
using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Online.ChatGuard
{
    public sealed class ChatGuardFeature : Feature
    {
        private const int AllowAll = 0;
        private const int BasicTagsOnly = 1;
        private const int ColourTagIndex = 0;
        private const string NoParseOpen = "<noparse>";
        private const string NoParseClose = "</noparse>";
        private const string NoParseName = "noparse";
        private const string ColourPrefix = "color=#";
        private const int MinimumColourDigits = 3;
        private const int MaximumColourDigits = 8;

        private static readonly string[] BasicTags = { "color", "b", "i", "u" };

        public ChatGuardFeature()
        {
            Incoming = Register(new ChoiceOption(
                "incoming",
                BasicTagsOnly,
                "choice.chatGuard.allow",
                "choice.chatGuard.limited",
                "choice.chatGuard.strip"));

            MaxLength = Register(new IntOption("maxLength", 200, 50, 500));
        }

        public override string Id => "chatGuard";

        public override FeatureCategory Category => FeatureCategory.Online;

        public ChoiceOption Incoming { get; }

        public IntOption MaxLength { get; }

        public string Sanitise(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return message;
            }

            var body = message.Length > MaxLength.Value
                ? message.Substring(0, MaxLength.Value)
                : message;

            if (Incoming.Index == BasicTagsOnly)
            {
                return KeepBasicTags(body);
            }

            return DropTags(body, Incoming.Index == AllowAll);
        }

        private static string DropTags(string body, bool escapesOnly)
        {
            var builder = new StringBuilder(body.Length);
            var copied = 0;
            var index = 0;

            while (index < body.Length)
            {
                if (body[index] != '<')
                {
                    index++;
                    continue;
                }

                var end = FindTagEnd(body, index);
                if (end < 0)
                {
                    index++;
                    continue;
                }

                if (escapesOnly && !IsClosingNoParse(body.Substring(index + 1, end - index - 1)))
                {
                    index = end + 1;
                    continue;
                }

                builder.Append(body, copied, index - copied);
                index = end + 1;
                copied = index;
            }

            return builder.Append(body, copied, body.Length - copied).ToString();
        }

        private static string KeepBasicTags(string body)
        {
            var builder = new StringBuilder(body.Length + 32).Append(NoParseClose);
            var depths = new int[BasicTags.Length];
            var textStart = 0;
            var index = 0;

            while (index < body.Length)
            {
                if (body[index] != '<')
                {
                    index++;
                    continue;
                }

                var end = FindTagEnd(body, index);
                if (end < 0)
                {
                    index++;
                    continue;
                }

                AppendLiteral(builder, body, textStart, index - textStart);

                var inner = body.Substring(index + 1, end - index - 1).Trim();
                var tag = ResolveBasicTag(inner, out var isClosing);
                if (tag >= 0 && (!isClosing || depths[tag] > 0))
                {
                    builder.Append('<').Append(inner).Append('>');
                    depths[tag] += isClosing ? -1 : 1;
                }

                index = end + 1;
                textStart = index;
            }

            AppendLiteral(builder, body, textStart, body.Length - textStart);

            for (var tag = 0; tag < depths.Length; tag++)
            {
                while (depths[tag] > 0)
                {
                    builder.Append("</").Append(BasicTags[tag]).Append('>');
                    depths[tag]--;
                }
            }

            return builder.Append(NoParseOpen).ToString();
        }

        private static void AppendLiteral(StringBuilder builder, string body, int start, int length)
        {
            if (length <= 0)
            {
                return;
            }

            builder.Append(NoParseOpen).Append(body, start, length).Append(NoParseClose);
        }

        private static int FindTagEnd(string body, int start)
        {
            for (var index = start + 1; index < body.Length; index++)
            {
                if (body[index] == '<')
                {
                    return -1;
                }

                if (body[index] == '>')
                {
                    return index;
                }
            }

            return -1;
        }

        private static bool IsClosingNoParse(string inner)
        {
            var trimmed = inner.Trim();
            if (trimmed.Length == 0 || trimmed[0] != '/')
            {
                return false;
            }

            var end = 1;
            while (end < trimmed.Length && trimmed[end] != '=' && trimmed[end] != ' ' && trimmed[end] != '"')
            {
                end++;
            }

            return string.Equals(trimmed.Substring(1, end - 1), NoParseName, StringComparison.OrdinalIgnoreCase);
        }

        private static int ResolveBasicTag(string inner, out bool isClosing)
        {
            isClosing = inner.Length > 0 && inner[0] == '/';
            var name = isClosing ? inner.Substring(1) : inner;

            for (var index = isClosing ? ColourTagIndex : ColourTagIndex + 1; index < BasicTags.Length; index++)
            {
                if (string.Equals(name, BasicTags[index], StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return !isClosing && IsColourTag(name) ? ColourTagIndex : -1;
        }

        private static bool IsColourTag(string name)
        {
            if (!name.StartsWith(ColourPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var digits = name.Length - ColourPrefix.Length;
            if (digits < MinimumColourDigits || digits > MaximumColourDigits)
            {
                return false;
            }

            for (var index = ColourPrefix.Length; index < name.Length; index++)
            {
                if (!Uri.IsHexDigit(name[index]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
