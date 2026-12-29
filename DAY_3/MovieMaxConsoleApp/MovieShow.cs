
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieMaxConsoleApp;

public class MovieShow
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("showId")]
    public string ShowId { get; set; } = string.Empty;

    [BsonElement("movieName")]
    public string MovieName { get; set; } = string.Empty;

    [BsonElement("genre")]
    public string Genre { get; set; } = string.Empty;

    [BsonElement("language")]
    public string Language { get; set; } = string.Empty;

    [BsonElement("ticketPrice")]
    public double TicketPrice { get; set; }

    [BsonElement("totalSeats")]
    public int TotalSeats { get; set; }

    [BsonElement("availableSeats")]
    public int AvailableSeats { get; set; }

    [BsonElement("showTime")]
    public string ShowTime { get; set; } = string.Empty;

    [BsonElement("active")]
    public bool Active { get; set; }

    [BsonElement("theatre")]
    public Theatre Theatre { get; set; } = new Theatre();

    [BsonElement("facilities")]
    public List<string> Facilities { get; set; } = new List<string>();
}
