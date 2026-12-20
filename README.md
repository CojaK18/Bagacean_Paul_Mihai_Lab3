# Biblioteca · Laboratorul 2

Aplicație ASP.NET Core Razor Pages pentru administrarea cărților, autorilor și editurilor. Proiect realizat de Bagacean Paul Mihai.

## Pornire pe Windows

Instalează SDK-ul .NET 10 și SQL Server Express LocalDB. Deschide soluția `Bagacean_Paul_Mihai_Lab3.sln` în Visual Studio și pornește proiectul cu Ctrl+F5. Din terminal, în directorul proiectului, poți folosi și comenzile următoare.

```powershell
dotnet restore
dotnet run --urls http://localhost:5138
```

Deschide [catalogul](http://localhost:5138/Books). La prima rulare, Entity Framework Core creează baza de date `Bagacean_Paul_Mihai_Lab3` pe instanța `(localdb)\MSSQLLocalDB` și aplică automat migrările. Pentru altă instanță SQL Server, configurează variabila de mediu `ConnectionStrings__Library` înainte de pornire.

## Verificarea cerințelor

1. În **Edituri** apar Humanitas, Nemira și Arthur. În **Autori** apar Mircea Cărtărescu și Frank Herbert.
2. În **Cărți**, selectează Frank Herbert și apasă **Filtrează**. Rămâne doar *Dune*. Apasă **Resetează** pentru a vedea și *Solenoid*.
3. Adaugă o carte, alege autorul și editura din liste, introdu prețul și data publicării. Verifică numele asociate în paginile de detalii, editare și ștergere.
4. Încearcă să ștergi un autor cu o carte asociată. Aplicația cere întâi schimbarea autorului sau ștergerea cărții.

Prețurile și datele de publicare sunt exemple pentru testare.

## Model și migrări

- `InitialCreate` creează tabelul Book cu autorul stocat ca text.
- `PublishingDate` adaugă data publicării și configurează prețul ca decimal(6,2).
- `Publishers` introduce relația prin PublisherID și încarcă trei edituri și două cărți.
- `Authors` înlocuiește textul cu AuthorID și leagă cărțile de autorii corespunzători.

Migrările sunt pregătite pentru o bază nouă de laborator. Datele de exemplu sunt introduse prin migrări o singură dată.
