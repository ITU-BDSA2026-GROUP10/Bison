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

namespace Bison.Tests.RepositoryTest;

public class PostRepositoryUnitTest
{
    private IPostRepository _postRepository;
    public void SetUp ()
    {
        _postRepository = new PostRepositoryClass(null);
    }
    
    [Fact]
    public void GetObservationDTOConvertsCorrectlyFromObservation()
    {
        SetUp();
        var TestAuthor = new Author{AuthorId = 1, Name = "NAME", Email = "EMAIL"};
        var TestTaxon = new Taxon{TaxonId = 1, dwc_TaxonID = "DWC_TAXONID", VernacularName = "VERNACULARNAME"};
        var TestObservation = new Observation{PostId = 1, Author = TestAuthor, Text = "TEXT", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, Taxon = TestTaxon, License = "LICENSED"};
        var TestObservations = new List<Observation> { TestObservation };
        
        var ObservationDTOs = _postRepository.GetObservationDTO(TestObservations);
        var ObservationDTO = ObservationDTOs[0];

        Assert.Equal(TestObservations.Count(), ObservationDTOs.Count());
        Assert.Equal(ObservationDTO.PostID, TestObservation.PostId);
        Assert.Equal(ObservationDTO.AuthorID, TestObservation.AuthorId);
        Assert.Equal(ObservationDTO.AuthorName, TestObservation.Author.Name);
        Assert.Equal(ObservationDTO.Text, TestObservation.Text);
        Assert.Equal(ObservationDTO.TimeStamp, TestObservation.TimeStamp.ToString());
        Assert.Equal(ObservationDTO.Taxon, TestObservation.Taxon);
        Assert.Equal(ObservationDTO.License, TestObservation.License);
    }
}
