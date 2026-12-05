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
    private readonly ConcurrentDictionary<string, object> _rooms = new();

    public string CreateRoom(
        int resolution,
        int framerate,
        bool audio
    )
    {
        var id = Guid.NewGuid().ToString("N");
        _rooms[id] = new object();
        return id;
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
