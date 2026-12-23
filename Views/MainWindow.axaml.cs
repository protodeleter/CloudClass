using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaApplication1.Services;
using System.Configuration;
using System;

using System.IO;
using System.Diagnostics;

namespace AvaloniaApplication1.Views;

public partial class MainWindow : Window
{
    private readonly CosmosDbClient _cosmos;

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

        load_logs();
    }


    private void RefreshLogs_Click(object? sender,
        RoutedEventArgs e)
    {

        load_logs();

    }


    private async void CreateDatabase_Click(
        object? sender,
        RoutedEventArgs e)
    {
        string databaseName =
            DatabaseNameTextBox.Text?.Trim() ?? "";

        string containerName =
            ContainerNameTextBox.Text?.Trim() ?? "";



        if (string.IsNullOrWhiteSpace(databaseName) ||
            string.IsNullOrWhiteSpace(containerName))
        {
            StatusText.Text =
                "Please enter database and container names.";
            return;
        }

        //try
        //{
        //    CreateButton.IsEnabled = false;
        //    StatusText.Text = "Creating database...";

            await _cosmos.CreateDbAsync(databaseName, containerName, "/id");

        //    StatusText.Text =
        //        "Database and container created!";

        //    // callback 
        //    MainWindow_Opened( sender, e);
        //}
        //catch (Exception ex)
        //{
        //    StatusText.Text =
        //        $"Error: {ex.GetBaseException().Message}";
        //}
        //finally
        //{
        //    CreateButton.IsEnabled = true;
        //}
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

    private void load_logs()
    {
        string logFilePath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../logs/app.log")
        );
        if (File.Exists(logFilePath))
        {
            string[] logLines = File.ReadAllLines(logFilePath);
            LogsTextBox.Text = string.Join(Environment.NewLine, logLines);
        }
        else
        {
            LogsTextBox.Text = "Log file not found.";
        }
    }
}