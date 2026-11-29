<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/maui-application (saved 2026-11-25) -->

# Lab 9: Implementing a .NET MAUI Application

## Objective

At the end of this lab, you should be able to:
- Explain the purpose of .NET Multi-platform App UI (MAUI).
- Describe the MVVM design pattern and how it decouples the user interface from application logic.
- Create a .NET MAUI application that calls the REST API using the existing API client.
- Bind UI controls to view model properties using data binding.
- Navigate between pages in a MAUI application.

In this lab, we will add a .NET MAUI application that communicates with the REST API through the existing API client. .NET MAUI is the evolution of Xamarin.Forms and allows you to build native cross-platform applications for Android, iOS, macOS, and Windows from a single C# codebase.

Because MAUI targets mobile and desktop platforms, it cannot access a database directly — there is no guarantee the database server is reachable, or even installed, on the target device. Instead, the MAUI app calls the REST API over HTTP, the same approach used by the WinForms application in Lab 7.

## The MVVM Pattern

MAUI applications are typically structured using the **Model-View-ViewModel (MVVM)** pattern. This pattern separates an application into three layers with clearly defined responsibilities.

![The MVVM pattern](images/mvvm-pattern-a5d6ea03a98e1a04a0d64287bb5bceb4.png)

### The Three Layers
-

**Model** — non-visual classes that encapsulate the app's data and business rules. In this lab, the models are the shared `ArtistModel` and `WorkModel` classes from the REST API client. Models have no knowledge of the View or ViewModel.
-

**View** — XAML pages that define the structure, layout, and appearance of the UI. The View is responsible only for display and user interaction; it contains no business logic. In MAUI, views are `ContentPage` classes where layout is written in XAML and a minimal code-behind handles wiring that cannot be expressed in XAML — such as setting the `BindingContext` and responding to navigation events.
-

**ViewModel** — C# classes that sit between the View and the Model. The ViewModel exposes data as bindable properties, calls the API client to load and save data, and notifies the View when data changes. ViewModels hold no reference to any View class — they have no knowledge of how the data is displayed.

### Data Binding

The View and ViewModel are connected through **data binding**. When you assign a ViewModel instance to the `BindingContext` property of a page, every child control can bind to properties of that ViewModel using the `{Binding PropertyName}` XAML syntax. The binding engine reads the property value and displays it in the control — and when the ViewModel raises a change notification, the engine updates the control automatically without any code in the View.

For this to work, the ViewModel must implement the `INotifyPropertyChanged` interface, which defines a single `PropertyChanged` event. When a property setter updates its backing field, it raises this event with the name of the property that changed. The binding engine listens for the event and refreshes any controls bound to that property.

### Why MVVM?

The relationship between layers is intentionally one-directional:
- The View knows about the ViewModel (via `BindingContext`), but the ViewModel knows nothing about the View.
- The ViewModel knows about the Model, but the Model knows nothing about the ViewModel.

This separation provides three practical benefits:
- **Testability** — because ViewModels have no dependency on any UI type, you can write unit tests for all data-loading and transformation logic without needing to create or render any controls.
- **Maintainability** — the View and ViewModel can evolve independently. A redesigned UI does not require changes to business logic, and a changed API response does not require changes to the XAML.
- **Parallel development** — a designer can work on the XAML layout at the same time as a developer builds the ViewModel, because neither depends on the other's implementation.

