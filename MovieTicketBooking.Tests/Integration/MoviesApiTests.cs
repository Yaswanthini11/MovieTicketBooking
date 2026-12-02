using System.Net;
using System.Net.Http.Json;
using MovieTicketBooking.DTOs.Movies;
using MovieTicketBooking.Tests.Infrastructure;

namespace MovieTicketBooking.Tests.Integration;

public class MoviesApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public MoviesApiTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetMovies_ReturnsSuccessAndAnEmptyCollectionInitially()
    {
        var response = await _client.GetAsync("/api/movies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var movies = await response.Content.ReadFromJsonAsync<List<MovieResponse>>();

        Assert.NotNull(movies);
        Assert.Empty(movies);
    }

    [Fact]
    public async Task GetMovieById_WhenMovieDoesNotExist_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/movies/1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
