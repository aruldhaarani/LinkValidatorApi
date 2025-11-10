using System.Collections.Generic;
using System.Threading.Tasks;
using LinkValidatorApi.Models;

namespace LinkValidatorApi.Interfaces
{
    public interface ILinkRepository
    {
        Task AddLinksAsync(IEnumerable<Link> links);
        Task<List<Link>> GetAllAsync();
        Task UpdateLinkAsync(Link link);
        Task<List<Link>> GetBrokenLinksAsync();
    }
}