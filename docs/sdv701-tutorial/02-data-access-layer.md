<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/data-access-layer (saved 2026-11-25) -->

# Lab 2: Database Access Layer

## Objective

At the end of this lab, you should be able to:
- Describe the difference between tiers and layers.
- Describe the purpose of the Repository and Unit Of Work patterns.
- Describe the different methods to map inheritance to a database.
- Create Data Access Layer using EntityFramework.
- Implement CRUD using the Repository and Unit Of Work.

## Tiers and Layers

The object of this stage is to organise the project into layers and tiers so that we can re-use as many classes as possible and stay within the Object-Oriented paradigm as much as possible.

The first point to be clear on is the difference between tiers and layers. A well-designed application will have multiple layers with carefully managed dependencies. Those layers could live in a single tier or be split across multiple tiers. A layer is just an organizational concept in an application, while a tier denotes physical separation or at least a design that will allow physical separation if needed. [1](#user-content-fn-1)

![img](images/layers-0ede9bd72aac1513684f98890b0b5985.png)

## Organise the Solution

As we progress through the tutorial we will organise the solution to allow for separate folders projects including the Data Access Layer, Business Layer, Models, RESTful API service, RESTful API client and the WinForms application and alternate client, in this case, an MVC ASP.NET website.

![img](images/projects-5c6631b657cc9a2fd05dc51a5eab2581.png)

### Reorganise the existing ArtGallery Namespace
1. Open the Solution from the previous lab.
2. From the Solution Explorer, rename the **ArtGallery** project to **WinForm**
3. Each project will have its own **Namespace** such as WinForm, DataAccessLayer, BusinessLayer etc..
4. Open one of the existing source files in the **WinForm** project, such as `Program.cs,` and find and replace in the project the `namespace ArtGallery` with `namespace WinForm`
5. **Compile** and find any errors, manually fixing the namespaces
6. Right-click on the project and change the **Startup object** to WinForm.Program - you should see it in the dropdown list.
7. **Recompile** to check you have fixed all the errors.

In a real-world project, we could organise the namespace with the company and project. i.e. `ArtGallery.DataAcessLayer`

The projects should appear in the solution explorer as shown below.

![img](images/solution-9826605827cec299a1159a8fffecdd30.png)

### Create the DataAccessLayer Project
1. Right-click on the solution and add a new **C# Class Library**, ensure you have the .NET Standard or .NET Core project template selected as shown below.
2. Give the project the name **DataAccessLayer**.
3. Ensure that **.NET 10** is selected

![](images/new-project-64be9329598e390732f7572cf7331f76.png)

## Create the Data Access Layer

### Entity Framework

[Entity Framework](https://entityframework.net/) is an ORM (Object-Relational Mapping) made by Microsoft. It maps objects to tables in a database and allows performing CRUD operations without having to write SQL queries. It supports Code First, Database First, Stored Procedure, Transactions.

Using Entity Framework you can map inheritance in your code to the database using one of three techniques:

**[Table per Concrete (TPC)](https://entityframework.net/tpc)** — each concrete class (`Painting`, `Photograph`, `Sculpture`) gets its own table containing all columns, including those inherited from `Work`. There is no table for the abstract base class. Simple to query individual types but duplicates shared columns across tables.

**[Table per Type (TPT)](https://entityframework.net/tpt)** — each class in the hierarchy gets its own table. Shared properties are stored in the base table (`Work`) and subtype properties in separate tables, joined on the primary key. Normalised but requires joins for every query.

**[Table per Hierarchy (TPH)](https://entityframework.net/tph)** — the entire inheritance hierarchy is stored in a single table. A **discriminator column** identifies which subtype each row represents. Nullable columns hold subtype-specific data. Fewer joins and simpler queries, at the cost of nullable columns in the table.

> **INFO:**
>
> In this tutorial we use **TPH** as it is the EF Core default and performs well for read-heavy workloads. You will see the discriminator column `WorkType` configured in `OnModelCreating` later in this lab.

### The Repository and Unit of Work Patterns

We will use Entity Framework Core with a **Database First Approach** to create the Data Access Layer and implement the [Repository](https://www.martinfowler.com/eaaCatalog/repository.html) and [Unit Of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html) patterns. The patterns are intended to create an abstraction layer between the data access layer and the business logic layer of an application. Implementing these patterns can help insulate your application from changes in the database and can facilitate automated unit testing or test-driven development (TDD). [2](#user-content-fn-2)

![](images/unit-of-work-b76e66baa41b4b0065e0c86fb2f13779.png)

> **INFO:**
>
> Review Martin Fowler's articles on the [Repository](https://www.martinfowler.com/eaaCatalog/repository.html) and [Unit Of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html) patterns.

### Import the Entity Framework NuGet Packages

**NuGet** is the package manager for .NET The NuGet client tools in Visual Studio provide the ability to import 3rd party code libraries.

We need to import the required Entity Framework libraries.
1. Right-click on the **DataAccessLayer** project and select the **Manage NuGet Packages** option
2. Search for and install the following required packages
  1. Microsoft.EntityFrameworkCore.SqlServer
  2. Microsoft.EntityFrameworkCore.Design
  3. Microsoft.EntityFrameworkCore.Relational
  4. Microsoft.EntityFrameworkCore.Tools
  5. Microsoft.EntityFrameworkCore.Proxies
  6. Microsoft.EntityFrameworkCore.DynamicLinq

![](images/nuget-f8a7d57a99f9973747391da5221dd510.png)

### Mapping Inheritance using Table Per Hierarchy

In the application, you can see there are Artists that create Paintings, Photographs and Sculptures that are all inherited from the Work type. The business classes highlighted below are currently serialized and stored on the local filesystem and will need to be stored in the database tables. For the tutorial, we will use the **Table Per Hierarchy** (TPH) method to map the objects to the database.

![](images/class-diagram-5637bb9bd866a390f950846b82d5b3a8.png)

### Install the Database System

In the tutorial, we will use LocalDB, a lightweight, minimal-configuration database engine designed for developers. It is part of SQL Server Express and is commonly used for development and testing purposes. Managing LocalDB versions efficiently ensures that applications are compatible with the required database engine.

The LocalDB 2019 is bundled with Visual Studio 2022 and LocalDB 2025 is bundled with Visual Studio 2026. If you have previously installed MS SQL Server Express 2022, you may have installed LocalDB 2022. The different versions of LocalDB use different file formats. Newer database versions are usually compatible with older versions, but not the other way around.

#### Checking Installed LocalDB Versions

To check which versions of LocalDB are installed on your system, open a Command Prompt and run:

```bat
sqllocaldb versions
```

This will list all installed LocalDB versions available on the system.

On my computer I have two versions installed.

Microsoft SQL Server 2022 (16.0.1165.1) Microsoft SQL Server 2025 (17.0.1000.7)

#### Listing Available LocalDB Instances

A LocalDB instance is a named, lightweight SQL Server process that runs in isolation within LocalDB. Each instance functions as an independent SQL Server environment, maintaining its own databases, security settings, and configurations. Instances allow developers to create and manage multiple database environments without affecting other projects or requiring a full SQL Server installation.

To list all available LocalDB instances on your system, use the following command:

```text
sqllocaldb info
```

This will return a list of all LocalDB instances along with their statuses.

By default, LocalDB creates an instance named **MSSQLLocalDB**. This is the default LocalDB instance that is automatically set up when LocalDB is installed. It is commonly used for quick development tasks and testing without needing to manually create an instance. If you have multiple versions of LocalDB it will usually be configured to use the first version of LocalDB you have installed.

#### Creating a New LocalDB Instance

Once a version is installed, create a new LocalDB instance by running:

```bat
sqllocaldb create "MyInstance"
```

To create an instance with a specific version:

```bat
sqllocaldb create "MyInstance" 15.0
```

#### Deleting a LocalDB Instance

If you no longer need a LocalDB instance, remove it using:

```text
sqllocaldb delete "MyInstance"
```

#### Starting and Stopping LocalDB Instances

To start a LocalDB instance:

```bat
sqllocaldb start "MyInstance"
```

To stop a running LocalDB instance

```bat
sqllocaldb stop "MyInstance"
```

#### Using SSMS to Manage the Database

SQL Server Management Studio (SSMS) is a graphical user interface (GUI) tool provided by Microsoft for managing SQL Server databases, including LocalDB instances. It allows users to execute queries, manage databases, configure security settings, and monitor performance in an easy-to-use environment.

##### Connect to LocalDB
- Open SSMS.
- Use `(localdb)\MyInstance` as the server name (or `(localdb)\MSSQLLocalDB` for the default instance).
- Choose Windows Authentication and click **Connect**.

#### Troubleshooting: LocalDB Connection Failure on NVMe Drives

If LocalDB fails to start or connect — particularly on computers with **NVMe SSDs** — you may see errors in the LocalDB error log related to disk sector size.

##### Why This Happens

Modern NVMe drives can report a physical sector size that SQL Server LocalDB does not support. LocalDB only works with **512-byte or 4096-byte** sector sizes — if the NVMe driver reports a larger value, LocalDB will refuse to create or attach database files.

##### Checking the LocalDB Error Log

Find your instance log at:

```text
%LOCALAPPDATA%\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\
```

Open `error.log` and look for sector size or OS error messages to confirm the cause.

##### Applying the Registry Fix

Run the following in an **elevated (Administrator) Command Prompt**, then **restart your computer**:

```bat
REG ADD "HKLM\SYSTEM\CurrentControlSet\Services\stornvme\Parameters\Device" /v "ForcedPhysicalSectorSizeInBytes" /t REG_MULTI_SZ /d "* 4095" /f
```

This tells Windows to report a compatible sector size to LocalDB for NVMe devices.

> **WARNING:**
>
> You must run Command Prompt **as Administrator**. Right-click it in the Start menu and choose **Run as administrator**.

> **INFO:**
>
> [Troubleshoot errors related to system disk sector size](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size?tabs=registry-editor) — Microsoft Docs

### Setup the Database in Visual Studio

#### Setup the Database

LocalDB has different file formats for the 2016, 2019 and 2022 versions, these are not compatible with each other. In Moodle locate the version of the **GalleryDB.mdf** for your version of LocalDB and download the database and move it to the **DataAccessLayer** project folder.

Alternatively, you can configure this in MS SQL Server if you are running it on your computer, depending on the version of SQL Server you may need to change the default settings for the database.

In Visual Studio 2022 Enterprise you can double click on the GalleryDB.mdf to open it in the Server Explorer. If this does not work in your version you will need to add a connection.

#### Add a Connection

Open the *Server Explorer* tab, right-click on Data Connections, select Add Connection... Visual Studio may ask you to install missing packages, go through with the installation process, it will restart VS if needed.

**Data provider** should read **Microsoft SQL Server Database File (SqlClient)** (see screenshot)

![img](images/connection-1-69a08b01461bb20627e796b8d85d0c37.png)

Then browse to the **GalleryDB.mdf** file, accept defaults and click OK.

![img](images/connection-2-60f7f27165e023bda30e02ba72e5738d.png)

#### View the Database in the Server Explorer

The database should now be accessible from the Server Explorer (screenshot). Right-click on any of the tables and select *Show Table Data* to view the sample data in the database.

![](data:image/png;base64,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)

#### Database Entity Relationship Diagram

The GalleryDB should match the Entity Relationship Diagram (ERD) below.

![](images/erd-247a44db3b26c899c8839490d6981585.png)

### Create the Entity Models

In the **DataAccessLayer** project create a folder called Models and new class `Artist.cs` in the the folder.

We will create classes that represent the tables in the database which will be mapped to business classes in our application.

#### SQL to C# Type Mappings

When creating entity classes, each C# property type must match the SQL column type. Entity Framework uses these mappings when reading from and writing to the database.

| SQL Type | C# Type | Notes |
|---|---|---|
| `int` | `int` |  |
| `bigint` | `long` |  |
| `smallint` | `short` |  |
| `tinyint` | `byte` |  |
| `bit` | `bool` |  |
| `decimal(p,s)` / `numeric(p,s)` | `decimal` | Configure precision with `.HasColumnType("decimal(18,2)")` |
| `float` | `double` | SQL `float` is a 64-bit IEEE 754 number |
| `real` | `float` | SQL `real` is a 32-bit IEEE 754 number |
| `nvarchar(n)` / `varchar(n)` | `string` | Configure length with `.HasMaxLength(n)` |
| `nchar(n)` / `char(n)` | `string` | Fixed-length; also mapped to `string` |
| `datetime` / `datetime2` | `DateTime` | Configure with `.HasColumnType("datetime")` |
| `date` | `DateOnly` | Date only, no time component |
| `time` | `TimeOnly` | Time only, no date component |
| `uniqueidentifier` | `Guid` |  |
| `varbinary` / `image` | `byte[]` | Binary data |

For nullable columns, use the nullable version of the C# type (e.g. `double?`, `int?`, `string?`). `string` is already a reference type and is nullable by default unless you enable nullable reference types.

Create an Artist model class as shown below.

```csharp
namespace DataAccessLayer.Models
{
    public partial class Artist
    {
        public Artist()
        {
            Works = new HashSet<Work>();
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Speciality { get; set; }
        public string Phone { get; set; }

        public virtual ICollection<Work> Works { get; set; }
    }
}
```

Create a Work class

```csharp
namespace DataAccessLayer.Models
{
    public abstract class Work
    {
        public int ID { get; set; }
        public int ArtistId { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public decimal Value { get; set; }

        public virtual Artist Artist { get; set; }
    }
}
```

And a Painting class

```c#
namespace DataAccessLayer.Models
{
    public partial class Painting : Work
    {
        public double? Width { get; set; }
        public double? Height { get; set; }
        public string Type { get; set; }
    }
}
```

> **INFO:**
>
> Create the remaining Photograph and Sculpture classes based on the examples

### Create the Context Class

The **Context** class in Entity Framework is a class that derives from [System.Data.Entity.DbContext](https://docs.microsoft.com/en-us/dotnet/api/system.data.entity.dbcontext) An instance of the context class implements the Unit Of Work and Repository patterns, where it can combine multiple changes under a single database transaction.

The context class is used to query or save data to the database. It is also used to configure domain classes, database-related mappings, change tracking settings, caching, and transactions.

For the tutorial, we will create a class implementing the Unit Of Work and Repository patterns specific to our solution.

The `OnModelCreating` method uses Entity Framework Core's **Fluent API**, which is an implementation of the **Builder pattern**. Rather than configuring entities through data annotations on the model classes, the Fluent API uses method chaining on a `ModelBuilder` object to build up the configuration step by step:

```csharp
entity.Property(e => e.Name).IsRequired().HasMaxLength(25);
```

Each method call returns the same builder object, allowing the next configuration call to be chained directly onto it. This continues until the configuration is complete.

> **INFO:**
>
> **Benefits of this approach:**
- **Readable** — configuration reads like a sentence, making intent clear
- **Separation of concerns** — model classes stay clean; all database mapping is centralised in one place
- **Flexible** — supports complex configurations (discriminators, constraints, relationships) that data annotations cannot express

> This same pattern appears throughout .NET — for example, `StringBuilder`, ASP.NET Core's middleware pipeline (`app.UseRouting().UseAuthentication()...`), and LINQ method chains all use the Builder pattern.

Create a class called **ModelContext** and copy the code below:

```csharp
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace DataAccessLayer
{
    public partial class ModelContext : DbContext
    {
        public ModelContext()
        {
        }

        public ModelContext(DbContextOptions<ModelContext> options) : base(options)
        {
        }

        public virtual DbSet<Artist> Artists { get; set; }
        public virtual DbSet<Work> Works { get; set; }
        public virtual DbSet<Painting> Paintings { get; set; }
        public virtual DbSet<Photograph> Photographs { get; set; }
        public virtual DbSet<Sculpture> Sculptures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Artist>(entity =>
            {
                entity.ToTable("Artist");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(25);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Speciality).HasMaxLength(20);
            });

            modelBuilder.Entity<Work>(entity =>
            {
                entity.ToTable("Work");
                entity.HasDiscriminator<int>("WorkType")
                    .HasValue<Work>(0)
                    .HasValue<Painting>(1)
                    .HasValue<Photograph>(2)
                    .HasValue<Sculpture>(3);
                entity.Property(e => e.Date).HasColumnType("datetime");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(25);
                entity.Property(e => e.Value).HasColumnType("decimal(18, 2)");
                entity.HasOne(d => d.Artist)
                    .WithMany(p => p.Works)
                    .HasForeignKey(d => d.ArtistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Work_Artist");
            });

            modelBuilder.Entity<Painting>(entity =>
            {
                entity.ToTable("Work");
                entity.HasDiscriminator<int>("WorkType");
                entity.Property(e => e.Type).HasColumnName("Type").HasMaxLength(15);
                entity.Property(e => e.Width).HasColumnName("Width");
                entity.Property(e => e.Height).HasColumnName("Height");
            });

            modelBuilder.Entity<Photograph>(entity =>
            {
                entity.ToTable("Work");
                entity.Property(e => e.Type).HasColumnName("Type").HasMaxLength(15);
                entity.Property(e => e.Width).HasColumnName("Width");
                entity.Property(e => e.Height).HasColumnName("Height");
            });

            modelBuilder.Entity<Sculpture>(entity =>
            {
                entity.ToTable("Work");
                entity.Property(e => e.Material).HasColumnName("Material").HasMaxLength(15);
                entity.Property(e => e.Weight).HasColumnName("Weight");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
```

> **INFO:**
>
> Inspect the `ModelContext` class and identify the following:
1. How are the entity classes (`Artist`, `Work`, `Painting`, etc.) exposed for querying?
2. In `OnModelCreating`, find where the discriminator column is configured. What values are assigned to each subtype?
3. How does the Fluent API configure the relationship between `Artist` and `Work`?

### Implement the Repository Pattern

The **Repository** pattern mediates between the domain and data mapping using a collection-like interface for accessing domain objects [3](#user-content-fn-4). In our code, the repository class will interact with the database context and the entity data model.

In the book [Patterns of Enterprise Application Architecture](https://www.amazon.com/Patterns-Enterprise-Application-Architecture-Martin/dp/0321127420/), Martin Fowler describes a repository as follows:

> **INFO:**
>
> A repository performs the tasks of an intermediary between the domain model layers and data mapping, acting in a similar way to a set of domain objects in memory. Client objects declaratively build queries and send them to the repositories for answers. Conceptually, a repository encapsulates a set of objects stored in the database and operations that can be performed on them, providing a way that is closer to the persistence layer. Repositories, also, support the purpose of separating, clearly and in one direction, the dependency between the work domain and the data allocation or mapping.

#### Create an abstract Repository class

Create a class `Repository` and add the following code, fix the required using’s. The repository classes provide the basic CRUD operations and additional functionality can be added to the `ArtistRepository` and `WorkRepository` classes as needed.

```csharp
public abstract class Repository
{
    public Repository(DbContext context)
    {
        Context = context;
    }

    protected DbContext Context { get; private set; }
}
```

#### Create the ArtistRepository class

Create a class `ArtistRepository` and replace the stub with the following code, fix the required using’s.

> **NOTE:**
>
> The ArtistRepository class has a single constructor with one parameter, the context. The ArtistRepository class cannot function without the connection to the database and is dependent on the ModelContext class.
> Passing in the dependency in the constructor illustrates the **dependency injection** technique in which an object receives other objects that it depends on, called dependencies when it is created.

```csharp
public class ArtistRepository : Repository
{
    public ArtistRepository(ModelContext context) : base(context)
    {
    }

    /// <summary>
    /// Creates a <see cref="DbSet<Artist>" /> that can be used to query and save instances of <see cref="DbSet<Artist>" />.
    /// </summary>
    protected virtual IQueryable<Artist> All
    {
        get
        {
            return Context.Set<Artist>();
        }
    }

    /// <summary>
    /// Adds an artist entity to the context and sets the artist entiy state to  <see cref="EntityState.Added" />.
    /// Entities with the added stste will be inserted in the database when SaveChanges() is called.
    /// </summary>
    /// <param name="instance"></param>
    public virtual void Add(Artist instance)
    {
        if (instance != null)
        {
            Context.Set<Artist>().Add(instance);
        }
    }

    /// <summary>
    /// Gets an artist
    /// </summary>
    /// <param name="id">The artist ID</param>
    /// <returns></returns>
    public virtual Artist Get(int id)
    {
        return All.FirstOrDefault(a => a.ID == id);
    }

    /// <summary>
    /// Changes the artist entiy state to <see cref="EntityState.Deleted" />.
    /// Entities with the deleted state will be update in the database when Save() is called.
    /// </summary>
    /// <param name="id">The artist ID</param>
    public virtual void Delete(int id)
    {
        Delete(Get(id));
    }

    /// <summary>
    /// Changes the artist entiy state to  <see cref="EntityState.Deleted" />.
    /// Entities with the deleted state will be update in the database when Save() is called.
    /// </summary>
    /// <param name="instance"></param>
    public virtual void Delete(Artist instance)
    {
        if (instance != null)
        {
            Context.Entry(instance).State = EntityState.Deleted;
        }
    }

    /// <summary>
    /// Changes the artist entiy state to  <see cref="EntityState.Modified" />.
    /// Entities with the modified stste will be updated in the database when Save() is called.
    /// </summary>
    /// <param name="instance"></param>

    public virtual void Update(Artist instance)
    {
        if (instance != null)
        {
            Context.Entry(instance).State = EntityState.Modified;
        }
    }

    /// <summary>
    /// Lists the artists
    /// </summary>
    /// <returns></returns>
    public virtual IEnumerable List()
    {
        return All.ToList();
    }
}
```

Use the quick actions and refactoring to extract the [interface](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) `IArtistRepository`

Compile and resolve any errors.

#### Eager Loading of Related Data

Entity Framework Core allows you to use the navigation properties in your model to load related entities. There are three common O/RM patterns used to load related data.
- **[Eager loading](https://docs.microsoft.com/en-us/ef/core/querying/related-data/eager)** means that the related data is loaded from the database as part of the initial query.
- **[Explicit loading](https://docs.microsoft.com/en-us/ef/core/querying/related-data/explicit)** means that the related data is explicitly loaded from the database at a later time.
- **[Lazy loading](https://docs.microsoft.com/en-us/ef/core/querying/related-data/lazy)** means that the related data is transparently loaded from the database when the navigation property is accessed.

We will use **eager loading** — update the `Get` method to use `Include(a => a.Works)`. This tells EF Core to fetch the artist and their works in a single SQL query rather than making a separate database call later.

```c#
public virtual Artist Get(int id)
{
    return All.Include(a=>a.Works).FirstOrDefault(a => a.ID == id);
}
```

With **lazy loading**, the works are not fetched until the `Works` navigation property is accessed. EF Core implements this using a proxy class that intercepts property access and triggers a separate database call at that point. This requires the `Microsoft.EntityFrameworkCore.Proxies` package and `virtual` navigation properties.

#### Create the WorkRepository class

Create a class `WorkRepository` following the same structure as `ArtistRepository`. Consider what is different — `Work` is an abstract type with subtypes (`Painting`, `Photograph`, `Sculpture`) stored in a single table using TPH. Think about how you would retrieve only works of a specific type in a repository method.

Use the quick actions and refactoring to extract the interface `IWorkRepository`.

Compile and resolve any errors.

### Implement the Unit Of Work Pattern

The Unit of Work class serves to make sure that when you use multiple repositories, they share a single database context. That way, when a unit of work is complete, you can call the `SaveChanges` method on that instance of the context and be assured that all related changes will be coordinated. [2](#user-content-fn-2)

The Unit of Work pattern maintains a list of objects affected by a business transaction and coordinates the writing out of changes [4](#user-content-fn-3). A business transaction or operation can involve multiple operations of insert/update/delete. The `DBContext` class implements the **Unit of Work** pattern and tracks changes to the data objects. The `DBContext` provides a method `Context.SaveChanges()` that saves the changes to the underlying database.

#### Create the UnitOfWork Class

Create a class `UnitOfWork.cs` and replace the stub with the following code, fixing the required usings.

The class stores a single `_context` instance passed in through the constructor. This shared context is the key to how `UnitOfWork` coordinates the repositories — both `ArtistRepository` and `WorkRepository` receive the same `_context`, so any changes tracked by one are part of the same transaction as the other.

The repository properties use **lazy initialisation** — the repository is only created the first time the property is accessed, and the same instance is returned on every call after that. `_context` is passed into each repository constructor — this is intentional, as it ensures all repositories share the same database connection.

```csharp
public class UnitOfWork : IDisposable
{
    private readonly ModelContext _context;
    private IArtistRepository _artistRepository;
    private IWorkRepository _workRepository;
    private bool _disposed = false;

    public UnitOfWork(ModelContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to
    /// release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!this._disposed)
        {
            if (disposing) { _context.Dispose(); }
        }
        this._disposed = true;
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

    /// <summary>
    /// Saves all changes made in this context to the database.
    /// </summary>
    public void Save()
    {
        _context.SaveChanges();
    }
}
```

> **INFO:**
>
> Add the `ArtistRepository` and `WorkRepository` properties to the `UnitOfWork` class. Each property should use lazy initialisation — only creating the repository the first time it is accessed. For example, a lazy initialisation property for a `Foo` class would look like:

```csharp
private IFoo _foo;

public IFoo Foo
{
    get
    {
        if (_foo == null)
        {
            _foo = new Foo();
        }
        return _foo;
    }
}
```

Use the quick actions and refactoring to extract the [interface](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) `IUnitOfWork`.

Compile and resolve any errors.

### Class Diagram

At this point, the DataAccessLayer you should have code that implements the UML class diagram below.

![](images/dataaccesslayer-class-diagram-9fcd894d471739ce8bdefb0a19a4f23f.png)

## Language Integrated Query (LINQ) Recap

You can write LINQ queries in C# for SQL Server databases, XML documents, ADO.NET Datasets, and any collection of objects that supports [IEnumerable](https://docs.microsoft.com/en-us/dotnet/api/system.collections.ienumerable) or the generic [IEnumerable](https://docs.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1) interface.

### Query Expressions

#### Overview
- Query expressions can be used to query and to transform data from any LINQ-enabled data source. For example, a single query can retrieve data from a SQL database, and produce an XML stream as output.
- The variables in a query expression are all strongly typed, although in many cases you do not have to provide the type explicitly because the compiler can infer it.
- A query is not executed until you iterate over the query variable, for example, in a `foreach` statement. For more information, see [Introduction to LINQ queries](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/introduction-to-linq-queries).
- Some query operations, such as [Count](https://docs.microsoft.com/en-us/dotnet/api/system.linq.enumerable.count) or [Max](https://docs.microsoft.com/en-us/dotnet/api/system.linq.enumerable.max), have no equivalent query expression clause and must therefore be expressed as a method call. [1](#user-content-fn-1)

Using Linq we can do the same thing with a query or method statement.

#### Query Syntax

The following example shows the complete query operation. The complete operation includes creating a data source, defining the query expression, and executing the query in a `foreach` statement.

```csharp
var results = new[] {
    new Result() { Name = "Leo", Score = 80 },
    new Result() { Name = "Bruno", Score = 85 },
    new Result() { Name = "Paprika", Score = 57 },
    new Result() { Name = "Chilli", Score = 75 }
};

IEnumerable<int> highScoresQuery =
    from result in results
    where result.Score > 70
    orderby result.Score descending
    select result.Score;

Console.WriteLine(string.Join(", ", highScoresQuery));
// Output: 85, 80, 75
```

#### Method Syntax

The following example shows the same query operation as above.

```csharp
var results = new[] {
    new Result() { Name = "Leo", Score = 80 },
    new Result() { Name = "Bruno", Score = 85 },
    new Result() { Name = "Paprika", Score = 57 },
    new Result() { Name = "Chilli", Score = 75 }
};

IEnumerable<int> highScoresQuery = results
    .Where(x => x.Score > 70)
    .OrderByDescending(x => x.Score)
    .Select(x=> x.Score);

Console.WriteLine(string.Join(", ", highScoresQuery));
// Output: 85, 80, 75
```

All LINQ query operations consist of three distinct actions:
1. Obtain the data source.
2. Create the query.
3. Execute the query.

The following example shows how the three parts of a query operation are expressed in source code. The example uses an integer array as a data source for convenience; however, the same concepts apply to other data sources also.

```csharp
static void Main(string[] args)
{
	// The Three Parts of a LINQ Query:
    // 1. Data source.
    int[] numbers = new int[7] { 0, 1, 2, 3, 4, 5, 6 };

    // 2. Query creation.
    // numQuery is an IEnumerable<int>
    var result =
        from num in numbers
        where (num % 2) == 0
        select num;

    // 3. Query execution.
    foreach (int num in result)
    {
        Console.Write("{0,1} ", num);
    }
    // Output: 0 2 4 6
}
```

#### Filtering

Filtering refers to the operation of restricting the result set to contain only those elements that satisfy a specified condition. It is also known as selection. [2](#user-content-fn-2)

#### Methods

| Method Name | Description | C# Query Expression Syntax | More Information |
|---|---|---|---|
| OfType | Selects values, depending on their ability to be cast to a specified type. | Not applicable. | [Enumerable.OfType](https://docs.microsoft.com/en-us/dotnet/api/system.linq.enumerable.oftype) [Queryable.OfType](https://docs.microsoft.com/en-us/dotnet/api/system.linq.queryable.oftype) |
| Where | Selects values that are based on a predicate function. | `where` | [Enumerable.Where](https://docs.microsoft.com/en-us/dotnet/api/system.linq.enumerable.where) |

The following example uses the `where` clause to filter an array of results where the name is a minimum length and the score is a minimum value.

```csharp
var results = new[] {
    new Result() { Name = "Leo", Score = 80 },
    new Result() { Name = "Bruno", Score = 85 },
    new Result() { Name = "Paprika", Score = 57 },
    new Result() { Name = "Chilli", Score = 75 }
};

var filtered = results
    .Where(result => result.Name.Length > 3 && result.Score > 60);

foreach (var result in filtered)
{
    Console.WriteLine($"{result.Name} scored {result.Score}");
}
// Output:
// Bruno scored 85
// Chilli scored 75
```

The following example uses the `OfType` clause to filter an array of items.

```csharp
IList list = new ArrayList();
list.Add(new Result() { Name = "Leo", Score = 80 });
list.Add(new Result() { Name = "Bruno", Score = 85 });
list.Add(new Attempt() { Name = "Paprika"});
list.Add(new Attempt() { Name = "Chilli"});

var filtered = from result in list.OfType<Attempt>()
    select result;

foreach (var item in filtered)
{
    Console.WriteLine($"{item.Name}");
}
// Output:
// Paprika
// Chilli
```

### Using LINQ in Repository Methods

LINQ provides a consistent query syntax that works across any `IEnumerable` source — in-memory collections, arrays, or database queries through EF Core. The key operations covered here are `Where` (filter), `OrderBy` (sort), `Select` (project/transform), and `OfType` (filter by type). Both query syntax and method syntax produce identical results; method syntax is more common in practice.

The `All` property in `ArtistRepository` returns an `IQueryable<Artist>` — a LINQ-queryable source backed by the database. This means you can add LINQ methods directly to extend the repository with more specific queries. For example, a method to find artists by speciality:

```csharp
public IEnumerable<Artist> GetBySpeciality(string speciality)
{
    return All.Where(a => a.Speciality == speciality).ToList();
}
```

In `WorkRepository`, `OfType` can be used to query only a specific subtype from the `Work` table:

```csharp
public IEnumerable<Painting> GetPaintings()
{
    return Context.Set<Work>().OfType<Painting>().ToList();
}
```

EF Core translates these LINQ queries into SQL — so `OfType<Painting>()` becomes a `WHERE WorkType = 1` clause against the database, using the discriminator value configured in `OnModelCreating`.

## Testing the Data Access Layer

At this stage, we should have a library that provides the data access layer interacting through the repository classes.

> **INFO:**
>
> Create a .NET 10 console application for the solution to test the data access layer.

You will need to add a Project Reference to the DataAccessLayer to be able to use it in the console application. To add a Project Reference right-click on the Console project and select Add > Project Reference. Then select the DataAccessLayer project and click ok.

![](images/reference-a9ddc577ad26a660c2f2b882bf2a31c8.png)

In the `Program.cs` add the code below, update the path to that correct path to the database on your computer.

**NOTE**: We wouldn't usually hardcode the connection string in the code, however, in this case, it's just to run a quick test to see if our DataAccessLayer can retrieve data from the database. We will develop a more robust solution in the following tutorial.

```csharp
var connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\courses\SDV701\Lab-2\DataAccessLayer\GalleryDB.mdf;Integrated Security=True";

var optionsBuilder = new DbContextOptionsBuilder<ModelContext>();
optionsBuilder.UseSqlServer(connectionstring);

using (var context = new ModelContext(optionsBuilder.Options))
{
    using (var unitOfWork = new UnitOfWork(context))
    {
        var artists = unitOfWork.ArtistRepository.List();

        //iterate the artists and print them to the console
    }
}
```

> **INFO:**
>
1. Complete the code to iterate the artists and print them to the console.
2. Write some code to retrieve an artist and print the artist's details to the console.
3. With the artist retrieved in the last step, update the Speciality and save, retrieve the artist from the database again and print the artist's details to the console to check if it was updated.
4. With the artist object can you enumerate the artist's works? If not you may need to look at how to [load related entities](https://docs.microsoft.com/en-us/ef/core/querying/related-data).

## Challenge
1. There is some repetition between `ArtistRepository` and `WorkRepository` a Generic Class can be used to encapsulate operations that are not specific to a particular data type see the [Generic Classes (C# Programming Guide)](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/generic-classes)
  1. Investigate how you create a generic repository class that can be reused for each child class.

## Review

We have covered quite a bit in this tutorial, take the time to review the patterns and concepts we have covered.
1. What problem does the Data Access Layer solve for the rest of the application?
2. The lab uses Repository and UoW on top of Entity Framework. What does this give you that using `DbContext` directly throughout the application would not?
3. Both repositories share the same `ModelContext` through `UnitOfWork`. What would happen if each had its own?
4. A LINQ query is not executed when it is defined. When does execution happen, and why does this matter?
5. The lab uses TPH to store all `Work` subtypes in a single table. What are the trade-offs compared to giving each subtype its own table?
6. `ModelContext` is passed into `ArtistRepository` through the constructor rather than created inside it. What does this make possible?

## In the next tutorial

In the next tutorial, we will start on the business layer.

## References

## Footnotes
1.

Simmons, D. (2009, June). *Anti-Patterns To Avoid In Entity Framework N-Tier Applications*. [https://docs.microsoft.com/en-us/archive/msdn-magazine/2009/june/anti-patterns-to-avoid-in-entity-framework-n-tier-applications](https://docs.microsoft.com/en-us/archive/msdn-magazine/2009/june/anti-patterns-to-avoid-in-entity-framework-n-tier-applications) [↩](#user-content-fnref-1) [↩2](#user-content-fnref-1-2)
2.

Dykstra, T. (2013, July 30). *Implementing the Repository and Unit of Work Patterns in an ASP.NET MVC Application (9 of 10)*. [https://docs.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-ef-5-using-mvc-4/implementing-the-repository-and-unit-of-work-patterns-in-an-asp-net-mvc-application](https://docs.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-ef-5-using-mvc-4/implementing-the-repository-and-unit-of-work-patterns-in-an-asp-net-mvc-application) [↩](#user-content-fnref-2) [↩2](#user-content-fnref-2-2) [↩3](#user-content-fnref-2-3)
3.

Hieatt, E., & Mee, R. (n.d.). *P of EAA: Repository*. Retrieved March 8, 2021, from [https://martinfowler.com/eaaCatalog/repository.html](https://martinfowler.com/eaaCatalog/repository.html) [↩](#user-content-fnref-4)
4.

Fowler, M. (n.d.). *P of EAA: Unit of Work*. Retrieved March 11, 2021, from [https://martinfowler.com/eaaCatalog/unitOfWork.html](https://martinfowler.com/eaaCatalog/unitOfWork.html) [↩](#user-content-fnref-3)
