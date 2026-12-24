using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaApplication1.Services;
using System.Configuration;
using System;

using System.IO;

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

        load_logs();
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

        string containerName =
            ContainerNameTextBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(databaseName) ||
            string.IsNullOrWhiteSpace(containerName))
        {
            StatusText.Text =
                "Please enter database and container names.";
            return;
        }

        try
        {
            CreateButton.IsEnabled = false;
            StatusText.Text = "Creating database...";

            bool res = await _cosmos.CreateDbAsync(databaseName, containerName, "/id");


            if(res)
            {
                StatusText.Text =
                    "Database and container created!";
            } else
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