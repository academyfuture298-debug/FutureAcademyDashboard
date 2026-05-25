using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutureAcademyDashboard.Models
{
    public class FeePayment
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int CourseId { get; set; }

        public decimal Amount { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? TransactionId { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime PaidDate { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }
    }
}
