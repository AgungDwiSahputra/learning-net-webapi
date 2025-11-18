# Store App

Aplikasi manajemen data toko yang terintegrasi dengan lokasi geografis. Aplikasi ini terdiri dari backend API menggunakan ASP.NET Core dan frontend web sederhana untuk melakukan operasi CRUD (Create, Read, Update, Delete) pada data toko.

## Fitur Utama

- **Manajemen Data Toko**: Tambah, edit, hapus, dan lihat daftar toko.
- **Lokasi Geografis**: Setiap toko memiliki koordinat latitude dan longitude yang ditampilkan pada peta interaktif.
- **Filter Data**: Cari toko berdasarkan nama atau alamat.
- **API RESTful**: Backend menyediakan API untuk integrasi dengan aplikasi lain.
- **Dokumentasi API**: Swagger UI untuk eksplorasi endpoint API. (On Development)

## Teknologi yang Digunakan

- **Backend**:
  - ASP.NET Core 10.0
  - Entity Framework Core dengan SQLite
  - Swashbuckle untuk Swagger

- **Frontend**:
  - HTML5, CSS3, JavaScript (ES6 Modules)
  - Leaflet untuk peta interaktif
  - Fetch API untuk komunikasi dengan backend

- **Database**:
  - SQLite (file-based database) [Belum menggunakan DB Server]

## Prasyarat

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) atau versi terbaru
- Browser web modern (Chrome, Firefox, Safari, Edge) dengan dukungan JavaScript

## Instalasi dan Setup

### 1. Clone Repository

```bash
git clone <repository-url>
cd store_app
```

### 2. Setup Backend (StoreApi)

```bash
cd StoreApi
dotnet restore
dotnet build
```

### 3. Jalankan Backend

```bash
dotnet run
```

Backend akan berjalan di `http://localhost:5000`. Pada mode development, Swagger UI dapat diakses di `http://localhost:5000/swagger`.

### 4. Jalankan Frontend

Buka file `frontend/index.html` di browser web Anda. Frontend akan terhubung ke backend API secara otomatis.

**Catatan**: Pastikan backend sudah berjalan sebelum membuka frontend, karena frontend bergantung pada API untuk mengambil dan mengirim data.

## Struktur Proyek

```
store_app/
├── store_app.sln                 # Solution file untuk .NET
├── StoreApi/                     # Backend API
│   ├── Controllers/
│   │   └── StoresController.cs   # Controller untuk operasi CRUD stores
│   ├── Data/
│   │   └── AppDbContext.cs       # Konfigurasi database context
│   ├── Models/
│   │   └── Store.cs              # Model data untuk Store
│   ├── Migrations/               # Migrasi database Entity Framework
│   ├── Program.cs                # Entry point aplikasi
│   └── StoreApi.csproj           # File proyek .NET
├── frontend/                     # Frontend web
│   ├── index.html                # Halaman utama
│   ├── style.css                 # Styling CSS
│   └── app.js                    # Logika JavaScript
└── README.md                     # Dokumentasi ini
```

## Model Data

### Store

| Field       | Tipe Data | Deskripsi                          |
|-------------|-----------|------------------------------------|
| Id          | int      | Primary key                        |
| NamaToko   | string   | Nama toko (wajib)                 |
| AlamatToko | string   | Alamat toko (wajib)               |
| Keterangan | string?  | Deskripsi tambahan (opsional)     |
| Latitude   | double   | Koordinat latitude                |
| Longitude  | double   | Koordinat longitude               |
| CreateDate | DateTime | Tanggal pembuatan record          |

## API Endpoints

| Method | Endpoint          | Deskripsi                    |
|--------|-------------------|------------------------------|
| GET    | /api/stores       | Ambil semua data toko       |
| GET    | /api/stores/{id}  | Ambil toko berdasarkan ID   |
| POST   | /api/stores       | Tambah toko baru            |
| PUT    | /api/stores/{id}  | Update toko                 |
| DELETE | /api/stores/{id}  | Hapus toko                  |

## Penggunaan

1. **Menambah Toko**: Isi form "Tambah Toko" dengan data yang diperlukan, termasuk koordinat latitude dan longitude.
2. **Melihat Toko**: Data toko ditampilkan dalam tabel dan pada peta.
3. **Mengedit Toko**: Klik tombol "Edit" pada baris tabel untuk mengubah data.
4. **Menghapus Toko**: Klik tombol "Delete" dan konfirmasi penghapusan.
5. **Filter**: Gunakan input filter untuk mencari toko berdasarkan nama atau alamat.

## Konfigurasi Database

Aplikasi menggunakan SQLite dengan file database `StoreDb.db` yang dibuat otomatis saat pertama kali dijalankan. Jika perlu mengubah koneksi database, edit `Program.cs` atau gunakan environment variables.

## Troubleshooting

- **Backend tidak bisa dijalankan**: Pastikan .NET SDK sudah terinstall dengan benar. Jalankan `dotnet --version` untuk memverifikasi.
- **Frontend tidak terhubung ke API**: Pastikan backend berjalan di port 5000. Jika port berbeda, ubah `API_URL` di `frontend/app.js`.
- **Error CORS**: Backend sudah dikonfigurasi untuk mengizinkan semua origin, tetapi di production sebaiknya batasi sesuai kebutuhan.

## Kontribusi

1. Fork repository ini.
2. Buat branch fitur baru (`git checkout -b feature/AmazingFeature`).
3. Commit perubahan (`git commit -m 'Add some AmazingFeature'`).
4. Push ke branch (`git push origin feature/AmazingFeature`).
5. Buat Pull Request.

## Lisensi

Proyek ini menggunakan lisensi MIT. Lihat file `LICENSE` untuk detail lebih lanjut.