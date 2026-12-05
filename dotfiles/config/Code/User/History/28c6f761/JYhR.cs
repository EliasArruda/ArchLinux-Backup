namespace VeyraScreen.Shared.Models.Room;

public record RoomModel
{
    public string Id { get; set; } = string.Empty;

    public int Width { get; set; } = default;
    public int Heigth { get; set; } = default;
    public int FrameRate { get; set; } = default;
    public bool Audio { get; set; } = default;
}
