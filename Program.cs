var builder = WebApplication.CreateBuilder(args);
// Step 1: Register services
builder.Services.AddAuthentication("Training")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization();
var app = builder.Build();

// Logging middleware FIRST — wraps everything else
app.UseMiddleware<RequestLoggingMiddleware>();

// Then the rest in correct order
app.UseExceptionHandler("/error");
app.UseHttpsRedirection();

// Step 2: Correct middleware order
app.UseRouting();
app.UseAuthentication();   // who are you? — BEFORE endpoint
app.UseAuthorization();    // are you allowed? — BEFORE endpoint
// Endpoint is LAST — only reached after security checks pass
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization(); // this endpoint requires login
app.Run();
