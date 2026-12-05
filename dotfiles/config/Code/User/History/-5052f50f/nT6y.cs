using StudyGTK;

GtkCore.gtk_init();

var window = GtkCore.gtk_window_new();

GtkCore.gtk_window_set_title(window, "Hello C#");
GtkCore.gtk_window_set_default_size(window, 800, 600);

GtkCore.gtk_window_present(window);
