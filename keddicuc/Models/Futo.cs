using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarathonAPI.Models
{
    [Table("maraton.futok")]
    public class Futo
    {
        [Key]
        [Column("fid")]
        public int Fid { get; set; }

        [Column("fnev")]
        [Required]
        [MaxLength(100)]
        public string Fnev { get; set; }

        [Column("szulev")]
        public int Szulev { get; set; }

        [Column("szulho")]
        public int Szulho { get; set; }

        [Column("csapat")]
        [MaxLength(100)]
        public string Csapat { get; set; }

        [Column("ffi")]
        public int Ffi { get; set; } // 1 = férfi, 0 = nő

        public virtual ICollection<Eredmeny> Eredmenyek { get; set; }
    }
}