using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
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

        public async Task<bool> SendReminderAsync(OutstandingReceivable receivable)
        {
            try
            {
                if (string.IsNullOrEmpty(receivable.NoWhatsApp))
                {
                    throw new Exception($"No WhatsApp not found for customer {receivable.KodePelanggan}");
                }

                string message = FormatReminderMessage(receivable);
                return await SendMessageAsync(receivable.NoWhatsApp, message);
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

        private async Task<bool> SendMessageAsync(string phoneNumber, string message)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Implementasi berbeda tergantung provider WhatsApp
                    // Opsi 1: Twilio
                    // Opsi 2: WhatsApp Business API
                    // Opsi 3: Selenium (WhatsApp Web)

                    var content = new StringContent(
                        $"phone={CleanPhoneNumber(phoneNumber)}&message={Uri.EscapeDataString(message)}&apikey={_apiKey}",
                        Encoding.UTF8,
                        "application/x-www-form-urlencoded"
                    );

                    var response = await client.PostAsync(_apiUrl, content);
                    return response.IsSuccessStatusCode;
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
