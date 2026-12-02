using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SocialHX.Models;

public class FollowUpWeek4
{
    public int FollowUpWeek4ID { get; set; }
    [Required]
    public int PrescriptionID { get; set; }
    [ForeignKey(nameof(PrescriptionID))]
    public Prescription? Prescription { get; set; }
    [Display(Name = "Met with prescriber?")]
    public Boolean DidMeet { get; set; }
    [Display(Name = "Date")]
    public DateTime DateTime { get; set; }
    [Display(Name = "Attended events?")]
    public Boolean DidAttend { get; set; }

    [Display(Name = "Events attended")]
    public int EventsAttended { get; set; }
    [Required]
    public required string Feelings { get; set; }
    [Required]
    public required string Barriers { get; set; }
    [Display(Name = "Refill?")]
    public Boolean Refill { get; set; }

}