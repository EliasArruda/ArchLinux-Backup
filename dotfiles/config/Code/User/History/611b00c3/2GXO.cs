using System.Collections.Concurrent;
using System.ComponentModel;

namespace VeyraScreen.Client.Features.RoomPrivate.Service;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, object> _rooms = new();

    public string CreateRoom()
    {
        var id = Guid.NewGuid().ToString("N");
        _rooms[id] = new object();
        return id;
    }
}
