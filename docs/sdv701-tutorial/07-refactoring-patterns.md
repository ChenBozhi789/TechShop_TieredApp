<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/refactoring-patterns (saved 2026-11-25) -->

# Lab 7 - Separating Concerns in the UI

## Objective

At the end of this lab, you should be able to:
- Migrate a code-behind WinForms app to MVP for separation of concerns, improved testability, and maintainability.
- Apply the Separation of Concerns principle by isolating UI, logic, and data.
- Depend on interfaces (not concrete forms) to achieve Dependency Inversion.
- Incrementally refactor a traditional WinForms project without altering behaviour.

## The Model View Presenter Pattern

MVP is a presentation pattern that divides an application into three core components:
- **Model** holds the data and business rules (e.g. your domain classes, data access).
- **View** is the UI layer (WinForm), responsible only for rendering and raising user events.
- **Presenter** contains all UI logic: it listens to View events, interacts with the Model, and updates the View.

![](images/mvp-39719531f8f287dc23a1f26d348ad022.png)

### Why MVP

#### Traditional code-behind in WinForms
- UI and business logic are tightly coupled in the same class.
- This approach leads to poor maintainability, high risk of defects, and difficult testing.
- Small changes can have unpredictable side effects across the codebase.

#### Why MVP for WinForms?
- MVP is practical for improving legacy WinForms applications, which lack advanced data binding and separation features.
- By moving logic into presenters and using interfaces, you make your code more testable and maintainable.
- Unlike MVVM (suited to WPF) or MVC (web/legacy), MVP fits the event-driven and control-centric nature of WinForms.

#### Benefits
- **Testability:** Presenters can be unit tested without a UI.
- **Maintainability:** Clear boundaries reduce accidental coupling and make refactoring safer.
- **Abstraction:** Presenters interact with interfaces, allowing for UI or technology replacement in future.

## Overview

At this point, we have:
1. A WinForms application that serialises the artists and work to a file
2. A Data Access Layer that interacts with a database using the Entity Framework
3. A Business Layer that maps the business objects to entity objects and interacts with the Data Access Layer to persist the data.
4. Shared business models are used to interact with the Business Layer and REST Service.
5. A REST API Service that interacts with the business layer
6. A REST API Client that interacts with the REST API Service.
7. A WinForm App that uses a traditional code-behind pattern, with UI and business logic intertwined in the Form.

The next step is to refactor the WinForms application to use the MVP pattern.

## Copy the existing WinForms project
1. Close Visual Studio.
2. In File Explorer, locate your original project folder (e.g. `WinFormsApp`).
3. Copy-paste the entire folder alongside the original. Rename it `WinFormsApp.MVP`.
4. Inside `WinFormsApp.MVP`, rename `WinFormsApp.csproj` → `WinFormsApp.MVP.csproj`.
5. Open the new `WinFormsApp.MVP.csproj` in a text editor and update `<AssemblyName>` and `<RootNamespace>` to `WinFormsApp.MVP`.
6. Right-click the solution **Add** > **Existing Project…** select `WinFormsApp.MVP\WinFormsApp.MVP.csproj`.
7. In the new project’s **Properties**, confirm **Default namespace** is `WinFormsApp.MVP`.
8. Replace the `WinFormsApp` namespace in the new project with `WinFormsApp.MVP`.

## Introduce the MVP folders

At the root of `WinFormsApp.MVP`, add the following folders
- **Models**
- **Views**
- **Presenters**

In most cases, we will reuse the existing models from the models project.

## Create the Main View and Presenter

### Create the View

Here, we need an interface `IMainView` and the `MainForm`, which is responsible only for rendering the UI and raising user events.

### Create the Interface

The view interface should expose only what the presenter needs to update the UI and receive user actions, keeping the view “dumb” and replaceable. In this case, the presenter needs to set the list of artists and the total value. Use properties for simple values (like total value) and methods for complex updates (like artist lists).

Inspect the current `MainForm` class, identify all the interactions, such as button click events, that require UI logic and create an `EventHandler` for each.

```c#
public interface IMainView
{
    decimal TotalValue { set; }

    void SetArtists(IList<ArtistModel> artists);

    event EventHandler AddRequested;
    event EventHandler<int> EditRequested;
    event EventHandler<int> DeleteRequested;
    event EventHandler QuitRequested;
    event EventHandler LoadRequested;

    void Close();
}
```

**Line 3** defines the model used to provide data to the view.

