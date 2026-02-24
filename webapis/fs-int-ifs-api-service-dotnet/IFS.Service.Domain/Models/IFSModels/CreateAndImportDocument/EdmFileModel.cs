using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument
{
    public class EdmFileModel
    {
        [JsonPropertyName("@odata.etag")]
        public string odataetag { get; set; } = string.Empty;
        public string luname { get; set; } = string.Empty;
        public string keyref { get; set; } = string.Empty;
        public string Objgrants { get; set; } = string.Empty;
        public string DocClass { get; set; } = string.Empty;
        public string DocNo { get; set; } = string.Empty;
        public string DocSheet { get; set; } = string.Empty;
        public string DocRev { get; set; } = string.Empty;
        public string DocType { get; set; } = string.Empty;
        public int? FileNo { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string LocalPath { get; set; } = string.Empty;
        public string CheckedInSign { get; set; } = string.Empty;
        public DateTime? CheckedInDate { get; set; }
        public string CheckedOutSign { get; set; } = string.Empty;
        public DateTime? CheckedOutDate { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string LocalFilename { get; set; } = string.Empty;
        public string UserFileName { get; set; } = string.Empty;
        public string FileExtention { get; set; } = string.Empty;
        public string FileData { get; set; } = string.Empty;
        public string Objstate { get; set; } = string.Empty;
    }
}