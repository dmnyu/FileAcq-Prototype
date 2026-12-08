using Avalonia.Controls;
using Avalonia.Controls.Models.TreeDataGrid;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FileAcq_Proto.Services;
using FileAcq_Proto.Models;

namespace FileAcq_Proto.ViewModels
{
    public partial class FSScanViewModel : ViewModelBase
    {
        public string Greeting { get; } = "Fileacq-Proto";

        [ObservableProperty]
        private string? _selectedRootPath;
        [ObservableProperty]
        private string? _projectName;
        [ObservableProperty]
        private string _log = "";
        [ObservableProperty]
        private string _sfHome;
        [ObservableProperty]
        private string _sfPath;
        private SiegfriedResult? SiegfriedScanResult;
        private SiegfriedResult? SelectedFiles;
        private SiegfriedResult? UnselectedFiles;
        [ObservableProperty]
        private IFolderPickerService _folderPicker;
        private ObservableCollection<FileSystemNode> Nodes { get; set; } = new ObservableCollection<FileSystemNode>();

        private ISiegfriedService _siegfriedService;

        [ObservableProperty]
        private HierarchicalTreeDataGridSource<FileSystemNode>? _treeSource;

        public FSScanViewModel(IFolderPickerService folderPicker)
        {
            _sfHome = Path.Combine(AppContext.BaseDirectory, "External");
            _sfPath = Path.Combine(_sfHome, "sf.exe");
            _siegfriedService = new SiegfriedService(_sfHome, _sfPath);
            _folderPicker = folderPicker;
        }
        
        public Dictionary<string, List<ScannedFile>> GetFSAsDictionary(SiegfriedResult sfr)
        {
            var fsDictionary = new Dictionary<string, List<ScannedFile>>();

            var root = Path.GetFullPath(SelectedRootPath);

            foreach (var file in sfr.Files)
            {
                var directory = Path.GetRelativePath(root, file.Directory ?? root);

                if (!fsDictionary.TryGetValue(directory, out var files))
                {
                    files = new List<ScannedFile>();
                    fsDictionary[directory] = files;
                }

                files.Add(file);
            }

            return fsDictionary;
        }

        [RelayCommand]
        private async Task UpdateSiegfriedAsync()      
        {
            Log += "Updating Siegfried...\n\n";
            var (output, error) = await _siegfriedService.UpdateSiegfriedAsync();
            Log += string.IsNullOrEmpty(error)
                ? $"Siegfried updated successfully.\nOutput: {output}\n"
                : $"error: {error}\n";
        }

        [RelayCommand]
        private async Task PickRootDirectory()
        {
            var path = await FolderPicker.PickFolderAsync();
            if (path is not null) SelectedRootPath = path;
        }

        [RelayCommand]
        private async Task RenderFileSystem()
        {
            if (string.IsNullOrEmpty(SelectedRootPath))
            {
                Log += "No directory selected.";
                return;
            }


            Log += $"Processing directory: {SelectedRootPath}\n";
            (SiegfriedScanResult, var error) = await _siegfriedService.RunSiegfriedScanAsync(SelectedRootPath);

            if (!string.IsNullOrEmpty(error) || SiegfriedScanResult is null)
            {
                Log += $"\nError: {error}";
                return;
            }

            SetFileAndPath(SiegfriedScanResult);
            string jsonString = JsonSerializer.Serialize(
                SiegfriedScanResult,
                new JsonSerializerOptions { WriteIndented = false }
            );

            SaveJson(jsonString, "scan");
            var sfDictionary = GetFSAsDictionary(SiegfriedScanResult);
            FileSystemNode fsNode = new FileSystemNode();
            Nodes = fsNode.BuildTree(sfDictionary);
            SetupFileTree(Nodes);
        }

        private void SetFileAndPath(SiegfriedResult sfr)
        {
            foreach (var file in sfr.Files)
            {
                file.File = Path.GetFileName(file.Filename);
                file.Directory = Path.GetDirectoryName(file.Filename);
            }
        }

        private void SaveJson(string output, string suffix)
        {
            string outputFilename = $"{suffix}.json";
            var outputFile = Path.Combine(SelectedRootPath, outputFilename);
            File.WriteAllBytes(outputFile, Encoding.UTF8.GetBytes(output));
        }

