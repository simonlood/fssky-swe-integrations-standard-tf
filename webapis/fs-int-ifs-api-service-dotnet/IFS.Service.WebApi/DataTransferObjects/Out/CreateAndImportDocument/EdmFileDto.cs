namespace IFS.Service.WebApi.DataTransferObjects.Out.CreateAndImportDocument
{
    public record EdmFileDto
    {
        public string odataetag { get; init; }
        public string DocClass { get; init; }
        public string DocNo { get; init; }
        public string DocSheet { get; init; }
        public string DocRev { get; init; }
        public string DocType { get; init; }
        public int? FileNo { get; init; }
        public string FileType { get; init; }
        public string UserFileName { get; init; }
        public string LocationName { get; init; }
        public string Path { get; init; }
        public string Objstate { get; init; }
    }
}