> **INFO:**
>
> For a detailed introduction to MVVM in MAUI see [Data binding and MVVM](https://learn.microsoft.com/en-us/dotnet/maui/xaml/fundamentals/mvvm) and [Enterprise application patterns using .NET MAUI — MVVM](https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm).

## Create the MAUI Project
1. Right-click on the solution and select **Add** > **New Project**.
2. Enter *MAUI* in the search box.
3. Select the **.NET MAUI App** template and select **Next**.
4. Give the project the name **MauiClientApp**.
5. Ensure that the **Framework** is **.NET 10.0 (Long-term support)**.
6. Select **Create**.

![](images/new-project-c7f07017f699466f94495de2df1e480f.png)

### Test the MAUI Application

Before adding any code, set **MauiClientApp** as the startup project and select **Windows Machine** as the target. Press the run button and verify the application starts successfully on Windows.

### Add the Project References
1. Right-click on the **MauiClientApp** project and select **Add > Project References**.
2. Select the **RestApi.Client** project. This also makes the **Models** project available transitively.

## Configure the Project

### Create the Settings Service

Unlike ASP.NET Core and WinForms, MAUI does not use `appsettings.json`. Instead, MAUI provides the `Preferences` API — a cross-platform key-value store backed by native storage on each platform (NSUserDefaults on iOS/macOS, SharedPreferences on Android, the registry on Windows). This is the recommended way to store and retrieve app settings in MAUI.

Create a **Services** folder in the **MauiClientApp** project. Inside it, create the `ISettingsService` interface:

```csharp
namespace MauiClientApp.Services;

public interface ISettingsService
{
    string ApiUrl { get; set; }
}
```

Then create the `SettingsService` class in the same folder:

```csharp
namespace MauiClientApp.Services;

public class SettingsService : ISettingsService
{
    private const string ApiUrlKey = "api_url";
    private const string ApiUrlDefault = "http://localhost:5000";

    public string ApiUrl
    {
        get
        {
            return Preferences.Get(ApiUrlKey, ApiUrlDefault);
        }
        set
        {
            Preferences.Set(ApiUrlKey, value);
        }
    }
}
```

Update the `ApiUrlDefault` constant to match the port in your REST API project's `launchSettings.json`.

The `Preferences.Get` method reads the stored value for the given key, returning the default if no value has been stored yet. The `Preferences.Set` method writes the value to native platform storage so it persists across app restarts.

You may notice this looks like duplication — the `SettingsService` class stores a URL string, and `ApiConfiguration` also holds a URL. They serve different responsibilities: the `SettingsService` class is responsible for persisting and retrieving settings using the platform's native storage mechanism, while the `ApiConfiguration` class is the typed object that the `RegisterClients` extension method expects to configure the HTTP client. The `Preferences` API can only store primitive types such as `string` and `int` — it cannot store a complex object like `ApiConfiguration` directly — so the URL string must be read from settings and used to construct the `ApiConfiguration` object separately.

### Configure Dependency Injection

Open **MauiProgram.cs** and replace the contents with the following:

```csharp
using ArtGallery.RestApi.Client;
using ArtGallery.RestApi.Client.Configuration;
using Microsoft.Extensions.Logging;
using MauiClientApp.Services;
using MauiClientApp.Views;
using MauiClientApp.ViewModels;

namespace MauiClientApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            var settings = new SettingsService();
            builder.Services.AddSingleton<ISettingsService>(settings);

            var apiConfig = new ApiConfiguration { Url = settings.ApiUrl };
            builder.Services.AddSingleton<IApiConfiguration>(apiConfig);
            builder.Services.RegisterClients();

            // Register view models
            builder.Services.AddTransient<ArtistListViewModel>();
            builder.Services.AddTransient<ArtistDetailViewModel>();

            // Register views
            builder.Services.AddTransient<ArtistListPage>();
            builder.Services.AddTransient<ArtistDetailPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
```

The `SettingsService` class is instantiated directly here so its `ApiUrl` property can be read before the dependency injection container is built. It is then registered as a singleton so view models can inject it later — for example, a settings page that lets the user change the API URL at runtime.

The `RegisterClients` extension method wires up the `IArtistClient` interface and its `HttpClient` using the `IApiConfiguration` registered above.

The view models and pages are registered as transient so the dependency injection container creates a fresh instance each time a page is navigated to.

Fix any missing `using` statements. The `ApiConfiguration` class, `IApiConfiguration` interface, and `RegisterClients` extension method are all defined in the `RestApi.Client` project.

## Implement the MVVM Pattern

### Create a Base ViewModel

Create a **ViewModels** folder in the **MauiClientApp** project. Inside it, create a class called `BaseViewModel` that implements `INotifyPropertyChanged`. All view models will inherit from this class.

```csharp
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private bool _isLoading;

    public bool IsLoading
    {
        get { return _isLoading; }
        set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(IsLoaded)); }
    }

    public bool IsLoaded { get { return !_isLoading; } }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
```

**Line 1** declares the `BaseViewModel` class and implements the `INotifyPropertyChanged` interface — the contract the binding engine requires in order to receive change notifications from a ViewModel.

**Line 3** declares the `PropertyChanged` event defined by `INotifyPropertyChanged`. The binding engine subscribes to this event to know when a property value has changed and the UI should be updated.

**Lines 7–11** expose `IsLoading` as a bindable property. The setter also calls `OnPropertyChanged(nameof(IsLoaded))` so that `IsLoaded` is notified at the same time — otherwise controls bound to `IsLoaded` would not update when `IsLoading` changes.

**Line 13** exposes `IsLoaded` as the logical inverse of `IsLoading`. Because MAUI bindings cannot negate a value in XAML, a separate property is needed to bind controls that should be visible or enabled only when loading is not in progress.

**Lines 15–18** define the `OnPropertyChanged` method that raises the `PropertyChanged` event. The `[CallerMemberName]` attribute automatically supplies the name of the calling property at compile time, so a property setter can call `OnPropertyChanged()` without passing the property name as a string manually.

**Lines 20–28** define the `SetProperty` helper. It uses `EqualityComparer<T>` to compare the new value against the current field value — if they are equal it returns `false` and raises no event, preventing the binding engine from refreshing the UI unnecessarily. If they differ, it updates the backing field, raises `PropertyChanged`, and returns `true`.

Add the `System.Runtime.CompilerServices` and `System.ComponentModel` namespaces to the using statements.

### Create the Artist List View Model

In the **ViewModels** folder, create a class called `ArtistListViewModel`:

```csharp
public class ArtistListViewModel : BaseViewModel
{
    private readonly IArtistClient _artistClient;
    private IList<ArtistModel> _artists;

    public IList<ArtistModel> Artists
    {
        get { return _artists; }
        set { SetProperty(ref _artists, value); }
    }

    public ArtistListViewModel(IArtistClient artistClient)
    {
        _artistClient = artistClient;
    }

    public async Task LoadArtistsAsync()
    {
        IsLoading = true;
        try
        {
            Artists = await _artistClient.ListAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }
}
```

**Lines 6–10** expose the list of artists as a bindable property. The setter calls the `SetProperty` helper method so the UI refreshes when the list is loaded.

**Lines 12–15** define the constructor that receives the `IArtistClient` interface through dependency injection.

**Lines 17–29** load the artist list. `IsLoading` is set to `true` before the API call so the UI shows a loading indicator. The `try/finally` block guarantees that `IsLoading` is reset to `false` even if the API call throws an exception, preventing the UI from being permanently stuck in a loading state.

### Create the Artist Detail View Model

In the **ViewModels** folder, create a class called `ArtistDetailViewModel`:

```csharp
namespace MauiClientApp.ViewModels
{
    public class ArtistDetailViewModel : BaseViewModel
    {
        private readonly IArtistClient _artistClient;
        private ArtistModel _artist;

        public ArtistModel Artist
        {
            get { return _artist; }
            set { SetProperty(ref _artist, value); }
        }

        public ArtistDetailViewModel(IArtistClient artistClient)
        {
            _artistClient = artistClient;
        }

        public async Task LoadArtistAsync(int id)
        {
            IsLoading = true;
            try
            {
                Artist = await _artistClient.GetAsync(id);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
```

The `LoadArtistAsync` method is called by the page after navigation, passing the selected artist's ID. Like `LoadArtistsAsync`, it is `async` to avoid blocking the UI thread.

## Create the Views

### Organise the Solution

Create a **Views** folder in the **MauiClientApp** project to hold the MAUI views.

### Create the Artist List Page

Right-click the **Views** folder and select **Add > New Item**. Select **.NET MAUI ContentPage (XAML)** and name it **ArtistListPage**.

This creates two files: `ArtistListPage.xaml` (the view) and `ArtistListPage.xaml.cs` (the code-behind).

#### ArtistListPage.xaml

Replace the contents of `ArtistListPage.xaml` with the following:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="MauiClientApp.Views.ArtistListPage"
             Title="Artists">

    <Grid>
        <CollectionView ItemsSource="{Binding Artists}"
                        SelectionMode="Single"
                        SelectionChanged="OnArtistSelected"
                        IsEnabled="{Binding IsLoaded}">

            <CollectionView.EmptyView>
                <Label Text="No artists found."
                       IsVisible="{Binding IsLoaded}"
                       HorizontalOptions="Center"
                       VerticalOptions="Center"
                       TextColor="Gray"
                       Margin="0,40,0,0"/>
            </CollectionView.EmptyView>

            <CollectionView.ItemTemplate>
                <DataTemplate>
                    <Border Margin="10,5"
                            Padding="12"
                            StrokeShape="RoundRectangle 8"
                            StrokeThickness="0"
                            BackgroundColor="White">
                        <Border.Shadow>
                            <Shadow Brush="Black" Opacity="0.1" Radius="4" Offset="0,2"/>
                        </Border.Shadow>
                        <Grid ColumnDefinitions="*,*">
                            <Label Grid.Column="0"
                                   Text="{Binding Name}"
                                   FontSize="16"
                                   VerticalOptions="Center"/>
                            <Label Grid.Column="1"
                                   Text="{Binding Speciality}"
                                   FontSize="14"
                                   TextColor="Gray"
                                   VerticalOptions="Center"/>
                        </Grid>
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

        <ActivityIndicator IsRunning="{Binding IsLoading}"
                           IsVisible="{Binding IsLoading}"
                           HorizontalOptions="Center"
                           VerticalOptions="Center"/>
    </Grid>

</ContentPage>
```

**Line 7** wraps the page content in a `Grid` so that the `ActivityIndicator` and `CollectionView` occupy the same cell and the spinner can overlay the list while loading.

**Lines 8–11** declare the `CollectionView`. `IsEnabled="{Binding IsLoaded}"` disables tap selection while a load is in progress.

**Lines 13–19** declare the `CollectionView.EmptyView` — a label displayed automatically by MAUI when the `Artists` collection is empty. This provides a clear message to the user rather than a blank screen.

**Lines 23–41** define the item template. Each row is wrapped in a `Border` with `StrokeShape="RoundRectangle 8"` for rounded corners and a `Shadow` for a subtle card effect. Inside, a two-column `Grid` shows the artist's name on the left and their speciality on the right.

**Lines 46–49** place the `ActivityIndicator` as a second child of the `Grid`, centering it over the list. `IsRunning` starts the spinner animation and `IsVisible` hides it when not loading.

#### ArtistListPage.xaml.cs

Update the code-behind `ArtistListPage.xaml.cs`:

```csharp
namespace MauiClientApp.Views
{
    public partial class ArtistListPage : ContentPage
    {
        private readonly ArtistListViewModel _viewModel;

        public ArtistListPage(ArtistListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadArtistsAsync();
        }

        private async void OnArtistSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not ArtistModel selected)
                return;

            await Shell.Current.GoToAsync($"{nameof(ArtistDetailPage)}?artistId={selected.ID}");

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
```

**Line 11** sets the `BindingContext` of the page to the view model. All bindings in the XAML resolve against this object.

**Lines 14–18** override `OnAppearing` to load the artist list each time the page is shown. The `OnAppearing` method is the correct place to trigger async data loading in MAUI — the constructor cannot be `async`, and loading in the constructor would block the UI.

**Lines 20–28** define the `OnArtistSelected` method that navigates to `ArtistDetailPage`, passing the selected artist's ID as a query parameter via Shell navigation.

### Create the Artist Detail Page

Right-click the **Views** folder, select **Add > New Item**, choose **.NET MAUI ContentPage (XAML)**, and name it **ArtistDetailPage**.

#### ArtistDetailPage.xaml

Replace the contents with the following:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="MauiClientApp.Views.ArtistDetailPage"
             Title="Artist Detail">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="10">

            <ActivityIndicator IsRunning="{Binding IsLoading}"
                               IsVisible="{Binding IsLoading}"
                               HorizontalOptions="Center"/>

            <Label Text="{Binding Artist.Name}"
                   FontSize="24"
                   FontAttributes="Bold"
                   IsVisible="{Binding IsLoaded}"/>

            <Label Text="{Binding Artist.Speciality}"
                   FontSize="16"
                   TextColor="Gray"
                   IsVisible="{Binding IsLoaded}"/>

            <Grid ColumnDefinitions="Auto,*"
                  Margin="0,8,0,0"
                  IsVisible="{Binding IsLoaded}">
                <Label Grid.Column="0" Text="Phone" FontAttributes="Bold" Margin="0,0,16,0"/>
                <Label Grid.Column="1" Text="{Binding Artist.Phone}"/>
            </Grid>

            <BoxView HeightRequest="1"
                     Color="LightGray"
                     Margin="0,8"
                     IsVisible="{Binding IsLoaded}"/>

            <Label Text="Works"
                   FontAttributes="Bold"
                   FontSize="18"
                   IsVisible="{Binding IsLoaded}"/>

            <CollectionView ItemsSource="{Binding Artist.Works}"
                            IsVisible="{Binding IsLoaded}">
                <CollectionView.ItemTemplate>
                    <DataTemplate>
                        <Border Margin="0,4"
                                Padding="12"
                                StrokeShape="RoundRectangle 8"
                                StrokeThickness="0"
                                BackgroundColor="White">
                            <Border.Shadow>
                                <Shadow Brush="Black" Opacity="0.08" Radius="3" Offset="0,1"/>
                            </Border.Shadow>
                            <Grid ColumnDefinitions="*,Auto">
                                <Label Grid.Column="0"
                                       Text="{Binding Name}"
                                       VerticalOptions="Center"/>
                                <Label Grid.Column="1"
                                       Text="{Binding Value, StringFormat='{0:C}'}"
                                       TextColor="Gray"
                                       VerticalOptions="Center"/>
                            </Grid>
                        </Border>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>

        </VerticalStackLayout>
    </ScrollView>

</ContentPage>
```

**Line 7** wraps all content in a `ScrollView` so the page can scroll if the content exceeds the screen height.

**Line 8** arranges its children vertically using `VerticalStackLayout`. `Padding="20"` adds space between the content and the screen edges, and `Spacing="10"` adds a gap between each child element.

**Lines 10–12** show an `ActivityIndicator` while the artist data is loading. It is hidden and stopped once `IsLoading` becomes `false`.

**Lines 14–17** display the artist's name as a large hero title at the top of the page, giving the page a clear focal point.

**Lines 19–22** display the artist's speciality as a subtitle beneath the name in a smaller gray font.

**Lines 24–27** display the phone number in a two-column `Grid` — the field label on the left and the value on the right, which is more compact than stacking them vertically.

**Lines 38–41** add a `BoxView` as a thin horizontal rule to visually separate the artist details from the works section below.

**Lines 48–71** display the artist's works in a `CollectionView`. Each work is wrapped in its own `Border` card. **Line 65** formats the work's value as a currency string using `StringFormat='{0:C}'`.

#### ArtistDetailPage.xaml.cs

Update the code-behind:

```csharp
namespace MauiClientApp.Views
{
    [QueryProperty(nameof(ArtistId), "artistId")]
    public partial class ArtistDetailPage : ContentPage
    {
        private readonly ArtistDetailViewModel _viewModel;
        private int _artistId;

        public int ArtistId
        {
            set { _artistId = value; }
        }

        public ArtistDetailPage(ArtistDetailViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_artistId > 0)
                await _viewModel.LoadArtistAsync(_artistId);
        }
    }
}
```

**`[QueryProperty]`** maps the `artistId` query parameter from the navigation URL to the `ArtistId` property setter.

**Lines 9–12** define the `ArtistId` property setter that stores the received ID in a field. The setter cannot be `async`, so the actual API call is deferred to the `OnAppearing` method.

**Lines 21–26** override `OnAppearing` to load the artist once the page is about to appear, by which point the ID has been set by the Shell navigation system.

## Configure Shell Navigation

MAUI uses **Shell** for navigation. Open **AppShell.xaml** and register the pages:

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Shell xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
       xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
   	   xmlns:local="clr-namespace:MauiClientApp"
       xmlns:views="clr-namespace:MauiClientApp.Views"
       x:Class="MauiClientApp.AppShell">

    <ShellContent
        Title="Artists"
        ContentTemplate="{DataTemplate views:ArtistListPage}"
        Route="ArtistListPage" />

</Shell>
```

**Lines 2–6** declare the `Shell` root element with MAUI and XAML namespace declarations, a `views` prefix mapped to the `MauiClientApp.Views` namespace, and `x:Class` pointing to the code-behind class.

**Lines 8–11** declare a `ShellContent` entry that makes `ArtistListPage` the default visible page when the app starts. `ContentTemplate` uses a `DataTemplate` so the page is resolved through the dependency injection container rather than instantiated directly. `Route` sets the navigation URL for this page.

Open **AppShell.xaml.cs** and register the detail page route:

```csharp
using MauiClientApp.Views;

namespace MauiClientApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ArtistDetailPage), typeof(ArtistDetailPage));
        }
    }
}
```

The `Routing.RegisterRoute` method makes `ArtistDetailPage` navigable by name from anywhere in the app using `Shell.Current.GoToAsync`.

## Update App.cs

Open **App.xaml.cs** and update it to use `AppShell`:

```csharp
namespace MauiClientApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
```

## Run the Application

Both the REST API and the MAUI app must run at the same time. Create a named solution launch profile so you can start both with a single click.

### Create a Mobile Launch Profile
1. Click the dropdown arrow next to the **Start** button at the top of Visual Studio.
2. Select **Configure Startup Projects…**
3. Click **Add** to create a new profile and name it **MauiClientApp + RestApi.**
4. In the project list, set **RestApi** to **Start** and the Debug Target to **RestApi**.
5. Set **MauiClientApp** to **Start** and select **Windows Machine** as its target.
6. Ensure the **RestApi** start before the **MauiClientApp** by making it the first item in the list of projects
7. Click **OK**.

The **MauiClientApp + RestApi** profile will now appear in the startup dropdown. Select it and press the run button — Visual Studio will launch both projects together.

![](images/profile-3230c8a53eda4ddaff200dd5ddedfbb3.png)

You should see a list of artists fetched from the REST API. Tap on an artist's name to navigate to the detail page showing their name, speciality, phone number, and list of works.

![](images/app-8dfd73ec2af087df52c6980e29d5baf6.png)

## XAML Hot Reload

While the app is running in debug mode, you can edit XAML files and see the changes applied immediately without restarting. This is called **XAML Hot Reload** and is enabled by default in Visual Studio.

To try it:
1. With the app running, open `ArtistListPage.xaml`.
2. Change a property — for example, increase the `FontSize` on the artist name label or change a `TextColor`.
3. Save the file (**Ctrl+S**).

The change will appear in the running app within a second or two without restarting.

XAML Hot Reload applies changes to layout, styles, data bindings, and control properties. It does not apply changes to C# code-behind or ViewModels — those still require a restart.

> **INFO:**
>
> XAML Hot Reload works for all MAUI targets, including Android and iOS. On Android and iOS, you may need to navigate away from the page and back for the changes to take effect.

## Testing on a Physical Android Device

MAUI applications can be deployed and debugged directly on a physical Android phone over USB.

**NOTE**: This section is still to be tested and m

### Prepare the Device
1. On the phone, go to **Settings > About Phone** and tap **Build Number** seven times to enable Developer Mode. If this doesn't work check online to see how to enable Developer Mode on your phone.
2. Go to **Settings > Developer Options** and enable **USB Debugging**.
3. Connect the phone to your PC via USB and accept the debugging prompt on the phone.

Visual Studio will detect the device and it will appear in the deployment target dropdown alongside **Windows Machine**. Select it and press the run button to deploy and launch the app on the phone.

### Configure the API URL

`localhost` on an Android device refers to the device itself, not your development PC. You must change `ApiUrlDefault` in `SettingsService` to use your PC's local network IP address:

```csharp
private const string ApiUrlDefault = "http://192.168.1.x:5000";
```

Replace `192.168.1.x` with the actual IP address of your PC. You can find it by running `ipconfig` in a terminal and looking for the IPv4 address of your Wi-Fi or Ethernet adapter. The phone and computer need to be om the same network.

### Configure the REST API to Accept External Connections

By default the REST API listens only on `localhost` and will not accept connections from other devices. Open `launchSettings.json` in the **RestApi** project and change the `applicationUrl` to listen on all interfaces:

```json
"applicationUrl": "http://0.0.0.0:5000"
```

You must also allow inbound connections on port 5000 through the Windows Firewall. Run the following command in an elevated terminal:

```text
netsh advfirewall firewall add rule name="REST API Dev" dir=in action=allow protocol=TCP localport=5000
```

### Allow Cleartext HTTP on Android

Android 9 and later block plain `http` traffic by default. To allow your app to connect to the REST API over `http`, add a network security configuration file to the Android platform project.

In the **MauiClientApp** project, open **Platforms/Android** and create a file named `network_security_config.xml` in the **Resources/xml** folder:

```xml
<?xml version="1.0" encoding="utf-8"?>
<network-security-config>
    <domain-config cleartextTrafficPermitted="true">
        <domain includeSubdomains="false">192.168.1.x</domain>
    </domain-config>
</network-security-config>
```

Replace `192.168.1.x` with your PC's IP address. Then open `AndroidManifest.xml` and reference the file by adding `android:networkSecurityConfig="@xml/network_security_config"` to the `<application>` element:

```xml
<application android:networkSecurityConfig="@xml/network_security_config" ...>
```

Once these changes are in place, deploy to the device and the app will connect to the REST API running on your PC.

## Extension Tasks

> **INFO:**
>
> Add an **Add Artist** page with an entry form that allows the user to create a new artist using `IArtistClient.AddAsync`. Display any validation error messages returned from the API to the user via a `DisplayAlert`.

> **INFO:**
>
> Investigate [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/) — a NuGet package that provides source-generated `[ObservableProperty]` and `[RelayCommand]` attributes so you don't need to write boilerplate property-changed code manually.
