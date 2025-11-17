using Common.DTOs;
using Data.Entities;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IArtistRepository"/>.
/// </summary>
public class ArtistRepository : IArtistRepository {
    private readonly SubscriptionContext _context;
    public ArtistRepository(SubscriptionContext context) {
        _context = context;
    }
    
    /// <inheritdoc />
    public void CreateArtist(Artist artist) {
       
        artist.UserId = Guid.NewGuid();

        _context.Artists.Add(artist);
        _context.SaveChanges();
    }

    /// <inheritdoc />
    public Artist? GetArtist(Guid userId) {
        return _context.Artists.Find(userId);
    }
    
    /// <inheritdoc />
    public void UpdateArtist(Artist artist) {

        var existing = _context.Artists.Find(artist.UserId);
        if (existing is null)
            throw new KeyNotFoundException($"Artist '{artist.UserId}' was not found.");

        existing.Currency = artist.Currency;

        _context.SaveChanges();
    }
    
    /// <inheritdoc />
    public void DeleteArtist(Guid userId) {
        var artist = _context.Artists.Find(userId);
        if (artist is null)
            throw new KeyNotFoundException($"Artist '{userId}' was not found.");

        _context.Artists.Remove(artist);
        _context.SaveChanges();
    }
}