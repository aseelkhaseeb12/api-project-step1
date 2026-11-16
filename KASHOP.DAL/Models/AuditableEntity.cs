namespace KASHOP.DAL.Models
{
    public class AuditableEntity
    {
        public DateTime CreatedAt { get; set; }
        public string CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? UpdateById { get; set; }
        public ApplicationUser? UpdateBy { get; set; }
    }
}
