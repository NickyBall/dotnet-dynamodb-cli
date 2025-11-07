// See https://aka.ms/new-console-template for more information
using Amazon.DynamoDBv2;
using DynamoDb.Cli;

Console.WriteLine("Hello, World!");

// Initialize (use dependency injection or create manually)
var dynamoDbClient = new AmazonDynamoDBClient();
var qrService = new QRCodeService(dynamoDbClient, "deposit-qr");

// Save QR code to DynamoDB
string qrId = await qrService.SaveQRCodeAsync("00020101021229370016A000000677010111021301055681509315802TH530376454072000.006304C022", ttlMinutes: 5);

// Use the ID to construct the display URL
string displayUrl = $"https://your-amplify-app.amplifyapp.com?id={qrId}";