using LinkValidatorApi.Interfaces;
using LinkValidatorApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LinkValidatorApi.Services
{
    public class LinkService
    {
        private readonly ILinkRepository _linkRepository;
        private readonly LinkValidator _linkValidator;

        public LinkService(ILinkRepository linkRepository, LinkValidator linkValidator)
        {
            _linkRepository = linkRepository;
            _linkValidator = linkValidator;
        }

        public async Task AddLinksAsync(IEnumerable<string> urls)
        {
            var links = urls.Select(url => new Link { Links = url }).ToList();
            await _linkRepository.AddLinksAsync(links);
        }

        public async Task ValidateAllAsync()
        {
            var allLinks = await _linkRepository.GetAllAsync();
            if (!allLinks.Any()) return;

            await _linkValidator.ValidateLinksAsync(allLinks, _linkRepository.UpdateLinkAsync);
        }

        public async Task<List<Link>> GetBrokenLinksAsync()
        {
            return await _linkRepository.GetBrokenLinksAsync();
        }
    }
}
