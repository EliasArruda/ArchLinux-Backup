using VeyraScreen.Shared.Contracts.Room;
using VeyraScreen.Shared.Interface;
using VeyraScreen.Shared.Models.Room;

namespace VeyraScreen.Services.Room;

public class RoomService(RoomManager _roomManager) : IRoomService
{
    public Task<RoomModel> CreateRoomAsync(CreateRoomRequest request)
    {
        var room = _roomManager.CreateRoom(
            request.Width,
            request.Heigth,
            request.FrameRate,
            request.Audio
        );
        return Task.FromResult(room);
    }

    public Task<RoomModel?> GetRoomAsync(string id)
    {
        return Task.FromResult(
            _roomManager.GetRoom(id)
        );
    }
}
