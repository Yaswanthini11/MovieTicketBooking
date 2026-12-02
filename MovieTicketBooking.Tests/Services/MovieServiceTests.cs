using Moq;
using MovieTicketBooking.DTOs.Movies;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repositories.Interfaces;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Tests.Services;

public class MovieServiceTests
{
    private readonly Mock<IMovieRepository> _repository = new();
    private readonly MovieService _service;

    public MovieServiceTests()
    {
        _service = new MovieService(_repository.Object);
    }

    [Fact]
    public async Task AddAsync_MapsRequestAndReturnsCreatedMovie()
    {
        var releaseDate = new DateTime(2026, 1, 15);
        var request = new CreateMovieRequest
        {
            Title = "Inception",
            Description = "A dream within a dream",
            DurationMinutes = 148,
            ReleaseDate = releaseDate,
            Language = "English",
            Genre = "Sci-Fi"
        };

        _repository
            .Setup(repository => repository.AddAsync(It.IsAny<Movie>()))
            .ReturnsAsync((Movie movie) =>
            {
                movie.MovieId = 7;
                return movie;
            });

        var result = await _service.AddAsync(request);

        Assert.Equal(7, result.MovieId);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.DurationMinutes, result.DurationMinutes);
        Assert.Equal(request.ReleaseDate, result.ReleaseDate);
        _repository.Verify(repository => repository.AddAsync(
            It.Is<Movie>(movie =>
                movie.Title == request.Title &&
                movie.Language == request.Language &&
                movie.Genre == request.Genre)), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMovieDoesNotExist_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(42))
            .ReturnsAsync((Movie?)null);

        var result = await _service.GetByIdAsync(42);

        Assert.Null(result);
        _repository.Verify(repository => repository.GetByIdAsync(42), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenMovieExists_UpdatesAndReturnsMovie()
    {
        var movie = new Movie
        {
            MovieId = 3,
            Title = "Old title",
            DurationMinutes = 100,
            Language = "English",
            Genre = "Drama"
        };
        var request = new UpdateMovieRequest
        {
            Title = "New title",
            Description = "Updated description",
            DurationMinutes = 120,
            ReleaseDate = new DateTime(2026, 2, 1),
            Language = "Tamil",
            Genre = "Action"
        };

        _repository.Setup(repository => repository.GetByIdAsync(3)).ReturnsAsync(movie);
        _repository
            .Setup(repository => repository.UpdateAsync(movie))
            .ReturnsAsync(movie);

        var result = await _service.UpdateAsync(3, request);

        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Language, result.Language);
        Assert.Equal(request.Genre, result.Genre);
        _repository.Verify(repository => repository.UpdateAsync(movie), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        _repository.Setup(repository => repository.DeleteAsync(9)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(9);

        Assert.True(result);
        _repository.Verify(repository => repository.DeleteAsync(9), Times.Once);
    }
}
