using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class Post
    {
        [Key]
        [Column(TypeName = "uuid")]
        public Guid Id { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid AuthorId { get; set; }

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string Visibility { get; set; } = default!;

        [Column(TypeName = "text")]
        public string Content { get; set; } = default!;

        [Column(TypeName = "timestamptz")]
        public DateTime CreatedAt { get; set; }


        [ForeignKey(nameof(AuthorId))]
        public virtual User Author { get; set; } = default!;

        public virtual ICollection<PostImage> PostImages { get; set; } = default!;
        public virtual ICollection<Like> Likes { get; set; } = default!;
        public virtual ICollection<Comment> Comments { get; set; } = default!;
    }
}
