
using Microsoft.Azure.Cosmos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services;

public sealed class CosmosDbClient : IDisposable
{


    private readonly CosmosClient _client;

    public CosmosDbClient()
    {
        // test

        string Endpoint =
            ConfigurationManager.AppSettings["CosmosEndpoint"] ?? throw new Exception("CosmosEndpoint missing");

        string Key =
            ConfigurationManager.AppSettings["CosmosKey"] ?? throw new Exception("CosmosKey missing");

        string environment =
            ConfigurationManager.AppSettings["Environment"] ?? throw new Exception("Environment missing");


        var options = new CosmosClientOptions
        {
            ConnectionMode = ConnectionMode.Gateway
        };

#if DEBUG
        options.HttpClientFactory = () =>
            new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            });
#endif

        _client = new CosmosClient(
            Endpoint,
            Key,
            options);
    }

    // Create database and container if they don't exist
    public async Task<bool> CreateDbAsync(
        string databaseName,
        string partitionKeyPath = "/id")
    {
        // Create database if it doesn't exist
        DatabaseResponse response =
            await _client.CreateDatabaseIfNotExistsAsync(
                databaseName);

        // Get database reference
        Database database = response.Database;

        try
        {
            await database.Client.CreateDatabaseIfNotExistsAsync(
                id: databaseName);
    
            Logger.Log("Database created :" + databaseName);
            return true;
        } catch ( Exception e )
        {
            Logger.Log(e.Message);
            return false;
        }

    }

    public async Task<bool> CreateContainer(
        string dbName,
        string containerName,
        string partitionKeyPath = "/id"
        )
    {
        try
        {
            Database db = _client.GetDatabase(dbName);
            ContainerResponse containerResult = await db.CreateContainerIfNotExistsAsync(containerName, partitionKeyPath);

            Logger.Log("Container created :" + containerName + " at database " + dbName + " Partition key " + partitionKeyPath);

            return true;
        }
        catch (Exception e)
        {

            Logger.Log(e.Message);
            return false;
        }
    }

    public async Task<bool> getDataBase()
    {


        return false;
    }

    // Verify an existing container
    public async Task ConnectAsync(
        string databaseName,
        string containerName)
    {
        Container container = _client.GetContainer(
            databaseName,
            containerName);

        await container.ReadContainerAsync();
    }

    public async Task<List<string>> GetDataBasesAsync()
    {
        FeedIterator<DatabaseProperties> iterator = _client.GetDatabaseQueryIterator<DatabaseProperties>();
        List<string> databaseIds = new List<string>();

        while ( iterator.HasMoreResults )
        {
            FeedResponse<DatabaseProperties> response = await iterator.ReadNextAsync();
            foreach (DatabaseProperties db in response)
            {
                databaseIds.Add(db.Id);
            }
        }

        return databaseIds;
    }
    // Insert a document
    public async Task InsertAsync<T>(
        string databaseName,
        string containerName,
        T document,
        string partitionKey)
    {
        Container container = _client.GetContainer(
            databaseName,
            containerName);

        await container.CreateItemAsync(
            document,
            new PartitionKey(partitionKey));
    }

    // Read a document
    public async Task<T> GetAsync<T>(
        string databaseName,
        string containerName,
        string id,
        string partitionKey)
    {
        Container container = _client.GetContainer(
            databaseName,
            containerName);

        ItemResponse<T> response =
            await container.ReadItemAsync<T>(
                id,
                new PartitionKey(partitionKey));

        return response.Resource;
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
