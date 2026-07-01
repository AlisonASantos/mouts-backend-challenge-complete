using System.Text.Json.Serialization;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Company
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Cnpj { get; set; }
        public required string SocialReason { get; set; }

        [JsonIgnore]
        public List<Branch> Branches { get; set; } = new List<Branch>();
    }
}
