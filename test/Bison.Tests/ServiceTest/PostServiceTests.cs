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

namespace Bison.Tests.ServiceTest;

public class PostServiceUnit
{
    private IPostRepository _postRepository;
    private IObservationRepository _observationRepository;
    private List<ObservationViewModel> _obs;
    private PostService _service;
    public void SetUp ()
    {
        _postRepository = new FakePostRepository();
        _observationRepository = new FakeObservationRepository();
        _service = new PostService(_postRepository);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnsPageOne(int page)
    {
        IPostRepository repository = new SinglePostRepository();
        IPostService postService = new PostService(repository);
        //Act
        int result = postService.ValidPageNumber(page);

        //Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void ValidPageNumberReturnsSamePage()
    {
        //Arrange 
        int page = 3;
        IPostRepository repository = new SinglePostRepository();
        IPostService postService = new PostService(repository);

        //Act
        int result = postService.ValidPageNumber(page);

        //Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromObservationDTO()
    {
        //Arrange
        SetUp();
        var TestObservationDTO = new ObservationDTO(){PostID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", TimeStamp = "TIMESTAMP", License = "by"};
        var ObservationDTOList = new List<ObservationDTO> { TestObservationDTO };

        //Act
        var ObservationViewModels = _service.GetObservationViewModels(ObservationDTOList);
        var ObservationViewModel = ObservationViewModels[0];

        //Assert
        Assert.Equal(ObservationDTOList.Count(), ObservationViewModels.Count());
        Assert.Equal(TestObservationDTO.PostID, ObservationViewModel.PostId);
        Assert.Equal(TestObservationDTO.AuthorName, ObservationViewModel.Author);
        Assert.Equal(TestObservationDTO.Text, ObservationViewModel.Message);
        Assert.Equal(TestObservationDTO.TimeStamp, ObservationViewModel.Timestamp);
        Assert.Equal(typeof(Observation), ObservationViewModel.type);
        Assert.Equal(TestObservationDTO.License, ObservationViewModel.License);
        Assert.Null(ObservationViewModel.taxon);
    }

    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromCommentDTO()
    {
        //Arrange
        SetUp();
        var TestCommentDTO = new CommentDTO(){ObservationID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", TimeStamp = "TIMESTAMP"};
        var CommentDTOList = new List<CommentDTO>{ TestCommentDTO };

        //Act
        var ObservationViewModels = _service.GetObservationViewModels(CommentDTOList);
        var ObservationViewModel = ObservationViewModels[0];

        //Assert
        Assert.Equal(CommentDTOList.Count(), ObservationViewModels.Count());
        Assert.Equal(TestCommentDTO.ObservationID, ObservationViewModel.PostId);
        Assert.Equal(TestCommentDTO.AuthorName, ObservationViewModel.Author);
        Assert.Equal(TestCommentDTO.Text, ObservationViewModel.Message);
        Assert.Equal(TestCommentDTO.TimeStamp, ObservationViewModel.Timestamp);
        Assert.Equal(typeof(Comment), ObservationViewModel.type);
        Assert.Null(ObservationViewModel.License);
        Assert.Null(ObservationViewModel.taxon);
    }
    [Fact]
    public void GetObservationViewModelsConvertCorrectlyFromProposalDTO()
    {
        //Arrange
        SetUp();
        var TestProposalDTO = new ProposalDTO(){ObservationID = 0, AuthorID = 0, AuthorName = "NAME", Text = "TEXT", Taxon = "TAXON", TimeStamp = "TIMESTAMP"};
        var ProposalDTOList = new List<ProposalDTO>{ TestProposalDTO };

        //Act
        var ObservationViewModels = _service.GetObservationViewModels(ProposalDTOList);
        var ObservationViewModel = ObservationViewModels[0];
        
        //Assert
        Assert.Equal(ProposalDTOList.Count(), ObservationViewModels.Count());
        Assert.Equal(TestProposalDTO.ObservationID, ObservationViewModel.PostId);
        Assert.Equal(TestProposalDTO.AuthorName, ObservationViewModel.Author);
        Assert.Equal(TestProposalDTO.Text, ObservationViewModel.Message);
        Assert.Equal(TestProposalDTO.TimeStamp, ObservationViewModel.Timestamp);
        Assert.Equal(typeof(Proposal), ObservationViewModel.type);
        Assert.Null(ObservationViewModel.License);
        Assert.Equal(TestProposalDTO.Taxon, ObservationViewModel.taxon);
    }
}
