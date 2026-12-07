using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Threading.Tasks;

namespace FileAcq_Proto.Services
{
    public class FolderPickerService(Visual visual) : IFolderPickerService
    {
        public async Task<string?> PickFolderAsync()
        {
            var topLevel = TopLevel.GetTopLevel(visual);
            if (topLevel is null) return null;
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(
                new FolderPickerOpenOptions { AllowMultiple = false });
            return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
        }
    }
}
