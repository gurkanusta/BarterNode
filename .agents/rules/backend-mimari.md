---
trigger: always_on
---

# BarterNode - Teknik Mimari ve İş Kuralları (V1.0)

## 1. Proje Vizyonu
BarterNode; gayrimenkul, araç, hizmet ve yatırım araçlarının (altın/gümüş) karma şekilde takas edilebildiği, nakit bağımlılığını minimize eden P2P bir ekosistemdir.

## 2. Teknik Temel
* **Framework:** .NET 8 / C#
* **Mimari:** Clean Architecture (Domain, Application, Infrastructure, API)
* **Desenler:** CQRS (MediatR), Repository, Unit of Work.
* **Veri:** PostgreSQL (EF Core), Redis (Cache), Elasticsearch (Arama/Eşleştirme).
* **İletişim:** SignalR (Canlı Pazarlık & Bildirim).

## 3. Güvenlik ve Gizlilik (Kritik)
* **Auth:** ASP.NET Core Identity + JWT (Refresh Token).
* **Doğrulama:** e-Devlet/KYC entegrasyonu zorunluluğu.
* **MFA:** Kritik işlemlerde 2FA zorunluluğu.
* **Data Masking:** Pazarlık aşamasında iletişim bilgileri gizlenecek, sadece Escrow onayıyla açılacak.
* **AI Fraud:** Sahte ilan ve spam tespiti için arka plan servisi.
* **Denetim:** Tüm işlemler Serilog + Seq ile loglanacak.

## 4. Gelişmiş Özellikler
* **Smart Match:** Satıcı ve alıcı tercihlerini çaprazlayan otonom eşleştirme.
* **Smart Valuator:** Dış API'lerden (altın, araç, emlak) anlık fiyat çeken AI değerleme asistanı.
* **Escrow & Kargo:** Güvenli havuz sistemi ve kargo API entegrasyonu.
* **E-Sözleşme:** Zaman damgalı, hukuki bağlayıcılığı olan otomatik PDF üretimi.

## 5. Uygulama Kuralları
* Tüm Business Logic 'Application' katmanında, Entity'ler 'Domain' katmanında olacak.
* Hata yönetimi global bir Middleware ile yapılacak.
* Kodlar DRY ve SOLID prensiplerine uygun, yüksek performanslı yazılacak.