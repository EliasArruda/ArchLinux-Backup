using VeyraScreen.Shared.Contracts.Room;
using VeyraScreen.Shared.Models.Room;

namespace VeyraScreen.Shared.Services.Room;

public interface IRoomService
{
    Task<RoomModel> CreateRoomAsync(CreateRoomRequest request);
    Task<RoomModel?> GetRoomAsync(string id);
}
