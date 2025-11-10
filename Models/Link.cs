using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace LinkValidatorApi.Models
{
    public class Link
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("Links")]
    public string Links { get; set; } = string.Empty;

        [BsonElement("status")]
        public string Status { get; set; } = "pending"; // pending / valid / broken

        [BsonElement("failureReason")]
        public string? FailureReason { get; set; }

        [BsonElement("lastValidatedAt")]
        public DateTime? LastValidatedAt { get; set; }
    }
}

