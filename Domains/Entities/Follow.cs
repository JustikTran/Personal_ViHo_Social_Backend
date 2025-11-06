using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ViHoBackend.Domains.Entities
{
    public class Follow
    {
        [Key]
        [Column(TypeName = "uuid")] 
        public Guid Id { get; set; }

        [Required]
        [Column(TypeName = "uuid")]
        public Guid FollowerId { get; set; } // nguoi theo doi

        [Required]
        [Column(TypeName = "uuid")]
        public Guid FollowingId { get; set; } // nguoi duoc theo doi

        [Column(TypeName = "timestamptz")]
        public DateTime CreatedAt { get; set; }


        [ForeignKey(nameof(FollowerId))]
        public virtual User Follower { get; set; } = default!;

        [ForeignKey(nameof(FollowingId))]
        public virtual User Following { get; set; } = default!;
    }
}
