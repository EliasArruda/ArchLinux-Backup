using VeyraScreen.Shared.Contracts.Room;
using VeyraScreen.Shared.Interface;

namespace VeyraScreen.Endpoints;

public static class RoomEndpoints
{
    public static void MapRoomEndpoints(
        this WebApplication app
    )
    {
        app.MapPost(
            "/api/rooms",
            async (
                CreateRoomRequest request,
                IRoomService rooms) =>
            {
                var room = await rooms.CreateRoomAsync(request);
                return Results.Ok(room);
            }
        );

        app.MapGet(
            "/api/rooms/{id}",
            async (
                string id,
                IRoomService rooms) =>
            {
                var room = await rooms.GetRoomAsync(id);
                return room is null
                    ? Results.NotFound()
                    : Results.Ok(room);
            }
        );
    }
}
