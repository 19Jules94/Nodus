using Nodus.Application.Interfaces.Repositories;
using Nodus.Rag.Interfaces;

namespace Nodus.Tests.Application;

public class DocumentTest
{
    [Fact]
    public async Task GetDocument_WhenStreamIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var documentReaderMock = new Mock<IDocumentReader>();
        var ingestionServiceMock = new Mock<IDocumentIngestionService>();
        var ragRepositoryMock = new Mock<IRagRepository>();

        var service = new DocumentService(
            documentReaderMock.Object,
            ingestionServiceMock.Object,
            ragRepositoryMock.Object);

        // Act
        await Assert.ThrowsAsync<ArgumentNullException>(()=> service.GetDocument(null!, string.Empty));
  
        // Assert
        documentReaderMock.Verify(
            x => x.GetDocumentContent(It.IsAny<Stream>()),
            Times.Never);
    }

    [Fact]
    public async Task GetDocument_WhenStreamIsValid_ReturnsDocumentDTO()
    {
        // Arrange
        var documentReaderMock = new Mock<IDocumentReader>();
        var ingestionServiceMock = new Mock<IDocumentIngestionService>();
        var ragRepositoryMock = new Mock<IRagRepository>();

        var document = new Document
        {
            NumberPages = 1,
            Content = "Hola Nodus desde un documento creado con Moq"
        };

        documentReaderMock
            .Setup(x => x.GetDocumentContent(It.IsAny<Stream>()))
            .Returns(document);

        var service = new DocumentService(
            documentReaderMock.Object,
            ingestionServiceMock.Object,
            ragRepositoryMock.Object);

        var bytes = Encoding.UTF8.GetBytes("%PDF-1.7");
        using var stream = new MemoryStream(bytes);

        // Act
        var documentDto = await service.GetDocument(stream, "sample.pdf");

        // Assert
        Assert.Equal(1, documentDto.NumberPages);
        Assert.Equal(
            "Hola Nodus desde un documento creado con Moq",
            documentDto.ContentDocument);
        Assert.Equal("sample.pdf", documentDto.PathDocument);
    }

    [Fact]
    public async Task GetDocument_WhenFileIsNotPdf_ThrowsInvalidDataException()
    {
        // Arrange
        var documentReaderMock = new Mock<IDocumentReader>();
        var ingestionServiceMock = new Mock<IDocumentIngestionService>();
        var ragRepositoryMock = new Mock<IRagRepository>();

        var service = new DocumentService(
            documentReaderMock.Object,
            ingestionServiceMock.Object,
            ragRepositoryMock.Object);

        var bytes = Encoding.UTF8.GetBytes("Hola Nodus");
        using var stream = new MemoryStream(bytes);

        // Act
        await Assert.ThrowsAsync<InvalidDataException>(()=> service.GetDocument(stream, "archivo.txt"));

        // Assert
        documentReaderMock.Verify(
            x => x.GetDocumentContent(It.IsAny<Stream>()),
            Times.Never);
    }
}