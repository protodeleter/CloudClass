using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaApplication1.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AvaloniaApplication1.Views;

public partial class MainWindow : Window
{
    private readonly CosmosDbClient _cosmos;
    private string LogFilePath = ConfigurationManager.AppSettings["LogFilePath"] ?? "../../../logs/app.log";
    public MainWindow()
    {
        InitializeComponent();

        // Initialize the database service once
        _cosmos = new CosmosDbClient();

        // Event handler for when the window is opened
        Opened += MainWindow_Opened;

        Logger lg = new Logger();

        string myName = ConfigurationManager.AppSettings["myName"] ?? "Unknown";
        string UserEmail = ConfigurationManager.AppSettings["myEmail"] ?? "Unknown";
        string UserId = ConfigurationManager.AppSettings["myId"] ?? "Unknown";
        string Environment = ConfigurationManager.AppSettings["Environment"] ?? "Unknown";
        string CosmosEndpoint = ConfigurationManager.AppSettings["CosmosEndpoint"] ?? "Unknown";
        string CosmosKey = ConfigurationManager.AppSettings["CosmosKey"] ?? "Unknown";

        UserInfoTextBlock.Text = $"Welcome, {myName}!";
        UserEmailBlock.Text = $"Email: {UserEmail}";
        UserIdBlock.Text = $"ID: {UserId}";
        EnvironmentBlock.Text = $"Environment: {Environment}";
        CosmosEndpointBlock.Text = $"Cosmos Endpoint: {CosmosEndpoint}";
        CosmosKeyBlock.Text = $"Cosmos Key: {CosmosKey}";
        LogPathBlock.Text = $"Log File Path: {Path.GetFullPath(LogFilePath)}";


        renderTable();

        load_logs();
    }


    private async void renderTable()
    {

        List<string> databases = await _cosmos.GetDataBasesAsync();

        GridTableBBB.Children.Clear();
        GridTableBBB.RowDefinitions.Clear();

        var borderOne = new Border
        {
            BorderBrush = new SolidColorBrush(Color.Parse("#DC143C")),
            BorderThickness = new Avalonia.Thickness(1),
            Padding = new Thickness(5, 5, 5, 5),
            Child = new TextBlock{Text = "DataBases"}
        };

        var borderTwo = new Border
        {
            BorderBrush = new SolidColorBrush(Color.Parse("#DC143C")),
            BorderThickness = new Avalonia.Thickness(1),
            Padding = new Thickness(5, 5, 5, 5),
            Child = new TextBlock { Text = "Container" }
        };
        var borderThree = new Border
        {
            BorderBrush = new SolidColorBrush(Color.Parse("#DC143C")),
            BorderThickness = new Avalonia.Thickness(1),
            Padding = new Thickness(5, 5, 5, 5),
            Child = new TextBlock { Text = "Items" }
        };

        // Create row 0 for the headers
        GridTableBBB.RowDefinitions.Add(
            new RowDefinition(GridLength.Auto));


        Grid.SetRow(borderOne, 0);
        Grid.SetColumn(borderOne, 0);
        Grid.SetRow(borderTwo, 0);
        Grid.SetColumn(borderTwo, 1);
        Grid.SetRow(borderThree, 0);
        Grid.SetColumn(borderThree, 2);

        GridTableBBB.Children.Add(borderOne);
        GridTableBBB.Children.Add(borderTwo);
        GridTableBBB.Children.Add(borderThree);
        int row = 1;

        foreach (string dbName in databases)
        {
            GridTableBBB.RowDefinitions.Add(
                new RowDefinition(GridLength.Auto));

            // Column 0: Database name
            var databaseText = new TextBlock
            {
                Text = dbName,
                Padding = new Thickness(5, 5, 5, 5),
            };

            Grid.SetRow(databaseText, row);
            Grid.SetColumn(databaseText, 0);
            GridTableBBB.Children.Add(databaseText);

            // Get containers
            List<string> containers =
                await _cosmos.getContainersByDb(dbName);

            // Column 1: Container names
            var containersPanel = new StackPanel
            {
                Spacing = 5
            };

            // Column 2: Item counts
            var countsPanel = new StackPanel
            {
                Spacing = 5,
                
            };

            foreach (string container in containers)
            {
                int count = await _cosmos.getCountItemsOfContainer(
                    container, dbName);

                containersPanel.Children.Add(new TextBlock
                {
                    Text = container,
                    Padding = new Thickness(5, 5, 5, 5),
                });

                countsPanel.Children.Add(new TextBlock
                {
                    Text = count.ToString(),
                    Padding = new Thickness(5, 5, 5, 5),
                });
            }

            Grid.SetRow(containersPanel, row);
            Grid.SetColumn(containersPanel, 1);
            GridTableBBB.Children.Add(containersPanel);

            Grid.SetRow(countsPanel, row);
            Grid.SetColumn(countsPanel, 2);
            GridTableBBB.Children.Add(countsPanel);

            row++;
        }


    }


