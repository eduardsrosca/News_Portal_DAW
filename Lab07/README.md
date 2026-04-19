# Lab07 — ASP.NET Core Identity: Autentificare & Autorizare

## Exerciții implementate

- **Exercițiul 1** — `[Authorize]` pe Create/Edit/Delete + `AuthorId` setat automat la creare
- **Exercițiul 2** — Content Ownership: helper `IsOwnerOrAdmin()` + `Forbid()` în Edit/Delete
- **Exercițiul 3** — Ascunderea butoanelor Edit/Delete în Views pentru vizitatori + ștergerea `IUserService`, `UserService`, `User.cs`

---

## Întrebări conceptuale

### 1. De ce Logout este implementat ca `<form method="post">` și nu ca un link `<a href="/Auth/Logout">`?

Logout-ul este o acțiune care modifică starea sesiunii — șterge cookie-ul de autentificare. Un link `<a href>` generează un request GET, iar requesturile GET ar trebui să fie idempotente și fără efecte secundare. Dacă logout-ul ar fi accesibil prin GET, orice imagine, script sau link extern inclus pe o pagină web ar putea declanșa delogarea involuntară a utilizatorului fără știrea lui — un atac de tip **CSRF (Cross-Site Request Forgery)**.

Prin folosirea unui `<form method="post">` cu token anti-CSRF (`[ValidateAntiForgeryToken]`), ASP.NET Core verifică că cererea vine dintr-un formular generat chiar de aplicația noastră, nu dintr-o sursă externă.

---

### 2. De ce login-ul face doi pași în loc de unul?

```csharp
var user = await _userManager.FindByEmailAsync(model.Email);       // pasul 1
var result = await _signInManager.PasswordSignInAsync(user.UserName!, ...); // pasul 2
```

ASP.NET Core Identity face distincție clară între **email** și **username**. Intern, `SignInManager.PasswordSignInAsync` identifică utilizatorul după `UserName`, nu după `Email` — pentru că indexul unic din baza de date pentru autentificare se face pe `NormalizedUserName`. Emailul este stocat separat și poate fi duplicat în unele configurații.

Dacă am apela direct `PasswordSignInAsync(email, password, ...)`, Identity ar căuta un utilizator cu `UserName == email`, ceea ce ar eșua dacă utilizatorul s-a înregistrat cu un username diferit de email.

Cei doi pași rezolvă problema: mai întâi găsim utilizatorul după email (o căutare explicită), apoi autentificăm prin username (mecanismul intern al Identity).

**Diferența dintre `UserName` și `Email`**: `UserName` este identificatorul principal folosit de Identity pentru autentificare și afișat în `User.Identity.Name`. `Email` este o proprietate de contact, nu de identitate, și poate fi modificat fără a afecta sesiunile active.

---

### 3. De ce nu este suficient să ascunzi butoanele Edit/Delete în View?

View-ul controlează **interfața**, nu **securitatea**. Un utilizator rău intenționat poate trimite direct un request HTTP la `/Articles/Edit/3` fără să apese vreun buton — de exemplu din Postman, curl sau un script. Dacă controller-ul nu verifică drepturile, acesta va procesa cererea și va returna formularul de editare, sau chiar va salva modificările.

**Stratificarea apărării** este esențială:
- `[Authorize]` în controller blochează utilizatorii neautentificați la nivel de request HTTP
- `IsOwnerOrAdmin()` + `Forbid()` verifică că utilizatorul autentificat are dreptul să acționeze pe *acel* articol
- Ascunderea butoanelor în View îmbunătățește **experiența utilizatorului** (UX) — nu afișăm opțiuni pe care utilizatorul oricum nu le poate folosi

**Invers**: dacă punem `[Authorize]` în controller dar nu ascundem butoanele în View, utilizatorul va vedea butoanele Editare/Ștergere pe articolele altor utilizatori. Când apasă, va primi un 403 Forbidden — funcționalitatea este securizată, dar experiența este confuză și neplăcută.

---

### 4. Ce este middleware pipeline-ul în ASP.NET Core?

Middleware pipeline-ul este o secvență ordonată de componente care procesează fiecare request HTTP înainte să ajungă la controller și fiecare response înainte să plece spre client. Fiecare middleware decide dacă pasează request-ul mai departe (`next()`) sau oprește procesarea.

**De ce `UseAuthentication()` trebuie înaintea `UseAuthorization()`?**

`UseAuthentication()` citește cookie-ul de sesiune și populează `HttpContext.User` (obiectul `ClaimsPrincipal`) cu identitatea utilizatorului. `UseAuthorization()` verifică dacă `HttpContext.User` are permisiunile necesare pentru a accesa resursa.

Dacă inversăm ordinea, `UseAuthorization()` va rula *înainte* ca `HttpContext.User` să fie populat — va vedea un utilizator anonim și va bloca toate request-urile protejate, chiar dacă utilizatorul are un cookie de sesiune valid. Practic, nimeni nu va putea accesa resursele cu `[Authorize]`, chiar dacă este autentificat.

---

### 5. Ce am fi trebuit să implementăm manual fără ASP.NET Core Identity?

Fără Identity, ar fi trebuit să scriem de la zero:

- **Stocarea parolelor**: hashing securizat cu salt (ex: bcrypt, Argon2) — nu MD5 sau SHA simplu
- **Tabela de utilizatori** cu toate câmpurile necesare (id, username, email, password hash, security stamp etc.)
- **Logica de autentificare**: verificarea hash-ului parolei la login
- **Managementul sesiunilor**: creare cookie de autentificare semnat criptografic, expirare, refresh
- **Protecție CSRF**: generare și validare token anti-forgery la fiecare formular
- **Lockout la atacuri brute-force**: numărarea tentativelor eșuate și blocarea temporară a contului
- **Gestionarea rolurilor**: tabele role/user-role și verificări în cod
- **Resetarea parolei**: generare token unic, trimitere email, invalidare după utilizare
- **Confirmarea emailului**: token temporar, flux de confirmare
- **Claims-based identity**: construirea manuală a obiectului `ClaimsPrincipal`

Identity implementează toate acestea, testate și auditate, în câteva linii de configurare.

---

### 6. Care sunt dezavantajele folosirii ASP.NET Core Identity?

- **Cuplare cu Entity Framework**: Identity presupune că folosești EF Core și o bază de date relațională. Dacă vrei să stochezi utilizatorii în MongoDB, Redis sau un alt sistem, trebuie să implementezi interfețe custom (`IUserStore`, `IRoleStore`) — ceea ce nu e trivial.

- **Schema rigidă și greu de migrat**: Identity generează ~8 tabele (`AspNetUsers`, `AspNetRoles`, `AspNetUserClaims` etc.) cu structuri impuse. Dacă vrei să migrezi utilizatorii într-un alt sistem (ex: Keycloak, Auth0), maparea schemei este complicată, mai ales hash-urile de parole nu sunt portabile între sisteme.

- **Proiectat pentru sesiuni cookie, nu pentru API-uri**: Identity funcționează nativ cu cookie-uri de browser. Dacă expui un API consumat de o aplicație mobilă sau un frontend Angular/React, ai nevoie de autentificare prin JWT tokens — ceea ce necesită configurare suplimentară separată (de obicei cu pachetul `Microsoft.AspNetCore.Authentication.JwtBearer`), iar cele două sisteme (cookie + JWT) trebuie gestionate în paralel.

- **Complexitate ascunsă**: Identity face multe lucruri automat (normalizare username/email, security stamps, concurrency tokens), ceea ce poate duce la comportamente surprinzătoare dacă modifici datele direct în baza de date fără a trece prin UserManager.
