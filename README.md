
# 📚 PerpustakaanOnline API

Backend untuk Sistem Aplikasi Perpustakaan Online menggunakan **.NET 8** dan **SQLite**.

---

## 🔗 Repository

[https://github.com/AnriNobel/Skill_test_Backend_AnriNobel](https://github.com/AnriNobel/Skill_test_Backend_AnriNobel)

---

## 🖥️ Clone Repository

```bash
git clone https://github.com/AnriNobel/Skill_test_Backend_AnriNobel.git
cd Skill_test_Backend_AnriNobel
```

---

## ⚡ Build & Run

Masuk ke folder API:

```bash
cd src/PerpustakaanOnline.Api
```

Restore dependencies:

```bash
dotnet restore
```

Run project:

```bash
dotnet run
```

Default akan jalan di:  
```
http://localhost:5000
```

Buka Swagger UI untuk testing endpoint:  
```
http://localhost:5000/swagger
```

---

## 🛠️ Fitur Endpoint

### Auth
| Method | Endpoint               | Deskripsi                            |
|--------|----------------------|-------------------------------------|
| POST   | `/api/Auth/register`  | Register user baru                  |
| POST   | `/api/Auth/login`     | Login dan dapat token JWT           |

### Books
| Method | Endpoint          | Deskripsi                           |
|--------|-----------------|------------------------------------|
| GET    | `/api/Books`      | Ambil daftar semua buku            |
| POST   | `/api/Books`      | Tambah buku baru (Admin)           |

### Borrowings
| Method | Endpoint               | Deskripsi                             |
|--------|-----------------------|--------------------------------------|
| GET    | `/api/Borrowings/me`  | Daftar pinjaman user                  |
| POST   | `/api/Borrowings`     | Pinjam buku                            |
| POST   | `/api/Borrowings/return` | Kembalikan buku                     |

### Admin
| Method | Endpoint                        | Deskripsi                             |
|--------|---------------------------------|--------------------------------------|
| GET    | `/api/Admin/borrowings/late`    | Daftar pinjaman terlambat             |
| GET    | `/api/Admin/borrowings/active`  | Daftar pinjaman aktif                 |

---

## 🔹 Swagger Tips

1. **Authorize**: Masukkan JWT token dari login untuk akses endpoint yang butuh auth.  
   - Klik tombol **Authorize** di kanan atas Swagger UI.  
   - Masukkan token dengan format:  
     ```
     Bearer <token>
     ```
2. **Try it out**: Klik **Try it out** di masing-masing endpoint, isi body JSON jika perlu, lalu tekan **Execute**.  

---

## 🔹 Contoh JSON Body

**Register User**
```json
{
  "email": "user@example.com",
  "password": "User1234"
}
```

**Login**
```json
{
  "email": "user@example.com",
  "password": "User1234"
}
```

**Pinjam Buku**
```json
{
  "bookId": 1
}
```

**Kembalikan Buku**
```json
{
  "bookId": 1
}
```

---

## 🧪 Cara Test API via Curl

**Register user baru**
```bash
curl -X POST "http://localhost:5000/api/Auth/register" -H "Content-Type: application/json" -d '{
  "email": "user@example.com",
  "password": "User1234"
}'
```

**Login untuk dapat token JWT**
```bash
curl -X POST "http://localhost:5000/api/Auth/login" -H "Content-Type: application/json" -d '{
  "email": "user@example.com",
  "password": "User1234"
}'
```

**Pinjam buku (gunakan token dari login)**
```bash
curl -X POST "http://localhost:5000/api/Borrowings" -H "Content-Type: application/json" -H "Authorization: Bearer <token>" -d '{
  "bookId": 1
}'
```

**Ambil daftar buku**
```bash
curl -X GET "http://localhost:5000/api/Books" -H "Authorization: Bearer <token>"
```

**Kembalikan buku**
```bash
curl -X POST "http://localhost:5000/api/Borrowings/return" -H "Content-Type: application/json" -H "Authorization: Bearer <token>" -d '{
  "bookId": 1
}'
```

---

## ⚙️ Admin Default

- Email: `admin@perpus.local`  
- Password: `Admin1234`  

Admin bisa akses endpoint `/api/Admin/*` untuk melihat pinjaman aktif dan terlambat.

---

## ⚙️ Catatan

- Database default menggunakan SQLite (`DefaultConnection` sudah ada di `appsettings.json`)  
- Pastikan port 5000 tidak digunakan oleh proses lain:  
```bash
lsof -i :5000
kill -9 <PID>
```
- Untuk menambahkan fitur baru atau mengubah database:  
```bash
dotnet ef migrations add <NamaMigration>
dotnet ef database update
```
- Semua response berupa JSON.  
- Endpoint `/api/Books` POST hanya bisa dipakai oleh Admin.  
- Field `bookId` di Borrowings adalah integer.

---

## 💡 Tips

- Gunakan Swagger UI untuk eksplorasi endpoint lebih cepat.  
- Token JWT berlaku sesuai yang di-generate saat login.  
- Semua endpoint sudah tervalidasi input (contoh: email harus valid, password minimal 6 karakter).  
