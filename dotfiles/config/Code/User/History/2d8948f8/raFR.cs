using System.Runtime.InteropServices;

namespace StudyGTK;

internal static partial class GtkCore
{
    private const string Library = "libgtk-4.so.1";

    [LibraryImport(Library)]
    internal static partial void gtk_init();

    [LibraryImport(Library)]
    internal static partial nint gtk_window_new();

    [LibraryImport(Library)]
    internal static partial void gtk_window_set_default_size(
        nint window,
        int width,
        int height
    );

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void gtk_window_set_title(
        nint window,
        string title
    );

    [LibraryImport(Library)]
    internal static partial void gtk_window_present(nint window);
}
