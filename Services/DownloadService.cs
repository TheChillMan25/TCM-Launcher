using System.IO;
using System.Net;
using System.Net.Http;
using TCM_Launcher.Core.Utils;
using TCM_Launcher.Interfaces;

namespace TCM_Launcher.Services
{
    public class DownloadService : IDownloadService
    {
        private static readonly HttpClient httpClient = CreateHttpClient();
        private const int BufferSize = 81920;
        private const uint MaxRetries = 3;
        private static HttpClient CreateHttpClient()
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                ConnectTimeout = TimeSpan.FromSeconds(15),
                MaxConnectionsPerServer = 6
            };

            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromMinutes(5)
            };

            client.DefaultRequestHeaders.UserAgent.ParseAdd("TCM-Launcher/1.0");
            return client;
        }

        public async Task<bool> DownloadFileAsync(string url, string destinationPath, string fileName)
        {
            if(!Directory.Exists(destinationPath))
            {
                Directory.CreateDirectory(destinationPath);
            }

            string targetDestination = Path.Combine(destinationPath, fileName);
            string tempDestination = targetDestination + ".tmp";
            Logger.Log($"Attempting to download file ({fileName})");
            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Get, url);

                    using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                    response.EnsureSuccessStatusCode();

                    await using (var read = await response.Content.ReadAsStreamAsync())
                    await using (var write = new FileStream(
                        tempDestination,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: BufferSize,
                        useAsync: true))
                    {
                        await read.CopyToAsync(write);
                        await write.FlushAsync();
                    }

                    File.Move(tempDestination, targetDestination, overwrite: true);
                    return true;
                }
                catch (HttpRequestException ex)
                {
                    CleanUpTempFiles(tempDestination);
                    Logger.Error(
                        $"HTTP network error downloading '{fileName}' (Attempt {attempt}/{MaxRetries}, Status: {ex.StatusCode}, URL: {url}).",
                        ex);

                    if (ex.StatusCode == HttpStatusCode.NotFound || ex.StatusCode == HttpStatusCode.Forbidden)
                    {
                        return false;
                    }
                }
                catch (TaskCanceledException ex)
                {
                    CleanUpTempFiles(tempDestination);
                    Logger.Error(
                        $"Download timed out for '{fileName}' (Attempt {attempt}/{MaxRetries}, URL: {url}).",
                        ex);
                }
                catch (IOException ex)
                {
                    CleanUpTempFiles(tempDestination);
                    Logger.Error(
                        $"Disk I/O error while saving '{fileName}' to '{targetDestination}' (Attempt {attempt}/{MaxRetries}).",
                        ex);
                }
                catch (Exception ex)
                {
                    CleanUpTempFiles(tempDestination);
                    Logger.Error(
                        $"Unexpected error downloading '{fileName}' (Attempt {attempt}/{MaxRetries}, URL: {url}).",
                        ex);
                    return false;
                }
            }
            Logger.Error($"Failed to download '{fileName}' after {MaxRetries} attempts. URL: {url}");
            return false;
        }

        private static void CleanUpTempFiles(string tempPath)
        {
            try
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
            catch (Exception ex)
            {
                Logger.Error("There was an exception while cleaning tmp files.", ex);
            }
        }
    }
}
