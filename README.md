<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<title>PerpustakaanOnline API - README</title>
<style>
    body { font-family: Arial, sans-serif; line-height: 1.6; max-width: 900px; margin: auto; padding: 20px; background: #f7f7f7; }
    code { background: #eee; padding: 2px 6px; border-radius: 4px; }
    pre { background: #eee; padding: 10px; border-radius: 6px; overflow-x: auto; position: relative; }
    button.copy-btn { position: absolute; top: 5px; right: 5px; padding: 2px 8px; cursor: pointer; }
    h1, h2, h3 { color: #333; }
    a { color: #1a0dab; text-decoration: none; }
</style>
</head>
<body>
<h1>PerpustakaanOnline API</h1>

<h2>Deskripsi</h2>
<p>Backend untuk Sistem Aplikasi Perpustakaan Online menggunakan <strong>.NET 8</strong> dan SQLite.</p>

<h2>Clone Repository</h2>
<pre><code id="cmd-clone">git clone https://github.com/AnriNobel/Skill_test_Backend_AnriNobel.git
cd Skill_test_Backend_AnriNobel</code>
<button class="copy-btn" onclick="copyCmd('cmd-clone')">Copy</button></pre>

<h2>Menjalankan Proyek</h2>
<pre><code id="cmd-run">dotnet restore
dotnet run</code>
<button class="copy-btn" onclick="copyCmd('cmd-run')">Copy</button></pre>
<p>Server default: <code>http://localhost:5000</code></p>

<h2>Swagger UI</h2>
<p>Testing API interaktif:</p>
<ul>
<li>Buka <a href="http://localhost:5000/swagger/index.html" target="_blank">Swagger UI</a></li>
<li>Endpoints tersedia:</li>
<ul>
<li><strong>Auth</strong>: /api/Auth/register, /api/Auth/login</li>
<li><strong>Books</strong>: /api/Books (GET, POST)</li>
<li><strong>Borrowings</strong>: /api/Borrowings (GET, POST, POST return)</li>
<li><strong>Admin</strong>: /api/Admin/borrowings/active, /api/Admin/borrowings/late</li>
</ul>
</ul>

<h2>Test API via cURL</h2>
<p>Register user:</p>
<pre><code id="cmd-register">curl -X POST "http://localhost:5000/api/Auth/register" -H "Content-Type: application/json" -d '{
    "email": "user1@gmail.com",
    "password": "Password123"
}'</code>
<button class="copy-btn" onclick="copyCmd('cmd-register')">Copy</button></pre>

<p>Login user:</p>
<pre><code id="cmd-login">curl -X POST "http://localhost:5000/api/Auth/login" -H "Content-Type: application/json" -d '{
    "email": "user1@gmail.com",
    "password": "Password123"
}'</code>
<button class="copy-btn" onclick="copyCmd('cmd-login')">Copy</button></pre>

<p>Borrow book (ganti &lt;TOKEN&gt; dengan token dari login):</p>
<pre><code id="cmd-borrow">curl -X POST "http://localhost:5000/api/Borrowings" \
-H "Content-Type: application/json" \
-H "Authorization: Bearer &lt;TOKEN&gt;" \
-d '{
    "bookId": 1
}'</code>
<button class="copy-btn" onclick="copyCmd('cmd-borrow')">Copy</button></pre>

<h2>Database</h2>
<p>SQLite digunakan, file DB otomatis dibuat di folder project saat dijalankan.</p>

<h2>Catatan</h2>
<ul>
<li>Pastikan tidak ada server lain berjalan di <code>localhost:5000</code>.</li>
<li>Jika port conflict, bisa ganti di <code>launchSettings.json</code> atau <code>Program.cs</code>.</li>
<li>Admin baru bisa ditambahkan lewat seed di <code>Program.cs</code>.</li>
</ul>

<script>
function copyCmd(id) {
    const el = document.getElementById(id);
    navigator.clipboard.writeText(el.innerText).then(() => {
        alert('Command copied to clipboard!');
    });
}
</script>
</body>
</html>
