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
public class EmptyPostRepository : IPostRepository
{

    //The methods cannot be left empty becuase error CS0161: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/jump-statement-errors
    //Instead use this exception: https://learn.microsoft.com/en-us/dotnet/api/system.notimplementedexception?view=net-10.0
    public Task<List<CommentDTO>> ReadCommentsWithID(int ID)
    {
        throw new NotImplementedException();
    }
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page)
    {
        return Task.FromResult(new List<ObservationDTO>());
    }
    public Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        throw new NotImplementedException();
    }

    public Observation ReadObservationWithID(int id)
    {
        throw new NotImplementedException();
    }
    public Task<List<ProposalDTO>> ReadProposalsWithID(int ID)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/)
    {
        throw new NotImplementedException();
    }
    /*public async Task<List<ObservationDTO>> ReadPosts()
    {
        throw new NotImplementedException();
    }*/

    public int GetMaxPostId() { return 0; }
    public Task<int> AddPost(Observation observation)
    {
        throw new NotImplementedException();
    }

    public Taxon ReadTaxonWithID(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Boolean> DoesThisAuthorExist(Author author)
    {
        throw new NotImplementedException();
    }
    public Task<int> GetAuthorIdFromAuthor(Author author)
    {
        throw new NotImplementedException();
    }
    public Task<Author> GetAuthorFromDatabase(string name, string email)
    {
        throw new NotImplementedException();
    }
    public int GetMaxAuthorId() { return 0; }

    public Task<int> AddAuthor(Author author, int authorId)
    {
        throw new NotImplementedException();
    }

    public Task<int> AddComments(Comment comment)
    {
        throw new NotImplementedException();
    }
    public Task<int> AddProposals(Proposal proposal)
    {
        throw new NotImplementedException();
    }

    public Task<int> AddFavorites(Author author, int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<ObservationDTO>> GetFavoritesFromAuthor(Author author)
    {
        throw new NotImplementedException();
    }
    public Task<List<TaxonDTO>> GetAllTaxons()
    {
        throw new NotImplementedException();
    }

    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {
        throw new NotImplementedException();
    }
    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {
        throw new NotImplementedException();
    }

    public Task<int> RemoveFavorites(Author author, int id)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAuthor(Author author)
    {
        throw new NotImplementedException();
    }
    public List<ObservationDTO> GetObservationDTOs(List<Observation> queryResult)
    {
        throw new NotImplementedException();
    }

    public Task AnonymizeAuthor(Author author)
    {
        throw new NotImplementedException();
    }
    
    /*public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult)
    {
        throw new NotImplementedException();
    }*/
    /*public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult)
    {
        throw new NotImplementedException();
    }*/
}