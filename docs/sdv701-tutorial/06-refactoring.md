<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/refactoring (saved 2026-11-25) -->

# Lab 6 - Refactoring - Updating the WinForm App

## Objective

At the end of this lab, you should be able to:
- Learn strategies to maintain, change, and improve legacy code
- Manage changes to legacy code
- Make changes without breaking existing code
- Break dependencies using design patterns

In this lab, we will update the WinForms to become a client application and consume the REST API service using the RESTful API Client as we did in the example console application.

## Overview

At this point, we have:
1. A WinForms application that serialises the artists and work to a file
2. A Data Access Layer that interacts with a database using the Entity Framework
3. A Business Layer that maps the business objects to entity objects and interacts with the Data Access Layer to persist the data.
4. Shared business models are used to interact with the Business Layer and REST Service.
5. A REST API Service that interacts with the business layer
6. A REST API Client that interacts with the REST API Service.

The next step is to refactor the WinForms application to use the RESTful API Client and Models projects to persist the application data.

## Layers and Tiers

Looking at the layers and tiers we can see where each of the projects fits in.

![](images/layers-7d76ffaa5e1b3593a68a8a3445cd5ba6.png)

## Reconfigure the WinForm Project

In the WinForm project we have business classes for Artist and the Work subclasses Painting, Photograph and Sculpture. We will refactor the project to use the classes from the Model's project.

### Add the Project References
1.

Right-click on the **WinForm** project and select the **Add > Project References** option.
2.

Select the **Models** and **RestApiClient** projects.

### Import the NuGet Packages
1. Right-click on the **WinForm** project and select the **Manage NuGet Packages** option
2. Search for the **Microsoft.Extensions.Configuration** package and install the latest version.
3. Search for the **Microsoft.Extensions.Configuration.Json** package and install the latest version.
4. Search for the **Microsoft.Extensions.Configuration.Binder** package and install the latest version.

## Refactoring

Think back to the first lab, di you make a list of areas in this program that are not working well and need fixing?

### Code smells

Some member variables are public and other classes can use the internal fields and methods of another class. This is the **inappropriate intimacy** code spell. Refactor the variables by clicking on the variable and using the keyboard shortcut **CTRL + .** select **Encapsulate Field (still use field)**.

The private variables do not meet the C# Style Guide and are not prefixed with an underscore, Use right-click, Rename to automate this process **CTRL +R +R**.

If you have made all of the variables private you will find the program is broken after these changes, as many variables are inaccessible due to their protection level.

### Update the WorkForm

Looking at the code these are the `SetDetails` and `GetDetails` methods. Apart from not working both appear to have very **long parameter lists**, this is another code smell. Instead of passing a list of data from another object as parameters, pass the object itself to the method, by using **preserve whole object** refactoring.

Start with the `SetDetails` methods from the `WorkForm`, `PaintingForm`, `PhotographForm` and `SculptureForm`. This method sets the values of the form.

Find each method and replace the long parameter list with an appropriate object, for example, In `WorkForm` use a Work class as a parameter rather than the list of variables and create a private variable to store the reference.

```csharp
Work _work;

public void SetDetails(Work work)
{
    _work = work;
    name.Text = work.Name;
    created.Value = work.Date;
    value.Text = Convert.ToString(work.Value);
}
```

In the `PhotographForm` class, you can pass the `Photograph` object to the base class as it inherits from the `Work` class.

```csharp
private Photograph _photograph;

public void SetDetails(Photograph photograph)
{
    _photograph = photograph;

    base.SetDetails(photograph);
    width.Text = Convert.ToString(photograph.Width);
    height.Text = Convert.ToString(photograph.Height);
    type.Text = photograph.Type;
}
```

**Line 7** the photograph object is passed to the method of the base class, as the `Photograph` class inherits from the `Work` class there is no need to cast the object.

Next, we will update the `GetDetails` methods to get the values from the form UI and set the values of the object as follows.

```csharp
public override void GetDetails()
{
    base.GetDetails();
    _painting.Width = Convert.ToSingle(width.Text);
    _painting.Height = Convert.ToSingle(height.Text);
    _painting.Type = type.Text;
}
```

Compile and fix any errors

Test the application and ensure it is working.

Next look at the `ArtistForm` we have a similar problem with the `SetDetails` and `GetDetails` methods. In this case, there is a list of values that pass the artist's details, the worklist, sort order and artist lists. When we introduce the REST API we will need to make further changes to how this works.

