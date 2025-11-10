using LinkValidatorApi.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using LinkValidatorApi.Models;

namespace LinkValidatorApi.Repository
{
    public class LinkRepository : ILinkRepository
    {
        private readonly IMongoCollection<Link> _linksCollection;

        public LinkRepository(IOptions<MongoSettings> mongoSettings)
        {
            var mongoClient = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
            _linksCollection = database.GetCollection<Link>("links");
        }


        public async Task AddLinksAsync(IEnumerable<LinkValidatorApi.Models.Link> links)
        {
            await _linksCollection.InsertManyAsync(links);
        }

        public async Task<List<LinkValidatorApi.Models.Link>> GetAllAsync()
        {
            return await _linksCollection.Find(_ => true).ToListAsync();
        }

        public async Task UpdateLinkAsync(LinkValidatorApi.Models.Link link)
        {
            var filter = Builders<LinkValidatorApi.Models.Link>.Filter.Eq(l => l.Id, link.Id);
            await _linksCollection.ReplaceOneAsync(filter, link);
        }

        public async Task<List<LinkValidatorApi.Models.Link>> GetBrokenLinksAsync()
        {
            var filter = Builders<LinkValidatorApi.Models.Link>.Filter.Eq(l => l.Status, "broken");
            return await _linksCollection.Find(filter).ToListAsync();
        }
    }
}
