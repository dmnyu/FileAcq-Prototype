using Avalonia.Controls;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using FileNode;
using SF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace FileAcq_Proto.Views
{
    public partial class MainWindow : Window
    {
        string? SelectedRootPath { get; set; }
        private CancellationTokenSource? _renderCts;

        static string sfHome = Path.Combine(AppContext.BaseDirectory, "External");
        static string sfPath = Path.Combine(sfHome, "sf.exe");
        SiegfriedResult SiegfriedScanResult { get; set; }
        SiegfriedResult SelectedFiles { get; set; }
        SiegfriedResult DeselectedFiles { get; set; }

        ObservableCollection<FileSystemNode> Nodes { get; set; } = new ObservableCollection<FileSystemNode>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ExitApp(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void UpdateSiegfried(object? sender, RoutedEventArgs e)
        {
            FSBox.Text += $"Updating Siegfried...\n\n";
            ProcessStartInfo processStart = new ProcessStartInfo
            {
                FileName = $"{sfPath}",
                Arguments = "-update -home {sfHome}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
            };

            Process process = new Process
            {
                StartInfo = processStart
            };

            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (string.IsNullOrEmpty(error))
            {
                FSBox.Text += $"Siegfried updated successfully.\n";
                FSBox.Text += $"Output: {output}\n";
            }
            else
            {
                FSBox.Text += $"error: {error}\n";
            }
        }

        private async void PickRootDirectory(object? sender, RoutedEventArgs e)
        {
            var rootDirectory = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                AllowMultiple = false
            });

            if (rootDirectory != null && rootDirectory.Count > 0)
            {
                SelectedRootPath = rootDirectory[0].Path.LocalPath;
                SelectedRootPathBox.Text = SelectedRootPath;
            }
        }

        private async void RenderFileSystem(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedRootPath))
            {
                FSBox.Text = "No directory selected.";
                return;
            }


            FSBox.Text = $"Processing directory: {SelectedRootPath}\n";
            ProcessStartInfo processStart = new ProcessStartInfo
            {
                FileName = sfPath,
                WorkingDirectory = Path.GetDirectoryName(sfPath)!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            processStart.ArgumentList.Add("-home");
            processStart.ArgumentList.Add(sfHome);
            processStart.ArgumentList.Add("-json");
            processStart.ArgumentList.Add(SelectedRootPath);

            //FSBox.Text += $"Executing command: {processStart.FileName} {processStart.Arguments}\n\n";
            Process process = new Process
            {
                StartInfo = processStart
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (string.IsNullOrWhiteSpace(output))
            {
                FSBox.Text += "\nNo JSON output received.";
                return;
            }

            //FSBox.Text += output;
            SiegfriedScanResult = JsonSerializer.Deserialize<SiegfriedResult>(output);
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

        private Dictionary<string, List<ScannedFile>> GetFSAsDictionary(SiegfriedResult sfr)
        {
            var fsDictionary = new Dictionary<string, List<ScannedFile>>();

            var root = Path.GetFullPath(SelectedRootPathBox.Text);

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

        private void SaveJson(string output, string suffix)
        {
            string outputFilename = $"{ProjectNameBox.Text}_{suffix}.json";
            var outputFile = Path.Combine(SelectedRootPathBox.Text, outputFilename);
            File.WriteAllBytes(outputFile, Encoding.UTF8.GetBytes(output));
        }


        private void SetupFileTree(ObservableCollection<FileSystemNode> tree)
        {
            var source = new HierarchicalTreeDataGridSource<FileSystemNode>(tree)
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
            FileTreeGrid.Source = source;
        }

        private void SaveSelected(Object? sender, RoutedEventArgs e)
        {
            SelectedFiles = SiegfriedScanResult.Clone();
            DeselectedFiles = SiegfriedScanResult.Clone();

            //*
            FSBox.Text += $"Saving selected files...\n";
            foreach (var node in Nodes)
            {
                ProcessNode(node);
            }

            var selectionInfo = new SelectionInfo
            {
                SelectorName = "Test Selector",
                SelectionDate = DateTimeOffset.Now,
                SelectionNote = "Selected files from the scan",
                SelectionRootPath = SelectedRootPathBox.Text,
                Hostname = Environment.MachineName
            };

            SelectedFiles.Files = SelectedFiles.Files.Where(file => file.Selected).ToList();
            SelectedFiles.SelectionInfo = selectionInfo;
            SelectedFiles.SelectionInfo.SelectedFileCount = SelectedFiles.Files.Count;
            var selectedJsonString = JsonSerializer.Serialize(SelectedFiles);
            SaveJson(selectedJsonString, "selected");

            DeselectedFiles.Files = DeselectedFiles.Files.Where(file => file.Selected == false).ToList();
            DeselectedFiles.SelectionInfo = selectionInfo;
            var deselectedJsonString = JsonSerializer.Serialize(DeselectedFiles);
            SaveJson(deselectedJsonString, "deselected");

            GenerateFacqFile();
            FSBox.Text += $"Saved selected files to {SelectedRootPathBox.Text}.facq.\n\n";
            FSBox.CaretIndex = FSBox.Text.Length;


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
                } else
                {
                    DeselectedFiles.Files.Find(f => f.Filename == node.Path).Selected = false;
                }
            }
        }

        private void GenerateFacqFile()
        {
            var scanFile = Path.Combine(SelectedRootPathBox.Text!, $"{ProjectNameBox.Text}_scan.json");
            var selectedFile = Path.Combine(SelectedRootPathBox.Text!, $"{ProjectNameBox.Text}_selected.json");
            var deselectedFile = Path.Combine(SelectedRootPathBox.Text!, $"{ProjectNameBox.Text}_deselected.json");
            var facqFile = Path.Combine(SelectedRootPathBox.Text!, $"{ProjectNameBox.Text}.facq");
            if(Path.Exists(facqFile))
            {
                FSBox.Text += $"Deleting existing facq file: {facqFile}\n";
                FSBox.CaretIndex = FSBox.Text.Length;
                File.Delete(facqFile);
            }
            using (ZipArchive zip = ZipFile.Open(facqFile, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(scanFile, Path.GetFileName(scanFile), CompressionLevel.Optimal);
                zip.CreateEntryFromFile(selectedFile, Path.GetFileName(selectedFile), CompressionLevel.Optimal);
                zip.CreateEntryFromFile(deselectedFile, Path.GetFileName(deselectedFile), CompressionLevel.Optimal);
            }

            foreach (var path in new List<string>(){ scanFile, selectedFile, deselectedFile })
            {
                File.Delete(path);
            }
        }
    }
}