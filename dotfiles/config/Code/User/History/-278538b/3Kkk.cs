namespace VeyraScreen.Endpoints;

public static class RoomEndpoints
{
    public static void MapRoomEndpoints(
        this WebApplication app
    )
    {
        app.MapPost(
            "/api/rooms",
        )
    }
}
