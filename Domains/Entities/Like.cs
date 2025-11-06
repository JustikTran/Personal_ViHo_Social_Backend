using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class Like
    {
        [Key]
        [Column(TypeName = "uuid")]
        public Guid Id { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid UserId { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid PostId { get; set; }

        [Column(TypeName = "timestamptz")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = default!;

        [ForeignKey(nameof(PostId))]
        public virtual Post Post { get; set; } = default!;
    }
}
