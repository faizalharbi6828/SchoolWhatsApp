using SchoolWhatsApp.Domain.DTOs;
using Serilog;
using System.Threading.Channels;

namespace SchoolWhatsApp.Infrastructure.WhatsApp
{
    public class MessageDispatcher
    {
        private readonly Channel<SendJob> _queue;
        private readonly WhatsAppClient _client;
        private readonly ILogger _logger;
        private CancellationTokenSource? _cts;
        private Task? _processingTask;
        private bool _isPaused;

        public event EventHandler<SendProgress>? OnProgress;
        public bool IsRunning => _processingTask != null && !_processingTask.IsCompleted;

        public MessageDispatcher(WhatsAppClient client)
        {
            _client = client;
            _queue = Channel.CreateUnbounded<SendJob>();
            _logger = Log.ForContext<MessageDispatcher>();
        }

        public async Task StartAsync(CancellationToken externalCt = default)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(externalCt);
            _isPaused = false;
            _processingTask = Task.Run(async () =>
            {
                var processed = 0;
                await foreach (var job in _queue.Reader.ReadAllAsync(_cts.Token))
                {
                    if (_cts.Token.IsCancellationRequested) break;
                    while (_isPaused)
                    {
                        await Task.Delay(500, _cts.Token);
                        if (_cts.Token.IsCancellationRequested) break;
                    }
                    try
                    {
                        await _client.SendMessageAsync(job.Phone, job.Message, _cts.Token);
                        processed++;
                        OnProgress?.Invoke(this, new SendProgress { Processed = processed, CurrentPhone = job.Phone, Status = SendProgressStatus.Sent });
                        await Task.Delay(Random.Shared.Next(3000, 7000), _cts.Token);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex, "Failed to send message to {Phone}", job.Phone);
                        OnProgress?.Invoke(this, new SendProgress { Processed = processed, CurrentPhone = job.Phone, Status = SendProgressStatus.Failed, Error = ex.Message });
                    }
                }
            }, _cts.Token);
            await Task.CompletedTask;
        }

        public async Task EnqueueAsync(SendJob job)
        {
            await _queue.Writer.WriteAsync(job);
        }

        public void Pause() { _isPaused = true; }
        public void Resume() { _isPaused = false; }

        public async Task StopAsync()
        {
            _cts?.Cancel();
            _queue.Writer.Complete();
            if (_processingTask != null) await _processingTask;
        }
    }

    public class SendProgress
    {
        public int Processed { get; set; }
        public int Total { get; set; }
        public string CurrentPhone { get; set; } = string.Empty;
        public SendProgressStatus Status { get; set; }
        public string? Error { get; set; }
    }

    public enum SendProgressStatus { Sent, Failed, Skipped }
}