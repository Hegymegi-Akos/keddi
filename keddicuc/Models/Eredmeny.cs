using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarathonAPI.Models
{
    [Table("maraton.eredmenyek")]
    public class Eredmeny
    {
        [Column("futo")]
        public int Futo { get; set; }

        [Column("kor")]
        public int Kor { get; set; }

        [Column("ido")]
        public int Ido { get; set; }

        [Column("PK")]
        public int PK { get; set; } // Elsődleges kulcs jelző

        [Column("FK")]
        public int FK { get; set; } // Idegen kulcs jelző

        [ForeignKey("Futo")]
        public virtual Futo FutoNavigation { get; set; }
    }
}
