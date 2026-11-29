<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/rest-api (saved 2026-11-25) -->

# Lab 4 Implementing a RESTful API

## Objective

At the end of this lab, you should be able to:
- Explain the purpose of using a RESTful API.
- Explain how HTTP Methods/Verbs are used in a RESTful API.
- Explain the purpose of Cross-Origin Resource Sharing (CORS).
- Create a RESTful API Service.

## Create the RESTful API

In this lab, we will create a self-hosted RESTful Service. REST is short for **Representational State Transfer,** an architectural style for building web services that use an HTTP protocol to transfer JSON or XML files between a server and client. A REST API (Application Programming Interface) conforms to the constraints of the REST architectural style.

The components involved include:
- **Client** software that runs on a user’s computer and initiates communication such as server, desktop or mobile app.
- **Server** that offers an API as a means of access to its data or features; and
- **Resource** is a piece of content that the server can provide to the client (for example, a video or a text file).

![](images/rest-api-637027dfb80e4cf54bf695dcd9dae2e8.png)

### Design

We will create the **RestApi** project. The RestApi project will contain the controllers for the API and provide access to the Business Layer

![](images/class-diagram-ed018e03fccacd3af55b3196a2ddc0f3.png)

## Setup the RestApi Project
1. Right-click on the solution and add a select **Add** > **New Project**.
2. Enter *Web API* in the search box.
3. Select the **ASP.NET Core Web API** template and select **Next**.
4. Give the project the name **RestApi**.
5. Ensure that the **Framework** is **.NET 10.0 (Long-term support)**.
6. Untick the **Configure for HTTPS** option.
7. Untick the **Enable OpenAPI support** option.
8. Confirm the checkbox for **Use controllers (uncheck to use minimal APIs)** is checked.
9. Select **Create**.

![](images/api-project-a41af85fd36c2dbf0cfa35285d8fcbc3.png)

### Import the Microsoft.AspNetCore.Mvc.NewtonsoftJson NuGet Package

The package enables the use of Newtonsoft.Json with ASP.NET Core MVC.
1. Right-click on the **RestApi** project and select the **Manage NuGet Packages** option
2. Search for the **Microsoft.AspNetCore.Mvc.NewtonsoftJson** package and install version **10.0.4** (or the most current version).

### Add the Project References
1.

Right-click on the **RestApi** project and select the **Add > Project References** option.
2.

Select the **Models** and **BusinessLayer** projects.

## Add Swagger Support

> **INFO:**
>
> Starting with .NET 9, the ASP.NET Core Web API project template no longer includes Swashbuckle. Microsoft replaced it with their own first-party package, `Microsoft.AspNetCore.OpenApi`, which generates an OpenAPI JSON document but provides no browser UI.
> The switch happened because the `Swashbuckle.AspNetCore` project had become under-maintained — unmerged pull requests and unresolved issues had built up over time. Microsoft decided to own OpenAPI support directly within the framework rather than depend on a third-party package in their default templates.
> `Microsoft.AspNetCore.OpenApi` only produces the raw JSON document at `/openapi/v1.json`. To get the familiar Swagger UI back you need to add Swashbuckle manually, which is what we will do below.

### Install the NuGet Package
1. Right-click on the **RestApi** project and select the **Manage NuGet Packages** option.
2. Search for the **Swashbuckle.AspNetCore** package and install the latest version.

### Update Program.cs

Add the following below the `AddControllers()` line

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

`AddEndpointsApiExplorer()` registers the services Swashbuckle needs to discover your endpoints. `UseSwagger()` exposes the OpenAPI document and `UseSwaggerUI()` serves the browser UI at `/swagger`.

## Test the Project

