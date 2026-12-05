using System.Collections.Concurrent;
namespace VeyraScreen.Client.Services.Room;

public record RoomModel
{
    public string Id { get; set; } = string.Empty;

    public string Resolution { get; set; } = string.Empty;
    public int FrameRate { get; set; } = default;
    public bool Audio { get; set; } = default;
}

public class RoomManager
{
    private readonly ConcurrentDictionary<string, RoomModel> _rooms = new();

    public RoomModel CreateRoom(
        string resolution,
        int framerate,
        bool audio
    )
    {
        RoomModel room = new()
        {
            Id = Guid.NewGuid().ToString("N"),
            Resolution = resolution,
            FrameRate = framerate,
            Audio = audio
        };

        _rooms[room.Id] = room;
        return room;
    }

    public RoomModel? GetRoom(string roomId)
    {
        return _rooms.GetValueOrDefault(roomId);
    }
}
