using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class PostImage
    {
        [Key]
        [Column(TypeName = "uuid")]
        public Guid Id { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid PostId { get; set; }

        [Required]
        [Column(TypeName = "varchar(255)")]
        public string ImageUrl { get; set; } = default!;

        [ForeignKey(nameof(PostId))]
        public virtual Post Post { get; set; } = default!;
    }
}
