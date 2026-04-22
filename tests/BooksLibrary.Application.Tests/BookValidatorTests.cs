using BooksLibrary.Application.Exceptions;
using FluentAssertions;

namespace BooksLibrary.Application.Tests;

public class BookValidatorTests
{
    private readonly BookValidator _sut;
    
    public BookValidatorTests()
    {
        _sut = new BookValidator();
    }
    
    [Fact]
    public void Validate_ShouldThrow_WhenTitleIsEmpty()
    {
        // Arrange
        var book = new Book { Title = "", Author = "A", Pages = 1 };

        // Act
        var act = () => _sut.Validate(book);

        // Assert
        act.Should()
            .Throw<BookValidationException>()
            .WithMessage(BookValidationMessages.TitleEmpty);
    }

    [Fact]
    public void Validate_ShouldThrow_WhenAuthorIsEmpty()
    {
        // Arrange
        var book = new Book { Title = "T", Author = "", Pages = 1 };

        // Act
        var act = () => _sut.Validate(book);

        // Assert
        act.Should()
            .Throw<BookValidationException>()
            .WithMessage(BookValidationMessages.AuthorEmpty);
    }

    [Fact]
    public void Validate_ShouldThrow_WhenPagesInvalid()
    {
        // Arrange
        var book = new Book { Title = "T", Author = "A", Pages = 0 };

        // Act
        var act = () => _sut.Validate(book);

        // Assert
        act.Should()
            .Throw<BookValidationException>()
            .WithMessage(BookValidationMessages.PagesInvalid);
    }

    [Fact]
    public void Validate_ShouldNotThrow_WhenValid()
    {
        // Arrange
        var book = new Book { Title = "T", Author = "A", Pages = 10 };

        // Act
        var act = () => _sut.Validate(book);

        // Assert
        act.Should().NotThrow();
    }
}