using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutureAcademyDashboard.Models
{
    public class AttendanceSession
    {
        [Key]
        public int Id { get; set; }

        public string QRCode { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public DateTime ExpiresAt { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int CreatedByUserId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class AttendanceRecord
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int SessionId { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public bool IsPresent { get; set; } = true;

        public double StudentLatitude { get; set; }
        public double StudentLongitude { get; set; }
        public double DistanceInMeters { get; set; }

        public DateTime MarkedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("SessionId")]
        public AttendanceSession Session { get; set; }
    }
}
