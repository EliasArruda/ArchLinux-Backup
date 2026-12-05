using System.Collections.Concurrent;
namespace VeyraScreen.Client.Services.Room;

public record Room
{
    public string Id { get; set; } = string.Empty;

    public string Resolution { get; set; } = string.Empty;
    public int FrameRate { get; set; } = default;
    public bool Audio { get; set; } = default;
}

public class RoomManager
{
    private readonly ConcurrentDictionary<string, Room> _rooms = new();

    public Room CreateRoom(
        string resolution,
        int framerate,
        bool audio
    )
    {
        Room room = new()
        {
            Id = Guid.NewGuid().ToString("N"),
            Resolution = resolution,
            FrameRate = framerate,
            Audio = audio
        };

        _rooms[room.Id] = room;
        return room;
    }

    public bool Exists(string id)
    {
        return _rooms.ContainsKey(id);
    }

    public void RemoveRoom(string id)
    {
        _rooms.TryRemove(id, out _);
    }
}
