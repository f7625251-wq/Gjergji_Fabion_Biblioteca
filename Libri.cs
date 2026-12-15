namespace Biblioteca
{
    public class Libri
    {
        public int IdLibro { get; set; }
        public string ISBN { get; set; } = "";
        public string Titolo { get; set; } = "";
        public string Autore { get; set; } = "";
        public string Editore { get; set; } = "";
        public int AnnoPubblicazione { get; set; }
        public string Genere { get; set; } = "";
        public bool Attivo { get; set; }
        public int CopieTotali { get; set; }
    }
}