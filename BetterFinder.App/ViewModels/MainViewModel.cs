using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BetterFinder.App.Models;
using BetterFinder.App.Services;

namespace BetterFinder.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly IFileSystemService _fileSystemService;
    private string _currentPath;
    private string _statusText = string.Empty;
    private FileSystemEntry? _selectedEntry;

    public MainViewModel(IFileSystemService fileSystemService)
    {
        _fileSystemService = fileSystemService;
        _currentPath = string.Empty;

        NavigateCommand = new Command(NavigateToCurrentPath);
        NavigateUpCommand = new Command(NavigateUp);
        OpenSelectedCommand = new Command<FileSystemEntry>(OpenEntry);

        Entries = new ObservableCollection<FileSystemEntry>();

        try
        {
            _currentPath = _fileSystemService.GetInitialDirectory();
            NavigateToCurrentPath();
        }
        catch (Exception ex)
        {
            StatusText = $"Startup error: {ex.Message}";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<FileSystemEntry> Entries { get; }

    public ICommand NavigateCommand { get; }
    public ICommand NavigateUpCommand { get; }
    public ICommand OpenSelectedCommand { get; }

    public string CurrentPath
    {
        get => _currentPath;
        set => SetProperty(ref _currentPath, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public FileSystemEntry? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (SetProperty(ref _selectedEntry, value) && value is not null)
            {
                OpenEntry(value);
                SelectedEntry = null;
            }
        }
    }

    private void NavigateToCurrentPath()
    {
        if (string.IsNullOrWhiteSpace(CurrentPath) || !Directory.Exists(CurrentPath))
        {
            StatusText = "Directory does not exist.";
            return;
        }

        LoadPath(CurrentPath);
    }

    private void NavigateUp()
    {
        try
        {
            var parent = Directory.GetParent(CurrentPath);
            if (parent is not null)
            {
                LoadPath(parent.FullName);
            }
        }
        catch
        {
            StatusText = "Unable to navigate to parent directory.";
        }
    }

    private void OpenEntry(FileSystemEntry? entry)
    {
        if (entry is null)
        {
            return;
        }

        if (!entry.IsDirectory)
        {
            StatusText = $"Selected file: {entry.Name}";
            return;
        }

        LoadPath(entry.FullPath);
    }

    private void LoadPath(string path)
    {
        CurrentPath = path;
        Entries.Clear();

        var entries = _fileSystemService.GetEntries(path);
        foreach (var entry in entries)
        {
            Entries.Add(entry);
        }

        StatusText = $"{Entries.Count} item(s) in {path}";
    }

    private bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }

        storage = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
