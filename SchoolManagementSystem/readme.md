
//migrate
dotnet ef migrations add CreateStudentTable --project School.Infrastructure --startup-project SchoolManagementSystem

dotnet ef migrations add InitialCreate --project School.Infrastructure --startup-project SchoolManagementSystem
//Tip (Very Useful)
dotnet ef migrations list --project School.Infrastructure --startup-project SchoolManagementSystem


//update database
dotnet ef database update --project School.Infrastructure --startup-project SchoolManagementSystem


//Create fresh migration
dotnet ef migrations add InitialCreate --project School.Infrastructure --startup-project SchoolManagementSystem


//Drop the database
dotnet ef database drop --force --project School.Infrastructure --startup-project SchoolManagementSystem

//drop last migrate     
dotnet ef database update 20251230222413_InitialCreate --project School.Infrastructure --startup-project SchoolManagementSystem
//Remove the migration files (ONLY this migration)
dotnet ef migrations remove `--project School.Infrastructure `--startup-project SchoolManagementSystem



dotnet ef migrations add AddGoogleAndOtpFieldsToUsers --project School.Infrastructure --startup-project SchoolManagementSystem
