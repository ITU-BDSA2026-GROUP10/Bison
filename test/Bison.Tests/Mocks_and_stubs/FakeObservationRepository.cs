using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Bison.Tests.MocksAndStubs;

public class FakeObservationRepository : IObservationRepository
{
    List <ObservationDTO> obsDTO = new List<ObservationDTO>();
    public async Task<int> AddPost(Observation observation)
    {
        ObservationDTO dto = new ObservationDTO{PostId = observation.PostId,
                                                AuthorName = observation.Author.Name, Text = observation.Text, 
                                                TimeStamp = observation.TimeStamp.ToString()};
        obsDTO.Add(dto);
        return observation.PostId;
    }
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page) { throw new NotImplementedException(); }
    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int num = 0;
        List<ObservationDTO> result = new List<ObservationDTO>();
        foreach (ObservationDTO dto in obsDTO)
        {
            result.Add(dto);
        }
        return result;
    }
    public Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page) { throw new NotImplementedException(); }
    public Task<List<ObservationDTO>> ReadPostWithID(int ID) { throw new NotImplementedException(); } 
    public Task <int> AddFavorites(Author author, int id) { throw new NotImplementedException(); }
    public Task<int> RemoveFavorites(Author author, int id) { throw new NotImplementedException(); }
    public Task<List<ObservationDTO>> GetFavoritesFromAuthor(Author author) { throw new NotImplementedException(); }
    public Observation ReadObservationWithID(int ID)
    {
        foreach (ObservationDTO dto in obsDTO)
        {
            if (dto.PostId == ID)
            {
                Observation observation = new Observation{PostId = ID, Author = new Author{AuthorId = 1, Name = "", Email = ""}, Text = "", TimeStamp = DateTime.Now, License = dto.License};
                return observation;
            }
        }
        return null;
        throw new NotImplementedException();
    }
    public Task<List<ObservationDTO>> ReadPosts(){ throw new NotImplementedException(); }
     public Task<List<ObservationDTO>> ReadFavoriteObservationsFromAuthor(Author author, int page) {
        throw new NotImplementedException();
    }

    public async Task DeleteObservationsByAuthor(string author, int page)
    {
        throw new NotImplementedException();
    }
}