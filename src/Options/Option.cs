using System;

namespace FishyClient.Options
{
    public abstract class Option
    {
        protected Option(string id)
        {
            Id = id;
        }

        public string Id { get; }

        public string OwnerId { get; internal set; }

        public string LabelKey => $"option.{OwnerId}.{Id}";

        public string DescriptionKey => $"option.{OwnerId}.{Id}.description";

        public Func<bool> VisibleWhen { get; set; }

        public bool IsVisible => VisibleWhen == null || VisibleWhen();
    }
}
