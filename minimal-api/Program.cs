using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using minimal_api_dto;

namespace minimal_api;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAuthorization();
        builder.Services.AddOpenApi();

        // DbContext'i kullanabilmek için
        builder.Services.AddDbContext<ApplicationDb>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        // DI GenericService'i kullanabilmek için
        builder.Services.AddScoped(typeof(IGenericServices<>), typeof(GenericService<>));

        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        // Root endpoint
        app.MapGet("/", () => "Hello World");
        // #region People Endpoints
        // // Get all people
        // app.MapGet("/people", (ApplicationDb db) => db.People.ToList());
        // // Get a person by id
        // app.MapGet("/people/{id}", (ApplicationDb db, int id) => db.People.Include(e => e.Educations).FirstOrDefault(e => e.Id == id));
        // // Create a person
        // app.MapPost("/people", (ApplicationDb db, Person person) =>
        // {
        //     db.People.Add(person);
        //     db.SaveChanges();
        //     return Results.Created($"/people/{person.Id}", person);
        // });
        // // Update a person
        // app.MapPut("/people/{id}", (ApplicationDb db, int id, Person person) =>
        // {
        //     var existingPerson = db.People.Find(id);
        //     if (existingPerson == null) return Results.NotFound();
        //     existingPerson.Name = person.Name;
        //     existingPerson.Email = person.Email;
        //     existingPerson.Phone = person.Phone;
        //     existingPerson.Address = person.Address;
        //     existingPerson.City = person.City;
        //     existingPerson.State = person.State;
        //     existingPerson.Educations = person.Educations;
        //     db.SaveChanges();
        //     return Results.Ok();
        // });
        // app.MapDelete("/people/{id}", (ApplicationDb db, int id) =>
        // {
        //     var person = db.People.Find(id);
        //     if (person == null) return Results.NotFound();
        //     db.People.Remove(person);
        //     db.SaveChanges();
        //     return Results.Ok();
        // });
        // #endregion
        // #region Educations Endpoints
        // // Get all educations   
        // app.MapGet("/educations", (ApplicationDb db) => db.Educations.ToList());
        // // Get an education by id
        // app.MapGet("/educations/{id}", (ApplicationDb db, int id) => db.Educations.Include(e => e.Person).FirstOrDefault(e => e.Id == id));
        // // Create an education
        // app.MapPost("/educations", [Authorize, My] (ApplicationDb db, Education education) =>
        // {
        //     db.Educations.Add(education);
        //     db.SaveChanges();
        //     return Results.Created($"/educations/{education.Id}", education);
        // });
        // // Update an education
        // app.MapPut("/educations/{id}", (ApplicationDb db, int id, Education education) =>
        // {
        //     var existingEducation = db.Educations.Find(id);
        //     if (existingEducation == null) return Results.NotFound();
        //     existingEducation.School = education.School;
        //     existingEducation.Degree = education.Degree;
        //     existingEducation.FieldOfStudy = education.FieldOfStudy;
        //     existingEducation.StartDate = education.StartDate;
        //     existingEducation.EndDate = education.EndDate;
        //     existingEducation.Person = education.Person;
        //     db.SaveChanges();
        //     return Results.Ok();
        // });
        // // Delete an education
        // app.MapDelete("/educations/{id}", (ApplicationDb db, int id) =>
        // {
        //     var education = db.Educations.Find(id);
        //     if (education == null) return Results.NotFound();
        //     db.Educations.Remove(education);
        //     db.SaveChanges();
        //     return Results.Ok();
        // });
        // #endregion
        #region Generic Endpoints
        // Map Generic Endpoints
        app.MapGenericEndpoints<Person>("people");
        app.MapGenericEndpoints<Education>("educations");
        #endregion

        var port = Environment.GetEnvironmentVariable("PORT") ?? "5248";
        app.Run($"http://0.0.0.0:{port}");
    }
}
