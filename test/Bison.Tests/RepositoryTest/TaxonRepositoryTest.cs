using Microsoft.AspNetCore.Mvc.Testing;
//using Microsoft.VisualStudio.TestPlatform.TestHost;
//using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.DTOs;
using System.Net;
using Bison.Core.Models;
using System.Net.Http.Json;
using Bison.Tests.MocksAndStubs;
using Microsoft.AspNetCore.Authorization;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Context;
using FluentAssertions;

namespace Bison.Tests.RepositoryTest;

public class TaxonRepositoryTests
{
    private DbContextOptions<BisonDBContext> options ;
    private IPostRepository _postRepository;
    private ITaxonRepository _taxonRepository;
    private Author author;
    private Taxon rootTaxon;
    private Taxon firstChildTaxon;
    private Taxon unrelatedTaxon;
    private DateTime timestamp;
    private Observation ROOTobservation;
    private Observation CHILDobservation;
    private Observation UNRELATEDobservation;
    private ObservationDTO relatedRootDTO;
    private ObservationDTO relatedChildDTO;
    private ObservationDTO unrelatedDTO;

    public TaxonRepositoryTests()
    {
        _postRepository = new PostRepositoryClass(null);
        _taxonRepository = new TaxonRepositoryClass(null);

        author = new Author{AuthorId = 100, Name = "Test author", Email = "Test@itu.dk"};

        rootTaxon = new Taxon{TaxonId = 10, dwc_TaxonID = "MST:ROOT TAXON DWC", VernacularName = "ROOT TAXON VERNACULAR", Parent = null};
        firstChildTaxon = new Taxon{TaxonId = 11, dwc_TaxonID = "MST:CHILD TAXON DWC", VernacularName = "CHILD TAXON VERNACULAR", Parent = rootTaxon};
        unrelatedTaxon = new Taxon{TaxonId = 12, dwc_TaxonID = "MST:UNRELATED TAXON DWC", VernacularName = "UNRELATED TAXON VERNACULAR", Parent = null};
    
        timestamp = DateTime.Now;

        ROOTobservation = new Observation{
            Author = author, 
            Taxon = rootTaxon,
            TimeStamp = timestamp,
            PostId = 1
        };

        CHILDobservation = new Observation
        {
            Author = author, 
            Taxon = firstChildTaxon,
            TimeStamp = timestamp,
            PostId = 3
        };
        
        UNRELATEDobservation = new Observation
        {
            Author = author, 
            Taxon = unrelatedTaxon,
            TimeStamp = timestamp,
            PostId = 2
        };
        
        unrelatedDTO = new ObservationDTO{
            AuthorID = UNRELATEDobservation.Author.AuthorId,
            AuthorName = UNRELATEDobservation.Author.Name,
            TimeStamp = UNRELATEDobservation.TimeStamp.ToString(),
            PostID = UNRELATEDobservation.PostId,
            Taxon = UNRELATEDobservation.Taxon.VernacularName
        };

        relatedRootDTO = new ObservationDTO{
            AuthorID = ROOTobservation.Author.AuthorId,
            AuthorName = ROOTobservation.Author.Name,
            TimeStamp = ROOTobservation.TimeStamp.ToString(),
            PostID = ROOTobservation.PostId,
            Text = null,
            Taxon = ROOTobservation.Taxon.VernacularName
        };

        relatedChildDTO = new ObservationDTO{
            AuthorID = CHILDobservation.Author.AuthorId,
            AuthorName = CHILDobservation.Author.Name,
            TimeStamp = CHILDobservation.TimeStamp.ToString(),
            PostID = CHILDobservation.PostId,
            Text = null,
            Taxon = CHILDobservation.Taxon.VernacularName
        };
        
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(connection)
            .Options;
    }

    public void SetUp(BisonDBContext context)
    {
        context.Database.EnsureCreated();

        _postRepository = new PostRepositoryClass(context);
        _taxonRepository = new TaxonRepositoryClass(context);
        
        //Act
        context.Taxons.Add(rootTaxon);
        context.Taxons.Add(firstChildTaxon);
        context.Taxons.Add(unrelatedTaxon);
        
        context.Observations.Add(ROOTobservation);
        context.Observations.Add(CHILDobservation);
        context.Observations.Add(UNRELATEDobservation);
        
        context.SaveChanges();
    }
    
