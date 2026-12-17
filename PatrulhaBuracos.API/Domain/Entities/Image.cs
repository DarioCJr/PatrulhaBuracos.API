using System.ComponentModel.DataAnnotations;

namespace PatrulhaBuracos.API.Domain.Entities
{
    public class Image
    {
        [Key]
        public Guid Id { get; set; }
        public string StorageKey { get; set; } = null!;
        public string ContentType { get; set; } = null!;

    }
}
