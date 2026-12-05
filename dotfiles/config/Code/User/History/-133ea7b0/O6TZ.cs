using VeyraScreen.Shared.Contracts.Room;
using VeyraScreen.Shared.Interface;
using VeyraScreen.Shared.Models.Room;

namespace VeyraScreen.Services.Room;

public class RoomService : IRoomService
{
    public Task<RoomModel> CreateRoomAsync(CreateRoomRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<RoomModel?> GetRoomAsync(string id)
    {
        throw new NotImplementedException();
    }
}