    [Theory]
    [InlineData("ROOT TAXON VERNACULAR", 2, "ROOT TAXON VERNACULAR", "CHILD TAXON VERNACULAR")]
    public async Task FilterByRootIncludesRootAndChild(string taxonId, int expectedAmount, string firstVernacular, string secondVernacular)
    {
        //Arrange
        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);
            var result = await _taxonRepository.FilterByTaxon(1, taxonId);
            var firstObservation = result[0];
            var secondObservation = result[1];
 
            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedRootDTO).
                And.ContainEquivalentOf(relatedChildDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(firstVernacular);
            secondObservation.Taxon.Should().Be(secondVernacular);
        }
    }

    [Theory]
    [InlineData("CHILD TAXON VERNACULAR", 1, "CHILD TAXON VERNACULAR")]
    public async Task FilterByChildDoesntIncludesRoot(string taxonId, int expectedAmount, string vernacular)
    {
        //Arrange
        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);
            var result = await _taxonRepository.FilterByTaxon(1, taxonId);
            var firstObservation = result[0];
 
            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedChildDTO).
                And.NotContainEquivalentOf(relatedRootDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(vernacular);
        }
    }

    [Theory]
    [InlineData("MST:ROOT TAXON DWC", 2, "MST:ROOT TAXON DWC", "MST:CHILD TAXON DWC")]
    public async Task FilterByRootIncludesRootAndChildWithDWC(string taxonId, int expectedAmount, string firstDWC, string secondDWC)
    {
        //Arrange
        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);

            //In this test the taxons should not have vernacular names
            rootTaxon.VernacularName = null;
            firstChildTaxon.VernacularName = null;
            unrelatedTaxon.VernacularName = null;
            
            //Change the DTO taxons to match with dwc
            relatedRootDTO.Taxon = ROOTobservation.Taxon.dwc_TaxonID;
            relatedChildDTO.Taxon = CHILDobservation.Taxon.dwc_TaxonID;
            unrelatedDTO.Taxon = UNRELATEDobservation.Taxon.dwc_TaxonID;

            var result = await _taxonRepository.FilterByTaxon(1, taxonId);
            var firstObservation = result[0];
            var secondObservation = result[1];

            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedRootDTO).
                And.ContainEquivalentOf(relatedChildDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(firstDWC);
            secondObservation.Taxon.Should().Be(secondDWC);
        }
    }

    [Theory]
    [InlineData("MST:CHILD TAXON DWC", 1, "MST:CHILD TAXON DWC")]
    public async Task FilterByChildDoesntIncludesRootWithDWC(string taxonId, int expectedAmount, string vernacular)
    {
        //Arrange
        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);

            //In this test the taxons should not have vernacular names
            rootTaxon.VernacularName = null;
            firstChildTaxon.VernacularName = null;
            unrelatedTaxon.VernacularName = null;
            
            //Change the DTO taxons to match with dwc
            relatedRootDTO.Taxon = ROOTobservation.Taxon.dwc_TaxonID;
            relatedChildDTO.Taxon = CHILDobservation.Taxon.dwc_TaxonID;
            unrelatedDTO.Taxon = UNRELATEDobservation.Taxon.dwc_TaxonID;

            var result = await _taxonRepository.FilterByTaxon(0, taxonId);
            var firstObservation = result[0];
 
            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedChildDTO).
                And.NotContainEquivalentOf(relatedRootDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(vernacular);
        }
    }

    [Theory]
    [InlineData("ROOT TAXON VERNACULAR", 3, "ROOT TAXON VERNACULAR", "CHILD TAXON VERNACULAR", "GRANDCHILD TAXON VERNACULAR")]
    public async Task FilterWorksWithGrandChildrenWithVernacular(string taxonId, int expectedAmount, string firstVernacular, string secondVernacular, string thirdVernacular)
    {
        //Arrange
        var GrandChildTaxon = new Taxon{TaxonId = 13, dwc_TaxonID = "MST:GRANDCHILD TAXON DWC", VernacularName = "GRANDCHILD TAXON VERNACULAR", Parent = firstChildTaxon};
        var GrandChildobservation = new Observation
        {
            Author = author, 
            Taxon = GrandChildTaxon,
            TimeStamp = timestamp,
            PostId = 4
        };
        var GrandChildDTO = new ObservationDTO{
            AuthorID = GrandChildobservation.Author.AuthorId,
            AuthorName = GrandChildobservation.Author.Name,
            TimeStamp = GrandChildobservation.TimeStamp.ToString(),
            PostID = GrandChildobservation.PostId,
            Text = null,
            Taxon = GrandChildobservation.Taxon.VernacularName
        };

        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);
            context.Taxons.Add(GrandChildTaxon);
            context.Observations.Add(GrandChildobservation);
            context.SaveChanges();

            var result = await _taxonRepository.FilterByTaxon(1, taxonId);
            var firstObservation = result[0];
            var secondObservation = result[1];
            var thirdObservation = result[2];
 
            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedRootDTO).
                And.ContainEquivalentOf(relatedChildDTO).
                And.ContainEquivalentOf(GrandChildDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(firstVernacular);
            secondObservation.Taxon.Should().Be(secondVernacular);
            thirdObservation.Taxon.Should().Be(thirdVernacular);
        }
    }

    [Theory]
    [InlineData("MST:ROOT TAXON DWC", 3, "MST:ROOT TAXON DWC", "MST:CHILD TAXON DWC", "MST:GRANDCHILD TAXON DWC")]
    public async Task FilterWorksWithGrandChildrenWithDWC(string taxonId, int expectedAmount, string firstDWC, string secondDWC, string thirdDWC)
    {
        //Arrange
        var GrandChildTaxon = new Taxon{TaxonId = 13, dwc_TaxonID = "MST:GRANDCHILD TAXON DWC", VernacularName = null, Parent = firstChildTaxon};
        var GrandChildobservation = new Observation
        {
            Author = author, 
            Taxon = GrandChildTaxon,
            TimeStamp = timestamp,
            PostId = 4
        };
        var GrandChildDTO = new ObservationDTO{
            AuthorID = GrandChildobservation.Author.AuthorId,
            AuthorName = GrandChildobservation.Author.Name,
            TimeStamp = GrandChildobservation.TimeStamp.ToString(),
            PostID = GrandChildobservation.PostId,
            Text = null,
            Taxon = GrandChildobservation.Taxon.dwc_TaxonID
        };

        using (var context = new BisonDBContext(options))
        {
            //Act
            SetUp(context);
            context.Taxons.Add(GrandChildTaxon);
            context.Observations.Add(GrandChildobservation);
            context.SaveChanges();

            //In this test the taxons should not have vernacular names
            rootTaxon.VernacularName = null;
            firstChildTaxon.VernacularName = null;
            unrelatedTaxon.VernacularName = null;
            
            //Change the DTO taxons to match with dwc
            relatedRootDTO.Taxon = ROOTobservation.Taxon.dwc_TaxonID;
            relatedChildDTO.Taxon = CHILDobservation.Taxon.dwc_TaxonID;
            unrelatedDTO.Taxon = UNRELATEDobservation.Taxon.dwc_TaxonID;

            var result = await _taxonRepository.FilterByTaxon(1, taxonId);
            var firstObservation = result[0];
            var secondObservation = result[1];
            var thirdObservation = result[2];
 
            //Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAmount, result.Count());
            result.Should().ContainEquivalentOf(relatedRootDTO).
                And.ContainEquivalentOf(relatedChildDTO).
                And.ContainEquivalentOf(GrandChildDTO).
                And.NotContainEquivalentOf(unrelatedDTO);
            firstObservation.Taxon.Should().Be(firstDWC);
            secondObservation.Taxon.Should().Be(secondDWC);
            thirdObservation.Taxon.Should().Be(thirdDWC);
        }
    }

    [Fact]
    public async Task ReadTaxFromVernacularNameWorks()
    {
        //arrange
        using (var context = new BisonDBContext(options))
        {
           SetUp(context);

            //act
            var rootTax = _taxonRepository.ReadTaxFromVernacularName("ROOT TAXON VERNACULAR");
            var childTax = _taxonRepository.ReadTaxFromVernacularName("CHILD TAXON VERNACULAR");
            var unrelatedTax = _taxonRepository.ReadTaxFromVernacularName("UNRELATED TAXON VERNACULAR");
            
            //assert
            Assert.Equal(rootTaxon, rootTax);
            Assert.Equal(firstChildTaxon, childTax);
            Assert.Equal(unrelatedTaxon, unrelatedTax);
        }
    }
    
    [Fact]
    public async Task ReadTaxFromDWCNameWorks()
    {
        //arrange
        using (var context = new BisonDBContext(options))
        {
            SetUp(context);
            
            //act
            var rootTax = _taxonRepository.ReadTaxFromDWCName("MST:ROOT TAXON DWC");
            var childTax = _taxonRepository.ReadTaxFromDWCName("MST:CHILD TAXON DWC");
            var unrelatedTax = _taxonRepository.ReadTaxFromDWCName("MST:UNRELATED TAXON DWC");
            
            //assert
            Assert.Equal(rootTaxon, rootTax);
            Assert.Equal(firstChildTaxon, childTax);
            Assert.Equal(unrelatedTaxon, unrelatedTax);
        }
    }
}
//andre tests
//de test vi har lavet men med DWC i stedet for vernacular - ændre vernacular name i felterne til at være null
//en med root, child, grandchild, hvor grandchild dukker op når man filtrerer efter root (var en bug)
//filter på et helt andet taxon vil få ingen af de andre observationer til at dukke op