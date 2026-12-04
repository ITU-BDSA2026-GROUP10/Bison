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
    public void GetObservationDTOsConvertsCorrectlyFromObservation()
    {
        //Arrange
        SetUp();
        var TestAuthor = new Author{AuthorId = 1, Name = "NAME", Email = "EMAIL"};
        var TestTaxon = new Taxon{TaxonId = 1, dwc_TaxonID = "DWC_TAXONID", VernacularName = "VERNACULARNAME"};
        var TestObservation = new Observation{PostId = 1, Author = TestAuthor, Text = "TEXT", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, Taxon = TestTaxon, License = "LICENSED"};
        var TestObservations = new List<Observation> { TestObservation };
        
        //Act
        var ObservationDTOs = _postRepository.GetObservationDTOs(TestObservations);
        var ObservationDTO = ObservationDTOs[0];

        //Assert
        Assert.Equal(ObservationDTOs.Count(), TestObservations.Count());
        Assert.Equal(ObservationDTO.PostID, TestObservation.PostId);
        Assert.Equal(ObservationDTO.AuthorID, TestObservation.AuthorId);
        Assert.Equal(ObservationDTO.AuthorName, TestObservation.Author.Name);
        Assert.Equal(ObservationDTO.Text, TestObservation.Text);
        Assert.Equal(ObservationDTO.TimeStamp, TestObservation.TimeStamp.ToString());
        Assert.Equal(ObservationDTO.Taxon, TestObservation.Taxon);
        Assert.Equal(ObservationDTO.Taxon, TestTaxon);
        Assert.Equal(ObservationDTO.License, TestObservation.License);
    }

    [Fact]
    public void GetCommentDTOsConvertsCorrectlyFromComment()
    {
        //Arrange
        SetUp();
        var TestAuthor = new Author{AuthorId = 1, Name = "NAME", Email = "EMAIL"};
        var TestObservation = new Observation{PostId = 1, Author = TestAuthor, Text = "TEXT", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, License = "LICENSED"};
        var TestComment = new Comment{PostId = 0, Author = TestAuthor, Text = "THIS IS A COMMENT!!", AuthorId = TestAuthor.AuthorId, Observation = TestObservation};
        var TestComments = new List<Comment> { TestComment };
        
        //Act
        var CommentDTOs = _postRepository.GetCommentDTOs(TestComments);
        var CommentDTO = CommentDTOs[0];

        //Assert
        Assert.Equal(CommentDTOs.Count(), TestComments.Count());
        Assert.Equal(CommentDTO.ObservationID, TestComment.PostId);
        Assert.Equal(CommentDTO.AuthorID, TestComment.AuthorId);
        Assert.Equal(CommentDTO.AuthorName, TestComment.Author.Name);
        Assert.Equal(CommentDTO.Text, TestComment.Text);
        Assert.Equal(CommentDTO.TimeStamp, TestComment.TimeStamp.ToString());
    }

    [Fact]
    public void GetProposalDTOsConvertsCorrectlyFromProposal()
    {
        //Arrange
        SetUp();
        var TestAuthor = new Author{AuthorId = 1, Name = "NAME", Email = "EMAIL"};
        var TestTaxonWithVernacularName = new Taxon{TaxonId = 1, dwc_TaxonID = "DWC_TAXONID", VernacularName = "VERNACULARNAME"};
        var TestTaxonWithoutVernacularName = new Taxon{TaxonId = 2, dwc_TaxonID = "DWC_TAXONID"};
        
        var TestObservationWithVernacularName = new Observation{PostId = 1, Author = TestAuthor, Text = "I LOVE MY VERNACULARNAME", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, Taxon = TestTaxonWithVernacularName, License = "LICENSED"};
        var TestObservationWithoutVernacularName = new Observation{PostId = 2, Author = TestAuthor, Text = "I HATE VERNACULARNAMES", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, Taxon = TestTaxonWithoutVernacularName, License = "LICENSED"};
        
        var TestProposalWithVernacularName = new Proposal{PostId = 1, Author = TestAuthor, Text = "THIS IS A PROPOSAL!!", AuthorId = TestAuthor.AuthorId, Observation = TestObservationWithVernacularName, Taxon = TestTaxonWithVernacularName};
        var TestProposalWithoutVernacularName = new Proposal{PostId = 2, Author = TestAuthor, Text = "THIS IS A PROPOSAL!!", AuthorId = TestAuthor.AuthorId, Observation = TestObservationWithoutVernacularName, Taxon = TestTaxonWithoutVernacularName};
        var TestProposals = new List<Proposal> { TestProposalWithVernacularName, TestProposalWithoutVernacularName };
        
        //Act
        var ProposalDTOs = _postRepository.GetProposalDTOs(TestProposals);
        
        //Assert
        Assert.Equal(ProposalDTOs.Count(), TestProposals.Count());
        for(var i = 0; i < TestProposals.Count(); i++){
            var ProposalDTO = ProposalDTOs[i];
            var Proposal = TestProposals[i];
            
            Assert.Equal(ProposalDTO.AuthorName, Proposal.Author.Name);
            Assert.Equal(ProposalDTO.Text, Proposal.Text);
            if(Proposal.Taxon.VernacularName == null){
                Assert.Equal(ProposalDTO.Taxon, Proposal.Taxon.dwc_TaxonID);
            } else {
                Assert.Equal(ProposalDTO.Taxon, Proposal.Taxon.VernacularName);
            }
            Assert.Equal(ProposalDTO.TimeStamp, Proposal.TimeStamp.ToString());
        }
    }
}
