using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SF;
public class SiegfriedResult
{
    [JsonPropertyName("siegfried")]
    public string Siegfried { get; set; }

    [JsonPropertyName("scandate")]
    public DateTimeOffset Scandate { get; set; }

    [JsonPropertyName("signature")]
    public string Signature { get; set; }

    [JsonPropertyName("created")]
    public DateTimeOffset Created { get; set; }

    [JsonPropertyName("identifiers")]
    public List<Identifier> Identifiers { get; set; } = new();

    [JsonPropertyName("selectioninfo")]
    public SelectionInfo SelectionInfo { get; set; }

    [JsonPropertyName("files")]
    public List<ScannedFile> Files { get; set; } = new();

    public SiegfriedResult Clone()
    {
        var clone = new SiegfriedResult();
        clone.Siegfried = this.Siegfried;
        clone.Scandate = this.Scandate;
        clone.Signature = this.Signature;
        clone.Created = this.Created;
        clone.Identifiers = this.Identifiers;
        clone.SelectionInfo = this.SelectionInfo;
        clone.Files = this.Files;
        return clone;
    }
}

public class Identifier
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("details")]
    public string Details { get; set; }
}

public class  SelectionInfo
{
    [JsonPropertyName("selectiondate")]
    public DateTimeOffset SelectionDate { get; set; }

    [JsonPropertyName("selectorname")]
    public string SelectorName { get; set; }

    [JsonPropertyName("selectionNote")]
    public string SelectionNote { get; set; }

    [JsonPropertyName("selectionrootpath")]
    public string SelectionRootPath { get; set; }

    [JsonPropertyName("hostname")]
    public string Hostname { get; set; }

    [JsonPropertyName("selectedfilecount")]
    public int SelectedFileCount { get; set; }
}

public class ScannedFile
{
    [JsonPropertyName("filename")]
    public string Filename { get; set; }

    [JsonIgnore]
    public string File { get; set; }

    [JsonIgnore]
    public string Directory { get; set; }

    [JsonPropertyName("filesize")]
    public long Filesize { get; set; }

    [JsonPropertyName("modified")]
    public DateTimeOffset Modified { get; set; }

    [JsonPropertyName("errors")]
    public string Errors { get; set; }

    [JsonPropertyName("matches")]
    public List<FileMatch> Matches { get; set; } = new();
    
    [JsonIgnore]
    public Boolean Selected { get; set; } = false;
}

public class FileMatch
{
    [JsonPropertyName("ns")]
    public string Ns { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("format")]
    public string Format { get; set; }

    [JsonPropertyName("version")]
    public string Version { get; set; }

    [JsonPropertyName("mime")]
    public string Mime { get; set; }

    [JsonPropertyName("class")]
    public string Class { get; set; }

    [JsonPropertyName("basis")]
    public string Basis { get; set; }

    [JsonPropertyName("warning")]
    public string Warning { get; set; }
}