### Update the ArtistForm

Apply the same pattern to the `ArtistForm` , this class has a few more parameters which we will leave for the moment.

```csharp
public void SetDetails(Artist artist, byte sortOrder, WorkList workList, ArtistList artistList)
{
    _artist = artist;

    name.Text = artist.Name;
    speciality.Text = artist.Speciality;
    phone.Text = artist.Phone;
    artists = artistList;
    works = workList;
    sortOrder = sortOrder;
    UpdateDisplay();
}
```

Next, we will update the `GetDetails` methods to get the values from the form UI and set the values of the object as follows.

```csharp
public void GetDetails(ref byte sortOrder)
{
    _artist.Name = name.Text;
    _artist.Speciality = speciality.Text;
    _artist.Phone = phone.Text;
    sortOrder = this.sortOrder;
}
```

Compile and fix any errors

It is important to make small changes and compile and test the application as you go.

Test the application and ensure it is working.

### Integrate the REST API

#### Configuration Settings

Copy the `appsettings.json` file from the **ConsoleApp project** to the **WinForm project**.

The file contents should look similar to the following.

```json
{
  "ConnectionStrings": {
    "Connection": "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\courses\\SDV701\\Lab-6\\DataAccessLayer\\GalleryDB.mdf;Integrated Security=True"
  },
  "ApiConfiguration": {
    "Url": "http://localhost:5000"
  }
}
```

Open the `Program.cs` file and add the code; we will use dependency injection.

```csharp
static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

        var configuration = builder.Build();

        var apiConfiguration = configuration.GetSection("ApiConfiguration").Get<ApiConfiguration>();

        var services = new ServiceCollection();
        services.AddSingleton<IApiConfiguration>(apiConfiguration);
        services.RegisterClients();
        //Use a singlton, as we will only ever want one MainForm
        services.AddSingleton<MainForm>();
        services.AddTransient<ArtistForm>();
        //Add any further forms here.

        var provider = services.BuildServiceProvider();

        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        Application.Run(provider.GetRequiredService<MainForm>());
    }
}
```

**Line 3** declares the public static variable for the configuration.

**Line 15** reads the API configuration section from the JSON file into an instance of an `ApiConfiguration` class.

**Lines 17-22** set up dependency injection by registering the API configuration and wiring the REST API clients and forms.

Compile and fix any errors

Test the application and ensure it is working.

#### Add the ArtistClient

Open the `MainForm` and update the constructor to instantiate a new `ArtistClient`.

```csharp
private readonly IArtistClient _artistClient;
private readonly IServiceProvider _services;

public MainForm(IArtistClient artistClient, IServiceProvider services)
{
    InitializeComponent();
    _artistClient = artistClient;
    _services = services;
}
```

Create a new async method `LoadArtists()` to retrieve the list of artists from the REST API.

```csharp
private async Task LoadArtists()
{
    var artists = await _artistClient.ListAsync();

    artistList.DataSource = artists;

    valueLabel.Text = artists.Sum(a => a.Works.Sum(w => w.Value)).ToString("C");
}
```

**Line 1** has the `async` modifier in its signature. That signals to the compiler that this method contains an `await` statement; it contains asynchronous operations.

**Line 3** the `await` keyword provides a non-blocking way to start a task and then continue execution when that task completes. Here, the list of the artists is retrieved from the REST API. We use the `ListAsync()` method rather than the `ListNamesAsync()` so we can sum the total value of the works.

**Line 7** uses Linq to compute the sum of the values of the each artist's works and then sums the total values of all artists.

### Next Steps
1. Compile and fix any errors.
2. Configure the `MainForm_Load` method to call the `LoadArtists()` method and remove the `Retrieve()` and `UpdateDisplay()` methods.
3. The `LoadArtists()` method should return a list of the ID and Name of the artists, update the `ValueMember` and `DisplayMember` properties of the artist list box. This will allow you to use the `artistList.SelectedValue` to get the ID while displaying the artist's name in the listbox.
4. Compile and fix any errors.

At this point, we have the Rest Client working in the application. We will need to change the application to use the ID's for the keys in the application and update the remaining forms. We also have a list of the artist models from the shared project.

Continue to integrate the Client API into the application following the same patterns and remove the WinFormApp business classes and replace them with the models from the project.
