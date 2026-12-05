using System.Collections.Concurrent;

namespace VeyraScreen.Client.Features.RoomPrivate.Service;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, object> _rooms = new();

    public string CreateRoom() { }
}
