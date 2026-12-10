using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace LibraryAPI.Tests;

public class LibraryApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public LibraryApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Health_ReturnsOkAndHealthy()
    {
        // TODO 1 : Ajouter le paramètre manquant 
        var response = await _client.GetAsync("............");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_AllBooks_ReturnsSuccess()
    {
        // TODO 2 : Ajouter le paramètre manquant 
        var response = await _client.GetAsync("...............");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_BookById_ExistingId_ReturnsOkAndBook()
    {
        var bookToCreate = new Book(0, "DevOps for Beginners", "Kim Wave");
        // TODO 3 : Ajouter le paramètre manquant 
        var postResponse = await _client.PostAsJsonAsync(".............", bookToCreate);
        var createdBook = await postResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);
        var response = await _client.GetAsync($"/api/books/{createdBook.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetchedBook = await response.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(fetchedBook);
        Assert.Equal(createdBook.Id, fetchedBook.Id);
        Assert.Equal(createdBook.Title, fetchedBook.Title);
        Assert.Equal(createdBook.Author, fetchedBook.Author);
    }

    [Fact]
    public async Task Get_BookById_NonExistingId_ReturnsNotFound()
    {
        var nonExistingId = 99999;
        // TODO 4 : Ajouter le paramètre manquant 
        var response = await _client.GetAsync($"...................{nonExistingId}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_Book_ReturnsCreatedAndValidBook()
    {
        var bookToCreate = new Book(0, "AWS Cloud Essentials", "Kevin Marcus");
        // TODO 5 : Ajouter le paramètre manquant 
        var response = await _client.PostAsJsonAsync(".................", bookToCreate);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var createdBook = await response.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);
        Assert.True(createdBook.Id > 0);
        Assert.Equal(bookToCreate.Title, createdBook.Title);
        Assert.Equal(bookToCreate.Author, createdBook.Author);
        Assert.Equal($"/api/books/{createdBook.Id}", response.Headers.Location.OriginalString);
    }
}
