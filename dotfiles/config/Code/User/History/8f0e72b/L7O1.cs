using System.Collections.Concurrent;
namespace VeyraScreen.Client.Services;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, object> _rooms = new();


    public string CreateRoom()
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
