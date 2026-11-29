<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/business-layer (saved 2026-11-25) -->

# Lab 3: Business Layer

## Objective

At the end of this lab, you should be able to:
- Describe the purpose of the Business Layer.
- Create a Business Layer.
- Implement business rules and validation in the Business Layer.
- Separation concerns by isolating your Business Layer from your Controllers and API Infrastructure.
- Implement validation of the Business Models.

## Create the Business Layer

In this lab, we are working on the business layer. The Data Access Layer created in the previous lab separates the data access logic from the application, however, it does not enforce any business rules that may apply. For example, there may be a business rule that an artist can have a maximum of 20 works.

The business layer enforces the real-world business domain model and rules that determine how data can be created, stored, and changed and interacts with the data access layer to store the application data.

![img](images/business-layer-ce892a5641f27a164ae0de1b6a8678c7.png)

### Design

We will create two more projects the **Business Layer** and **Models** projects. The Business Layer project will contain the logic, and the Models project will contain the business models; we will use a separate project so that we can share these models across other projects, such as the Console and WinForms.

![](images/class-diagram-bll-39f460b7a2efe389588ebb234502c639.png)

## Organise the Solution

We will create two more projects the **Business Layer** and **Models** projects in Visual Studio.

![img](images/solution-da6d628b63a36390fad7d5b368946470.png)

### Create the Models Project
1. Right-click on the solution and add a new **C# Class Library**, ensure you have the .NET Standard or .Net Core project template selected (same as the previous lab).
2. Give the project the name **Models**.
3. Ensure that **.NET 10** is selected

### Create the Business Layer Project
1. Right-click on the solution and add a new **C# Class Library**, ensure you have the project template that targets .NET or .NET Standard selected (same as the previous lab).
2. Give the project the name **BusinessLayer**.
3. Ensure that **.NET 10** is selected

#### Add the Project Reference
1.

Right-click on the **BusinessLayer** project and select the **Add > Project References** option.
2.

Select the **Models** and **DataAccessLayer** projects as shown below. This will allow you to use the classes in the **BusinessLayer** project.

![](images/references-c1e100a3a6add1745ca76c90fc0ea34c.png)

#### Import the AutoMapper NuGet Package

[AutoMapper](https://automapper.org/) is a library built to map one object to another. We will use this to map the business objects to the entity models.
1. Right-click on the **BusinessLayer** project and select the **Manage NuGet Packages** option
2. Search for the **AutoMapper** package and install the latest stable version, as shown below. The version was 13.0.1 when the tutorial was written; it will likely be a newer version.

![](images/automapper-d4a86d261e522c0317320b8a9dc202a3.png)

## Create the Business Models

The business models we create in the shared Models project will replace the business domain in the existing application. The classes should be similar to those in the class diagram of the existing WinForm application.

At this point, you may be asking; why am I creating more classes that look like the entity models in the data access layer?

There are a number of reasons:
- The business models represent the business domain; they may have a different structure that doesn't directly mirror the entity data models or the structure in the database.
- The data integrity enforced by the database may not implement all the required business rules and validation.
- To isolate the dependencies of the data layer, above the business layer, we want to remove references to the database or the Entity Framework.

![](images/class-diagram-5637bb9bd866a390f950846b82d5b3a8.png)

### Create an Artist Model

Create a new class in the **Models** project called **ArtistModel** and update the code with the following:

```csharp
public class ArtistModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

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

Fix any usings that are missing. It won't compile yet as we need to add the `WorkModel`.

**Line 20** the `IWorkModel` interface is used rather than a `WorkModel` class. By using the interface here we can have a list of the artist's works consisting of the child's types that implement `IWorkModel` being either `PaintModel`, `PhotographModel` or `SculptureModel` rather than `WorkModel`. This is more useful than having a list of `WorkModel` objects, as we would not be able to determine what type of work they were or the additional properties of each child.

**Lines 3, 6,7, 11, 12, 15,16 and 18** are [data annotations](https://docs.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations) such as `[StringLength(20)]`. These data annotations define metadata and can be used for the validation of the business model. In the example above, the Name of the Artist is required and cannot be more than 25 characters; this should relate to the limit in the database, i.e. the artist name column in the database is limited to 25 characters and is not null.

The `JsonPropertyName` attribute is used when the object is serialised to JSON and specifies the name part of the name/value pairs.

> **INFO:**
>
> Investigate the [data annotations namespace](https://docs.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations) and discover the different types of attributes that can be used.

> **INFO:**
>
> You may have noticed the validation attributes inherit from `System.ComponentModel.DataAnnotations.ValidationAttribute` . Validation attributes are extensible; you can create your own.
> Are there validation options missing from the classes found in the [data annotations namespace](https://docs.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations)?

### Create a Work Model

Create a new class in the **Models** project called **WorkModel** and update the code with the following:

```csharp
public class WorkModel
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("artistId")]
	public int ArtistId
	{ get; set; }

	[Required]
	[StringLength(25)]
	[JsonPropertyName("name")]
	public string Name { get; set; }

	[Required]
	[JsonPropertyName("date")]
	public DateTime Date { get; set; }

	[Required]
	[JsonPropertyName("value")]
	public decimal Value { get; set; }
}
```

Use the quick actions and refactoring to **extract** the [interface](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) `IWorkModel` .

Fix any usings that are missing.

Compile and resolve any errors.

### Create the remaining models

Create the remaining `PaintingModel`, `PhotographModel` and `SculptureModel` classes and create the required properties, for example, add the width, height and type properties for the `PaintingModel` class. Ensure the classes inherit from the `WorkModel` class as shown below.

```csharp
public class PaintingModel : WorkModel
{
    //Create the required properties for the class
}
```

## Create the Business Services

The business service classes will contain the business logic and interact with the data access layer by validating and mapping the business models to the entity models passed to the data access layer. [1](#user-content-fn-1)

In a simple application, it may appear that the service class is just a direct mapping of the CRUD in the Repository class; however, the service classes will interact with the `UnitOfWork` class and one or more of the repositories.

For example, in the case of an e-commerce application, the order service method could take the following actions:
1. Validate the order model properties i.e. an order must have a customer and order items.
2. Check the available stock levels of each order item.
3. Decrement the stock levels of each order item.
4. Place the order by adding the order to the order repository.
5. Triggering the email service to send a notification.

### Create an Artist Service

#### Class and Constructor

Create a new class in the **BusinessLayer** project called **ArtistService**.

Create a **constructer** using the dependency injection pattern to pass an `IUnitOfWork` object.

```csharp
public class ArtistService
{
    private readonly IUnitOfWork _unitOfWork;

