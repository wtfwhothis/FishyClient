using System.Collections.Generic;
using UnityEngine;

namespace FishyClient.Core
{
    public enum NotificationKind
    {
        Info,
        Success,
        Warning,
    }

    public sealed class Notification
    {
        public Notification(string message, NotificationKind kind, float createdAt, float lifetime)
        {
            Message = message;
            Kind = kind;
            CreatedAt = createdAt;
            Lifetime = lifetime;
        }

        public string Message { get; }

        public NotificationKind Kind { get; }

        public float CreatedAt { get; }

        public float Lifetime { get; }

        public float ElapsedFraction => Mathf.Clamp01((Time.unscaledTime - CreatedAt) / Lifetime);

        public bool HasExpired => Time.unscaledTime - CreatedAt >= Lifetime;
    }

    public static class Notifier
    {
        private const float DefaultLifetime = 3.5f;
        private const int MaxVisible = 5;

        private static readonly List<Notification> Entries = new List<Notification>();

        public static IReadOnlyList<Notification> Items => Entries;

        public static void Push(string message, NotificationKind kind = NotificationKind.Info)
        {
            Entries.Add(new Notification(message, kind, Time.unscaledTime, DefaultLifetime));
            while (Entries.Count > MaxVisible)
            {
                Entries.RemoveAt(0);
            }
        }

        public static void Prune()
        {
            for (var index = Entries.Count - 1; index >= 0; index--)
            {
                if (Entries[index].HasExpired)
                {
                    Entries.RemoveAt(index);
                }
            }
        }
    }
}
