## Gambaran Umum: Apa yang Sebenarnya Kita Pelajari Hari Ini?
Inti dari pertemuan ke-13 ini adalah mempersiapkan aplikasi WinForms kita agar siap "terjun ke dunia nyata" atau dibagikan ke pengguna lain. Selama ini mungkin kita hanya menjalankan aplikasi di komputer sendiri saat *coding*. Nah, kalau aplikasi mau dibagikan, ada dua masalah besar yang harus dibereskan: **keamanan data** (jangan sampai satu pengguna bisa mengacak-acak data pengguna lain) dan **pengemasan aplikasi** (*packaging* agar bisa jalan di komputer orang lain tanpa perlu instal Visual Studio).

---

## 1. Arsitektur Keamanan Data: Kenapa Tidak Langsung Konek ke Database?
Hal pertama yang saya tangkap adalah soal cara aplikasi WinForms kita mengobrol dengan database PostgreSQL di Supabase. Ketika aplikasi sudah dibagikan ke banyak orang, kita **tidak boleh** menanamkan *password* database PostgreSQL atau *admin key* (`service_role`) di dalam kode aplikasi. Kalau sampai bocor, habis sudah semua data kita.

Solusinya, aplikasi WinForms kita hanya boleh berkomunikasi lewat **Supabase Auth** dan **Data API**. 
* Yang boleh ditaruh di kode aplikasi (`SupabaseApi.vb`) cuma **Project URL** dan **Publishable Key** (kunci publik yang memang aman untuk dilihat).
* Saat pengguna login lewat aplikasi, Supabase Auth akan memberikan **token sesi**. Token inilah yang terus dibawa-bawa oleh WinForms setiap kali mau baca atau ubah data sebagai bukti identitas.

---

## 2. Mengunci Data dengan RLS (Row Level Security)
Karena semua pengguna memakai jalur akses yang sama, bagaimana cara memastikan Pengguna A tidak bisa mengintip atau mengubah tugas milik Pengguna B? Jawabannya ada di fitur **RLS (Row Level Security)** pada PostgreSQL.

Dari praktik di Supabase, alur pengamanannya seperti ini:
1. **Simulasi Dua Pengguna:** Kita bikin dua akun uji coba (Akun A dan Akun B) di menu *Authentication*, lalu masing-masing diberi baris data di tabel `tugas_p13` yang terhubung lewat kolom `pemilik_id` (diisi dengan User UID mereka).
2. **Cabut Semua Hak Akses Awal:** Secara *default*, kita aktifkan RLS dan cabut semua akses dari peran `public`, `anon` (pengguna yang belum login), dan `authenticated`. Jadi, siapapun yang belum login otomatis ditolak mentah-mentah.
3. **Beri Hak Minimum (*Principle of Least Privilege*):** Untuk pengguna yang sudah login (`authenticated`), kita hanya beri izin `SELECT` (baca) dan `UPDATE` khusus pada kolom `judul` saja. Mereka tidak dikasih izin hapus atau ubah kolom lain.
4. **Buat Aturan Main (*Policies*):** Kita memasang dua "satpam" menggunakan fungsi `auth.uid()` (yang otomatis mendeteksi siapa yang sedang login):
   * **Kebijakan SELECT ("Baca tugas sendiri"):** Menggunakan klausa `USING`, sistem mengecek apakah `pemilik_id` di baris data sama dengan ID orang yang login. Kalau beda, datanya disembunyikan.
   * **Kebijakan UPDATE ("Ubah tugas sendiri"):** Menggunakan `USING` (mengecek data sebelum diubah) dan `WITH CHECK` (memastikan hasil setelah diubah tetap milik dia). Jadi, meskipun Akun A mencoba memaksa mengubah data Akun B lewat API, sistem akan menolaknya dan data Akun B tetap aman.

---

## 3. Menyambungkan dan Menguji di WinForms
Setelah urusan di dapur (Supabase) beres, kita beralih ke Visual Studio:
* Kita masukkan `Project URL` dan `publishable key` ke dalam file `SupabaseApi.vb`.
* Saat dijalankan (`F5`), kita melakukan pengujian skenario: mencoba akses tanpa login (harus gagal), login sebagai Akun A lalu ubah tugas sendiri (harus berhasil), dan mencoba menargetkan tugas Akun B (harus gagal/tidak berubah).

---

## 4. Packaging: Membungkus Aplikasi Agar Siap Rilis
Bagian terakhir adalah mengubah proyek kodingan kita menjadi aplikasi *desktop* utuh yang profesional dan siap kirim.

### A. Merapikan Identitas Aplikasi
Sebelum dibungkus, aplikasi harus punya identitas yang jelas. Kita mengatur metadata di file proyek (`Daftar Tugas.vbproj`) dan properti Form:
* **Judul Jendela:** Diatur lewat properti `Text` pada Form.
* **Nama File `.exe`:** Diatur lewat `AssemblyName`.
* **Ikon Aplikasi:** Memasang file `.ico` melalui `ApplicationIcon`.
* **Versi Aplikasi:** Menetapkan `Version` (`1.0.0`) dan `FileVersion` (`1.0.0.0`) supaya mudah dilacak jika nanti ada pembaruan.

### B. Proses *Publish* (Menerbitkan Aplikasi)
Di Visual Studio, kita memakai fitur **Publish → Folder** dengan konfigurasi khusus agar aplikasi bisa jalan di komputer lain yang tidak punya .NET terinstal:
* **Configuration:** Pilih `Release` (bukan *Debug*, supaya performa optimal).
* **Deployment Mode:** Pilih `Self-contained`. Ini penting karena semua komponen pendukung .NET akan ikut dibungkus ke dalam folder, jadi komputer tujuan tidak perlu repot instal *runtime* tambahan.
* **Target Runtime:** Pilih `win-x64` (untuk sistem operasi Windows 64-bit).

### C. Distribusi & Pengecekan Akhir
Hasil dari proses *publish* adalah sebuah folder berisi `DaftarTugas.exe` beserta puluhan file pendampingnya. 
* **Jangan pisahkan mereka:** Seluruh isi folder tersebut harus di-ZIP menjadi satu. Kalau cuma file `.exe`-nya saja yang dikirim, aplikasinya tidak akan bisa jalan.
* **Audit Keamanan Sebelum Kirim:** Pastikan di dalam paket ZIP tidak ada file yang menyimpan kredensial rahasia (password PostgreSQL, kunci `sb_secret_...` / `service_role`, atau catatan password akun uji).
* **Uji Coba di Komputer Lain:** Terakhir, ekstrak file ZIP tersebut di komputer Windows x64 lain, cek apakah ikon, judul jendela, dan detail versinya sudah sesuai, lalu tes login dan ubah data untuk memastikan semuanya berjalan mulus seperti di komputer kita.

---

## Kesimpulan
Dari pertemuan ini saya sadar bahwa membuat aplikasi yang "jalan" saja belum cukup. Mengamankan akses data di sisi *server* (menggunakan RLS) jauh lebih penting daripada sekadar menyembunyikan tombol di tampilan aplikasi, dan memahami cara *packaging* (`Self-contained`) adalah kunci agar karya kita benar-benar bisa dipakai oleh orang lain tanpa kendala teknis.