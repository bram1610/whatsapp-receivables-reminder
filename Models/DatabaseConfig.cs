using System;

namespace WhatsAppReminder.Models
{
    public class DatabaseConfig
    {
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string TableViewName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool UseWindowsAuthentication { get; set; }
        public int ConnectionTimeout { get; set; }
    }

    public class OutstandingReceivable
    {
        public string KodePelanggan { get; set; }
        public string NamaPelanggan { get; set; }
        public string NoFaktur { get; set; }
        public string TglFaktur { get; set; }
        public string JatuhTempo { get; set; }
        public decimal SisaPiutang { get; set; }
        public string NoWhatsApp { get; set; }
    }

    public class CustomerWhatsAppMapping
    {
        public string KodePelanggan { get; set; }
        public string NamaPelanggan { get; set; }
        public string NoWhatsApp { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