    public ArtistService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
}
```

#### Get Method

Create a **Get** method to return an `ArtistModel` using the following code.

```csharp
public ArtistModel Get(int id)
{
    var artist = _unitOfWork.ArtistRepository.Get(id);

    if (artist == null)
    {
        return null;
    }

    var config = new MapperConfiguration(cfg =>
    {
        cfg.CreateMap<Artist, ArtistModel>();
        cfg.CreateMap<Sculpture, SculptureModel>();
        cfg.CreateMap<Painting, PaintingModel>();
        cfg.CreateMap<Photograph, PhotographModel>();
        cfg.CreateMap<Sculpture, IWorkModel>().As<SculptureModel>();
        cfg.CreateMap<Painting, IWorkModel>().As<PaintingModel>();
        cfg.CreateMap<Photograph, IWorkModel>().As<PhotographModel>();
    }, new NullLoggerFactory());

    IMapper mapper = new Mapper(config);

    var model = new ArtistModel();

    mapper.Map(artist, model);

    return model;
}
```

**Line 3** the artist is retrieved using the repository.

**Lines 5-8** check if the artist exists. If the repository returns `null` the method returns `null` immediately rather than attempting to map a non-existent entity.

**Lines 10-19** create the AutoMapper configuration for the classes that map to other classes. The first mapping `cfg.CreateMap<Artist, ArtistModel>();` configures `Artist` to map to `ArtistModel` and the second maps `Sculpture` to `SculptureModel` and so on. The last three enable the mapping of the `IWorkModel` items. By default, AutoMapper will map the properties in the objects that have the same names, so if your business models and entity models have the same properties nothing further is required.

**Line 21** creates the mapping object.

**Line 23** creates the artist model object that the artist will be mapped to.

**Line 25** does the mapping populating the model.

> **INFO:**
>
> Look over the [Getting Started Guide](https://docs.automapper.org/en/latest/Getting-started.html) to get an overview of how AutoMapper works.

#### Add Method

Create an **Add** method to add an `ArtistModel` using the following code.

```csharp
public int Add(ArtistModel model)
{
    //TODO Validate the artist model

    var config = new MapperConfiguration(
        cfg => cfg.CreateMap<ArtistModel,
        Artist>().ForMember(x => x.Works, opt => opt.Ignore()),
        new NullLoggerFactory());

    IMapper mapper = new Mapper(config);

    var data = new Artist();

    mapper.Map(model, data);

    _unitOfWork.ArtistRepository.Add(data);
    _unitOfWork.Save();

    return data.Id;
}
```

**Line 3** the artist model should be validated here.

**Line 6 and 7** create the configuration mapping `ArtistModel` to `Artist` , note that this is the other way round to the Get method. The `model.Works` property is also ignored as in this case we are only adding the artist.

**Line 13** maps the mode to the entity

**Line 16** adds the entity to the Entity Framework context

**Line 17** calls the save method causing the addition to be persisted to the database.

**Line 20** returns the ID of the newly added artist.

#### Update Method

Create an **Update** method to add an `ArtistModel` using the following code.

```csharp
public int? Update(ArtistModel model)
{
    //TODO Validate the artist model

    var data = _unitOfWork.ArtistRepository.Get(model.ID);

    if (data == null)
    {
        return null;
    }

    var config = new MapperConfiguration(
        cfg => cfg.CreateMap<ArtistModel,
        Artist>().ForMember(x => x.Works, opt => opt.Ignore()),
        new NullLoggerFactory());

    IMapper mapper = new Mapper(config);

    mapper.Map(model, data);

    _unitOfWork.ArtistRepository.Update(data);
    _unitOfWork.Save();

    return data.Id;
}
```

**Line 3** the artist model should be validated here as for the Add method.

**Line 5** the existing artist is retrieved from the repository first, before any mapping is attempted.

**Lines 7-10** check if the artist exists. If not, `null` is returned. The return type `int?` (nullable int) allows the method to signal to the caller that the record was not found.

**Line 18** the artist model is mapped to the retrieved entity.

**Line 23** returns the ID of the updated artist.

#### Delete Method

Create a **Delete** method using the following code.

```csharp
public bool Delete(int id)
{
    var artist = _unitOfWork.ArtistRepository.Get(id);

    if (artist == null)
    {
        return false;
    }

    _unitOfWork.ArtistRepository.Delete(artist);
    _unitOfWork.Save();

    return true;
}
```

**Lines 3-7** check whether the artist exists before attempting to delete. If the artist is not found, the method returns `false` so the caller knows the record did not exist.

**Line 10** passes the retrieved entity to the repository's Delete method.

**Line 13** returns `true` to confirm the deletion was successful.

**NOTE**: In a real-world application you would also check at this point whether the current user has permission to delete the artist.

#### List Method

Create a **List** method using the following code.

```csharp
public IList<ArtistModel> List()
{
    var artists = _unitOfWork.ArtistRepository.List();

    var config = new MapperConfiguration(cfg =>
    {
        cfg.CreateMap<Artist, ArtistModel>();
        cfg.CreateMap<Sculpture, SculptureModel>();
        cfg.CreateMap<Painting, PaintingModel>();
        cfg.CreateMap<Photograph, PhotographModel>();
        cfg.CreateMap<Sculpture, IWorkModel>().As<SculptureModel>();
        cfg.CreateMap<Painting, IWorkModel>().As<PaintingModel>();
        cfg.CreateMap<Photograph, IWorkModel>().As<PhotographModel>();
    }, new NullLoggerFactory());

    IMapper mapper = new Mapper(config);

    var models = new List<ArtistModel>();

    mapper.Map(artists, models);

    return models;
}
```

#### ListNames Method

Create a **ListNames **method using the following code.

```csharp
public IEnumerable ListNames()
{
    return _unitOfWork.ArtistRepository.ListNames();
}
```

#### Extract the interface

Use the quick actions and refactoring to extract the [interface](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) `IArtistService` .

Fix any usings that are missing.

Compile and resolve any errors.

### Create a Painting Service

#### Class and Constructor

Create a new class in the **BusinessLayer** project called **PaintingService**.

Create a **constructer** using the dependency injection pattern to pass an `IUnitOfWork` object.

```csharp
public class PaintingService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaintingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
}
```

#### Get, Add, Update, Delete, Methods

Replicate the Get, Add, Update, and Delete methods as completed for the `ArtistService` replacing Artist references with Painting. Remember to include the same exist checks — `Get` and `Update` should return `null` if the record is not found, and `Delete` should return `bool`.

#### List Method

As we build up the business layer, we may want to add additional methods to the Repository.

Create a **List** method using the following code.

```csharp
public IList<PaintingModel> List(int artistId)
{
    var paintings = UnitOfWork.WorkRepository.List<Painting>(artistId);

    var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Painting, PaintingModel>();
        }, new NullLoggerFactory());

    IMapper mapper = new Mapper(config, new NullLoggerFactory());

    var models = new List<PaintingModel>();

    mapper.Map(paintings, models);

    return models;
}
```

**Line 3** uses a new generic method `List<T>(artistID)` in the `WorkRepository` you will need to add this so that a list of paintings for an artist can be returned.

#### Update the WorkRepository

Locate the **WorkRepository** class in the **DataAccessLayer** project and create a generic List method as follows:

```csharp
public virtual IEnumerable<T> List<T>(int artistID)
{
    //Filter by the artist and specified type i.e. Painting
    return All.Where(a=>a.ArtistID == artistID)
        .OfType<T>()
        .ToList();
}
```

**Line 1** the `T` is a placeholder for the type passed to the method allowing us to use the `OfType<T>()` method on **line 5** to filter the LINQ query.

**Line 4** filters the list by the specified artist ID.

Also, remember to update the `IWorkRespostory` interface.

#### Extract the interface

Use the quick actions and refactoring to extract the [interface](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) `IPaintingService` .

Fix any usings that are missing.

Compile and resolve any errors.

### Create the remaining services

Create the remaining `PhotographService` and `SculptureService` classes replicating the process followed for the `PaintingService`.

Compile at regular points and fix any errors.

### Adding Validation

When the business models were created we added data annotations that can be used for validation. These attributes can be used for validation.

> **INFO:**
>
> If you were solely using the REST API we may choose to forgo the separation of the business and API controllers and implement the business logic in the API controllers.

#### Create a Model Validator

In the **BusinessLayer** project create a new `ModelValidator` class using the code below.

```csharp
internal class ModelValidator
{
    /// <summary>
    /// List of validation errors from the last validation
    /// </summary>
    public ICollection<ValidationResult> Errors { get; }

