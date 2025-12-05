using Ardalis.Result;
using CDM.Application.Features.Documents.DTOs;
using CDM.Application.Features.Documents.Queries;
using CDM.WebApp.Models.Documents;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CDM.WebApp.Controllers;

[Route("api/documents")]
[ApiController]
public class DocumentsController : ControllerBase
{
    private readonly IQueryMediator _queryMediator;
    private readonly IWebHostEnvironment _environment;

    public DocumentsController(IQueryMediator queryMediator, IWebHostEnvironment environment)
    {
        _queryMediator = queryMediator;
        _environment = environment;
    }

    [HttpGet("regulations")]
    [ProducesResponseType(typeof(PagedResult<List<PublicDocumentDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<List<PublicDocumentDto>>>> GetRegulations(
        [FromQuery] GetDocumentsRequest request)
    {
        try
        {
            var query = new GetPublicDocumentsQuery
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Type = Domain.Enums.DocumentType.Regulations,
                SearchText = request.SearchText,
            };

            var result = await _queryMediator.QueryAsync(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Log the exception
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("resolutions")]
    [ProducesResponseType(typeof(PagedResult<List<PublicDocumentDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<List<PublicDocumentDto>>>> GetResolutions(
       [FromQuery] GetDocumentsRequest request)
    {
        try
        {
            var query = new GetPublicDocumentsQuery
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Type = Domain.Enums.DocumentType.Resolution,
                SearchText = request.SearchText,
            };

            var result = await _queryMediator.QueryAsync(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Log the exception
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("download/{id:guid}")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DownloadDocument(Guid id)
    {
        try
        {
            // Primero obtenemos la información del documento
            var documentQuery = new GetDocumentByIdQuery { DocumentId = id };
            var documentResult = await _queryMediator.QueryAsync(documentQuery);

            if (!documentResult.IsSuccess || documentResult.Value == null)
            {
                return NotFound(new { error = "Documento no encontrado" });
            }

            var document = documentResult.Value;

            // Verificamos que tenga ruta de archivo
            if (string.IsNullOrEmpty(document.PathUpload))
            {
                return BadRequest(new { error = "El documento no tiene archivo asociado" });
            }

            // Obtenemos el archivo físico
            var filePath = Path.Combine(_environment.WebRootPath, document.PathUpload.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { error = "Archivo no encontrado en el servidor" });
            }

            // Determinamos el content type
            var contentType = GetContentType(document.FileName);
            var fileName = WebUtility.UrlEncode(document.FileName);

            // Devolvemos el archivo
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, contentType, fileName);
        }
        catch (Exception ex)
        {
            // Log the exception
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno del servidor" });
        }
    }
    [HttpGet("view/{id:guid}")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ViewDocument(Guid id)
    {
        try
        {
            var documentQuery = new GetDocumentByIdQuery { DocumentId = id };
            var documentResult = await _queryMediator.QueryAsync(documentQuery);

            if (!documentResult.IsSuccess || documentResult.Value == null)
            {
                return NotFound(new { error = "Documento no encontrado" });
            }

            var document = documentResult.Value;

            if (string.IsNullOrEmpty(document.PathUpload))
            {
                return BadRequest(new { error = "El documento no tiene archivo asociado" });
            }

            var filePath = Path.Combine(_environment.WebRootPath, document.PathUpload.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { error = "Archivo no encontrado en el servidor" });
            }

            var contentType = GetContentType(document.FileName);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            // Para visualización en el navegador (inline)
            return File(fileBytes, contentType);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno del servidor" });
        }
    }

    private string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}
