using FishyClient.Options;

namespace FishyClient.Ui
{
    public interface IKeyCaptureHost
    {
        bool IsCapturing(KeyOption option);

        void BeginCapture(KeyOption option);
    }
}
