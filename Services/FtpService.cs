using System;
using System.IO;
using FluentFTP;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SimpleFtpFileWatcher.Services
{

    public interface IFtpService
    {
        void SendFile(string name, string fullPath);
    }

    public class FtpService : IFtpService
    {
        private readonly AppSettings _settings;
        private readonly ILogger<FtpService> _logger;
        public FtpService(ILogger<FtpService> logger, IOptions<AppSettings> settings)
        {
            _settings = settings.Value;
            _logger = logger;
        }
        public void SendFile(string name, string fullPath)
        {
            if (File.Exists(fullPath))
            {

                var remoteDirectory = _settings.FtpRemote.RemoteDirectory;
                var remotePath = string.IsNullOrEmpty(remoteDirectory)
                                  ? $"/{name}"
                                  : $"/{remoteDirectory}/{name}";
                try
                {
                    _logger.LogInformation("Starting ftp upload.");

                    using (var client = new FtpClient(_settings.FtpRemote.Address, _settings.FtpRemote.Username, _settings.FtpRemote.Password))
                    {
                        client.Connect();
                        var status = client.UploadFile(fullPath, remotePath, FtpRemoteExists.Overwrite, true);
                        _logger.LogInformation($"Upload File Complete, status {status}");
                    }

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            else
                _logger.LogWarning($"File Not Found : {name}.  Ensure the path, {fullPath}, is correct.");
        }
    }
}