    private void RefreshTable_Click(object? sender, RoutedEventArgs e)
    {
        renderTable();
    }

    private void RefreshLogs_Click(object? sender,
        RoutedEventArgs e)
    {
        load_logs();
    }

    private void Clear_Logs_Click(object? sender, RoutedEventArgs e)
    {
        Logger.ClearLogs();
        load_logs();
    }


    private async void CreateDatabase_Click(
        object? sender,
        RoutedEventArgs e)
    {
        string databaseName =
            DatabaseNameTextBox.Text?.Trim() ?? "";


        if (!Validation.ValidateTextField(databaseName))

        {
            StatusText.Text =
                "Please enter database name.";
            DatabaseNameTextBox.BorderBrush = new SolidColorBrush(Color.Parse("#FF0000"));
            return;
        }
        else
        {
            DatabaseNameTextBox.ClearValue(TemplatedControl.BorderBrushProperty);
        }


        try
        {
            CreateButton.IsEnabled = false;
            StatusText.Text = "Creating database...";

            bool res = await _cosmos.CreateDbAsync(databaseName, "/id");

            if (res)
            {
                StatusText.Text =
                    "Database created!";
                DatabaseNameTextBox.Clear();
                renderTable();
                CreateButton.IsEnabled = true;
            }
            else
            {
                StatusText.Text =
                    "Some error occured!";

            }
            // callback 
            MainWindow_Opened(sender, e);
        }
        catch (Exception ex)
        {
            StatusText.Text =
                $"Error: {ex.GetBaseException().Message}";
        }
        finally
        {
            CreateButton.IsEnabled = true;
        }
    }


    private async void DatabaseNameTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {

        if (sender is TextBox textBox)
        {

            if (Validation.ValidateTextField(textBox.Text!))
            {
                textBox.Classes.Remove("invalid");
            }
            else
            {
                textBox.Classes.Add("invalid");
                CreateButton.IsEnabled = true;

            }

        }
    }

    private async void SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (Validation.ValidateDropDown(comboBox.Text!))
            {
                comboBox.Classes.Remove("invalid");
            }
            else
            {
                comboBox.Classes.Add("invalid");
            }
        }
    }

    private async void CreateContainer_Click(object? sender,
        RoutedEventArgs e)
    {

        string containerName =
         ContainerNameTextBox.Text?.Trim() ?? "";

        string dbName = DatabasesList.SelectedItem as string ?? "";



        if (!Validation.ValidateDropDown(dbName))
        {
            DatabasesList.Classes.Add("invalid");
            StatusText.Text = "Choose Database";
            return;
        }
        else
        {
            DatabasesList.Classes.Remove("invalid");
        }

        if (!Validation.ValidateTextField(containerName))
        {
            StatusText.Text = "Please enter Container name.";
            ContainerNameTextBox.Classes.Add("invalid");
            return;
        }
        else
        {
            ContainerNameTextBox.Classes.Remove("invalid");
        }


        try
        {
            CreateButton.IsEnabled = false;
            StatusText.Text = "Creating database...";

            bool res = await _cosmos.CreateContainer(dbName, containerName, "/id");

            if (res)
            {
                StatusText.Text =
                    "Container created!";

                ContainerNameTextBox.Clear();
                ContainerNameTextBox.Classes.Remove("invalid");
                renderTable();

            }
            else
            {
                StatusText.Text =
                    "Some error occured!";
            }
            // callback 
            MainWindow_Opened(sender, e);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _cosmos.Dispose();
        base.OnClosed(e);
    }

    private async void MainWindow_Opened(object? sender, EventArgs e)
    {
        Opened -= MainWindow_Opened;
        try
        {
            var databases = await _cosmos.GetDataBasesAsync();
            DatabasesList.ItemsSource = databases;
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }

    private async void SendLogs_Click(object? sender, RoutedEventArgs e)
    {
        if (LogsTextBox != null)
        {
            string logLines = Logger.GetLogs();
            Mailer mailer = new Mailer();
            string logEmail = "" +
                "Your logs." +
                "\n" +
                "\n" +
                logLines;

            bool success = await mailer.SendEmailAsync("pavel.nsnv@gmail.com", "C# app logs", logEmail);

            if (success)
            {
                StatusText.Text = "Email sent";
            }
            else
            {
                StatusText.Text = "Some error occured";
            }
        }


    }

    private void TabControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.Source is TabControl tabControl)
        {
            var selectedTab = tabControl.SelectedItem as TabItem;

            if (selectedTab != null && selectedTab.Header.ToString() == "Project Details")
            {
                load_logs();
            }
        }
    }

    private void Recreacte_Logs_Click(object? sender, RoutedEventArgs e)
    {
        Logger.CreateLogFile();
        load_logs();
    }

    private async void load_logs()
    {
        if (LogsTextBox != null)
        {
            LogsTextBox.Text = Logger.GetLogs();
        }
    }
}