**Lines 6 - 10** define the events the UI will raise that require some sort of logic. Events decouple the view from the presenter. The view raises events; the presenter handles them, keeping UI logic out of the view.

**Lines 8 - 9** allow the event to pass the ID of the selected item, in this case the selected artist in the list box, and pass the value to the presenter. The view should not know what to do with the ID, that is the presenter's responsibility.

> **TIP:**
>
> **Properties vs Methods in MVP (and .NET):**
> Use properties for data that:
- It is conceptually a simple value or object.
- Can be retrieved or assigned quickly.
- The assignment has no significant side effects (beyond simple UI updates).
- Does not require parameters for setting.
- Typical use: `Text`, `SelectedIndex`, `IsVisible`, etc.

> Use methods when:
- Setting the value may involve significant side effects, complex logic, or validation.
- More than one parameter is required.
- The action being performed is more than just assigning a value (e.g. `LoadData()`, `RefreshList()`, `ShowError()`).
- The intent is to *do* something, rather than just *set* a value.

### Create the View (Form)

Create the `MainForm` class in the Views folder that inherits from the `Form` class. It should be in a different namespace than the old `MainForm` class, which will allow us to create a class with the same name.

Copy the UI controls from the old form to the new form and arrange them in the same way as the old form.

Edit the `MainForm` class to implement the `IMainView` interface.

```c#
public partial class MainForm : Form, IMainView
{
    public event EventHandler AddRequested;
    public event EventHandler<int> EditRequested;
    public event EventHandler<int> DeleteRequested;
    public event EventHandler QuitRequested;
    public event EventHandler LoadRequested;

    public MainForm()
    {
        InitializeComponent();
    }

    public void SetArtists(IList<ArtistModel> artists)
    {
        artistList.DataSource = null;
        artistList.DisplayMember = "Name";
        artistList.ValueMember = "ID";
        artistList.DataSource = artists ?? new List<ArtistModel>();
    }

    public decimal TotalValue
    {
        set { valueLabel.Text = value.ToString("C"); }
    }
}
```

The class should just render the data passed to it.

#### Implement the UI events

For each of the UI controls that raise events in the old `MainForm`, configure the constructor to attach event handlers' methods to view control events.

```text
public MainForm()
{
    InitializeComponent();

	// Wire up UI controls to event handler methods
    addButton.Click += OnAddButtonClick;
    artistList.DoubleClick += OnArtistListDoubleClick;
    deleteButton.Click += OnDeleteButtonClick;
    quitButton.Click += OnQuitButtonClick;
    Load += OnMainFormLoad;
}
```

**Lines 6 – 10** define the events the UI will raise that require custom logic to handle user interactions:

**Line 6**: Attaches the `OnAddButtonClick` method to the `Click` event of `addButton`, so logic is executed when the user clicks to add an item.

**Line 7**: Attaches the `OnArtistListDoubleClick` method to the `DoubleClick` event of `artistList`, enabling behaviour when a user double-clicks an artist.

**Line 8*: Attaches the `OnDeleteButtonClick` method to the `Click` event of `deleteButton`, triggering logic to delete an item.

**Line 9**: Attaches the `OnQuitButtonClick` method to the `Click` event of `quitButton`, which likely exits or closes the application.

**Line 10**: Attaches the `OnMainFormLoad` method to the form's `Load` event, allowing initialisation code to run just before the form is shown.

#### Implement the UI methods

Implement the methods that invoke the UI logic defined in the presenter. The edit and delete actions need to get the selected artist from the list box.

```c#
private void OnAddButtonClick(object sender, EventArgs e)
{
    AddRequested?.Invoke(this, EventArgs.Empty);
}

private void OnArtistListDoubleClick(object sender, EventArgs e)
{
    var selectedValue = artistList.SelectedValue;
    if (selectedValue != null)
    {
        int id = (int)selectedValue;

        EditRequested?.Invoke(this, id);
    }
}

private void OnDeleteButtonClick(object sender, EventArgs e)
{
    var selectedValue = artistList.SelectedValue;
    if (selectedValue != null)
    {
        int id = (int)selectedValue;

        DeleteRequested?.Invoke(this, id);
    }
}

private void OnQuitButtonClick(object sender, EventArgs e)
{
    QuitRequested?.Invoke(this, EventArgs.Empty);
}

private void OnMainFormLoad(object sender, EventArgs e)
{
    LoadRequested?.Invoke(this, EventArgs.Empty);
}
```

### Create the Presenter

Create the `MainPresenter` class in the Presenters folder.