        private void SetupFileTree(ObservableCollection<FileSystemNode> tree)
        {
            TreeSource = new HierarchicalTreeDataGridSource<FileSystemNode>(tree)
            {
                Columns =
                {
                    new TemplateColumn<FileSystemNode>( "Select", "SelectTemplate", width: new GridLength(40)),
                    new HierarchicalExpanderColumn<FileSystemNode>(
                        new TextColumn<FileSystemNode, string>("Name", x => x.Name),
                        x => x.Children
                    ),
                    new TextColumn<FileSystemNode, string>("PUID", x => x.Id),
                    new TextColumn<FileSystemNode, string>("Format", x => x.Format),
                    new TextColumn<FileSystemNode, string>("Version", x => x.Version),
                    new TextColumn<FileSystemNode, string>("Mime", x => x.Mime)
                }
            };
        }

        [RelayCommand]
        private async Task SaveSelectedFiles()
        {
            SelectedFiles = SiegfriedScanResult.Clone();
            UnselectedFiles = SiegfriedScanResult.Clone();

            Log += $"Saving elected files...\n";
            foreach (var node in Nodes)
            {
                ProcessNode(node);
            }

            SelectedFiles.Files = SelectedFiles.Files.Where(file => file.Selected).ToList();

            var selectedJsonString = JsonSerializer.Serialize(SelectedFiles);
            SaveJson(selectedJsonString, "selected");

            UnselectedFiles.Files = UnselectedFiles.Files.Where(file => file.Selected == false).ToList();
            var unselectedJsonString = JsonSerializer.Serialize(UnselectedFiles);
            SaveJson(unselectedJsonString, "unselected");

            var selectionInfo = new SelectionInfo
            {
                SelectorName = "Test Selector",
                SelectionDate = DateTimeOffset.Now,
                SelectionNote = "Selected files from the scan",
                SelectionRootPath = SelectedRootPath,
                Hostname = Environment.MachineName,
                SelectedFileCount = SelectedFiles.Files.Count
            };

            var selectionInfoJsonString = JsonSerializer.Serialize(selectionInfo);
            SaveJson(selectionInfoJsonString, "selection_metadata");


            GenerateFacqFile();
            Log += $"Project file saved to {SelectedRootPath}.facq.\n\n";
        }

        private void ProcessNode(FileSystemNode node)
        {
            if (node.IsDirectory)
            {
                foreach (var child in node.Children)
                {
                    ProcessNode(child);
                }
            }
            else
            {
                if (node.Selected)
                {
                    SelectedFiles.Files.Find(f => f.Filename == node.Path).Selected = true;
                }
                else
                {
                    UnselectedFiles.Files.Find(f => f.Filename == node.Path).Selected = false;
                }
            }
        }

        private void GenerateFacqFile()
        {
            var scanFile = Path.Combine(SelectedRootPath, "scan.json");
            var selectedFile = Path.Combine(SelectedRootPath, "selected.json");
            var unselectedFile = Path.Combine(SelectedRootPath, "unselected.json");
            var metadataFile = Path.Combine(SelectedRootPath, "selection_metadata.json");

            var facqFile = Path.Combine(SelectedRootPath, $"{ProjectName}.facq");
            if (Path.Exists(facqFile))
            {
                Log += $"Deleting existing facq file: {facqFile}\n";
                File.Delete(facqFile);
            }
            using (ZipArchive zip = ZipFile.Open(facqFile, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(scanFile, Path.GetFileName(scanFile), CompressionLevel.Optimal);
                zip.CreateEntryFromFile(selectedFile, Path.GetFileName(selectedFile), CompressionLevel.Optimal);
                zip.CreateEntryFromFile(unselectedFile, Path.GetFileName(unselectedFile), CompressionLevel.Optimal);
                zip.CreateEntryFromFile(metadataFile, Path.GetFileName(metadataFile), CompressionLevel.Optimal);
            }

            foreach (var path in new List<string>() { scanFile, selectedFile, unselectedFile, metadataFile })
            {
                File.Delete(path);
            }
        }


    }
}
