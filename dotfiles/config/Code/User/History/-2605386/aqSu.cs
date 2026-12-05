namespace AuryNotes.Web.Components.Shared;

public static class CnHelper
{
    public static string Cn(params string?[] styles)
    {
        return string.Join(
            " ",
            styles.Where(value => !string.IsNullOrWhiteSpace(value))
        );
    }
}