```c#
public class MainPresenter
{
    readonly IMainView _view;
    readonly Func<IArtistView> _artistViewFactory;
    readonly IArtistClient _artistClient;

    public MainPresenter(IMainView view, Func<IArtistView> artistViewFactory, IArtistClient artistClient)
    {
        _view = view;
        _artistViewFactory = artistViewFactory;
        _artistClient = artistClient;

        _view.AddRequested += OnAdd;
        _view.EditRequested += OnEdit;
        _view.DeleteRequested += OnDelete;
        _view.QuitRequested += OnQuitRequested;
		_view.LoadRequested += OnLoadRequested;
    }
}
```

**Lines 3 - 5** define the dependencies (`IMainView` view, `Func<IArtistView>` artistView, `IArtistClient` artistClient) that the presenter relies on to interact with the main view, artist view and access artist data.

**Lines 9 – 11** initialise the presenter by assigning the injected dependencies to private readonly fields, establishing the presenter's connection to the view, a function that, when called, produces a new artist dialog/form and the data source. Using the function, the artist view is only loaded if needed. We will need to create the `IArtistView`before this will compile.

**Lines 13–17** define the event handlers for the various events the view may raise, enabling the presenter to respond appropriately to user actions:

**Line 13**: Subscribes to the `AddRequested` event, linking it to the `OnAdd` method.

**Line 14**: Subscribes to the `EditRequested` event, linking it to the `OnEdit` method.

**Line 15**: Subscribes to the `DeleteRequested` event, linking it to the `OnDelete` method.

**Line 16**: Subscribes to the `QuitRequested` event and closes the form when triggered by casting the view to a `Form` and calling `Close()`.

**Line 17**: Subscribes to the `LoadRequested` event and calls `LoadArtistsAsync()` asynchronously to populate the view when it loads.

#### Implement the methods

Add the UI logic to the presenter.

The

```c#
private async Task LoadArtistsAsync()
{
    var artists = await _artistClient.ListAsync();

    _view.SetArtists(artists);
    _view.TotalValue = artists.Sum(a => a.Works?.Sum(w => w.Value) ?? 0);
}

private async void OnAdd(object sender, EventArgs e)
{
    //We will complete this in the next part.
}

private async void OnEdit(object sender, int id)
{
    //We will complete this in the next part.
}

private async void OnDelete(object sender, int id)
{
    _artistClient.DeleteAsync(id);

    await LoadArtistsAsync();
}

private void OnQuitRequested(object? sender, EventArgs e)
{
    _view.Close();
}

private async void OnLoadRequested(object? sender, EventArgs e)
{
    await LoadArtistsAsync();
}
```

## Create the Artist View and Presenter

After refactoring the MainForm, you will need to implement the MVP structure for the artist editor dialog. This is used for both adding and editing artists.

### Create the IArtistView Interface

Define `IArtistView` in the `Views` folder.

This interface exposes only the data and events the presenter requires, keeping the view "dumb" and testable.

```csharp
public interface IArtistView
{
    string ArtistName { get; set; }
    string Speciality { get; set; }
    string Phone { get; set; }
    int SortOrder { get; set; }

    void SetWorks(IList<IWorkModel> works);

    void Close();
    DialogResult ShowDialog();

    event EventHandler SaveRequested;
}
```

The interface exposes properties for editing artist fields, a property to set the list of works, and events for when the user saves.

This allows the presenter to interact with the view without knowledge of the concrete form.

### Implement the ArtistForm

Implement `ArtistForm` as a WinForms dialog that inherits from `Form` and implements `IArtistView`. Place this in the `Views` folder.

```c#
public partial class ArtistForm : Form, IArtistView
{
    public event EventHandler SaveRequested;
    public event EventHandler CloseRequested;

    public ArtistForm()
    {
        InitializeComponent();
    }

    public ArtistModel Model
    {
        set
        {
            name.Text = value.Name;
            speciality.Text = value.Speciality;
            phone.Text = value.Phone;
            workList.DataSource = value.Works;
        }
    }

    public string ArtistName { get => name.Text; set => name.Text = value; }
    public string Speciality { get => speciality.Text; set => speciality.Text = value; }
    public string Phone { get => phone.Text; set => phone.Text = value; }

    public int SortOrder
    {
        get => byName.Checked ? 0 : 1;
        set
        {
            byName.Checked = value == 0;
            byDate.Checked = value == 1;
        }
    }

    public void SetWorks(IList<IWorkModel> works)
    {
        if (SortOrder == 0)
        {
            workList.DataSource = works.OrderBy(w => w.Name).ToList();
        }
        else
        {
            workList.DataSource = works.OrderBy(w => w.Date).ToList();
        }
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        SaveRequested?.Invoke(this, EventArgs.Empty);
    }
}
```

