<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/rest-api-client (saved 2026-11-25) -->

# Lab 5 Implementing a RESTful API Client

## Objective

At the end of this lab, you should be able to:
- Describe the parts of an API request.
- Explain the difference between synchronous and asynchronous programming.
- Perform asynchronous operations using async and await keywords.
- Submit an HTTP request to an API endpoint to get, create, modify, or delete resources.
- Create a RESTful client.

## Create the RESTful API Client

In this lab, we will create a RESTful API Client to access the RESTful Service created in the previous lab. You may have used a web-based client using JavaScript to submit requests to a RESTful API, using C# the process is similar.

![](images/rest-api-637027dfb80e4cf54bf695dcd9dae2e8.png)

### Design

We will create the **RestApi.Client** project. The RestApi project will contain the controllers for the API and provide access to the Business Layer

![](images/class-diagram-267d0a5742f0995c9fd96ec9c9f5205f.png)

### The HTTP Request

Any time you want to query the RESTful API you need to create and submit an HTTP request

The parts of the request include:
- **Endpoint** - (or route) is the URL used for the HTTP. Each API request has its own endpoint that maps to the controller methods we created in the previous lab. For example, [http://localhost:5000/api/artist](http://localhost:5000/api/artist).
- **HTTP Method **- the HTTP methods GET, POST, PUSH and DELETE – correspond to read, create, update, and delete actions of the API.
- **HTTP Headers** - contain information indicating the format or content type of the request and response.
- **Data** - A REST API request also requires data, usually in JSON, either submitted or returned in the response.

### Setup the RestApiClient Project
1.

Right-click on the solution and add a new **C# Class Library**, ensure you have the project template that targets .NET or .NET Standard selected (same as the previous lab).
2.

Give the project the name **RestApi.Client **.
3.

Ensure that **.NET 10** is selected.

### Import the NuGet Packages
1. Right-click on the **RestApiClient** project and select the **Manage NuGet Packages** option
2. Search for the **Microsoft.Extensions.DependencyInjection.Abstractions** package and install the latest version.
3. Search for the **Microsoft.Extensions.Http** package and install the latest version.
4. Search for the **Newtonsoft.Json** package and install the latest version.

### Add the Model Project Reference
1.

Right-click on the **RestApi.Client** project and select the **Add > Project References** option.
2.

Select the **Models** projects.

## Asynchronous Programming

So far, we have used synchronous programming methods where the code is executed line by line, much like a queue. Each line of code must finish before moving to the next line. This is easy to manage, but for tasks that take a longer time to complete the program is blocked until the request finishes. For a Windows application, the main thread would appear to freeze, and the application would not respond. So, if you have any I/O-bound process (such as requesting data from a network, accessing a database, or reading and writing to a file system), you'll want to utilise asynchronous programming.
 For an analogy, you can think of it as cooking breakfast
1. Pour a cup of coffee.
2. Heat up a pan, then fry two eggs.
3. Fry three slices of bacon.
4. Toast two pieces of bread.
5. Add butter and jam to the toast.
6. Pour a glass of orange juice. [1](#user-content-fn-1)

If you completed these tasks **synchronously** you would complete each task before starting the next. If you have experience with cooking, you'd execute those instructions **asynchronously**. You'd start warming the pan for eggs, then start the bacon. You'd put the bread in the toaster, then start the eggs. At each step of the process, you'd start a task, and then turn your attention to tasks that are ready for your attention.[1](#user-content-fn-1)

> **TIP:**
>
> Watch the video discussing the example - [*Introduction To Async, Await, And Tasks*](https://learn.microsoft.com/en-us/shows/c-advanced/introduction-to-async-await-and-tasks--c-advanced-5-of-8) code samples can be found in the article *[Asynchronous programming with async and await](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-scenarios)*.

The core of async programming is the `Task` and `Task<T>` objects, which model asynchronous operations. They are supported by the `async` and `await` keywords. [2](#user-content-fn-2)

The model is fairly simple in most cases:
- For I/O-bound code, you await an operation that returns a `Task` or `Task<T>` inside of an `async` method. [2](#user-content-fn-2)
- For CPU-bound code, you await an operation that is started on a background thread with the [Task.Run](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.run) method. [2](#user-content-fn-2)

### IO-bound example

You may need to download a resource from a website or RESTful API. The `GetDotNet()` method runs synchronously until it reaches its first `await` expression, at which point the method is suspended until the awaited task is complete; in this case, the webpage is retrieved.

```csharp
private readonly HttpClient _httpClient = new HttpClient();

public async Task<string> GetDotNet()
{
    // The await operator suspends the GetDotNet() method, returning control to its caller.
    // This is what allows the app to be responsive and not block the UI thread.
    var html = await _httpClient.GetStringAsync("https://dotnetfoundation.org");

    return html;
}
```

### CPU-bound example: Perform a calculation for a game

Say you're writing an application where you need to perform a complicated calculation that takes time. Performing the calculation can be expensive, and doing it on the UI thread would make the application appear to pause as the calculation is performed. [2](#user-content-fn-2)

The best way to handle this is to start a background thread, which does the work using `Task.Run`, and await its result using `await`. This allows the UI to feel smooth as the work is being done. [2](#user-content-fn-2)

```csharp
private Result CalculateInterest()
{
    // Calculation takes time to complete
}

calculateButton.Clicked += async (o, e) =>
{
    // This line will yield control to the UI while CalculateInterest()
    // performs its work. The UI thread is free to perform other work.
    var result = await Task.Run(() => CalculateTotal());
    DisplayTotal(result);
};
```

### Key Points
- The application needs to be written in a way that it can continue while the asynchronous task can run in the background.
- Async code can be used for both I/O-bound and CPU-bound code, but differently for each scenario.
- Async code uses `Task<T>` and `Task`, which are constructs used to model work being done in the background.
- The `async` keyword turns a method into an async method, which allows you to use the `await` keyword in its body.
- When the `await` keyword is applied, it suspends the calling method and yields control back to its caller until the awaited task is complete.
- `await` can only be used inside an async method. [2](#user-content-fn-2)

## Create the API Configuration

Create a class to hold the configuration details for the client to connect to the API.

Include a field for the base URL and optionally additional settings you may want to configure such as the `HttpClient` request timeout.

```csharp
public class ApiConfiguration : IApiConfiguration
{
    /// <summary>
    /// The url of the REST service
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// The timeout in seconds for a http request
    /// </summary>
    public int Timeout {  get ; set; }

    public ApiConfiguration()
    {
        Timeout = 60;
    }
}
```

Extract the interface.

## Create the Client

We will create a client to access each controller in the REST API. We will use an abstract base class as many of the calls to the API are similar and we can reuse the same code.

```csharp
public abstract class ClientBase : IDisposable
{
    private readonly IApiConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private bool _disposed;

    public IApiConfiguration Configuration { get => _configuration; }

    protected HttpClient Client { get => _httpClient; }

    public ClientBase(IApiConfiguration configuration, HttpClient httpClient)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(configuration.Timeout);
        _httpClient.BaseAddress = new Uri(configuration.Url);
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to
    /// release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing) { Client.Dispose(); }
        }
        _disposed = true;
    }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources
    /// related to the context.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
```

**Line 9** the constructor takes an `IApiConfiguration` and `HttpClient` as dependencies. The API configuration will be passed from a configuration file and for the `HttpClient` we will use the **HttpClientFactory** dependency injection provider to create and manage the lifetime of the `HttpClient`.

**Lines 15 - 16** configure the `HttpClient` using the configuration values, the base address to the REST API is set for the HTTP requests.

### Add a GetAsync Method

Add a generic async method to submit an HTTP GET request to the REST API. The `GetAsync` method can be used for any GET request returning one or more items.

```csharp
protected async Task<T> GetAsync<T>(string path)
{
    var response = await Client.GetAsync(path);
    var content = await response.Content.ReadAsStringAsync();

    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        return default;
    }

    if (response.IsSuccessStatusCode)
    {
        var settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.All,
            NullValueHandling = NullValueHandling.Ignore
        };
        return JsonConvert.DeserializeObject<T>(content, settings);
    }
    else
    {
        throw new Exception(content);
    }
}
```

**Line 1** the method signature requires the generic type `T` to be specified to indicate the type of objects to be deserialised and returned i.e. `GetAsync<ArtistModel>("/api/artist/{id}")`.

**Line 3** the `HttpClient` submits a GET request for the `path`, at this point the method is suspended until the awaited task is completed.

**Line 4** reads the response content — either the JSON or an error message.

**Lines 6-9** check for a `404 Not Found` response and return `default` (which is `null` for reference types). This is consistent with the business layer where `Get` returns `null` when a record does not exist.

**Lines 11-17** deserialise the JSON response if the status code is successful. The `TypeNameHandling.All` setting is required for the `IList<IWorkModel>` list in the artist model and `NullValueHandling.Ignore` excludes null properties from the JSON.

**Line 21** throws an exception for any other non-success response, such as a server error.

### Add an AddAsync Method

Add an async method to submit an HTTP POST request to the REST API. The AddAsync method can be used for any POST request returning the ID of the item that was added.

```csharp
protected async Task<int> AddAsync(string path, object model)
{
    var settings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.All,
        NullValueHandling = NullValueHandling.Ignore
    };
    var json = JsonConvert.SerializeObject(model, settings);
    var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
    var response = await Client.PostAsync(path, jsonContent);
    var content = await response.Content.ReadAsStringAsync();
    if (response.IsSuccessStatusCode)
    {
        return Convert.ToInt32(content);
    }
    else
    {
        throw new Exception(content);
    }
}
```

**Lines 3 - 7** set the serialisation settings, as before the `TypeNameHandling.All` setting includes the type of required for the `IList<IWorkModel>` list in the artist model. The other setting `NullValueHandling.Ignore` is required to ignore properties that have null values and exclude them from the resulting JSON

**Line 8** does the serialisation.

**Line 9** creates the content that will be sent in the request, to send JSON you need to specify **UTF8** and the **application/json** content type.

**Line 10** the `HttpClient` submits the POST request, at this point, the method is suspended until the awaited task is completed.

**Line 12** checks if the response code is successful.

**Line 14** returns the ID of the new model.

**Line 18** throws an error if the response code was not successful, the content may contain details of what is wrong.

### Add an UpdateAsync Method

Add an async method to submit an HTTP PUT request to the REST API. The UpdateAsync method can be used for any PUT request returning the ID of the item that was updated.

```csharp
protected async Task<int?> UpdateAsync(string path, object model)
{
    var settings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.All,
        NullValueHandling = NullValueHandling.Ignore
    };
    var json = JsonConvert.SerializeObject(model, settings);
    var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
    var response = await Client.PutAsync(path, jsonContent);
    var content = await response.Content.ReadAsStringAsync();

    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        return null;
    }

    if (response.IsSuccessStatusCode)
    {
        return Convert.ToInt32(content);
    }
    else
    {
        throw new Exception(content);
    }
}
```

**Lines 3-7** set the serialisation settings. `TypeNameHandling.All` is required for the `IList<IWorkModel>` list in the artist model and `NullValueHandling.Ignore` excludes null properties from the JSON.

**Line 8** serialises the model to JSON.

**Line 9** creates the request content, specifying **UTF8** encoding and the **application/json** content type.

**Line 10** the `HttpClient` submits the PUT request and the method is suspended until the awaited task is completed.

**Lines 13-16** check for a `404 Not Found` response and return `null`, consistent with the business layer where `Update` returns `null` when the record does not exist.

**Line 20** returns the ID of the updated model on success.

**Line 24** throws an exception for any other non-success response.

### Add a DeleteAsync Method

Add an async method to submit an HTTP DELETE request to the REST API. The method returns `true` if the delete was successful (`204 No Content`) or `false` if the record was not found (`404 Not Found`).

```csharp
protected async Task<bool> DeleteAsync(string path)
{
    var response = await Client.DeleteAsync(path);
    return response.IsSuccessStatusCode;
}
```

## Create the ArtistClient

Create a new `ArtistClient` inheriting from the `ClientBase` class.

Create a method to get, list, add, update and delete artists from the REST API. Use the protected methods from the base class.

> **INFO:**
>
> The path needs to correspond to the related path to the corresponding REST API controller.

```csharp
public class ArtistClient : ClientBase
{
    public ArtistClient(IApiConfiguration configuration, HttpClient httpClient) : base(configuration, httpClient)
    {

    }

    public async Task<ArtistModel> GetAsync(int id)
    {
        return await GetAsync<ArtistModel>($"/api/artist/{id}");
    }

    public async Task<IList<ArtistModel>> ListAsync()
    {
        return await GetAsync<IList<ArtistModel>>("/api/artist");
    }

    public async Task<IList<ArtistListItemModel>> ListNamesAsync()
    {
        return await GetAsync<IList<ArtistListItemModel>>("/api/artist/names");
    }

    public async Task<int> AddAsync(ArtistModel model)
    {
        return await AddAsync("/api/artist", model);
    }

    public async Task<int?> UpdateAsync(ArtistModel model)
    {
        return await UpdateAsync("/api/artist", model);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await DeleteAsync($"/api/artist/{id}");
    }
}
```

Extract the `IArtistCLient` interface.

### Create a Dependency Registration Method for the RestApiClient

The best place to **register** all of the dependencies from the API client including the `ArtistClient`, `PaintingClient`, `PhotographClient` and `SculptureClient` is the **RestApiCient** project.

In the **RestApi.Client** project create a new file called **ServiceProviderExtension.cs**.

Create a [static extension method](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods).

```csharp
public static class ServiceProviderExtension
{
    public static IServiceCollection RegisterClients(this IServiceCollection container)
    {
        container.AddHttpClient();
        container.AddScoped<IArtistClient, ArtistClient>();
        //Uncomment the following if you implemented the remaining clients
        //container.AddScoped<IPaintingClient, PaintingClient>();
        //container.AddScoped<ISculptureService, SculptureClient>();
        //container.AddScoped<IPhotographClient, PhotographClient>();

        return container;
    }
}
```

**Line 5** adds the `HttpClient` to the dependency injection provider.

### Update the ArtistModel

We need to make a fix to the `ArtistModel`.

Changes to .NET 6 require more care around null values requiring them to be specified if they are not nullable objects. We need to add the constructor creating the empty `IWorkModel` list, otherwise, we get an error on the controller deserializing the null collection.

```csharp
public class ArtistModel
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [Required]
    [StringLength(25)]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [StringLength(20)]
    [JsonPropertyName("speciality")]
    public string Speciality { get; set; }

    [StringLength(20)]
    [JsonPropertyName("phone")]
    public string Phone { get; set; }

    [JsonPropertyName("works")]
    public IList<IWorkModel> Works { get; set; }

    public ArtistModel()
    {
        Works = new List<IWorkModel>();
    }
}
```

## Test the Project

Up until now, we have created the Repository and Service objects to test the project. We will now configure the ConsoleApp to run using dependency injection.

### Create a Console Application Class

In the **ConsoleApp** project create a new file called **ConsoleApplication.cs**.

Add the following code, note that to test the client we have `IArtistClient` as a dependency. The `Run()` method will be called from the application entry point. Code to run when your application starts should be put in there.

```csharp
public class ConsoleApplication : IConsoleApplication
{
    private readonly IArtistClient _artistClient;

    public ConsoleApplication(IArtistClient artistClient)
    {
        _artistClient = artistClient;
    }

    public void Run()
    {
		//Add code here that runs

        Console.ReadKey();
    }
}
```

Extract the interface.

### Configure the Console Application Settings

Create a **new file** in the **ConsoleApp** project called `appsettings.json` and add the following JSON
1. Update the path to the location of your database.
2. Update the URL and port to match your REST API.
3. In the Properties Window set **Copy to Output Directory** to **Copy Always** this will copy the settings file to the Debug directory when you run the application.

```json
{
  "ConnectionStrings": {
    "Connection": "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\courses\\SDV701\\Lab-5\\DataAccessLayer\\GalleryDB.mdf;Integrated Security=True"
  },
  "ApiConfiguration": {
    "Url": "http://localhost:5000"
  }
}
```

### Configure the Dependency Injection Provider

In the **ConsoleApp** project open In **Program.cs**

Running the ConsoleApp using dependency injection can be configured using the following code:

```csharp
using ConsoleApp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestApiClient;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

var configuration = builder.Build();

var serviceProvider = new ServiceCollection()
    .Configure<ApiConfiguration>(configuration.GetSection("ApiConfiguration"))
    .AddSingleton<IApiConfiguration>(x => x.GetRequiredService<IOptions<ApiConfiguration>>().Value)
    .AddSingleton<IConsoleApplication, ConsoleApplication>()
    .RegisterClients()
    .BuildServiceProvider();

IServiceScope scope = serviceProvider.CreateScope();
scope.ServiceProvider.GetRequiredService<IConsoleApplication>().Run();

if (serviceProvider is IDisposable)
{
    serviceProvider.Dispose();
}
```

**Lines 7 - 9** loads the app settings file.

**Line 14** configures the `IOptions<ApiConfiguration>` from the app settings file mapping the properties in the configuration section to the `ApiConfiguration` object.

**Line 15** creates the dependency `IApiConfiguration` using the value of the `ApiConfiguration` loaded from the app setting file.

**Line 16** creates the Console application dependency.

**Line 17** registers the clients using the static extension method from the **RestApiCLient** project.

**Line 21** runs the `ConsoleApplicaiton.Run` method starting the **ConsoleApp**.

Run the ConsoleApp to check it works, you should see the Console popup with the prompt.

### Calling the REST API Client

Now we are set up we need to test the REST API client.

Remember the client methods are async methods so we need to call them from a method that is marked as **async**.

Open the **ConsoleApplication** class and create the following method

```csharp
public async void LoadArtists()
{
    Console.WriteLine("Called await _artistClient.GetAsync(1)");
    var artist = await _artistClient.GetAsync(1);
    Console.WriteLine($"GetAsync returned with {artist.Name}");
    Console.WriteLine($"Listing works");
    Console.WriteLine(artist.Name);
    foreach (var work in artist.Works)
    {
        Console.WriteLine(work.Name);
    }
}
```

Update the `Run()` method to call the `LoadArtists` method.

```csharp
public void Run()
{
    Console.WriteLine("Start");
    LoadArtists();
    Console.WriteLine("End");
    Console.ReadKey();
}
```

### Run the Console and RestApi projects

To test the project we need to run both the **ConsoleApp** and **RestApi** projects when we debug.
1. To do this right-click on the **Solution** > **Properties**.
2. Under **Common Properties** > **Startup Project** select **Multiple startup projects.**
3. For both the RestApi and ConsoleApp projects set the **action** to **Start**.
4. Arrange the projects so the RestApi is started first.
5. Click ok to close.

![](images/solution-properties-5ea885c5a48b01d75334de4859556034.png)

Run the application.

> **INFO:**
>
> Test the ConsoleApp and RestApi.
1. Try retrieving an artist from the API and updating it.
2. Try adding a new artist.
3. Try deleting an artist.

## References

## Footnotes
1.

Microsoft. (2021, 28 Oct). *Asynchronous programming with async and await*. [https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/) [↩](#user-content-fnref-1) [↩2](#user-content-fnref-1-2)
2.

Microsoft. (2022, 03 Dec). *Asynchronous programming*. [https://docs.microsoft.com/en-us/dotnet/csharp/async](https://docs.microsoft.com/en-us/dotnet/csharp/async) [↩](#user-content-fnref-2) [↩2](#user-content-fnref-2-2) [↩3](#user-content-fnref-2-3) [↩4](#user-content-fnref-2-4) [↩5](#user-content-fnref-2-5) [↩6](#user-content-fnref-2-6)
