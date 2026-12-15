namespace Biblioteca
{
    public class Utenti
    {
        public int IdUtente { get; set; }
        public string CodiceTessera { get; set; } = "";
        public string Nome { get; set; } = "";
        public string Cognome { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefono { get; set; } = "";
        public DateTime DataIscrizione { get; set; }
        public bool Attivo { get; set; }
    }
}