All data access is via properties or methods defined in the interface, keeping the view implementation interchangeable and testable.

The view simply binds UI controls to the interface properties and raises events as instructed by the presenter.

### Implement the ArtistPresenter

Create `ArtistPresenter` in the `Presenters` folder. This presenter coordinates the logic between the `IArtistView` and the data client.

```c#
public class ArtistPresenter
{
    readonly IArtistView _view;
    readonly IArtistClient _artistClient;
    private ArtistModel _artist;

    public ArtistModel Artist { get => _artist; set => _artist = value; }

    public ArtistPresenter(IArtistView view, IArtistClient artistClient)
    {
        _view = view;
        _artistClient = artistClient;

        _view.SaveRequested += SaveRequested;
    }

    public void Set(ArtistModel model)
    {
        _artist = model;

        _view.ArtistName = model.Name;
        _view.Speciality = model.Speciality;
        _view.Phone = model.Phone;
        _view.Works = model.Works ?? new List<IWorkModel>();
        _view.SortOrder = 0;
    }

    private async void SaveRequested(object? sender, EventArgs e)
    {
        _artist.Name = _view.ArtistName;
        _artist.Speciality = _view.Speciality;
        _artist.Phone = _view.Phone;

        var validator = new ModelValidator();
        if (!validator.Validate(_artist))
        {
            var errorMessages = string.Join(Environment.NewLine, validator.Errors.Select(e => e.ErrorMessage));
            MessageBox.Show(errorMessages, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (_artist.ID > 0)
        {
            await _artistClient.UpdateAsync(_artist);
        }
        else
        {
            await _artistClient.AddAsync(_artist);
        }
        _view.Close();
    }
}
```

The presenter controls all business logic, leaving the view responsible only for user interaction and display.

The `Set` method initialises the form for editing or adding an artist.

Validation and persistence logic are handled by the presenter, ensuring clear separation of concerns and improved testability.

### Wiring Up in the MainPresenter

The `MainPresenter` coordinates launching the artist dialog for both Add and Edit operations. It uses the view factory and the presenter, so the code remains loosely coupled and easily testable.

```text
private async void OnAdd(object sender, EventArgs e)
{
    var view = _artistViewFactory();
    var presenter = new ArtistPresenter(view, _artistClient);
    presenter.Set(new ArtistModel());

    if (view.ShowDialog() == DialogResult.OK)
    {
        await LoadArtistsAsync();
    }
}

private async void OnEdit(object sender, int id)
{
    var view = _artistViewFactory();
    var presenter = new ArtistPresenter(view, _artistClient);

    var model = await _artistClient.GetAsync(id);
    presenter.Set(model);

    if (view.ShowDialog() == DialogResult.OK)
    {
        await LoadArtistsAsync();
    }
}
```

`IArtistView` and `ArtistPresenter` are created via DI, maintaining separation and supporting testability.

The form is shown as a modal dialog; if the user saves changes (`DialogResult.OK`), the main list is reloaded.

## Registering with Dependency Injection

Configure the application to run using dependency injection.

```c#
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

        services.AddTransient<IArtistView, ArtistForm>();
        services.AddTransient<Func<IArtistView>>(sp => () => sp.GetRequiredService<IArtistView>());
        services.AddTransient<ArtistPresenter>();

        // Register MainForm as a singleton because WinForms applications
		// typically have only one main window for the application's lifetime.
        services.AddSingleton<MainPresenter>();
        services.AddSingleton<IMainView, MainForm>();

        var provider = services.BuildServiceProvider();

        ApplicationConfiguration.Initialize();

        // Resolve main form and presenter from the DI container rather than constructing manually.
		// This ensures all dependencies are injected, wiring is performed, and no hidden dependencies remain.
        var mainView = provider.GetRequiredService<IMainView>();
		// Ensures the presenter subscribes to view events before the UI is shown.
        provider.GetRequiredService<MainPresenter>();

        Application.Run((Form)mainView);
    }
}
```

## Run The Application

Compile and fix any errors.

Run the application, and you should have something similar to the following.

![](data:image/png;base64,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)

## Next Steps
1. Refactor the remaining forms.
