using System;
using System.Security.Cryptography;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace DynamoDb.Cli;

public class QRCodeService
{
    private readonly IAmazonDynamoDB _dynamoDbClient;
    private readonly string _tableName;

    public QRCodeService(IAmazonDynamoDB dynamoDbClient, string tableName = "deposit-qr")
    {
        _dynamoDbClient = dynamoDbClient;
        _tableName = tableName;
    }

    public async Task<string> SaveQRCodeAsync(string qrString, int ttlMinutes = 5)
    {
        // Generate unique ID
        string id = GenerateUniqueId();

        // Calculate expiration timestamps
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long expiresAt = now + (ttlMinutes * 60);

        // Create DynamoDB item
        var item = new Dictionary<string, AttributeValue>
        {
            ["qrpayment"] = new AttributeValue { S = id },
            ["qrstring"] = new AttributeValue { S = qrString },
            ["createdAt"] = new AttributeValue { N = now.ToString() },
            ["expiresAt"] = new AttributeValue { N = expiresAt.ToString() },
            ["ttl"] = new AttributeValue { N = expiresAt.ToString() }
        };

        // Put item in DynamoDB
        var request = new PutItemRequest
        {
            TableName = _tableName,
            Item = item
        };

        await _dynamoDbClient.PutItemAsync(request);

        return id;
    }

    private string GenerateUniqueId()
    {
        byte[] randomBytes = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        return BitConverter.ToString(randomBytes).Replace("-", "").ToLower();
    }
}
