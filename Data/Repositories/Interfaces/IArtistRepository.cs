using Common.DTOs;
using Data.Entities;

namespace Data.Repositories.Interfaces;

/// <summary>
/// Provides methods for creating, retrieving, updating and deleting artist accounts,
/// as well as retrieving related subscription and billing information.
/// </summary>
public interface IArtistRepository
{ 
    /// <summary>
    /// Persists a new artist in the database.
    /// The Id should already be a valid Stripe user/account identifier.
    /// </summary>
    /// <param name="artist">The artist to be created.</param>
    void CreateArtist(Artist artist);
    
    /// <summary>
    /// Retrieves an artist by ID.
    /// </summary>
    /// <param name="userId">The unique artist/user identifier.</param>
    /// <returns>The matching artist if it exists; otherwise <c>null</c>.</returns>
    Artist? GetArtist(Guid userId);
    
    /// <summary>
    /// Updates an existing artist.
    /// </summary>
    /// <param name="artist">The updated artist entity.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the specified artist does not exist in the database.
    /// </exception>
    void UpdateArtist(Artist artist);
    
    /// <summary>
    /// Deletes an artist.
    /// </summary>
    /// <param name="userId">The unique artist/user identifier.</param>
    /// /// <exception cref="KeyNotFoundException">
    /// Thrown when the specified artist does not exist in the database.
    /// </exception>
    void DeleteArtist(Guid userId);
    
}