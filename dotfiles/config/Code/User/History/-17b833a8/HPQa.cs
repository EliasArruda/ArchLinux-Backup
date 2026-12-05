using System.Collections.Concurrent;
using VeyraScreen.Shared.Models.Room;
namespace VeyraScreen.Services.Room;

public class RoomManager
{
    private readonly ConcurrentDictionary<string, RoomModel> _rooms = new();
}
