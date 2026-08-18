using System.IO;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Chanakya3.Data;

[Route("reimbursements")]
public class ReimbursementsController : Controller
{
    private readonly DBCntxClient _client;
    private readonly string _basePath;

    public ReimbursementsController(DBCntxClient client, IConfiguration config)
    {
        _client = client;
        // prefer production UNC, fall back to debug path if not set
        _basePath = config["BaseUNC"] ?? config["BaseUNCdebug"] ?? string.Empty;
    }

    [HttpGet("bill/{rid:int}")]
    public async Task<IActionResult> GetBill(int rid)
    {
        var rec = await _client.Reimbursements.FindAsync(rid);
        if (rec == null || string.IsNullOrWhiteSpace(rec.BillPath))
            return NotFound("Bill not found.");

        // If BillPath is an http(s) url, redirect
        if (Uri.TryCreate(rec.BillPath, UriKind.Absolute, out var uri) &&
            (uri.Scheme == "http" || uri.Scheme == "https"))
        {
            return Redirect(rec.BillPath);
        }

        // Resolve candidate path. If BillPath is relative, combine with _basePath
        var candidate = rec.BillPath!;
        if (!Path.IsPathRooted(candidate) && !string.IsNullOrEmpty(_basePath))
            candidate = Path.Combine(_basePath, candidate);

        try
        {
            candidate = Path.GetFullPath(candidate);
        }
        catch
        {
            return BadRequest("Invalid path.");
        }

        // Validate it's inside allowed base path
        if (string.IsNullOrEmpty(_basePath) ||
            !candidate.StartsWith(Path.GetFullPath(_basePath), StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Access denied.");
        }

        if (!System.IO.File.Exists(candidate))
            return NotFound("File not found on disk.");

        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(candidate, out var contentType))
            contentType = "application/octet-stream";

        var stream = System.IO.File.OpenRead(candidate);
        var fileName = Path.GetFileName(candidate);
        return File(stream, contentType, fileName);
    }
}