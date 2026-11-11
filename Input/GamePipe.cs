using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;

#if POE1
using Core = ExileCore;
#else
using Core = ExileCore2;
#endif

namespace InputHumanizer.Input
{
    // Connects this HUD to the pipes of the game it's attached to, so with several games running each HUD
    // drives its own. The background input module in PoeProxyDX12 names its pipes after the game's process id.
    //
    // It's one file so upstream updates merge cleanly. This type has the same name as the framework's, and a
    // type in BackgroundInput's own namespace beats its `using`, so BackgroundInput.cs lands here without being
    // edited. If an update starts using another member of the pipe, the build fails here: add a forwarder.
    internal sealed class NamedPipeClientStream : IDisposable
    {
        private readonly System.IO.Pipes.NamedPipeClientStream _pipe;

        public NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options)
        {
            var gameProcessId = Core.Core.Current.GameController.Window.Process.Id;
            _pipe = new System.IO.Pipes.NamedPipeClientStream(serverName, $"{pipeName}.{gameProcessId}", direction, options);
        }

        public bool IsConnected => _pipe.IsConnected;

        public Task ConnectAsync(int timeout) => _pipe.ConnectAsync(timeout);

        public Task WriteAsync(byte[] buffer, int offset, int count) => _pipe.WriteAsync(buffer, offset, count);

        public Task FlushAsync() => _pipe.FlushAsync();

        public Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            _pipe.ReadAsync(buffer, offset, count, cancellationToken);

        public void Dispose() => _pipe.Dispose();
    }
}
