using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class Comment
    {
        [Key]
        [Column(TypeName = "uuid")]
        public Guid Id { get; set; }

        [Column(TypeName = "uuid")]
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid PostId { get; set; }

        [Column(TypeName = "uuid")]
        public Guid ParentId { get; set; }

        [Required]
        [Column(TypeName = "text")]
        public string Content { get; set; } = default!;

        [Column(TypeName = "timestamptz")]
        public DateTime CreatedAt { get; set; }

        public bool Deleted { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = default!;

        [ForeignKey(nameof(PostId))]
        public virtual Post Post { get; set; } = default!;

        [ForeignKey(nameof(ParentId))]
        public virtual Comment ParentComment { get; set; } = default!;
        public virtual ICollection<Comment> ChildrenComment { get; set; } = default!;
    }
}
