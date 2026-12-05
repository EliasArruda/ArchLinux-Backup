using System.Runtime.CompilerServices;

unsafe
{
    var app = GtkCore.gtk_application_new(
        "com.example.studygtk",
        0);

    delegate* unmanaged[Cdecl]<nint, nint, void> activate = &Activate;

    GtkCore.g_signal_connect_data(
        app,
        "activate",
        (nint)activate,
        0,
        0,
        0);

    var exitCode = GtkCore.g_application_run(
        app,
        0,
        0);

    GtkCore.g_object_unref(app);

    return exitCode;
}

[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
static void Activate(nint app, nint userData)
{
    var window = Gtk.gtk_application_window_new(app);

    Gtk.gtk_window_set_title(
        window,
        "Study GTK");

    Gtk.gtk_window_set_default_size(
        window,
        800,
        600);

    Gtk.gtk_window_present(window);
}
