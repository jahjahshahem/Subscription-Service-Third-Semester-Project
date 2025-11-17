using System;
using System.Collections.Generic;
using System.Linq;
using Common.DTOs;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Data.IntegrationTests;
public class ArtistRepositoryTests { 
    private static SubscriptionContext CreateContext() {
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SubscriptionContext(options);
    }
    private static Artist NewArtist(string currency = "USD")
        => new Artist { Currency = currency };

    [Fact]
    public void CreateArtist_AssignsGuid_And_Persists() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var artist = NewArtist("USD");

        // Act.
        repo.CreateArtist(artist);

        // Assert.
        Assert.NotEqual(Guid.Empty, artist.UserId);

        var fromDb = ctx.Artists.Single();
        Assert.Equal(artist.UserId, fromDb.UserId);
        Assert.Equal("USD", fromDb.Currency);
    }

    [Fact]
    public void GetArtist_ReturnsNull_WhenNotFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var id = Guid.NewGuid();

        // Act.
        var result = repo.GetArtist(id);

        // Assert.
        Assert.Null(result);
    }

    [Fact]
    public void GetArtist_ReturnsEntity_WhenFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var artist = NewArtist("EUR");
        repo.CreateArtist(artist);

        // Act.
        var fetched = repo.GetArtist(artist.UserId);

        // Assert.
        Assert.NotNull(fetched);
        Assert.Equal(artist.UserId, fetched!.UserId);
        Assert.Equal("EUR", fetched.Currency);
    }

    [Fact]
    public void UpdateArtist_Throws_WhenNotFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var missing = new Artist { UserId = Guid.NewGuid(), Currency = "EUR" };

        // Act & Assert.
        var ex = Assert.Throws<KeyNotFoundException>(() => repo.UpdateArtist(missing));
        Assert.Contains("was not found", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UpdateArtist_UpdatesCurrency_WhenFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var artist = NewArtist("USD");
        repo.CreateArtist(artist);

        // Act.
        artist.Currency = "DKK";
        repo.UpdateArtist(artist);

        // Assert.
        var fromDb = ctx.Artists.AsNoTracking().Single();
        Assert.Equal("DKK", fromDb.Currency);
    }

    [Fact]
    public void DeleteArtist_Throws_WhenNotFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var id = Guid.NewGuid();

        // Act & Assert.
        var ex = Assert.Throws<KeyNotFoundException>(() => repo.DeleteArtist(id));
        Assert.Contains("was not found", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DeleteArtist_RemovesEntity_WhenFound() {
        // Arrange.
        using var ctx = CreateContext();
        var repo = new ArtistRepository(ctx);
        var artist = NewArtist("USD");
        repo.CreateArtist(artist);

        // Act.
        repo.DeleteArtist(artist.UserId);

        // Assert.
        Assert.Empty(ctx.Artists.ToList());
    }
}
