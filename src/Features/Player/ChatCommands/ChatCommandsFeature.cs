using System;
using System.Linq;
using System.Text;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Player.ChatCommands
{
    public sealed class ChatCommandsFeature : Feature
    {
        private const string HelpCommand = "help";
        private const string ListCommand = "list";
        private const string OnCommand = "on";
        private const string OffCommand = "off";
        private const string ArgumentPlaceholder = "id";
        private const string Separator = "  ";
        private const string TitleKey = "ui.title";
        private const string BrandColour = "F0A830";
        private const string AccentColour = "4CE8B0";
        private const string ErrorColour = "FF6B6B";

        private static readonly char[] PrefixCharacters = { '!', '.' };

        public ChatCommandsFeature()
        {
            Prefix = Register(new ChoiceOption(
                "prefix",
                0,
                "choice.commandPrefix.bang",
                "choice.commandPrefix.dot"));

            Echo = Register(new BoolOption("echo", true));
        }

        public override string Id => "chatCommands";

        public override FeatureCategory Category => FeatureCategory.Player;

        public ChoiceOption Prefix { get; }

        public BoolOption Echo { get; }

        private char PrefixCharacter => PrefixCharacters[Prefix.Index];

        public bool TryHandle(string line)
        {
            if (string.IsNullOrEmpty(line))
            {
                return false;
            }

            var trimmed = line.Trim();
            if (trimmed.Length < 2 || trimmed[0] != PrefixCharacter || !char.IsLetter(trimmed[1]))
            {
                return false;
            }

            var body = trimmed.Substring(1);
            var separator = body.IndexOf(' ');
            var command = separator < 0 ? body : body.Substring(0, separator);
            var argument = separator < 0 ? string.Empty : body.Substring(separator + 1).Trim();

            if (Matches(command, HelpCommand))
            {
                PrintHelp();
                return true;
            }

            if (Matches(command, ListCommand))
            {
                PrintActive();
                return true;
            }

            if (Matches(command, OnCommand))
            {
                ApplyToggle(argument, true);
                return true;
            }

            if (Matches(command, OffCommand))
            {
                ApplyToggle(argument, false);
                return true;
            }

            Print(Colour(StripMarkup(trimmed), ErrorColour));
            return true;
        }

        private void PrintHelp()
        {
            Print(Colour(Written(HelpCommand), AccentColour)
                + Separator + Colour(Written(ListCommand), AccentColour)
                + Separator + Colour(Written(OnCommand) + " " + ArgumentPlaceholder, AccentColour)
                + Separator + Colour(Written(OffCommand) + " " + ArgumentPlaceholder, AccentColour));
        }

        private void PrintActive()
        {
            var active = FeatureRegistry.All
                .Where(feature => feature.IsToggleable && feature.IsActive)
                .ToList();

            if (active.Count == 0)
            {
                Print(Colour(Written(ListCommand), ErrorColour));
                return;
            }

            var builder = new StringBuilder();
            for (var index = 0; index < active.Count; index++)
            {
                if (index > 0)
                {
                    builder.Append(Separator);
                }

                builder.Append(Colour(active[index].Id, AccentColour));
            }

            Print(builder.ToString());
        }

        private void ApplyToggle(string featureId, bool enable)
        {
            var command = Written(enable ? OnCommand : OffCommand);
            var target = featureId.Length == 0 ? null : Find(featureId);

            if (target == null || !target.IsToggleable)
            {
                var typed = featureId.Length == 0 ? ArgumentPlaceholder : StripMarkup(featureId);
                Print(Colour(command + " " + typed, ErrorColour));
                return;
            }

            target.Enabled.Value = enable;

            if (Echo.Value)
            {
                Print(Colour(command + " " + target.Id, AccentColour) + " " + Strings.Get(target.NameKey));
            }
        }

        private static Feature Find(string featureId)
        {
            return FeatureRegistry.All
                .FirstOrDefault(feature => string.Equals(feature.Id, featureId, StringComparison.OrdinalIgnoreCase));
        }

        private static bool Matches(string command, string expected)
        {
            return string.Equals(command, expected, StringComparison.OrdinalIgnoreCase);
        }

        private string Written(string command)
        {
            return PrefixCharacter + command;
        }

        private static void Print(string body)
        {
            ChatManager.ChatMessage("[" + Colour(Strings.Get(TitleKey), BrandColour) + "] " + body);
        }

        private static string Colour(string text, string hex)
        {
            return "<color=#" + hex + ">" + text + "</color>";
        }

        private static string StripMarkup(string value)
        {
            return value.Replace("<", string.Empty);
        }
    }
}
