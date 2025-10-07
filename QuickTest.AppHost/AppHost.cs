var builder = DistributedApplication.CreateBuilder(args);

// compute environment
var k8s = builder.AddKubernetesEnvironment("k8s-env");


// Storage Account
var storage = builder.AddAzureStorage("storage").RunAsEmulator(emulator =>
{
    emulator.WithDataVolume();
    emulator.WithLifetime(ContainerLifetime.Persistent);
});

var blobs = storage.AddBlobs("blobs");


// Cosmos DB
var cosmos = builder.AddAzureCosmosDB("cosmos-db").RunAsEmulator(
emulator =>
{
    emulator.WithPartitionCount(250);
    emulator.WithDataVolume();
    emulator.WithLifetime(ContainerLifetime.Persistent);
});

var team1Database = cosmos.AddCosmosDatabase("team1-orders-inventory-db");
var ordersContainer = team1Database.AddContainer("orders", "/customerId");
var inventoryContainer = team1Database.AddContainer("inventory", "/productId");
var shipmentsContainer = team1Database.AddContainer("shipments", "/shipmentId");

var team2Database = cosmos.AddCosmosDatabase("team2-user-support-db");
var profilesContainer = team2Database.AddContainer("userProfiles", "/userId");
var feedbackContainer = team2Database.AddContainer("feedback", "/feedbackId");
var ticketsContainer = team2Database.AddContainer("supportTickets", "/ticketId");

// Event Hub
var eventHub = builder.AddAzureEventHubs("event-hub").RunAsEmulator(emulator =>
{
    emulator.WithLifetime(ContainerLifetime.Persistent);
});

var acrHub = eventHub.AddHub("acrlogs");
var aksHub = eventHub.AddHub("akslogs");


var firstAspireAzureFunction = builder.AddAzureFunctionsProject<Projects.QuickTest_FirstAspireAzureFunctionApp>("FirstAspireAzureFunctionApp")
    .WithHostStorage(storage)
    .WithReference(blobs)
    .WithReference(acrHub)
    .WithReference(ordersContainer)
    .WithReference(inventoryContainer)
    .WithReference(shipmentsContainer)
    .WithComputeEnvironment(k8s);


builder.Build().Run();
