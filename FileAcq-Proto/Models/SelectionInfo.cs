using System;
using System.Text.Json.Serialization;

namespace FileAcq_Proto.Models
{
    public class SelectionInfo
    {
        [JsonPropertyName("selectiondate")]
        public DateTimeOffset SelectionDate { get; set; }

        [JsonPropertyName("selectorname")]
        public string SelectorName { get; set; }

        [JsonPropertyName("selectionnote")]
        public string SelectionNote { get; set; }

        [JsonPropertyName("selectionrootpath")]
        public string SelectionRootPath { get; set; }

        [JsonPropertyName("hostname")]
        public string Hostname { get; set; }

        [JsonPropertyName("selectedfilecount")]
        public int SelectedFileCount { get; set; }
    }
}
