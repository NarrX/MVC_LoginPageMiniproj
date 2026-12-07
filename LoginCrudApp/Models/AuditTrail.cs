using System.ComponentModel.DataAnnotations;

namespace LoginCrudApp.Models

{
    public class AuditTrail
    {
        public int Id {get; set;}

        [Required]
        public string AffectedTable {get;set;} = string.Empty;
        public int AffectedTableId {get;set;} =0;
        [Required]
        public int performedById {get;set;} = 0;
        public string performedByName {get; set;} = "System";

        [Required]
        public string Action {get;set;} = string.Empty;

        public string? Changes {get;set;}

        public DateTime Timestamp {get;set;} = DateTime.Now;

    }
}