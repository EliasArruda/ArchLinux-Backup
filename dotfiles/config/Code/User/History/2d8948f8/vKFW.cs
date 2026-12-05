using System.Runtime.InteropServices;

namespace GtkCore;

internal static partial class GtkCore
{
    private const string GtkLibrary = "libgtk-4.so.1";
    private const string GioLibrary = "libgio-2.0.so.0";
    private const string GObjectLibrary = "libgobject-2.0.so.0";

    [LibraryImport(
        GtkLibrary,
        StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint gtk_application_new(
        string applicationId,
        int flags);

    [LibraryImport(GtkLibrary)]
    internal static partial nint gtk_application_window_new(
        nint application);

    [LibraryImport(
        GtkLibrary,
        StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void gtk_window_set_title(
        nint window,
        string title);

    [LibraryImport(GtkLibrary)]
    internal static partial void gtk_window_set_default_size(
        nint window,
        int width,
        int height);

    [LibraryImport(GtkLibrary)]
    internal static partial void gtk_window_present(
        nint window);

    [LibraryImport(
        GObjectLibrary,
        StringMarshalling = StringMarshalling.Utf8)]
    internal static partial ulong g_signal_connect_data(
        nint instance,
        string detailedSignal,
        nint callback,
        nint data,
        nint destroyData,
        int connectFlags);

    [LibraryImport(GioLibrary)]
    internal static partial int g_application_run(
        nint application,
        int argc,
        nint argv);

    [LibraryImport(GObjectLibrary)]
    internal static partial void g_object_unref(
        nint obj);
}
