namespace VeyraScreen.Shared.Contracts.Room;

public record CreateRoomRequest(
    int Width,
    int Heigth,
    int FrameRate,
    bool Audio
);
