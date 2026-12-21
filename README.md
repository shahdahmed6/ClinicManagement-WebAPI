# ClinicManagement - Session 01 Web API project

This is the ClinicManagement ASP.NET Core Web API from the Session 01 course videos, rebuilt as a real Visual Studio project: one file per class, in the folder its namespace implies, plus the solution file.

- .NET 8 (`net8.0`), `Microsoft.NET.Sdk.Web`
- EF Core 8 with SQL Server, EF Core Design/Tools, AutoMapper 13, Swashbuckle (Swagger)
- Endpoints: `GET/POST/PUT/PATCH/DELETE api/clinics` and, from the practice task, `GET/POST/PUT/DELETE api/doctors`

## How to open it

1. Extract the zip anywhere (for example `D:\Courses\ClinicManagement`).
2. Double-click `ClinicManagement.sln`, or in Visual Studio use File > Open > Project/Solution.
3. Visual Studio 2022 (17.8 or newer) with the **ASP.NET and web development** workload. On first build, NuGet restores the packages by itself; if not, right-click the project > Restore NuGet Packages.
4. Press F5 (the `https` profile opens Swagger at `https://localhost:7224/swagger`).

## Change the connection string

Open `ClinicManagement/appsettings.json` and change `ConnectionStrings:DefaultConnection` to your own SQL Server:

```json
"DefaultConnection": "server=.;Database=ClinicManagementDB;Trusted_Connection=true;TrustServerCertificate=True"
```

`server=.` means the local default instance (SQL Server Express users usually need `server=.\SQLEXPRESS`). If you use SQL authentication, replace `Trusted_Connection=true` with `User Id=...;Password=...`.

## Create the database yourself (migration)

The `InitialCreate` migration is **not** included - the video creates it with the EF tool, so you do it once:

- Visual Studio: Tools > NuGet Package Manager > Package Manager Console, then:
  ```
  Add-Migration InitialCreate
  Update-Database
  ```
- or the CLI, inside the `ClinicManagement` folder:
  ```
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

The app applies any pending migration and seeds the data on startup (`MigrateAndSeedAsync`), so after the first `Update-Database` it just runs.

## Two lines that were not fully visible in the video

- **`ClinicService.UpdateAsync`** - the last two lines were cut off on screen. They are written here to match the other methods:
  ```csharp
  var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
  return result;
  ```
- **The connection string** - the right end of the line ran past the visible width of the editor. It is completed as `...;TrustServerCertificate=True` (the usual local SQL Server form).

## Files that are not code

- `ClinicManagement/DataSeeding/Files/clinics.json` - the seed data the seeder reads. The video adds this file by hand without showing it; the three clinics here are samples, edit them freely.
- `ClinicManagement/Properties/launchSettings.json` - ports for running from Visual Studio (http 5024, https 7224, same as the video).

`ProgramExtentions.cs` keeps the spelling from the video on purpose.

## Doctors module (Practice Task - Doctors)

The practice task adds a `Doctors` module next to `Clinics` with the same layers and patterns: entity and configuration, `DbSet`, generic repository, service, AutoMapper profile, controller, DI registration and seed data.

### What was added

- `Entities/DoctorTitle.cs` - the `DoctorTitle` enum: `Consultant`, `Specialist`, `Resident`.
- `Entities/Doctor.cs` - `FullName`, `Email`, `Phone`, `Title`, `YearsOfExperience`, `ClinicId`, the `Clinic` navigation, plus the inherited `Id` and `CreatedAt`.
- `Entities/Clinic.cs` - a new `Doctors` collection, the other side of the one-to-many.
- `Configurations/DoctorConfiguration.cs` - FullName required (max 100), Email required (max 100) with a unique index, Phone required (max 20) with a unique index, Title saved as text (`nvarchar(20)`), and the `Clinic` foreign key with `DeleteBehavior.Restrict`, so a clinic that still has doctors cannot be deleted.
- `Contexts/ClinicDbContext.cs` - `DbSet<Doctor> Doctors`.
- `DTOs/Doctors/DoctorDto.cs`, `CreateDoctorDto.cs`, `UpdateDoctorDto.cs`.
- `Services/Interfaces/IDoctorService.cs`, `Services/Classes/DoctorService.cs`.
- `Controllers/DoctorsController.cs` - `GET api/doctors`, `GET api/doctors/{id}`, `POST api/doctors`, `PUT api/doctors/{id}`, `DELETE api/doctors/{id}`.
- `Profiles/MappingProfile.cs` - `Doctor -> DoctorDto` (Title as text, `ClinicName` from the loaded clinic), `CreateDoctorDto -> Doctor`, `UpdateDoctorDto -> Doctor`.
- `DataSeeding/DoctorDataSeeder.cs` and `DataSeeding/Files/doctors.json` - six doctors, called from `ProgramExtentions.MigrateAndSeedAsync` right after the clinic seeder.
- `Program.cs` - `IDoctorService`/`DoctorService` registration, and a `JsonStringEnumConverter` so a request can send `"title": "Consultant"` as text (the number `0` still works).
- `Repositories/Interfaces/IGenericRepository.cs`, `Repositories/Classes/GenericRepository.cs` - two extra methods, `GetAllWithIncludesAsync` and `GetByIdWithIncludesAsync`, which take `Include` expressions. `DoctorDto` needs `ClinicName`, and the generic repository had no way to load a navigation. The Clinics methods are unchanged.

### The DTO shape

| Doctor (entity) | DoctorDto | CreateDoctorDto / UpdateDoctorDto |
| --- | --- | --- |
| Id | Id | - |
| FullName, Email, Phone | FullName, Email, Phone | FullName, Email, Phone |
| Title (enum) | Title (text) | Title (enum) |
| YearsOfExperience | YearsOfExperience | YearsOfExperience |
| ClinicId + Clinic | ClinicId, ClinicName | ClinicId |
| CreatedAt | - | - |

`ClinicName` comes from `doctor.Clinic.Name`, so the service loads the clinic with `GetAllWithIncludesAsync(ct, d => d.Clinic)` and `GetByIdWithIncludesAsync(id, ct, d => d.Clinic)`. `POST` reads the new doctor back with its clinic before answering, so the 201 body has `clinicName` filled in too.

### Seeding

`doctors.json` names its clinic (`"clinicName": "Alshifa"`) instead of hard-coding an id, and `DoctorDataSeeder` looks the id up from the clinics that were just seeded. If a name does not match a seeded clinic, that doctor is skipped with a warning in the log instead of failing startup.

### Migration

No migration is included, same as before. If you have not created the initial migration yet, `Add-Migration InitialCreate` now creates the Clinics and Doctors tables together. If you already created it, add a second one:

```
Add-Migration AddDoctorsModule
Update-Database
```

### Try the endpoints

`ClinicManagement.http` has a request for every Doctors endpoint, or use Swagger: `GET /api/doctors` returns the six seeded doctors with `clinicName` filled in.
