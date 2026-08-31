namespace FishyClient.Core
{
    public interface IUserInterface
    {
        bool IsOpen { get; }

        void Tick(float unscaledDelta);

        void Draw();

        void Toggle();

        void Close();
    }
}
