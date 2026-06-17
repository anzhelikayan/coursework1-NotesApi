using Microsoft.AspNetCore.Mvc;
using Moq;
using NotesApi.Controllers;
using NotesApi.Dtos;
using NotesApi.Services;
using Xunit;

namespace NotesApi.Tests;

public sealed class NotesControllerTests
{
    [Fact]
    public void GetById_ReturnsOk_WithNoteFromService()
    {
        var noteId = Guid.NewGuid();
        var service = new Mock<INoteService>();
        var response = new NoteResponse(
            noteId,
            Guid.NewGuid(),
            "student",
            null,
            null,
            "Title",
            "Content",
            false,
            false,
            DateTime.UtcNow,
            DateTime.UtcNow);

        service.Setup(notes => notes.GetById(noteId)).Returns(response);
        var controller = new NotesController(service.Object);

        var actionResult = controller.GetById(noteId);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Same(response, okResult.Value);
    }
}
