using System.ComponentModel.DataAnnotations;

namespace Internal_IT_Helpdesk_Lite.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Priority { get; set; }

        // يتم تعبئتها من النظام
        public string? Status { get; set; }

        public string? TechnicianNotes { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}