The project template creates a `WeatherForecast` API. With Swashbuckle added, you can test it using [Swagger UI](https://swagger.io/swagger-ui/), a web-based UI that provides information about the service using the generated OpenAPI specification.

> **INFO:**
>
> [Swagger UI](https://swagger.io/swagger-ui/) is a web-based UI that provides information about the service, using the generated OpenAPI specification. Swashbuckle includes an embedded version of Swagger UI, so that it can be hosted in your ASP.NET Core app using a registration call.

Select the **RestApi** project as the **startup** project. The project runs using [Kestrel](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/servers/?view=aspnetcore-6.0), a lightweight web server built into ASP.NET Core that handles incoming HTTP requests.

Check **RestApi** is selected and run the project.

![](images/run-dcd33c398089a731323fc5e580df01ff.png)

Visual Studio launches the default browser and navigates to `https://localhost:<port>/swagger/index.html`, where `<port>` is a randomly chosen port number.

Select **GET** > **Try it out** > **Execute**. The page displays:
- The [Curl](https://curl.haxx.se/) command to test the WeatherForecast API.
- The URL to test the WeatherForecast API.
- The response code, body, and headers.
- A drop-down list box with media types and the example value and schema.

![](images/swagger-a055ae0d25f883e6e6d86cd50018b757.png)

### Review the Launch Settings

Open **Properties > launchSettings.json**. The key settings are:
- **`commandName`** — `"Project"` runs the app using the built-in Kestrel web server.
- **`launchBrowser`** — `false` means Visual Studio will not automatically open a browser when the project starts. You will navigate to the URL manually.
- **`applicationUrl`** — the URL and port the app listens on.
- **`ASPNETCORE_ENVIRONMENT`** — setting this to `"Development"` enables the Swagger UI, since the middleware is registered inside `if (app.Environment.IsDevelopment())`.

```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5138",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

### Run the Project

Run the application, the URL `https://localhost:<port>/weatherforecast` should load in the browser.

The JSON response should be similar to the following example:

```json
[
  {
    "date": "2022-04-06T03:47:07.557924+12:00",
    "temperatureC": -20,
    "temperatureF": -3,
    "summary": "Warm"
  },
  {
    "date": "2022-04-07T03:47:07.5586399+12:00",
    "temperatureC": 2,
    "temperatureF": 35,
    "summary": "Warm"
  },
  {
    "date": "2022-04-08T03:47:07.5586481+12:00",
    "temperatureC": 49,
    "temperatureF": 120,
    "summary": "Warm"
  },
  {
    "date": "2022-04-09T03:47:07.558649+12:00",
    "temperatureC": -19,
    "temperatureF": -2,
    "summary": "Scorching"
  },
  {
    "date": "2022-04-10T03:47:07.5586494+12:00",
    "temperatureC": 26,
    "temperatureF": 78,
    "summary": "Cool"
  }
]
```

You should have a RESTful API service using the default example Weather Forecast.

Once you have tested the API you can **delete** the WeatherController.

## Dependency Injection

Dependency Injection helps to reduce the tight coupling among software and reduce the hard-coded dependencies among your classes by injecting those dependencies at run time instead of design time.

> **INFO:**
>
> .NET supports the dependency injection (DI) software design pattern, which is a technique for achieving [Inversion of Control (IoC)](https://docs.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles#dependency-inversion) between classes and their dependencies. Dependency injection in .NET is a built-in part of the framework, along with configuration, logging, and the options pattern. [1](#user-content-fn-1)

Dependency injection enables low coupling by:
- Using an **interface** or **base class** to abstract the dependency implementation.
- **Registration** of the dependency in a service container. .NET provides a built-in service container, [IServiceProvider](https://docs.microsoft.com/en-us/dotnet/api/system.iserviceprovider). Services are classes typically registered at the app's start-up and appended to an [IServiceCollection](https://docs.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection). Once all services are added, you use [BuildServiceProvider](https://docs.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.servicecollectioncontainerbuilderextensions.buildserviceprovider) to create the service container.
- **Injection** of the service into the constructor of the class where it's used. The framework takes on the responsibility of creating an instance of the dependency and disposing of it when it's no longer needed. [1](#user-content-fn-1)

Dependency Injection is facilitated by passing the dependency to the class through the constructor and you will recognise the following pattern:

```csharp
public class UnitOfWork
{
    private readonly ModelContext Context;

    public UnitOfWork(ModelContext context)
    {
        Context = context;
    }
}
```

### Register the Database Context

The `UnitOfWork` we created earlier is dependent on the `ModelContext` for the connection to the database. Using dependency injection the `ModelContext` can be provided to the `UnitOfWork` by the service provider.

ASP.NET Core applications are [configured using dependency injection](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/startup). Entity Framework Core can be added to this configuration using [AddDbContext](https://docs.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.entityframeworkservicecollectionextensions.adddbcontext)

The `ModelContext` required a connection string. Recall for the previous test we hard coded the connection string in the Console application for testing. Rather than hardcode the connection string we will use a configuration file.

Open `appsettings.json` and add the `ConnectionStrings` section, updating the path to the location of your database file.

```json
{
  "ConnectionStrings": {
    "Connection": "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\courses\\SDV701\\Lab-4\\DataAccessLayer\\GalleryDB.mdf;Integrated Security=True"
  }
}
```

### Create a Dependency Registration Method for the Data Access Layer

The best place to **register** all of the dependencies from the Data Access Layer including the `DBContext`, `UnitOfWork`, `ArtistRepository` and `WorkRepository` is the **DataAccessLayer** project.

In the **DataAccessLayer** project create a new file called **ServiceProviderExtension.cs**.

Create a [static extension method](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods).

> **INFO:**
>
> Extension methods enable you to "add" methods to existing types without creating a new derived type, recompiling, or otherwise modifying the original type. Extension methods are static methods, but they're called as if they were instance methods on the extended type. [2](#user-content-fn-2)

```csharp
public static class ServiceProviderExtension
{
    public static IServiceCollection RegisterRepositories(this IServiceCollection container)
    {
        container.AddScoped<IUnitOfWork, UnitOfWork>();
        container.AddScoped<IArtistRepository, ArtistRepository>();
        container.AddScoped<IWorkRepository, WorkRepository>();

        return container;
    }

    public static IServiceCollection RegisterDbContext(this IServiceCollection container, string connectionString)
    {
        container.AddDbContext<ModelContext>(options => options.UseSqlServer(connectionString));

        return container;
    }
}
```

**Lines 5-7** add the scoped dependency, when each of the interfaces such as `IUnitOfWork` are required the service provider will provide the instantiated dependency (Scoped lifetime services are created once per request)

**Line 14** added the `ModelContext` and connection string from the configuration file.

### Create a Dependency Registration Method for the Business Layer

The best place to **register** all of the dependencies from the Business Layer including the `ArtistService`, `PaintingService`, `PhotographService` and `SculptureService` is the **BusinessLayer** project.

In the **BusinessLayer** project create a new file called **ServiceProviderExtension.cs**.

Create a [static extension method](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods).

```csharp
public static class ServiceProviderExtension
{
    public static IServiceCollection RegisterServices(this IServiceCollection container)
    {
        container.AddScoped<IArtistService, ArtistService>();
        container.AddScoped<IPaintingService, PaintingService>();
        container.AddScoped<ISculptureService, SculptureService>();
        container.AddScoped<IPhotographService, PhotographService>();

        return container;
    }
}
```

### Call the Registration Methods

In the **RestApi** project open **Program.cs** and update it as follows:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterDbContext(builder.Configuration.GetConnectionString("Connection"));
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();
builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    options.SerializerSettings.TypeNameHandling = Newtonsoft.Json.TypeNameHandling.Auto;
    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
});
```

**Lines 3 - 5** call the static extension methods created with the connection string passed to the DBContext.

**Lines 6 - 9** configure the controllers to use Newtonsoft.Json, which is required for the **serialization** and **deserialization** of the `IWorkModel` works collection in the `ArtistModel`. Newtonsoft.Json is able to include JSON for each of the **underlying types** rather than JSON objects representing the `IWorkModel`. Without this, the client calling the API would not be able to differentiate between the `PaintingModel`, `PhotographModel` and `SculptureModel` objects as the JSON does not usually include type information.

Fix the usings.

## Scaffold a Controller
1. Right-click the *Controllers* folder.
2. Select **Add** > **New Scaffolded Item**.
3. Select **API Controller with read/write actions**, and then select **Add**.
4. Enter the name **ArtistController** and click **Add**.

Open the **ArtistController.cs** file you should have the following code. This is basic structure for an REST API Controller with all the required methods.

```csharp
namespace RestApi.Controllers
{
    [ApiController]
    [Route("api/artist")]
    public class ArtistController : ControllerBase
    {
        // GET: api/<ArtistController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ArtistController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ArtistController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ArtistController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ArtistController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
```

## Update the Controller

We need to customise the controller a little.

### Add a Constructor

Create a constructor with the `IArtistService` dependency

```csharp
readonly IArtistService _artistService;

public ArtistController(IArtistService artistService)
{
    _artistService = artistService;
}
```

When the controller is instantiated the `IArtistService` dependency is provided by the service provider.

### Update the Get Methods

```csharp
// GET: api/artist
[HttpGet]
public ActionResult<IEnumerable> Get()
{
    return Ok(_artistService.List());
}

// GET api/artist/1
[HttpGet("{id}")]
public ActionResult<ArtistModel> Get(int id)
{
    var artist = _artistService.Get(id);

    if (artist == null)
    {
        return NotFound();
    }
    return Ok(artist);
}

// GET api/artist/names
[HttpGet("names")]
public ActionResult<IEnumerable<string>> Names()
{
    return Ok(_artistService.ListNames());
}
```

`ActionResult<T>` allows the method to return either a typed result or an HTTP status code result such as `NotFound()`. The `Get(int id)` method returns `404 Not Found` when the business layer returns `null`, rather than returning an empty response.

### Update the Post Method

```csharp
// POST api/artist
[HttpPost]
public ActionResult<int> Post([FromBody] ArtistModel model)
{
    var id = _artistService.Add(model);

    return Created(string.Empty, id);
}
```

`Created` returns a `201 Created` status code with the new ID in the response body, which correctly signals to the client that a resource was created.

### Update the Put Method

```csharp
// PUT api/artist
[HttpPut]
public ActionResult<int> Put([FromBody] ArtistModel model)
{
    var id = _artistService.Update(model);
    if (id != null && id > 0)
    {
        return Ok(id);
    }
    else
    {
        return NotFound();
    }
}
```

Because `Update` in the business layer now returns `int?`, the controller checks for `null` and returns `404 Not Found` if the artist did not exist.

### Update the Delete Method

```csharp
// DELETE api/artist/1
[HttpDelete("{id}")]
public ActionResult Delete(int id)
{
    var success = _artistService.Delete(id);
    if (success)
    {
        return NoContent();
    }
    return NotFound();
}
```

`NoContent` returns a `204 No Content` status, the conventional response for a successful DELETE. If the business layer returns `false` the artist was not found and `404 Not Found` is returned.

## Enable Cross-Origin Resource Sharing (CORS)

Browser security prevents a web page from making AJAX requests to another domain. This restriction is called the *same-origin policy*, and prevents a malicious site from reading sensitive data from another site. However, sometimes you might want to let other sites call your web API.

> **INFO:**
>
> [Cross Origin Resource Sharing](http://www.w3.org/TR/cors/) (CORS) is a W3C standard that allows a server to relax the same-origin policy. Using CORS, a server can explicitly allow some cross-origin requests while rejecting others. CORS is safer and more flexible than earlier techniques such as [JSONP](http://en.wikipedia.org/wiki/JSONP).

**NOTE**: If you run a website on the same domain as the REST API you do not need to enable CORS.

To enable CORS, open **Program.cs** and add the policy registration in the services section:

```csharp
builder.Services.AddCors(p => p.AddPolicy("corsapp", builder =>
    {
        builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
    }));
```

Then add the middleware call in the pipeline section, before `app.UseAuthorization()`:

```csharp
app.UseCors("corsapp");
```

## Test the Project

In **Properties > launchSettings.json**, update `launchUrl` from `"WeatherForecast"` to `"api/artist"`

Run the application, the URL `https://localhost:<port>/api/artist` should load in the browser.

You should see the JSON list of artists in the browser.

> **INFO:**
>
> Run swagger and test the REST API

## References

## Footnotes
1.

Microsoft. (2022, 1 Jan). *Dependency injection in .NET*. [https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection) [↩](#user-content-fnref-1) [↩2](#user-content-fnref-1-2)
2.

Microsoft. (2021, 10 Jan). *Extension Methods (C# Programming Guide)*. [https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods) [↩](#user-content-fnref-2)
