<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/web-application (saved 2026-11-25) -->

# Lab 8 Implementing a Web Application

## Objective

At the end of this lab, you should be able to:
- Use the business layer.
- Describe the purpose of the Repository and Unit Of Work patterns.
- Use the MVC design pattern to decouple user interface, data, and application logic
- Create an MVC web application.

In this lab, we will add an MVC Web Application using the existing Data Access Layer, Business Layer and Models projects we have created. Alternatively, you could also use the REST Service to create a JavaScript client-side solution.

MVC is a design pattern used to decouple user interface (view), data (model), and application logic (controller). This pattern helps to achieve separation of concerns. Using this pattern, user requests are routed to a Controller which is responsible for working with the Business Layer and Model to perform user actions and/or retrieve results of queries. The Controller chooses the View to display to the user, provides it with any Model data it requires and returns the HTML to the user.

![](images/mvc-3dcad0c9b3fbd1c9767577c7fbdac644.png)

**NOTE:** This lab is not intended as an in-depth tutorial on MVC or the associated technologies, for a detailed tutorial see [Get started with ASP.NET Core MVC](https://docs.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc).

## Create the WebApp Project

Create a new C# **ASP.NET Web Application (.NET Framework)** project called WebApp
1. Right-click on the solution and add a select **Add** > **New Project**.
2. Enter *Web App* in the search box.
3. Select the **ASP.NET Core Web App (Model-View-Controller)** template and select **Next**.
4. Give the project the name **WebApp**.
5. Ensure that the **Framework** is **.NET 10.0 (Long-term support)**.
6. Untick the **Configure for HTTPS**
7. Select **Create**.

![](images/new-project-8b1b217c9abb594a779d70c59c13c34b.png)

### Test the Web Application

If you set the WebApp as the solution's start-up project, you can press the run button to see a basic website.

### Add the Project References
1.

Right-click on the **WebApp** project and select the **Add > Project References** option.
2.

Select the **Models**, **BusinessLayer** and **DataAccessLayer** projects.

## Configure the Project

### Add the Connection String

The web application will use the business layer and access the database directly rather than using the REST API.

The Data Access Layer created earlier requires a connection to the database.

Update the `appsettings.json` and add the following JSON, updating the path to the location of your database file.

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "Connection": "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\courses\\SDV701\\Lab-7\\DataAccessLayer\\GalleryDB.mdf;Integrated Security=True"
  }
}
```

### Configure the Dependency Injection

In the **WebApp** project open In **Program.cs** and update the file with the static extension registration methods as below

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.RegisterDbContext(builder.Configuration.GetConnectionString("Connection"));
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Lines 4 - 6** call the static extension methods

## Implement the Model View Controller pattern

### Create an Artist View Model

Create a class called `ArtistViewModel` in the Models folder. This is the view model we will populate using the Business Layer. The view model should contain the properties required to display the view and include the business models in this case the list of artists to display.

```csharp
public class ArtistListViewModel
{
    public string Title { get; set; }

    public IList<ArtistModel> Artists { get; set; }
}
```

### Update the Home Controller

Expand the Controllers and Views folders, by default for each Controller you should have a corresponding View folder, for example, HomeController has a Home view folder.

Each View in the folder relates to a method in the Controller that returns a view i.e. Index() returns the view Index.chtml etc… This can be changed but it is the default behaviour.

![](images/controller-view-d4fe430596d1d83d5c1acfc4822a68a9.png)

Open the `HomeController` and add read-only a field for `IAristService _artistService` and update the constructor to pass the service to the controller as a dependency and assign it to the field.

```csharp
private readonly ILogger<HomeController> _logger;
private readonly IArtistService _artistService;

public HomeController(ILogger<HomeController> logger, IArtistService artistService)
{
    _logger = logger;
    _artistService = artistService;
}
```

In the `Index` method create a variable model of the type `ArtistViewModel` and set the title and retrieve the list of artists using the artist service class.

Use the model as a parameter for the View.

```csharp
[HttpPost]
[HttpGet]
public IActionResult Index()
{
    var model = new ArtistListViewModel
    {
        Title = "Art Gallery",
        Search = search,
        Artists = _artistService.List()
    };

    return View(model);
}
```

### Listing Artists

Locate the **Index.cshtm**l file as seen earlier at *Views > Home > Index.cshtml* and edit the file.

Select the contents and replace the contents with the following Razor HTML. The [Razor syntax reference for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor) documentation provides a good overview of the razor syntax.

```html
@model WebApp.Models.ArtistListViewModel
<h1>@Model.Title</h1>
<h2>Current Artists</h2>
<div class="row">
    <div class="col-md-3"><p><strong>Artist</strong></p></div>
    <div class="col-md-3"><p><strong>Speciality</strong></p></div>
</div>
@foreach (var artist in Model.Artists)
{
    <div class="row">
        <div class="col-md-3">
            <p>@artist.Name</p>
        </div>
        <div class="col-md-3">
            <p>@artist.Speciality</p>
        </div>
    </div>
}
```

**Line 1** specifies the type of the Model property used with the view.

**Line 2** prints the value of the title

**Line 9 - 32** repeats for each artist in the list of artists

Set the WebApp as the start-up project and run the app.

Click run, and the web app should pop open in a browser and show the list of artists.

![](images/list-artists-e4aaa0cc35899fa30abe3f39b7630f19.png)

### View an Artist

#### Add a link to view the artist

From here you need to expand on the functionality, such as viewing individual artists and works. From the artist list, we could add a link on the artist's name to click through and view an artist.

Open the **Index.cshtml** view and locate the `foreach` loop and add the `ActionLink` helper as shown below.

```html
@foreach (var artist in Model.Artists)
{
    <div class="row">
        <div class="col-md-3">
            <p>@Html.ActionLink(artist.Name, "Artist", "Home", new { id = artist.ID }, null)</p>
        </div>
        <div class="col-md-3">
            <p>@artist.Speciality</p>
        </div>
        <div class="col-md-3">
            <p>
                @artist.Works.Count
                @if (artist.Works.Count == 1)
                {
                    <text>work</text>
                }
                else
                {
                    <text>works</text>
                }
            </p>
        </div>
    </div>
}
```

**Line 5**: This returns an HTML anchor element for the specified link text and action. In this case, the helper will create a URL that will trigger the `Artist` method of the `HomeController` and pass the selected artist ID.

#### Add a Method to the Controller

Open the `HomeController` and add the Artist method to match the parameters used in the `ActionLink` helper

```c#
[HttpGet]
public IActionResult Artist(int id)
{
    var model = new ArtistViewModel
    {
        Title = "Art Gallery",
        Artist = _artistService.Get(id)
    };

    return View(model);
}
```