    public ModelValidator()
    {
        Errors = new List<ValidationResult>();
    }

    public bool Validate(object model)
    {
        Errors.Clear();

        var context = new ValidationContext(model, null, null);

        return Validator.TryValidateObject(model, context, Errors, true);
    }
}
```

Add the `System.ComponentModel.DataAnnotations` using

**Line 6** is the collection of errors that can be accessed to produce some sort of message to the user.

**Line 19** validates the model and populated the error collection if the model is not valid.

#### Create a Model Validation Exception class

As a best practice, we should push up the errors to the layer above so that it can manage how the error is handled. To do this we will throw an error and pass through the list of errors.

In the **BusinessLayer** project create a new `ModelValidationException` class using the code below. The class inherits from the Exception class.

```csharp
public class ModelValidationException : Exception
{
    public ICollection<ValidationResult> Errors { get; }

    public ModelValidationException()
    {
    }

    public ModelValidationException(string message, ICollection<ValidationResult> errors): base(message)
    {
        Errors = errors;
    }
}
```

**Line 9** defines a constructor that accepts the list of errors that can be used by the class calling the business layer method.

#### Validating a Model

A model can be validated by throwing an error if the model is not valid.

```csharp
var modelValidator = new ModelValidator();
if (!modelValidator.Validate(model))
{
	throw new ModelValidationException($"{nameof(model)} is invalid", modelValidator.Errors);
}
```

You can add this code to your Add and Update methods to validate the model.

Or alternatively, create an abstract base service class and create a `Validate(object model)` method that can be reused across each of the service implementations, similar to the abstract Repository class. It would make sense to move the `UnitOfWork` property to the base class.

```csharp
public abstract class ServiceBase
{
    protected IUnitOfWork UnitOfWork { get; private set; }

    public ServiceBase(IUnitOfWork unitOfWork)
    {
        UnitOfWork = unitOfWork;
    }

    protected virtual bool Validate(object model)
    {
        //Validate the model here
    }
}
```

## Test the Business Layer class in the Console Application
1.

Configure the Console application project so it references the **BusinessLayer** project
2.

Update the Console App to get the list of artist names using the `ArtistService` class and print them to the console.
3.

Experiment with other methods.
4.

Test the validation method if you have added it.
5.

Compile and run the app

## In the next tutorial

In the following tutorial, we will create a REST API service that uses the business layer.

## References

## Footnotes
1.

Walther, S. (2020, 2 Feb). *Validating with a Service Layer (C#)*. [https://docs.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/models-data/validating-with-a-service-layer-cs](https://docs.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/models-data/validating-with-a-service-layer-cs) [↩](#user-content-fnref-1)
