var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var manualSteps = new[]
    {
     new
    {
        StepNo = 1,
        userRolde = "Billing User Entry",
        goal = "Create a Billing User Entry",
    },

    new
    {
        StepNo = 2,
        userRolde = "Billing User Entry",
        goal = "Create a Billing User Entry",
    },
    new
    {
        StepNo = 3,
        userRolde = "Billing User Entry",
        goal = "Create a Billing User Entry",
    }
    };

app.MapGet("/", () =>
{
    return "Manual Setup Api is Runing";
});

app.MapGet("/api/ping", () =>
{
    return new
    {
        message = "Api is Runing"
    };
}

);

app.MapGet("/api/manual-step", () =>
{

    {
        return manualSteps;
    }
    ;
});

app.Run();