using PuppeteerSharp;
using Serilog;

namespace SchoolWhatsApp.Infrastructure.WhatsApp
{
    public class WhatsAppClient
    {
        private IBrowser? _browser;
        private IPage? _page;
        private readonly ILogger _logger;
        private readonly SessionStorage _sessionStorage;
        public bool IsConnected => _page != null && !_page.IsClosed;

        public WhatsAppClient(SessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
            _logger = Log.ForContext<WhatsAppClient>();
        }

        public async Task<bool> LaunchAsync()
        {
            try
            {
                var launchOptions = new LaunchOptions
                {
                    Headless = true,
                    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                };

                _browser = await Puppeteer.LaunchAsync(launchOptions);
                _page = await _browser.NewPageAsync();
                await _page.GoToAsync("https://web.whatsapp.com", WaitUntilNavigation.Networkidle2);

                var qrSelector = "[data-testid='qr-code']";
                var chatSelector = "[data-testid='chat-list']";

                var startTime = DateTime.UtcNow;
                while (DateTime.UtcNow - startTime < TimeSpan.FromMinutes(3))
                {
                    var qrExists = await _page.QuerySelectorAsync(qrSelector) != null;
                    var chatExists = await _page.QuerySelectorAsync(chatSelector) != null;

                    if (chatExists)
                    {
                        _logger.Information("WhatsApp Web connected successfully");
                        return true;
                    }

                    if (qrExists)
                    {
                        _logger.Information("QR code displayed - waiting for scan");
                    }

                    await Task.Delay(3000);
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to launch WhatsApp Web");
                return false;
            }
        }

        public async Task SendMessageAsync(string phoneNumber, string message, CancellationToken ct = default)
        {
            if (_page == null || _page.IsClosed)
                throw new InvalidOperationException("WhatsApp Web not connected");

            var chatUrl = $"https://web.whatsapp.com/send?phone={phoneNumber}";
            await _page.GoToAsync(chatUrl, WaitUntilNavigation.Networkidle2);
            await Task.Delay(3000, ct);

            var inputSelector = "[data-testid='conversation-compose-box-input']";
            await _page.WaitForSelectorAsync(inputSelector, new WaitForSelectorOptions { Timeout = 30000 });
            await _page.TypeAsync(inputSelector, message);

            var sendButton = "[data-testid='send']";
            await _page.ClickAsync(sendButton);
            await Task.Delay(2000, ct);
        }

        public async Task DisconnectAsync()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
                _browser = null;
                _page = null;
            }
        }
    }
}