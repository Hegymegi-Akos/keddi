using MarathonAPI.Models;

namespace MarathonAPI.DTOs
{
    public class NoiFutoDto
    {
        public string Nev { get; set; }
        public int SzuletesiEv { get; set; }
    }

    public class FutoEredmenyDto
    {
        public Futo Futo { get; set; }
        public List<Eredmeny> Eredmenyek { get; set; }
    }

    public class EredmenyModositDto
    {
        public int Futo { get; set; }
        public int Kor { get; set; }
        public int UjIdo { get; set; }
    }
}