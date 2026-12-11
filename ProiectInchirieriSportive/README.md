# ProiectInchirieriSportive

## Descriere proiect

ProiectInchirieriSportive este o aplicație Windows Forms realizată în C#, destinată gestionării unui sistem de închirieri pentru echipamente sportive.

Aplicația permite autentificarea utilizatorilor în funcție de rol, administrarea echipamentelor, clienților, închirierilor, plăților, notificărilor și rapoartelor. Datele sunt salvate local într-o bază de date SQLite, folosind Entity Framework Core.

## Tehnologii folosite

- C#
- Windows Forms
- .NET Framework 4.7.2
- Entity Framework Core 3.1.32
- SQLite
- Visual Studio

## Structura aplicației

Aplicația este organizată în mai multe formulare, fiecare având un rol clar:

- FrmLogin - autentificarea utilizatorilor;
- FrmRegisterClient - crearea unui cont nou de client;
- FrmMain - panoul principal pentru administrator;
- FrmStaffMain - panoul principal pentru angajat;
- FrmClientMain - panoul principal pentru client;
- FrmEchipamente - administrarea echipamentelor sportive;
- FrmClienti - administrarea clienților;
- FrmInchirieri - administrarea închirierilor;
- FrmPlati - administrarea plăților;
- FrmNotificari - administrarea notificărilor;
- FrmRapoarte - administrarea rapoartelor;
- FrmUtilizatori - administrarea utilizatorilor aplicației.

## Baza de date

Baza de date folosită este SQLite, iar conexiunea este configurată în clasa AppDbContext.

Fișierul bazei de date este:

text inchirieri_sportive.db 

Acesta este creat automat la pornirea aplicației, dacă nu există deja.

Principalele tabele ale aplicației sunt:

- Utilizatori
- Clienti
- Echipamente
- Inchirieri
- Plati
- Notificari
- Rapoarte

## Roluri utilizatori

Aplicația folosește trei tipuri de roluri:

### Administrator

Administratorul are acces la toate funcționalitățile aplicației:

- gestionare utilizatori;
- gestionare clienți;
- gestionare echipamente;
- gestionare închirieri;
- gestionare plăți;
- notificări;
- rapoarte;
- dashboard cu statistici.

### Angajat

Angajatul poate gestiona partea operațională a aplicației:

- echipamente;
- clienți;
- închirieri;
- plăți;
- notificări pentru angajați.

### Client

Clientul poate folosi aplicația pentru:

- vizualizarea echipamentelor disponibile;
- filtrarea echipamentelor după categorie;
- trimiterea cererilor de închiriere;
- vizualizarea propriilor închirieri;
- vizualizarea plăților;
- vizualizarea notificărilor personale.

## Funcționalități principale

### Autentificare

Utilizatorul introduce username-ul și parola. Aplicația caută datele în tabela Utilizatori, iar în funcție de rol deschide formularul corespunzător.

### Creare cont client

Un utilizator nou își poate crea cont de client. Contul este salvat în tabela Utilizatori, iar clientul este asociat prin email/username.

### Gestionare echipamente

Aplicația permite:

- adăugarea unui echipament;
- modificarea unui echipament;
- ștergerea unui echipament;
- căutarea echipamentelor;
- afișarea stocului total și disponibil;
- validarea datelor introduse.

### Gestionare închirieri

Pentru fiecare închiriere se salvează:

- clientul;
- echipamentul;
- data închirierii;
- data estimată de returnare;
- data reală de returnare;
- cantitatea;
- costul total;
- statusul închirierii.

Statusurile folosite sunt:

- In asteptare
- Aprobata
- Activa
- Returnata
- Anulata

Stocul echipamentului este actualizat în funcție de statusul închirierii.

### Gestionare plăți

Plățile sunt asociate unei închirieri. Pentru fiecare plată se salvează:

- ID-ul închirierii;
- suma;
- data plății;
- metoda de plată.

Metodele de plată disponibile sunt:

- Cash
- Card
- Transfer bancar

### Notificări

Aplicația folosește notificări pentru a informa utilizatorii despre acțiuni importante, cum ar fi trimiterea unei cereri de închiriere.

Notificările pot fi destinate:

- clientului;
- angajatului;
- utilizatorilor din aplicație.

### Rapoarte

Formularul de rapoarte permite salvarea unor rapoarte simple, formate din:

- titlu;
- descriere;
- data generării.

## Date inițiale

La crearea bazei de date sunt introduse automat câteva date inițiale, precum:

### Cont administrator

text Username: admin Parola: admin Rol: Administrator 

### Cont angajat

text Username: angajat Parola: 1234 Rol: Angajat 

### Echipamente inițiale

- Bicicleta MTB
- Schiuri Atomic
- Cort 4 persoane

Aceste date sunt introduse în metoda OnModelCreating() din AppDbContext.

## Cum se rulează proiectul

1. Se deschide proiectul în Visual Studio.
2. Se verifică pachetele NuGet instalate.
3. Se setează platforma pe x86.
4. Se pornește aplicația.
5. La prima rulare, baza de date SQLite este creată automat.
6. Se poate intra cu unul dintre conturile inițiale sau se poate crea un cont nou de client.

## Observații

Parolele sunt salvate simplificat, ca text, deoarece proiectul este realizat în scop educațional. Într-o aplicație reală, parolele ar trebui salvate securizat, folosind hashing.

Baza de date este locală, deci aplicația nu necesită server separat.

## Autor

Proiect realizat pentru disciplina Medii Software Orientate pe Aplicații.

Student: Cetean Raul Alexandru