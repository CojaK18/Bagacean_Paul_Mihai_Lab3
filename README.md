# Biblioteca · Laboratorul 3

Aplicație ASP.NET Core Razor Pages pentru administrarea cărților, autorilor și editurilor. Proiect realizat de Bagacean Paul Mihai.

## Pornire pe Windows

Instalează SDK-ul .NET 10 și SQL Server Express LocalDB. Deschide soluția `Bagacean_Paul_Mihai_Lab3.sln` în Visual Studio și pornește proiectul cu Ctrl+F5. Din terminal, în directorul proiectului, poți folosi și comenzile următoare.

```powershell
dotnet restore
dotnet run --urls http://localhost:5143
```

Deschide [catalogul](http://localhost:5143/Books). La prima rulare, Entity Framework Core creează baza de date `Bagacean_Paul_Mihai_Lab3` pe instanța `(localdb)\MSSQLLocalDB` și aplică automat migrările. Pentru altă instanță SQL Server, configurează variabila de mediu `ConnectionStrings__Library` înainte de pornire.

## Verificarea laboratorului 3

1. Deschide pagina principală. Catalogul afișează titlul, autorul, editura, data, prețul și categoriile fiecărei cărți.
2. La *Solenoid*, apasă **Editează**. Sunt bifate **Literatură română** și **Fantastic**. Modifică selecția, salvează și verifică pagina **Detalii**.
3. Cartea nouă, *Mântuitorul Dunei*, aparține categoriei **Science-fiction**. Creează încă o carte și bifează una sau mai multe categorii.
4. În **Categorii** poți adăuga, consulta, modifica și șterge categorii. Pentru a șterge o categorie folosită, debifeaz-o întâi la cărțile asociate.

Migrarea `BookCategoryModif` adaugă tabelele Category și BookCategory. Indexul unic pe perechea BookID și CategoryID împiedică asocierile duplicate. Datele de publicare și prețurile sunt exemple de laborator.
