
using MongoDB.Bson.Serialization.Attributes;

namespace MovieMaxConsoleApp;

public class Theatre
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("screenNumber")]
    public int ScreenNumber { get; set; }
}
