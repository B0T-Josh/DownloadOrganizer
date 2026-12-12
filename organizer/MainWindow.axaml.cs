using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace organizer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnBrowseClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = GetTopLevel(this);
        if (topLevel is null) return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select a Folder",
            AllowMultiple = false
        });

        if (folders.Count > 0)
        {
            FolderPathBox.Text = folders[0].Path.LocalPath;
            StatusText.Text = "Ready to organize.";
        }
    }

    private async void OnOrganizeClick(object? sender, RoutedEventArgs e)
    {
        string selectedPath = FolderPathBox.Text ?? string.Empty;
        StatusText.Text = "Organizing...";

        string result = await Task.Run(() => Organizer.Organize(selectedPath));
        StatusText.Text = result;
    }
}