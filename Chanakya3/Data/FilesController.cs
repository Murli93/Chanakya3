using Chanakya3.Data;
using FaceRecognitionDotNet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.UniversalAccessibility.Drawing;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;


namespace Chanakya3.Controllers
{
    [Route("api/[controller]")]
    public class FilesController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly DbCntx _db;
        private readonly DbCntxAss _dbAss;
        private readonly string _faceModelDir;
        private readonly IConfiguration _configuration;


        public FilesController(IWebHostEnvironment env, DbCntx db, DbCntxAss dbAss, IConfiguration configuration)
        {
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _dbAss = dbAss ?? throw new ArgumentNullException(nameof(dbAss));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _faceModelDir = Path.Combine(_env.ContentRootPath, "models");
        }

        [HttpPost("combine")]
        public IActionResult CombineFiles([FromBody] CombineRequest request)
        {
            if (request == null || request.Files == null || request.Files.Count == 0 || string.IsNullOrWhiteSpace(request.MobileNo))
                return BadRequest("Invalid request");

            var outputFileName = $"new_{request.MobileNo}.pdf";
            var outputDir = Path.GetDirectoryName(request.Files[0]);
            var outputPath = Path.Combine(outputDir, outputFileName);

            using (var outPdf = new PdfDocument())
            {
                foreach (var filePath in request.Files)
                {
                    var ext = Path.GetExtension(filePath).ToLowerInvariant();
                    if (ext == ".pdf")
                    {
                        using (var inputStream = System.IO.File.OpenRead(filePath))
                        {
                            var inputPdf = PdfReader.Open(inputStream, PdfDocumentOpenMode.Import);
                            for (int i = 0; i < inputPdf.PageCount; i++)
                            {
                                outPdf.AddPage(inputPdf.Pages[i]);
                            }
                        }
                    }
                    else if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        var page = outPdf.AddPage();
                        using (var xgr = XGraphics.FromPdfPage(page))
                        using (var img = XImage.FromFile(filePath))
                        {
                            page.Width = img.PixelWidth * 72 / img.HorizontalResolution;
                            page.Height = img.PixelHeight * 72 / img.VerticalResolution;
                            xgr.DrawImage(img, 0, 0, page.Width, page.Height);
                        }
                    }
                }
                outPdf.Save(outputPath);
            }

