using System.Text.Json.Serialization;

namespace IFS.Service.WebApi.DataTransferObjects.Out
{
    public record PersonDto
    {
        [JsonPropertyName("@odata.etag")]
        public string? odataetag { get; init; }
        public string? luname { get; init; }
        public string? keyref { get; init; }
        public string? ObjGrants { get; init; }
        public string? PartyType { get; init; }
        public string? Identity { get; init; }
        public int? CommId { get; init; }
        public string? Value { get; init; }
        public string? Description { get; init; }
        public string? ValidFrom { get; init; }
        public string? ValidTo { get; init; }
        public bool? MethodDefault { get; init; }
        public bool? AddressDefault { get; init; }
        public string? Name { get; init; }
        public string? MethodId { get; init; }
        public string? AddressId { get; init; }
        public string? PartyTypeDbVal { get; init; }
        public bool? CfSendInfoKp { get; init; }
    }
}