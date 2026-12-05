using System.Collections.Concurrent;
namespace VeyraScreen.Services;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, object> _rooms = new();
}