            return Ok(new { FilePath = outputPath });
        }
        public class CombineRequest
        {
            public List<string> Files { get; set; }
            public string MobileNo { get; set; }
        }

        [HttpGet("getfile")]
        public IActionResult GetFile([FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
                return NotFound("File not found.");

            var ext = Path.GetExtension(path).ToLowerInvariant();
            var fileName = Path.GetFileName(path);

            var mimeTypes = new Dictionary<string, string>
    {
        { ".pdf", "application/pdf" },
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".gif", "image/gif" },
        { ".doc", "application/msword" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xls", "application/vnd.ms-excel" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".ppt", "application/vnd.ms-powerpoint" },
        { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" }
    };

            var mimeType = mimeTypes.ContainsKey(ext) ? mimeTypes[ext] : "application/octet-stream";
            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);

            // For PDFs and images, set Content-Disposition to inline
            if (ext == ".pdf" || ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
            {
                Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");
            }
            else
            {
                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");
            }

            return File(stream, mimeType, fileName);
        }

        [HttpGet("getunc")]
        public IActionResult GetUncFile([FromQuery] string path)
        {
            // Example: Check authentication (replace with your logic)
            // For example, check a cookie, session, or JWT
            //if (!User.Identity.IsAuthenticated)
            //{
            //    return Unauthorized();
            //}

            // Sanitize and combine path
            var fullPath = path;
            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(fullPath, contentType, Path.GetFileName(fullPath));
        }

        [HttpGet("GetImgUrl")]
        public IActionResult GetImgUrl([FromQuery] int EmpId, string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
                return NotFound("File not found.");

            var tempDir = Path.Combine(_env.WebRootPath, "tempimages");
            if (!Directory.Exists(tempDir))
                Directory.CreateDirectory(tempDir);

            var ext = Path.GetExtension(path);
            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var destPath = Path.Combine(tempDir, uniqueName);

            System.IO.File.Copy(path, destPath, true);

            // Return the relative URL to the file
            var url = $"tempimages/{uniqueName}";
            return Ok(new { url });
        }

        [HttpPost("CleanTempImages")]
        public IActionResult CleanTempImages()
        {
            var tempDir = Path.Combine(_env.WebRootPath, "tempimages");
            if (!Directory.Exists(tempDir))
                return Ok("No tempimages directory.");

            var files = Directory.GetFiles(tempDir);
            var now = DateTime.Now;
            int deleted = 0;

            foreach (var file in files)
            {
                var info = new FileInfo(file);
                if (now - info.CreationTime > TimeSpan.FromHours(1))
                {
                    try
                    {
                        System.IO.File.Delete(file);
                        deleted++;
                    }
                    catch { }
                }
            }
            return Ok($"{deleted} files deleted.");
        }
        [HttpPost("SaveDocImageToTemp")]
        public IActionResult SaveDocImageToTemp([FromBody] SaveDocImageRequest request)
        {
            if (request == null || request.ImageBytes == null || request.ImageBytes.Length == 0)
                return BadRequest("No image data provided.");

            var tempDir = Path.Combine(_env.WebRootPath, "tempimages");
            if (!Directory.Exists(tempDir))
                Directory.CreateDirectory(tempDir);

            // Use a unique filename for each image
            var fileName = $"{Guid.NewGuid()}.jpg";
            var filePath = Path.Combine(tempDir, fileName);

            // Save the image bytes as a jpg file
            System.IO.File.WriteAllBytes(filePath, request.ImageBytes);

            // Return the relative URL to the file for use in <img src="">
            var url = $"tempimages/{fileName}";
            return Ok(new { url });
        }
        public class SaveDocImageRequest
        {
            public byte[] ImageBytes { get; set; }
        }

        [HttpGet("DownloadIdCardPdf")]
        public IActionResult DownloadIdCardPdf([FromQuery] string PDFUser)
        {
            try
            {

                // 1. Download all matching data from SQL Server
                var cardDataList = _db.idCardPdf
                    .Where(x => x.RqEmpCode == PDFUser || x.EmpCode == PDFUser)
                    .ToList();

                if (cardDataList == null || cardDataList.Count == 0)
                    return StatusCode(500, $"No Employee in queue to print");

                // Insert or update progress record
                var progress = _db.Set<IcardPdfProgress>()
                    .FirstOrDefault(p => p.EmpCode == PDFUser);

                if (progress == null)
                {
                    progress = new IcardPdfProgress
                    {
                        EmpCode = PDFUser,
                        ToPrint = cardDataList.Count,
                        Printed = 0
                    };
                    _db.Add(progress);
                }
                else
                {
                    progress.ToPrint = cardDataList.Count;
                    progress.Printed = 0;
                    _db.Update(progress);
                }
                _db.SaveChanges();

                // 2. Create PDF document (55mm x 88mm per page)
                double mmToPoint = 2.83465; // 1mm = 2.83465 points
                double width = 55 * mmToPoint;
                double height = 88 * mmToPoint;

                using var doc = new PdfDocument();

                int printedCount = 0;
                foreach (var cardData in cardDataList)
                {
                    var page = doc.AddPage();
                    page.Width = width;
                    page.Height = height;

                    using var gfx = XGraphics.FromPdfPage(page);

                    // Draw white background
                    gfx.DrawRectangle(XBrushes.White, 0, 0, width, height);

                    // Draw photo (with face crop)
                    if (cardData.Photo != null && cardData.Photo.Length > 0)
                    {
                        //using var bmp = Bitmap.FromFile(cardData.PhotoPath);

                        var cropped = Bitmap.FromFile(cardData.PhotoPath);
                        //var cropped = cardData.NoCrop ? bmp : GetCropBMP(bmp, _faceModelDir);

                        if (cropped != null)
                        {
                            using var ms = new MemoryStream();
                            cropped.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            ms.Position = 0;
                            using var ximg = XImage.FromStream(ms);
                            double iw = 28.4 * mmToPoint;
                            double ih = 37.9 * mmToPoint;
                            double tp = 22.1 * mmToPoint;
                            gfx.DrawImage(ximg, (width - iw) / 2, tp, iw, ih);
                        }
                    }

                    // Background image
                    var bgPath = Path.Combine(_env.WebRootPath, "images", "IDCard6.png");
                    if (System.IO.File.Exists(bgPath))
                    {
                        using var bgImg = XImage.FromFile(bgPath);
                        gfx.DrawImage(bgImg, 0, 0, width, height);
                    }

                    // Text fields...
                    var font = new XFont("arial", 7, XFontStyleEx.Regular);
                    var fontb = new XFont("arial", 11, XFontStyleEx.Bold);
                    var fontmb = new XFont("arial", 8, XFontStyleEx.Bold);

                    double y = 255 / 3.93701 * mmToPoint;

                    var txt = cardData.EmpName ?? "";
                    double nmFnt = 10;
                    XFont fontbDyn = fontb;
                    var textSize = gfx.MeasureString(txt, fontbDyn);
                    while (textSize.Width > width - 5 && nmFnt >= 7)
                    {
                        fontbDyn = new XFont("arial", nmFnt, XFontStyleEx.Bold);
                        textSize = gfx.MeasureString(txt, fontbDyn);
                        nmFnt -= 0.5;
                    }
                    double xCenter = (width - textSize.Width) / 2;
                    gfx.DrawString(txt, fontbDyn, XBrushes.Black, xCenter, y);

                    y += 18 / 3.93701 * mmToPoint;

                    txt = cardData.DesignName ?? "";
                    textSize = gfx.MeasureString(txt, fontmb);
                    xCenter = (width - textSize.Width) / 2;
                    gfx.DrawString(txt, fontmb, XBrushes.Black, xCenter, y);

                    y += 16 / 3.93701 * mmToPoint;


                    // EmpCode
                    txt = "EmpCode:";
                    textSize = gfx.MeasureString(txt, font);
                    xCenter = (width / 2 - textSize.Width - 5);
                    gfx.DrawString(txt, font, XBrushes.Black, xCenter, y);
                    txt = cardData.EmpCode ?? "";
                    gfx.DrawString(txt, font, XBrushes.Black, width / 2 + 5, y);

                    y += 13 / 3.93701 * mmToPoint;

                    // Issue Date
                    txt = "Issue Date:";
                    textSize = gfx.MeasureString(txt, font);
                    xCenter = (width / 2 - textSize.Width - 5);
                    gfx.DrawString(txt, font, XBrushes.Black, xCenter, y);
                    txt = cardData.Issdate?.ToString("dd MMM yyyy") ?? "";
                    gfx.DrawString(txt, font, XBrushes.Black, width / 2 + 5, y);

                    y += 13 / 3.93701 * mmToPoint;

                    // Valid Till
                    txt = "Valid Till:";
                    textSize = gfx.MeasureString(txt, font);
                    xCenter = (width / 2 - textSize.Width - 5);
                    gfx.DrawString(txt, font, XBrushes.Black, xCenter, y);
                    txt = cardData.ValidTill?.ToString("dd MMM yyyy") ?? "";
                    gfx.DrawString(txt, font, XBrushes.Black, width / 2 + 5, y);

                    // Update progress after each card
                    printedCount++;
                    progress.Printed = printedCount;
                    _db.Update(progress);
                    _db.SaveChanges();
                }

                // Return PDF as file
                using var msPdf = new MemoryStream();
                doc.Save(msPdf, false);
                msPdf.Position = 0;
                return File(msPdf.ToArray(), "application/pdf", $"{PDFUser}_IDCards.pdf");
            }
            catch (Exception ex)
            {
                try
                {
                    var err = new URLErr
                    {
                        dt = DateTime.Now,
                        Srv = "FileContrller.DownloadIdCardPdf",
                        Msg = ex.Message,
                        StkTrc = ex.StackTrace
                    };

                    _db.urlErr.Add(err);
                    _db.SaveChanges();
                }
                catch
                {
                    // swallow logging failures to avoid masking original error
                }
                return StatusCode(500, $"Error generating ID cards: {ex.Message}");
            }
        }

        // Helper: Crop face using FaceRecognitionDotNet
        private static Bitmap GetCropBMP(Bitmap obmp, string modelDir)
        {
            using var faceRec = FaceRecognition.Create(modelDir);
            using var frImage = FaceRecognition.LoadImage(obmp);
            var faces = faceRec.FaceLocations(frImage).ToList();
            if (faces.Count > 0)
            {
                // Get the first face rectangle
                var rect = faces[0];
                // rect: Top, Right, Bottom, Left
                int width = rect.Right - rect.Left;
                int height = rect.Bottom - rect.Top;
                var cropRect = new System.Drawing.Rectangle(rect.Left, rect.Top, width, height);
                var printRect = new System.Drawing.Rectangle(0, 0, 0, 0);

                int rtMrg = frImage.Width - cropRect.Left - cropRect.Width;
                float Margin = 2.5f;
                int mxWd = cropRect.Width;
                if (cropRect.Height > mxWd)
                    mxWd = cropRect.Height;

                if (rtMrg > mxWd * Margin && cropRect.Left > mxWd * Margin)
                {
                    printRect.X = (int)(cropRect.Left - (mxWd * 0.8));
                    printRect.Width = (int)(Margin * 2 * mxWd);
                }
                else if (cropRect.X > rtMrg)
                {
                    printRect.X = frImage.Width - 2 * rtMrg - mxWd;
                    printRect.Width = 2 * rtMrg + mxWd;
                }
                else
                {
                    printRect.X = 0;
                    printRect.Width = 2 * cropRect.Left + mxWd;
                }

                if (cropRect.Top - (mxWd * 0.65) < 0)
                    printRect.Y = 0;
                else
                    printRect.Y = (int)(cropRect.Top - (mxWd * 0.65));

                printRect.Height = (int)(printRect.Width * 4.0 / 3.0);

                // Ensure printRect is within image bounds
                if (printRect.X < 0) printRect.X = 0;
                if (printRect.Y < 0) printRect.Y = 0;
                if (printRect.X + printRect.Width > obmp.Width) printRect.Width = obmp.Width - printRect.X;
                if (printRect.Y + printRect.Height > obmp.Height) printRect.Height = obmp.Height - printRect.Y;
                if (printRect.Width <= 0 || printRect.Height <= 0) return null;

                var faceBitmap = new Bitmap(printRect.Width, printRect.Height);
                using (var g = Graphics.FromImage(faceBitmap))
                {
                    using var brs = new SolidBrush(System.Drawing.Color.FromArgb(255, 153, 0));
                    g.FillRectangle(brs, new System.Drawing.Rectangle(0, 0, faceBitmap.Width, faceBitmap.Height));
                    g.DrawImage(obmp, new System.Drawing.Rectangle(0, 0, faceBitmap.Width, faceBitmap.Height), printRect, GraphicsUnit.Pixel);
                    using var pn = new Pen(Brushes.White) { Width = 10 };
                    // Optionally draw border or other decorations here if needed
                }
                return faceBitmap;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("DownloadPoPdf")]
        public IActionResult DownloadPoPdf([FromQuery] int poId)
        {
            if (poId <= 0)
                return BadRequest("Invalid PO Id");

            var po = _dbAss.AssetPoMaster
                .Include(p => p.Vendor)
                .Include(p => p.Shipment)
                .Include(p => p.Items)
                .FirstOrDefault(p => p.POId == poId);

            if (po == null)
                return NotFound("Purchase order not found.");

            var branch = _db.branch.FirstOrDefault(b => b.BrId == po.BrId);

            using var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            var gfx = XGraphics.FromPdfPage(page);
            var tf = new XTextFormatter(gfx);

            // Fonts
            var fTitle = new XFont("Arial", 14, XFontStyleEx.Bold);
            var fHeader = new XFont("Arial", 9, XFontStyleEx.Bold);
            var fText = new XFont("Arial", 9);
            var fSmall = new XFont("Arial", 8);
            var fBold = new XFont("Arial", 9, XFontStyleEx.Bold);

            var sfTL = XStringFormats.TopLeft;
            var sfTC = XStringFormats.TopCenter;
            var sfTR = XStringFormats.TopRight;
            var sfC = XStringFormats.Center;
            var sfCR = XStringFormats.CenterRight;

            XBrush blue = new XSolidBrush(XColor.FromArgb(32, 55, 100));

            double m = 30;
            double y = m;
            double pageW = page.Width.Point;
            double contentW = pageW - 2 * m;

            /* ================= NEW HEADER: logo (left), title (center), date/PO (right) ================= */

            // Logo
            var logoPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "NSBBPO250.png");
            double logoW = 120;
            double logoH = 50;
            if (System.IO.File.Exists(logoPath))
            {
                using var logo = XImage.FromFile(logoPath);
                // preserve aspect ratio
                var ratio = logo.PixelWidth > 0 ? (double)logo.PixelHeight / logo.PixelWidth : 1.0;
                var drawW = logoW;
                var drawH = logoW * ratio;
                logoH = drawH;
                if (logo.PixelWidth * drawH / logo.PixelHeight < drawW)
                {
                    // adjust width to preserve ratio
                    drawW = logo.PixelWidth * drawH / logo.PixelHeight;
                }
                gfx.DrawImage(logo, m, m, drawW, drawH);
            }
            else
            {
                // Fallback: draw company name left if no logo
                gfx.DrawString("NSB BPO SOLUTIONS LIMITED", fHeader, XBrushes.Black, new XRect(m, m, logoW, 18), sfTL);
            }

            // Title centered
            var titleY = m + 8; // slightly lower to vertically center with logo
            gfx.DrawString("PURCHASE ORDER", fTitle, XBrushes.Black,
                new XRect(m + 0, titleY, contentW, 30), sfTC);

            //// Draw a thin underline under title (visual separation)
            var titleUnderlineY = titleY + 26;
            //gfx.DrawLine(XPens.Black, m + 80, titleUnderlineY, pageW - m - 80, titleUnderlineY);

            // Date and PO number on right
            var dateX = pageW - m - 150;
            var dateY = m + 6;
            gfx.DrawString($"Date: {po.PODate:dd/MM/yyyy}", fBold, XBrushes.Black, dateX, dateY + 4);
            gfx.DrawString($"PO No.: {po.PONumber}", fBold, XBrushes.Black, dateX, dateY + 18);

            // Advance y below header area
            y = Math.Max(m + logoH, titleUnderlineY) + 10;

            /* ================= THREE COLUMNS: Billed To | Supplier | Ship To ================= */

            double gutter = 10;
            double colW = (contentW - 2 * gutter) / 3.0;
            double boxH = 80;

            double col1X = m;
            double col2X = m + colW + gutter;
            double col3X = m + 2 * (colW + gutter);

            void DrawBox(double x, double top, double width, double height, string header, string body)
            {
                // Outer border
                gfx.DrawRectangle(XPens.Black, x, top, width, height);

                // Header strip
                gfx.DrawRectangle(blue, x, top, width, 18);
                gfx.DrawString(header, fHeader, XBrushes.White, new XRect(x + 6, top + 3, width - 12, 12), sfTL);

                // Body text
                tf.DrawString(body, fText, XBrushes.Black, new XRect(x + 6, top + 22, width - 12, height - 26));
            }

            // Billed To (use branch info / company name)
            var billedTo = $"NSB BPO SOLUTIONS LTD.\n{branch?.Address}\n{branch?.GSTNo}";
            // Supplier (vendor)
            var supplier = $"{po.Vendor?.VendorName}\n{po.Vendor?.Address}\nGSTNO. :{po.Vendor?.GSTNo}\nPan No. :{po.Vendor?.PanCardNo}";
            // Ship To (shipment)
            var shipTo = $"{po.Shipment?.CompanyName}\n{po.Shipment?.Address}\nGSTNo.:{po.Shipment?.GSTNo}";

            // Draw boxes
            DrawBox(col1X, y, colW, boxH, "Billed To", billedTo);
            DrawBox(col2X, y, colW, boxH, "Supplier", supplier);
            DrawBox(col3X, y, colW, boxH, "SHIP TO", shipTo);

            // Move y below boxes
            y += boxH + 12;

            /* ================= ITEM TABLE (unchanged) ================= */

            double[] col = { 35, 210, 40, 50, 70, 50, 80 };
            string[] head = { "S.NO", "ITEM DESCRIPTION", "QTY", "UNIT", "UNIT PRICE", "GST", "TOTAL" };
            double cellH = 20;

            gfx.DrawRectangle(blue, m, y, contentW, cellH);
            double x = m;
            for (int i = 0; i < head.Length; i++)
            {
                gfx.DrawString(head[i], fHeader, XBrushes.White,
                    new XRect(x, y, col[i], cellH), sfC);
                x += col[i];
            }
            y += cellH;

            void DrawRow(double rowY)
            {
                double xx = m;
                for (int i = 0; i < col.Length; i++)
                {
                    gfx.DrawRectangle(XPens.Black, xx, rowY, col[i], cellH);
                    xx += col[i];
                }
            }

            int sn = 1;
            foreach (var it in po.Items)
            {
                DrawRow(y);
                x = m;

                gfx.DrawString(sn++.ToString(), fText, XBrushes.Black, new XRect(x, y, col[0], cellH), sfC);
                x += col[0];

                tf.DrawString(it.ItemDescription, fText, XBrushes.Black,
                    new XRect(x + 4, y + 3, col[1] - 8, cellH - 6));
                x += col[1];

                gfx.DrawString(it.Quantity.ToString(), fText, XBrushes.Black, new XRect(x, y, col[2], cellH), sfC);
                x += col[2];

                gfx.DrawString("Nos.", fText, XBrushes.Black, new XRect(x, y, col[3], cellH), sfC);
                x += col[3];

                gfx.DrawString(it.UnitPrice.ToString("N2"), fText, XBrushes.Black,
                    new XRect(x, y, col[4], cellH), sfCR);
                x += col[4];

                gfx.DrawString($"{it.GST}", fText, XBrushes.Black, new XRect(x, y, col[5], cellH), sfC);
                x += col[5];

                decimal total = it.Quantity * it.UnitPrice;
                gfx.DrawString(total.ToString("N2"), fText, XBrushes.Black,
                    new XRect(x, y, col[6], cellH), sfCR);

                y += cellH;
            }

            for (int i = po.Items.Count; i < 8; i++)
            {
                DrawRow(y);
                y += cellH;
            }

            y += 12;

            /* ================= COMMENTS and TOTALS (unchanged layout) ================= */
            double commentsW = contentW - 230;
            double totalsX = m + commentsW + 10;

            gfx.DrawRectangle(XPens.Black, m, y, commentsW, 110);
            gfx.DrawRectangle(blue, m, y, commentsW, 18);
            gfx.DrawString("Comments or Special Instructions", fHeader, XBrushes.White,
                new XRect(m + 5, y + 3, commentsW, 14), sfTL);
            string Terms = "";
            int tno = 1;
            Terms = tno + ". Payment Terms: " + po.PaymentTerms;
            tno++;

            //Terms and conditions
            if (!string.IsNullOrWhiteSpace(po.TermsCond))
            {
                var termItems = po.TermsCond
                    .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                Terms += Environment.NewLine + string.Join(Environment.NewLine, termItems.Select((t, i) => $"{tno + i}. {t}"));
                tno += termItems.Count();
            }

            tf.DrawString(Terms,
                fSmall, XBrushes.Black,
                new XRect(m + 5, y + 22, commentsW - 10, 80));

            /* ================= TOTALS ================= */
            double ty = y + 10;
            void TRow(string lbl, decimal val, bool bold = false)
            {
                gfx.DrawString(lbl, bold ? fBold : fText, XBrushes.Black,
                    new XRect(totalsX, ty, 120, 14), sfTR);
                gfx.DrawString($"{val:N2}", bold ? fBold : fText, XBrushes.Black,
                    new XRect(totalsX + 120, ty, 100, 14), sfTR);
                ty += 18;
            }

            TRow("SUBTOTAL", po.SubTotal);
            TRow("CGST", po.CGST);
            TRow("SGST", po.SGST);
            TRow("IGST", po.IGST);

            gfx.DrawRectangle(XBrushes.LightGray, totalsX, ty - 4, 230, 20);
            TRow("TOTAL", po.GrandTotal, true);

            /* ================= SIGNATURE and FOOTER (unchanged) ================= */
            double signY = ty + 60; // small gap after the totals block

            gfx.DrawString("AUTHORIZED SIGNATORY", fBold, XBrushes.Black,
                new XRect(totalsX, signY, 220, 14), sfTC);

            double footerY = page.Height - 60;
            gfx.DrawString("Registered Office:", fBold, XBrushes.Black, new XRect(m, footerY, contentW, 14), sfTC); footerY += 14;
            gfx.DrawString("NSB BPO SOLUTIONS LIMITED", fBold, XBrushes.Black, new XRect(m, footerY, contentW, 14), sfTC); footerY += 14;
            gfx.DrawString("3rd Floor Plot No-13 Railway Conony, Main Raod Near 12 No.Bus Stop", fBold, XBrushes.Black, new XRect(m, footerY, contentW, 14), sfTC); footerY += 14;
            gfx.DrawString("Bhopal MP 462039", fBold, XBrushes.Black, new XRect(m, footerY, contentW, 14), sfTC);

            using var ms = new MemoryStream();
            doc.Save(ms);
            return File(ms.ToArray(), "application/pdf", $"PO_{po.PONumber}.pdf");
        }

        public class UploadProfilePhotoRequest
        {
            public string EmpCode { get; set; } = string.Empty;
            public byte[] ImageBytes { get; set; } = Array.Empty<byte>();
        }
        [HttpGet("UploadProfilePhoto")]
        public async Task<IActionResult> UploadProfilePhoto([FromBody] UploadProfilePhotoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmpCode) || request.ImageBytes == null || request.ImageBytes.Length == 0)
                return BadRequest("Invalid request.");

            try
            {
                var emp = _db.Employees.FirstOrDefault(e => e.EmpCode == request.EmpCode);
                if (emp == null)
                    return NotFound("Employee not found.");

                // BaseUNC from configuration (e.g. appsettings.json: "BaseUNC": "\\\\server\\share")
                var baseUnc = _configuration["BaseUNC"];
                if (string.IsNullOrWhiteSpace(baseUnc))
                    return StatusCode(500, "BaseUNC not configured.");

                // Ensure "GetRequest" subfolder under BaseUNC
                var getRequestDir = Path.Combine(baseUnc, "GetRequest");
                if (!Directory.Exists(getRequestDir))
                    Directory.CreateDirectory(getRequestDir);

                // \\server\share\GetRequest\<EmpCode>_photo.jpg
                var fileName = $"{request.EmpCode}_photo.jpg";
                var fullUncPath = Path.Combine(getRequestDir, fileName);

                // Save JPEG (if bytes are PNG you can still write them, but extension should match)
                await System.IO.File.WriteAllBytesAsync(fullUncPath, request.ImageBytes);

                // Optionally also store UNC or relative path in DB
                emp.PhotoPath = fullUncPath;
                _db.Update(emp);
                await _db.SaveChangesAsync();

                return Ok(new { emp.EmpId, emp.EmpCode, emp.PhotoPath, Path = fullUncPath });
            }
            catch (Exception ex)
            {
                try
                {
                    var err = new URLErr
                    {
                        dt = DateTime.Now,
                        Srv = "FilesController.UploadProfilePhoto",
                        Msg = ex.Message,
                        StkTrc = ex.StackTrace
                    };
                    _db.urlErr.Add(err);
                    _db.SaveChanges();
                }
                catch { }

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("ImgToUrl")]
        public async Task<IActionResult> ImgToUrl()
        {
            try
            {
                var baseUnc = _configuration["BaseUNC"];
                if (string.IsNullOrWhiteSpace(baseUnc))
                    return StatusCode(500, "BaseUNC not configured.");

                int processedCount = 0;
                while (true)
                {
                    var queueEntry = await _db.employeeImgQue
                        .AsNoTracking()
                        .Where(q => q.Remarks == null)
                        .FirstOrDefaultAsync();

                    if (queueEntry == null)
                        break;

                    int empId = queueEntry.EmpId;
                    var yyyymm = DateTime.Now.ToString("yyyyMM");
                    var targetDir = Path.Combine(baseUnc, yyyymm);
                    if (!Directory.Exists(targetDir))
                        Directory.CreateDirectory(targetDir);

                    string? photoPath = null;
                    try
                    {

                        // primary photo (Doctype == 1)
                        var photo = await _db.DocImages
                            .Where(d => d.LinkId == empId && d.LinkType == 0 && d.Doctype == 1)
                            .FirstOrDefaultAsync();

                        if (photo?.Img != null && photo.Img.Length > 0)
                        {
                            using var ms = new MemoryStream(photo.Img);
                            using var origBmp = new Bitmap(ms);

                            using var croppedBmp = GetCropBMP(origBmp, _faceModelDir) ?? new Bitmap(origBmp);

                            // Photo (cropped)
                            photoPath = Path.Combine(targetDir, $"{empId}_Photo.jpg");
                            SaveJpeg(croppedBmp, photoPath, 92);

                            // PhotoM (600w)
                            using (var photoM = ResizeBitmap(croppedBmp, 600))
                            {
                                var photoMPath = Path.Combine(targetDir, $"{empId}_PhotoM.jpg");
                                SaveJpeg(photoM, photoMPath, 92);
                            }

                            // PhotoS (200w)
                            using (var photoS = ResizeBitmap(croppedBmp, 200))
                            {
                                var photoSPath = Path.Combine(targetDir, $"{empId}_PhotoS.jpg");
                                SaveJpeg(photoS, photoSPath, 92);
                            }

                            // PhotoO - original converted to jpg
                            var photoOPath = Path.Combine(targetDir, $"{empId}_PhotoO.jpg");
                            using (var origClone = new Bitmap(origBmp))
                            {
                                SaveJpeg(origClone, photoOPath, 92);
                            }
                        }

                        // other documents joined with empDoctype to get doc type name
                        var docs = await (
                            from a in _db.DocImages
                            join b in _db.empDoctype on (int)a.Doctype equals b.Docid
                            where a.LinkId == empId && a.LinkType == 0 && a.Doctype != 1
                            select new { a.Img, DocTypeName = b.Doctype }
                        ).ToListAsync();

                        var docEntries = new List<object>();
                        int sno = 1;
                        foreach (var d in docs)
                        {
                            if (d.Img == null || d.Img.Length == 0) { sno++; continue; }

                            using var msd = new MemoryStream(d.Img);
                            using var docBmp = new Bitmap(msd);

                            var safeDocType = string.IsNullOrWhiteSpace(d.DocTypeName) ? "Doc" : d.DocTypeName.Replace(' ', '_');
                            var docPath = Path.Combine(targetDir, $"{empId}_{sno}_{safeDocType}.jpg");
                            SaveJpeg(docBmp, docPath, 92);

                            docEntries.Add(new { SNo = sno, FileType = d.DocTypeName, FilePath = docPath });
                            sno++;
                        }

                        // update employee record
                        // Replace the manual employee update + queue deletion block with this call to DbCntx.SaveEmpUpdImgUrlAsync
                        var json = System.Text.Json.JsonSerializer.Serialize(docEntries);
                        // Call DbCntx helper to persist PhotoPath + DocImgs and remove queue entries.
                        // Expected signature on DbCntx: Task<bool> SaveEmpUpdImgUrlAsync(int empId, string? photoPath, string docImgsJson)
                        var saved = await _db.SaveEmpUpdImgUrlAsync(empId, photoPath, json);
                        if (!saved)
                        {
                            if (empId > 0)
                            {
                                var remark = $"Save failed";
                                if (remark.Length > 1000) remark = remark.Substring(0, 1000);

                                await _db.Database.ExecuteSqlInterpolatedAsync(
                                    $"UPDATE EmployeeImgQue SET Remarks = {remark} WHERE EmpId = {empId}"
                                );
                            }
                        }
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        if (empId > 0)
                        {
                            var remark = $"{ex.Message} ?? Error \r\n {ex.StackTrace}";
                            if (remark.Length > 1000) remark = remark.Substring(0, 1000);

                            // Use interpolated SQL to avoid manual parameter creation and tracking issues
                            await _db.Database.ExecuteSqlInterpolatedAsync(
                                $"UPDATE EmployeeImgQue SET Remarks = {remark} WHERE EmpId = {empId}"
                            );
                        }
                    }
                }
                return Ok($"Employee Images processed: {processedCount}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }

        // Local helpers
        static void SaveJpeg(Bitmap bmp, string path, long quality = 90L)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var encoder = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);
            var encParams = new EncoderParameters(1);
            encParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);

            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            bmp.Save(fs, encoder, encParams);
        }

        static Bitmap ResizeBitmap(Bitmap src, int targetWidth)
        {
            if (src.Width <= targetWidth)
                return new Bitmap(src);

            double ratio = (double)targetWidth / src.Width;
            int targetHeight = (int)Math.Round(src.Height * ratio);

            var dest = new Bitmap(targetWidth, targetHeight);
            using (var g = Graphics.FromImage(dest))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.DrawImage(src, 0, 0, targetWidth, targetHeight);
            }
            return dest;
        }

        [HttpGet("DownloadEmpDocsZip")]
        public async Task<IActionResult> DownloadEmpDocsZip([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            // Limit to 200 employees
            var employees = await _db.GetEmpNapsDetailsAsync(fromDate, toDate);
            if (employees == null || employees.Count == 0)
                return NotFound("No employees found in the given date range.");

            if (employees.Count > 200)
                return BadRequest("Too many employees selected. Please narrow your date range to 200 or fewer.");

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                foreach (var emp in employees)
                {
                    if (string.IsNullOrWhiteSpace(emp.Empcode))
                        continue;

                    // Each employee's docs in a folder
                    var empFolder = emp.Empcode;
                    if (string.IsNullOrWhiteSpace(emp.Docimgs))
                        continue;

                    var docs = System.Text.Json.JsonSerializer.Deserialize<List<DocPathModel>>(emp.Docimgs);
                    int i = 1;
                    foreach (var d in docs)
                    {
                        if (d == null || string.IsNullOrEmpty(d.FilePath))
                            continue;
                        if (d.FileType?.Equals("Recruitment Form", StringComparison.OrdinalIgnoreCase) == true)
                            continue;

                        if (!System.IO.File.Exists(d.FilePath))
                            return BadRequest($"File not found: {d.FilePath}");

                        var ext = Path.GetExtension(d.FilePath);
                        var fileName = $"{empFolder}/{emp.Empcode}_{d.FileType?.Replace(" ", "_")}_{i}{ext}";
                        var entry = zip.CreateEntry(fileName, CompressionLevel.Optimal);
                        using var entryStream = entry.Open();
                        using var fileStream = System.IO.File.OpenRead(d.FilePath);
                        await fileStream.CopyToAsync(entryStream);
                        i++;
                    }
                }
            }
            ms.Position = 0;
            var zipName = $"EmployeeDocs_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.zip";
            return File(ms.ToArray(), "application/zip", zipName);
        }

        public class DocPathModel { public string? FilePath { get; set; } public string? FileType { get; set; } }
    } //Class
} //Namespace
public class CustomFontResolver : IFontResolver
{
    private readonly string _fontsFolder;

