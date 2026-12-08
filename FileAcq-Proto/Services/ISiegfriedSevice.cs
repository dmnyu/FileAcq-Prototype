using System.Threading.Tasks;
using FileAcq_Proto.Models;

namespace FileAcq_Proto.Services
{
    public interface ISiegfriedService
    {
        Task<(string?, string?)> UpdateSiegfriedAsync();
        Task<(SiegfriedResult?, string?)> RunSiegfriedScanAsync(string selectedRootPath);
    }
}
