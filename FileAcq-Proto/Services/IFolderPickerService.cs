using System.Threading.Tasks;

namespace FileAcq_Proto.Services

{

    public interface IFolderPickerService
    {
        Task<string?> PickFolderAsync();
    }
    
}