    // Face keys returned by ResolveTypeface
    private const string ArialRegularKey = "Arial#Regular";
    private const string ArialBoldKey = "Arial#Bold";
    private const string ArialItalicKey = "Arial#Italic";
    private const string ArialBoldItalicKey = "Arial#BoldItalic";

    public CustomFontResolver()
    {
        _fontsFolder = "fonts";
    }

    // Resolve family + style to one of our face keys
    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (string.Equals(familyName, "Arial", StringComparison.OrdinalIgnoreCase))
        {
            if (isBold && isItalic)
                return new FontResolverInfo(ArialBoldItalicKey);
            if (isBold)
                return new FontResolverInfo(ArialBoldKey);
            if (isItalic)
                return new FontResolverInfo(ArialItalicKey);
            return new FontResolverInfo(ArialRegularKey);
        }

        // fallback: return null to let PDFsharp try other resolvers
        return null;
    }

    // Return raw TTF bytes for a given face key
    public byte[] GetFont(string faceName)
    {
        string filePath = faceName switch
        {
            ArialBoldItalicKey => Path.Combine(_fontsFolder, "arial_bold_italic.ttf"), // bold italic
            ArialBoldKey => Path.Combine(_fontsFolder, "arial_bold.ttf"),       // bold
            ArialItalicKey => Path.Combine(_fontsFolder, "arial_italic.ttf"),      // italic
            ArialRegularKey => Path.Combine(_fontsFolder, "arial.ttf"),      // regular
            _ => throw new NotSupportedException($"Font face '{faceName}' not supported by CustomFontResolver.")
        };

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Font file not found: {filePath}");

        return File.ReadAllBytes(filePath);
    }
}

