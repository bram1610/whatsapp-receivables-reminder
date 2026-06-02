using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using WhatsAppReminder.Models;

namespace WhatsAppReminder.Services
{
    public class WhatsAppService
    {
        private string _apiKey;
        private string _apiUrl;

        public WhatsAppService(string apiKey, string apiUrl = "https://api.whatsapp.com/send")
        {
            _apiKey = apiKey;
            _apiUrl = apiUrl;
        }

        public bool SendReminder(OutstandingReceivable receivable)
        {
            try
            {
                if (string.IsNullOrEmpty(receivable.NoWhatsApp))
                {
                    throw new Exception($"No WhatsApp not found for customer {receivable.KodePelanggan}");
                }

                string message = FormatReminderMessage(receivable);
                return SendMessage(receivable.NoWhatsApp, message);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending WhatsApp reminder: {ex.Message}");
            }
        }

        private string FormatReminderMessage(OutstandingReceivable receivable)
        {
            return $@"Assalamu'alaikum {receivable.NamaPelanggan},

Reminder Piutang Outstanding:

Kode Pelanggan: {receivable.KodePelanggan}
No. Faktur: {receivable.NoFaktur}
Tanggal Faktur: {receivable.TglFaktur}
Jatuh Tempo: {receivable.JatuhTempo}
Sisa Piutang: Rp {receivable.SisaPiutang:N0}

Dimohon untuk segera melakukan pembayaran.
Terima kasih atas perhatian Anda.

Untuk pertanyaan, silahkan hubungi tim accounting kami.";
        }

        private bool SendMessage(string phoneNumber, string message)
        {
            try
            {
                // Implementasi menggunakan WebClient (kompatibel dengan .NET 4.5)
                using (WebClient client = new WebClient())
                {
                    string cleanedPhone = CleanPhoneNumber(phoneNumber);
                    string postData = $"phone={cleanedPhone}&message={Uri.EscapeDataString(message)}&apikey={_apiKey}";
                    
                    client.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                    string result = client.UploadString(_apiUrl, postData);
                    
                    return !string.IsNullOrEmpty(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending WhatsApp message: {ex.Message}");
            }
        }

        private string CleanPhoneNumber(string phoneNumber)
        {
            // Hapus karakter non-digit
            string cleaned = System.Text.RegularExpressions.Regex.Replace(phoneNumber, @"\D", "");

            // Tambahkan kode negara Indonesia jika belum ada
            if (!cleaned.StartsWith("62"))
            {
                if (cleaned.StartsWith("0"))
                {
                    cleaned = "62" + cleaned.Substring(1);
                }
                else if (!cleaned.StartsWith("62"))
                {
                    cleaned = "62" + cleaned;
                }
            }

            return cleaned;
        }
    }
}
