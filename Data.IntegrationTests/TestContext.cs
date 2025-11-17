using System;
using Microsoft.EntityFrameworkCore;

namespace Data.IntegrationTests;

public static class TestContext
{
    public static SubscriptionContext CreateContext(string? dbName = null) {
        dbName ??= "TestDb_" + Guid.NewGuid(); // unique DB per test
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(dbName)
            .EnableSensitiveDataLogging()
            .Options;

        var ctx = new SubscriptionContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }
}

    