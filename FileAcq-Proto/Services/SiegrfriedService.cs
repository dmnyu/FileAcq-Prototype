using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FileAcq_Proto.Models;

namespace FileAcq_Proto.Services
{
    internal class SiegfriedService : ISiegfriedService
    {
        private string _sfHome;
        private string _sfPath;
        public SiegfriedService(string sfHome, string sfPath)
        {
            _sfHome = sfHome;
            _sfPath = sfPath;
        }
        public async Task<(string?, string?)> UpdateSiegfriedAsync()
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = $"\"{_sfPath}\"",
                Arguments = $"-update -home \"{_sfHome}\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
            };

            using var process = Process.Start(psi)!;
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            return string.IsNullOrEmpty(error) ? (output, null) : (null, error);

        }

        public async Task<(SiegfriedResult?, string?)> RunSiegfriedScanAsync(string selectedRootPath)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = _sfPath,
                WorkingDirectory = Path.GetDirectoryName(_sfPath)!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            psi.ArgumentList.Add("-home");
            psi.ArgumentList.Add(_sfHome);
            psi.ArgumentList.Add("-json");
            psi.ArgumentList.Add(selectedRootPath);

            using var process = Process.Start(psi)!;
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            return string.IsNullOrEmpty(error) ? (JsonSerializer.Deserialize<SiegfriedResult>(output), null) : (null, error);
        }
    }
}
