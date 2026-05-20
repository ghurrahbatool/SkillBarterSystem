using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillBarter.Models
{
    public class Session
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int TeacherId { get; set; }
        public User? Teacher { get; set; }

        public int LearnerId { get; set; }
        public User? Learner { get; set; }

        public int SkillId { get; set; }
        public Skill? Skill { get; set; }

        public string Status { get; set; } = "Pending";

        public string Note { get; set; }

        public DateTime? ProposedTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override string ToString()
            => $"{Skill?.Name} with {Teacher?.Name} — {Status}";
    }
}
