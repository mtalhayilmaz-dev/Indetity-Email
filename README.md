# 📬 Postane

*ASP.NET Core MVC, ASP.NET Core Identity ve MailKit altyapısıyla geliştirilmiş, uçtan uca çalışan web tabanlı e-posta ve mesajlaşma uygulaması.*

---

## 📌 Proje Hakkında

Bu proje; kullanıcı kimlik doğrulama, süreli e-posta onay kodu, şifre sıfırlama, klasör/etiket yönetimi ve dashboard analizlerini tek panelde birleştirmek amacıyla **ASP.NET Core MVC** üzerinde geliştirilmiştir. Kayıt ve giriş akışlarından başlayarak gelen kutusu, taslaklar, yıldızlı mesajlar, çöp kutusu ve profil/şifre yönetimi modüllerini içerir.

---

## 🛠️ Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC, C#
- **Kimlik & Veri Katmanı:** ASP.NET Core Identity, Entity Framework Core, SQL Server
- **E-posta (SMTP):** MailKit, MimeKit
- **Frontend & Grafik:** Razor Views, Bootstrap 5, Bootstrap Icons, Chart.js

---

## 🖼️ Proje Ekran Görüntüleri

### 🔐 Kayıt Ol & Giriş Ekranı
Yeni kullanıcı kayıt ekranı ile kullanıcı adı veya e-posta üzerinden oturum açma ekranı.

![Kayıt Ekranı](<img width="1471" height="810" alt="Üye_Sayfası" src="https://github.com/user-attachments/assets/ae180e39-1418-4ef1-8521-689b0966321f" />
)
![Giriş Ekranı](<img width="1471" height="762" alt="Ekran görüntüsü 2026-12-01 160309" src="https://github.com/user-attachments/assets/ec5b50fc-ff25-4c16-ba7c-f7317caaad3a" />
)

### ✉️ SMTP Doğrulama Kodu & Şifre Sıfırlama
Kayıt sonrası 3 dakika geçerli 6 haneli doğrulama kodu maili, Şifremi Unuttum ekranı ve Yeni Şifre Belirle akışı.

![Doğrulama Kodu Maili](<img width="1226" height="731" alt="Ekran görüntüsü 2026-12-01 160208" src="https://github.com/user-attachments/assets/d5fc08b6-de8f-41cf-8616-76755b3709fc" />
)
![Şifremi Unuttum](<img width="1472" height="760" alt="Ekran görüntüsü 2026-12-01 161332" src="https://github.com/user-attachments/assets/beba0125-b38b-44c7-83a4-709a7b54d1b0" />
)
![Yeni Şifre Belirle](<img width="1432" height="750" alt="Ekran görüntüsü 2026-12-01 161521" src="https://github.com/user-attachments/assets/55562e7d-04a1-4650-a7e8-6e2aaca1b545" />
)

### 📊 Dashboard & Gelen Kutusu
Son 7 günlük mesaj aktivitesi grafiği, kutu sayıları ve gelen mesajların listelendiği ana panel görünümleri.

![Dashboard](<img width="1470" height="730" alt="Ekran görüntüsü 2026-12-01 161231" src="https://github.com/user-attachments/assets/e678aa59-edf5-4776-95c7-a31bbc3598d2" />
)
![Gelen Kutusu](<img width="1468" height="770" alt="Ekran görüntüsü 2026-12-01 160759" src="https://github.com/user-attachments/assets/c4a632de-e47c-4368-905c-07f6aa00ba90" />
)

### 🗑️ Çöp Kutusu & Profil Yönetimi
Silinen mesajları geri yükleme/kalıcı silme ekranı ile profil bilgileri ve şifre güncelleme ekranı.

![Çöp Kutusu](<img width="1470" height="760" alt="Ekran görüntüsü 2026-12-01 161003" src="https://github.com/user-attachments/assets/1bfc22dd-b851-4042-9366-a947533990ec" />
)
![Profil ve Şifre Güncelleme](<img width="1448" height="766" alt="Ekran görüntüsü 2026-12-01 161147" src="https://github.com/user-attachments/assets/3e712b24-a934-4549-ba52-5b2b3ce41518" />
)

---

## ⚙️ Kurulum ve Çalıştırma

### 1. Repoyu Klonlayın
```bash
git clone [https://github.com/mtalhayilmaz-dev/Indetity-Email.git](https://github.com/mtalhayilmaz-dev/Indetity-Email.git)
cd Indetity-Email
