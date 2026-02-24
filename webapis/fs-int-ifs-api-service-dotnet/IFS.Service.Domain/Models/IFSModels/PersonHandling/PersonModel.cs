using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonHandling
{

    public class PersonModel
    {
        [JsonPropertyName("@odata.etag")]
        public string? odataetag { get; set; }
        public string? lumame { get; set; }
        public string? keyref { get; set; }
        public string? ObjGrants { get; set; }
        public string? PartyType { get; set; }
        public string? Identity { get; set; }
        public int? CommId { get; set; }
        public string? Value { get; set; }
        public string? Description { get; set; }
        public string? ValidFrom { get; set; }
        public string? ValidTo { get; set; }
        public bool? MethodDefault { get; set; }
        public bool? AddressDefault { get; set; }
        public string? Name { get; set; }
        public string? MethodId { get; set; }
        public string? AddressId { get; set; }
        public string? PartyTypeDbVal { get; set; }
        public bool? CfSendInfoKp { get; set; }
    }

}