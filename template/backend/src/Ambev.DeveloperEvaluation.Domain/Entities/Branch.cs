using System.Text.Json.Serialization;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Branch
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Cnpj { get; set; }
        public Guid CompanyId { get; set; }

        [JsonIgnore]
        public Company Company { get; set; }
    }
}
