using System.Reflection;
using Bison.Core.Models;
using System.Net.Http.Json;
using System.Net;

namespace Bison.Tests;

public class EndToEndTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public EndToEndTests (CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UsersNotLoggedInCanAccessPublicTimeLine ()
    {
        // arrange
        // act
        var response = await _client.GetAsync("/obs");

        // assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    }

    [Fact]
    public async Task UsersNotLoggedInCannotPostObservations ()
    {
        // arrange
        Author author = new Author {AuthorId = 1, Name = "Sofie", Email = "verysecret@mail.com"};
        var observation = new Post {PostId = 1, Author = author, Text = "I saw a heron eating icecream", TimeStamp = DateTime.Now};

        // act
        var response = await _client.PostAsJsonAsync("/obs",observation);

        // assert
        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }
}

