using System.Collections.Concurrent;
using VeyraScreen.Shared.Models.Room;
namespace VeyraScreen.Services.Room;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, RoomModel> _rooms = new();

    private RoomModel CreateRoom(
        int width,
        int height,
        int framerate,
        bool audio
    )
    {
        RoomModel room = new()
        {
            Id = Guid.NewGuid().ToString("N"),
            Width = width,
            Heigth = height,
            FrameRate = framerate,
            Audio = audio
        };

        _rooms[room.Id] = room;
        return room;
    }

    public RoomModel? GetRoom(string id)
    {
        _rooms.TryGetValue(id, out var room);
        return room;
    }
}
