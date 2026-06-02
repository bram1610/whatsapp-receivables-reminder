# WhatsApp Receivables Reminder Mini EXE

Aplikasi untuk mengirimkan reminder piutang outstanding melalui WhatsApp.

## 📋 Fitur Utama

- **Koneksi SQL Server 2008 R2**: Ambil data piutang dari database
- **Pemilihan Dinamis**: Pilih Server, Database, dan Table/View
- **Customer WhatsApp Mapping**: Kelola mapping nomor WhatsApp customer
- **Pengiriman Reminder**: Kirim reminder piutang otomatis via WhatsApp
- **Query Intelligent**: Filter piutang yang belum dibayar

## 🏗️ Struktur Project

```
whatsapp-receivables-reminder/
├── Models/
│   └── DatabaseConfig.cs          # Model database & receivables
├── Services/
│   ├── DatabaseService.cs         # Koneksi SQL Server & query
│   └── WhatsAppService.cs         # Integrasi WhatsApp API
├── UI/
│   ├── MainForm.cs                # Logic form utama
│   └── MainForm.Designer.cs       # UI design
├── SQL/
│   └── CreateMappingTable.sql     # Script membuat table mapping
├── App.config                      # Konfigurasi aplikasi
├── Program.cs                      # Entry point
└── WhatsAppReminder.csproj        # Project file
```

## 🎯 Fitur Per Tab

### Tab 1: Database Configuration
- Input Server, Database, Table/View
- Pilihan Windows Authentication atau SQL Server Authentication
- Test Connection
- Load Outstanding Receivables

### Tab 2: Customer WhatsApp Mapping
- Input Kode Pelanggan + No. WhatsApp
- View semua mappings yang tersimpan
- Reload data mappings
- Auto mapping saat kirim reminder

### Tab 3: Send Reminders
- Input WhatsApp API Key
- Send reminders ke semua customers dengan piutang outstanding
- Status tracking pengiriman

## 🔧 Setup & Installasi

### Prerequisites
- .NET Framework 4.5+
- SQL Server 2008 R2 atau lebih baru
- Visual Studio 2015+
- WhatsApp API Key (Twilio, WhatsApp Business API, atau Selenium)

### Langkah 1: Database Setup
1. Jalankan SQL script di `SQL/CreateMappingTable.sql`
2. Script akan membuat table `CustomerWhatsAppMapping`
3. Pastikan table berisi kolom: KodePelanggan, NamaPelanggan, NoWhatsApp, LastUpdated

### Langkah 2: Compile Project
1. Buka `WhatsAppReminder.csproj` di Visual Studio
2. Restore NuGet packages
3. Build solution (Release mode untuk production)
4. Output EXE ada di `bin/Release/WhatsAppReminder.exe`

### Langkah 3: Konfigurasi Aplikasi
1. Edit `App.config` dengan setting default Anda
2. Masukkan informasi WhatsApp API provider

## 📝 Contoh Query Piutang

Query yang digunakan untuk mengambil outstanding receivables:

```sql
SELECT * FROM 
(
    SELECT kode_cust AS KodePelanggan,
           nama_cust AS NamaPelanggan,
           No_Ref AS NoFaktur,
           CONVERT(VARCHAR(10), Tgl_Ref, 103) AS TglFaktur,
           CONVERT(VARCHAR(10), tgl_jt, 103) AS JatuhTempo,
           SUM(Debet_MU) - SUM(kredit_mu) AS SisaPiutang
    FROM vw_trans_piut
    GROUP BY Kode_Cust, Nama_Cust, No_Ref, Tgl_Ref, tgl_jt
) xx
WHERE SisaPiutang > 0
ORDER BY KodePelanggan, JatuhTempo
```

## 💬 Format Pesan WhatsApp

Pesan reminder dikirim dengan format:

```
Assalamu'alaikum [Nama Pelanggan],

Reminder Piutang Outstanding:

Kode Pelanggan: [KODE]
No. Faktur: [NO_FAKTUR]
Tanggal Faktur: [TGL_FAKTUR]
Jatuh Tempo: [JATUHTEMPO]
Sisa Piutang: Rp [SISA_PIUTANG]

Dimohon untuk segera melakukan pembayaran.
Terima kasih atas perhatian Anda.

Untuk pertanyaan, silahkan hubungi tim accounting kami.
```

## 🔐 WhatsApp API Configuration

### Option 1: Twilio
- Daftar di https://www.twilio.com
- Dapatkan Account SID dan Auth Token
- Setup WhatsApp sandbox

### Option 2: WhatsApp Business API
- Daftar di Facebook Business Manager
- Konfigurasi WhatsApp Business Account
- Dapatkan API credentials

### Option 3: Selenium (WhatsApp Web)
- Menggunakan automation WhatsApp Web
- Lebih sederhana tapi lebih lambat

## 🚀 Menjalankan Aplikasi

1. Double-click `WhatsAppReminder.exe`
2. Masukkan konfigurasi database
3. Test connection
4. Load outstanding receivables
5. Pastikan customer WhatsApp mappings tersedia
6. Masukkan WhatsApp API Key
7. Klik "Send All Reminders"

## 📊 Database Struktur

### Table: CustomerWhatsAppMapping
```sql
Id (INT, PK, Identity)
KodePelanggan (VARCHAR(50), Unique)
NamaPelanggan (VARCHAR(255))
NoWhatsApp (VARCHAR(20))
LastUpdated (DATETIME)
CreatedDate (DATETIME)
```

### View/Table Source: vw_trans_piut
- Kode_Cust
- Nama_Cust
- No_Ref
- Tgl_Ref
- tgl_jt
- Debet_MU
- Kredit_MU

## ⚠️ Error Handling

Aplikasi dilengkapi dengan:
- Connection validation
- Phone number validation & formatting
- Error logging
- User-friendly error messages

## 📄 Lisensi

MIT License - Bebas digunakan untuk keperluan pribadi atau komersial

## 👤 Author

bram1610

## 💡 Tips & Tricks

1. **Phone Number Format**: Aplikasi otomatis convert nomor ke format internasional (62xxx)
2. **Batch Sending**: Gunakan loop untuk mengirim ke multiple customers
3. **Rate Limiting**: Berikan delay antar pengiriman untuk avoid API rate limit
4. **Logging**: Catat setiap pengiriman untuk audit trail

## 🐛 Troubleshooting

**Q: Connection failed**
A: Periksa server name, database name, dan credentials

**Q: No receivables found**
A: Pastikan query match dengan struktur table Anda

**Q: WhatsApp not sending**
A: Validasi API Key dan format nomor telepon

## 📞 Support

Untuk pertanyaan atau issue, silakan buat GitHub Issue di repository ini.
