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

namespace Bison.Tests;

public class UnitTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnsPageOne(int page)
    {

        //Act
        int result = ObservationService.ValidPageNumber(page);

        //Assert
        Assert.Equal(1, result);
    }


    [Fact]
    public void ValidPageNumberReturnsSamePage()
    {
        //Arrange 
        int page = 3;

        //Act
        int result = ObservationService.ValidPageNumber(page);

        //Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public async Task EmptyObservationsReturnsEmptyList()
    {
        //Arrange 
        EmptyPostRepository repository = new EmptyPostRepository();
        ObservationService service = new ObservationService(repository);

        //Act
        var result = await service.GetObservations(1);


        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task EmptyAuthorObservationsReturnsEmptyList()
    {
        //Arrange 
        EmptyPostRepository repository = new EmptyPostRepository();
        ObservationService service = new ObservationService(repository);
        string author = "Raamin";

        //Act
        var result = await service.GetObservationsFromAuthor(author, 1);


        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AuthorObservationsReturnsCorrectData()
    {
        //Arrange 
        SinglePostRepository repository = new SinglePostRepository();
        ObservationService service = new ObservationService(repository);
        string author = "Raamin";

        //Act
        var result = await service.GetObservationsFromAuthor(author, 1);
        var observation = result[0];

        //Assert
        Assert.NotEmpty(result);
        Assert.Equal("Raamin", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
        Assert.Equal("10/25/26 12:00:00", observation.Timestamp);
    }


    [Fact]
    public async Task GetObservationReturnsCorrectData()
    {
        //Arrange 
        SinglePostRepository repository = new SinglePostRepository();
        ObservationService service = new ObservationService(repository);

        //Act
        var result = await service.GetObservations(1);
        var observation = result[0];

        //Assert
        Assert.Single(result);
        Assert.Equal("Raamin", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
        Assert.Equal("10/25/26 12:00:00", observation.Timestamp);
    }

    /*[Fact]
    public async Task MessageRepositoryUnitTest1()
    {
        // Arrange
        using var connection = new SqliteConnection("Filename=:memory:");
        await connection.OpenAsync();
        BisonDBContext _context;
        var builder = _context.UseSqlite(connection);
        using var context = new BisonDBcontext(builder.Options);
        await context.Database.EnsureCreatedAsync(); // Applies the schema to the database
        IPostRepository repository = new FakePostRepository(context);
        IObservationService service = new ObservationService(repository);
        int nr = 4;

        // Act
        var result = repository.ReadPosts(nr);
        var task = service.GetObservations(nr);

        //Assert
        Assert.NotNull(result);
    }*/

    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromObservationDTO()
    {
        //Arrange
        var TestObservationDTO = new ObservationDTO(){PostID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", TimeStamp = "TIMESTAMP", License = "by"};
        var ObservationDTOList = new List<ObservationDTO> { TestObservationDTO };

        //Act
        var ObservationService = new ObservationService(null);
        var ObservationViewModels = ObservationService.GetObservationViewModels(ObservationDTOList);
        
        //Assert
        Assert.Equal(ObservationDTOList.Count(), ObservationViewModels.Count());
        for(int i = 0; i < ObservationDTOList.Count(); i++)
        {
            var ObservationViewModel = ObservationViewModels[i];
            var DTO = ObservationDTOList[i];
            Assert.Equal(DTO.PostID, ObservationViewModel.PostId);
            Assert.Equal(DTO.AuthorName, ObservationViewModel.Author);
            Assert.Equal(DTO.Text, ObservationViewModel.Message);
            Assert.Equal(DTO.TimeStamp, ObservationViewModel.Timestamp);
            Assert.Equal(typeof(Observation), ObservationViewModel.type);
            Assert.Equal(DTO.License, ObservationViewModel.License);
            Assert.Null(ObservationViewModel.taxon);
        }
    }

    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromCommentDTO()
    {
        //Arrange
        var TestCommentDTO = new CommentDTO(){ObservationID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", TimeStamp = "TIMESTAMP"};
        var CommentDTOList = new List<CommentDTO>{ TestCommentDTO };

        //Act
        var ObservationService = new ObservationService(null);
        var ObservationViewModels = ObservationService.GetObservationViewModels(CommentDTOList);
        
        //Assert
        Assert.Equal(CommentDTOList.Count(), ObservationViewModels.Count());
        for(int i = 0; i < CommentDTOList.Count(); i++)
        {
            var ObservationViewModel = ObservationViewModels[i];
            var DTO = CommentDTOList[i];
            Assert.Equal(DTO.ObservationID, ObservationViewModel.PostId);
            Assert.Equal(DTO.AuthorName, ObservationViewModel.Author);
            Assert.Equal(DTO.Text, ObservationViewModel.Message);
            Assert.Equal(DTO.TimeStamp, ObservationViewModel.Timestamp);
            Assert.Equal(typeof(Comment), ObservationViewModel.type);
            Assert.Null(ObservationViewModel.License);
            Assert.Null(ObservationViewModel.taxon);
        }
    }

    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromProposalDTO()
    {
        //Arrange
        var TestProposalDTO = new ProposalDTO(){ObservationID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", Taxon = "TAXON", TimeStamp = "TIMESTAMP"};
        var ProposalDTOList = new List<ProposalDTO>{ TestProposalDTO };

        //Act
        var ObservationService = new ObservationService(null);
        var ObservationViewModels = ObservationService.GetObservationViewModels(ProposalDTOList);
        
        //Assert
        Assert.Equal(ProposalDTOList.Count(), ObservationViewModels.Count());
        for(int i = 0; i < ProposalDTOList.Count(); i++)
        {
            var ObservationViewModel = ObservationViewModels[i];
            var DTO = ProposalDTOList[i];
            Assert.Equal(DTO.ObservationID, ObservationViewModel.PostId);
            Assert.Equal(DTO.AuthorName, ObservationViewModel.Author);
            Assert.Equal(DTO.Text, ObservationViewModel.Message);
            Assert.Equal(DTO.TimeStamp, ObservationViewModel.Timestamp);
            Assert.Equal(typeof(Proposal), ObservationViewModel.type);
            Assert.Null(ObservationViewModel.License);
            Assert.Equal(DTO.Taxon, ObservationViewModel.taxon);
        }
    }
}

public class EmptyPostRepository : IPostRepository
{
    public Task<List<ObservationDTO>> ReadPosts(int page)
    {
        //https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.fromresult?view=net-10.0
        //This line returns an already completed task containing an empty list 
        return Task.FromResult(new List<ObservationDTO>());
    }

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
        return null;
    }
    public Task<List<ProposalDTO>> ReadProposalsWithID(int ID)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadPosts()
    {
        throw new NotImplementedException();
    }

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
    public Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
    public Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
}

public class SinglePostRepository : IPostRepository
{
    public Task<List<ObservationDTO>> ReadPosts(int page)
    {
        ObservationDTO observation = new ObservationDTO
        {
            AuthorName = "Raamin",
            Text = "I saw a penguin",
            TimeStamp = "10/25/26 12:00:00",
        };
        return Task.FromResult(new List<ObservationDTO> { observation });
    }

    //The methods cannot be left empty becuase error CS0161: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/jump-statement-errors
    //Instead use this exception: https://learn.microsoft.com/en-us/dotnet/api/system.notimplementedexception?view=net-10.0
    public Task<List<CommentDTO>> ReadCommentsWithID(int ID)
    {
        throw new NotImplementedException();
    }
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page)
    {
        ObservationDTO observation = new ObservationDTO
        {
            AuthorName = author,
            Text = "I saw a penguin",
            TimeStamp = "10/25/26 12:00:00",
        };
        return Task.FromResult(new List<ObservationDTO> { observation });
    }
    public Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        throw new NotImplementedException();
    }
    public Task<List<ProposalDTO>> ReadProposalsWithID(int ID)
    {
        throw new NotImplementedException();
    }

    public Observation ReadObservationWithID(int id)
    {
        return null;
    }
    public async Task<List<ObservationDTO>> ReadPosts()
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/)
    {
        throw new NotImplementedException();
    }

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
    public Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
    public Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
}


// https://moleseyhill.com/2009-07-06-unit-testing-with-repository-pattern.html
public class FakePostRepository : IPostRepository
{
    private readonly BisonDBContext _context;
    // new BisonDBContext(Configuration.ConnectionStrings["FakeRepoTest"].ConnectionString);

    public FakePostRepository()
    { }

    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int numberOfObs = 32;

        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page - 1) * numberOfObs).Take(numberOfObs);

        // Execute the query and store the results
        var result = await query.ToListAsync();

        return GetObservationDTO(result);
    }
    private List<ObservationDTO> GetObservationDTO(List<Observation> queryResult)
    {
        var posts = new List<ObservationDTO>();
        foreach (var obs in queryResult)
        {
            posts.Add(new ObservationDTO
            {
                PostID = obs.PostId,
                AuthorID = obs.Author.AuthorId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                TimeStamp = obs.TimeStamp.ToString()
            });
        }
        return posts;
    }
    public async Task<List<ObservationDTO>> ReadPosts()
    {
        throw new NotImplementedException();
    }
    public Observation ReadObservationWithID(int id)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/)
    {
        throw new NotImplementedException();
    }
    public Taxon ReadTaxonWithID(int id)
    {
        throw new NotImplementedException();
    }
    //The following are simply not written yet:
    public async Task<List<ProposalDTO>> ReadProposalsWithID(int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ObservationDTO>> ReadPostWithID(int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<CommentDTO>> ReadCommentsWithID(int p)
    {
        throw new NotImplementedException();
    }

    public int GetMaxPostId() { return 0; }
    public Task<int> AddPost(Observation obs)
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
    public Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
    public Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int id)
    {
        throw new NotImplementedException();
    }
}