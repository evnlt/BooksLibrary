using BooksLibrary.Application.Exceptions;
using FluentAssertions;
using Moq;

namespace BooksLibrary.Application.Tests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repository;
    
    private readonly BookService _sut;
    
    public BookServiceTests()
    {
        _repository = new Mock<IBookRepository>();
        
        _sut = new BookService(_repository.Object, new BookValidator());
    }
    
    [Fact]
    public async Task Add_ShouldCallRepository_WhenBookIsValid()
    {
        // Arrange
        var book = new Book
        {
            Title = "Clean Code",
            Author = "Robert Martin",
            Pages = 300
        };

        // Act
        await _sut.Add(book);

        // Assert
        _repository.Verify(r => r.Create(It.Is<Book>(b =>
            b.Title == "Clean Code" &&
            b.Author == "Robert Martin" &&
            b.Pages == 300
        )), Times.Once);
    }

    [Fact]
    public async Task Add_ShouldThrow_WhenBookIsInvalid()
    {
        // Arrange
        var book = new Book
        {
            Title = "",
            Author = "Author",
            Pages = 10
        };

        // Act
        var act = async () => await _sut.Add(book);

        // Assert
        await act.Should()
            .ThrowAsync<BookValidationException>()
            .WithMessage(BookValidationMessages.TitleEmpty);

        _repository.Verify(r => r.Create(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task GetAll_ShouldReturnSortedByAuthorThenTitle_ExpectedResult()
    {
        // Arrange
        _repository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<Book>
            {
                new Book { Title = "Z Book", Author = "B Author", Pages = 100 },
                new Book { Title = "A Book", Author = "A Author", Pages = 100 },
                new Book { Title = "B Book", Author = "A Author", Pages = 100 }
            });

        // Act
        var result = (await _sut.GetAll()).ToList();

        // Assert
        result.Should().HaveCount(3);

        result[0].Author.Should().Be("A Author");
        result[0].Title.Should().Be("A Book");

        result[1].Author.Should().Be("A Author");
        result[1].Title.Should().Be("B Book");

        result[2].Author.Should().Be("B Author");
        result[2].Title.Should().Be("Z Book");
    }

    [Fact]
    public async Task Search_ShouldBeCaseInsensitive_AndMatchTitle()
    {
        // Arrange
        _repository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<Book>
            {
                new Book { Title = "Clean Code", Author = "A", Pages = 100 },
                new Book { Title = "The Clean Coder", Author = "B", Pages = 100 },
                new Book { Title = "Random Book", Author = "C", Pages = 100 }
            });

        // Act
        var result = (await _sut.Search("clean")).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(b => b.Title == "Clean Code");
        result.Should().Contain(b => b.Title == "The Clean Coder");
    }
}