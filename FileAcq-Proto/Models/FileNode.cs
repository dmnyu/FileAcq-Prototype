using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace FileAcq_Proto.Models;

public class FileSystemNode : INotifyPropertyChanged
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Id { get; set; } = " ";

    public string Format { get; set; } = "";
    public string Version { get; set; } = "";
    public string Mime   { get; set; } = "";

    public bool IsDirectory { get; set; }

    private bool _selected;

    public bool Selected { get => _selected; set { _selected = value; OnPropertyChanged(); } }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ScannedFile? FileInfo { get; set; }

    public ObservableCollection<FileSystemNode> Children { get; set; } = new();

    public ObservableCollection<FileSystemNode> BuildTree(
        Dictionary<string, List<ScannedFile>> fsDictionary)
    {
        var root = new ObservableCollection<FileSystemNode>();

        foreach (var entry in fsDictionary)
        {
            var currentLevel = root;

            var parts = entry.Key == "."
                ? Array.Empty<string>()
                : entry.Key.Split(
                    new[] { '\\', '/' },
                    StringSplitOptions.RemoveEmptyEntries);

            // Create directory hierarchy
            foreach (var part in parts)
            {
                var directory = currentLevel
                    .FirstOrDefault(x => x.Name == part && x.IsDirectory);

                if (directory == null)
                {
                    directory = new FileSystemNode
                    {
                        Name = part,
                        IsDirectory = true
                    };

                    currentLevel.Add(directory);
                }

                currentLevel = directory.Children;
            }

            // Add files to the appropriate directory
            foreach (var file in entry.Value)
            {
                currentLevel.Add(new FileSystemNode
                {
                    Name = file.File,
                    Path = file.Filename,
                    Id = file.Matches[0].Id,
                    Format = file.Matches[0].Format,
                    Version = file.Matches[0].Version,
                    Mime = file.Matches[0].Mime,
                    IsDirectory = false,
                    FileInfo = file,
                    Selected = false
                });
            }
        }

        return root;
    }
}


