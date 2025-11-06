using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class User
    {
        [Key]
        [Column(TypeName = "uuid")]
        public Guid Id { get; set; }

        [Required]
        [Column(TypeName = "varchar(30)")]
        public string Username { get; set; } = default!;
        
        [Required]
        [Column(TypeName = "varchar(80)")]
        public string Password { get; set; } = default!;

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string FirstName { get; set; } = default!;

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string LastName { get; set; } = default!;

        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Avatar { get; set; } = default!;

        [Required]
        [Column(TypeName = "varchar(100)")]
        public string Email { get; set; } = default!;

        [Column(TypeName = "text")]
        public string? Bio { get; set; } = default!;

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string Role { get; set; } = default!;

        public bool Verified { get; set; }
        public bool Ban { get; set; }
        public bool Deleted { get; set; }

        [Column(TypeName = "timestamptz")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "timestamptz")]
        public DateTime LastLogin { get; set; }

        public virtual ICollection<Follow> Followers { get; set; } = default!;
        public virtual ICollection<Follow> Followings { get; set; } = default!;
        public virtual ICollection<Post> Posts { get; set; } = default!;
        public virtual ICollection<Like> Likes { get; set; } = default!;
        public virtual ICollection<Comment> Comments { get; set; } = default!;
    }
}
