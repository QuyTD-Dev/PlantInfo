// using System;
// using System.Text.RegularExpressions;
// using System.IO;
// using System.Collections.Generic;
// using GrapeCity.ActiveReports.SectionReportModel;
// using GrapeCity.ActiveReports.Export.Pdf.Section;
// using GrapeCity.ActiveReports.Document.Drawing;
// using PlantInfo.Services;
// using PlantInfo.DTOs;

// namespace PlantInfo.Pages.Admin.Dashboard
// {
//     public static class ReportBuilder
//     {
//         // Xuất PDF tổng quan Dashboard
//         public static byte[] BuildDashboardPdf(DashboardSummaryDto dto, DashboardExportPayload payload, Action<string> log = null)
//         {
//             log?.Invoke($"BuildDashboardPdf: dto null? {dto == null}, payload null? {payload == null}");
//             if (dto == null || payload == null)
//                 throw new ArgumentNullException("Input data is null!");

//             var report = new GrapeCity.ActiveReports.SectionReport();

//             // Header
//             var header = new PageHeader();
//             var title = new Label
//             {
//                 Text = "Báo cáo Dashboard",
//                 Top = 0.1f,
//                 Left = 0.1f,
//                 Height = 0.3f,
//                 Width = 6f,
//                 Style = "font-weight:bold; font-size:16pt"
//             };
//             header.Controls.Add(title);
//             report.Sections.Add(header);

//             // Detail
//             var detail = new Detail();
//             float top = 0.0f;

//             // Thêm ảnh chart từ base64
//             if (payload.Charts != null)
//             {
//                 foreach (var ch in payload.Charts)
//                 {
//                     log?.Invoke($"Chart {ch.Id}: base64 length={ch.ImageBase64?.Length ?? 0}");
//                     if (string.IsNullOrWhiteSpace(ch.ImageBase64))
//                         continue;
//                     try
//                     {
//                         var imgBytes = ExtractBase64(ch.ImageBase64);
//                         using var ms = new MemoryStream(imgBytes);
//                         var sysImage = Image.FromStream(ms);

//                         var picture = new Picture
//                         {
//                             Image = sysImage,
//                             Top = top,
//                             Left = 0.1f,
//                             Height = 3.0f,
//                             Width = 6.0f,
//                             SizeMode = SizeModes.Zoom
//                         };
//                         detail.Controls.Add(picture);
//                         top += 3.2f;
//                     }
//                     catch (Exception ex)
//                     {
//                         log?.Invoke($"Lỗi chart {ch.Id}: {ex}");
//                     }
//                 }
//             }

//             // Thêm bảng tóm tắt Top Favorites
//             var lbl = new Label
//             {
//                 Text = "Top Cây Yêu Thích",
//                 Top = top + 0.1f,
//                 Left = 0.1f,
//                 Height = 0.2f,
//                 Width = 3.0f,
//                 Style = "font-weight:bold"
//             };
//             detail.Controls.Add(lbl);
//             top += 0.4f;

//             if (dto.TopFavoritePlantLabels != null && dto.TopFavoritePlantValues != null)
//             {
//                 for (int i = 0; i < dto.TopFavoritePlantLabels.Count; i++)
//                 {
//                     var text = $"{i + 1}. {dto.TopFavoritePlantLabels[i]} - {dto.TopFavoritePlantValues[i]}";
//                     detail.Controls.Add(new TextBox
//                     {
//                         Text = text,
//                         Top = top,
//                         Left = 0.2f,
//                         Height = 0.2f,
//                         Width = 5.5f
//                     });
//                     top += 0.25f;
//                     log?.Invoke($"Thêm dòng tóm tắt: {text}");
//                 }
//             }
//             else
//             {
//                 log?.Invoke("Không có dữ liệu TopFavoritePlantLabels hoặc TopFavoritePlantValues.");
//             }

//             report.Sections.Add(detail);

//             var pdfExport = new PdfExport();
//             using var msOut = new MemoryStream();

//             try
//             {
//                 log?.Invoke("Bắt đầu report.Run()");
//                 report.Run();
//                 log?.Invoke("Bắt đầu pdfExport.Export()");
//                 pdfExport.Export(report.Document, msOut);
//                 var arr = msOut.ToArray();
//                 log?.Invoke($"Kết quả PDF bytes: {arr.Length} byte");
//                 return arr;
//             }
//             catch (Exception ex)
//             {
//                 log?.Invoke("Lỗi khi xuất PDF Dashboard: " + ex);
//                 throw new Exception("Lỗi khi xuất PDF Dashboard: " + ex.Message, ex);
//             }
//         }

//         // Xuất PDF drilldown (hiển thị plain text)
//         public static byte[] BuildDrilldownPdf(string html, Action<string> log = null)
//         {
//             log?.Invoke($"BuildDrilldownPdf: html length={html?.Length ?? 0}");
//             if (string.IsNullOrWhiteSpace(html))
//                 throw new ArgumentNullException("Input HTML is null!");

//             var report = new GrapeCity.ActiveReports.SectionReport();
//             var detail = new Detail();

//             var tb = new TextBox
//             {
//                 Top = 0.1f,
//                 Left = 0.1f,
//                 Height = 6.0f,
//                 Width = 6.0f,
//                 Text = StripHtmlTags(html)
//             };
//             detail.Controls.Add(tb);
//             report.Sections.Add(detail);

//             var pdfExport = new PdfExport();
//             using var ms = new MemoryStream();

//             try
//             {
//                 log?.Invoke("Bắt đầu report.Run()");
//                 report.Run();
//                 log?.Invoke("Bắt đầu pdfExport.Export()");
//                 pdfExport.Export(report.Document, ms);
//                 var arr = ms.ToArray();
//                 log?.Invoke($"Kết quả PDF bytes: {arr.Length} byte");
//                 return arr;
//             }
//             catch (Exception ex)
//             {
//                 log?.Invoke("Lỗi khi xuất PDF Drilldown: " + ex);
//                 throw new Exception("Lỗi khi xuất PDF Drilldown: " + ex.Message, ex);
//             }
//         }

//         // Xuất PDF cho từng biểu đồ riêng biệt (ảnh + bảng dữ liệu)
//         public static byte[] BuildSingleChartPdf(ExportChartPdfPayload payload, Action<string> log = null)
//         {
//             log?.Invoke($"BuildSingleChartPdf: chartId={payload.ChartId}, imageBase64 length={payload.ImageBase64?.Length ?? 0}");

//             var report = new GrapeCity.ActiveReports.SectionReport();
//             var detail = new Detail();

//             float top = 0.1f;

//             // Thêm ảnh chart
//             if (!string.IsNullOrWhiteSpace(payload.ImageBase64))
//             {
//                 try
//                 {
//                     var imgBytes = ExtractBase64(payload.ImageBase64);
//                     using var ms = new MemoryStream(imgBytes);
//                     var sysImage = Image.FromStream(ms);

//                     var picture = new Picture
//                     {
//                         Image = sysImage,
//                         Top = top,
//                         Left = 0.1f,
//                         Height = 3.0f,
//                         Width = 6.0f,
//                         SizeMode = SizeModes.Zoom
//                     };
//                     detail.Controls.Add(picture);
//                     top += 3.2f;
//                 }
//                 catch (Exception ex)
//                 {
//                     log?.Invoke($"Lỗi ảnh: {ex}");
//                 }
//             }

//             // Thêm tiêu đề bảng
//             var lbl = new Label
//             {
//                 Text = "Bảng dữ liệu " + payload.ChartId,
//                 Top = top + 0.1f,
//                 Left = 0.1f,
//                 Height = 0.3f,
//                 Width = 6.0f,
//                 Style = "font-weight:bold; font-size:14pt"
//             };
//             detail.Controls.Add(lbl);
//             top += 0.4f;

//             // Thêm dòng tiêu đề cột
//             string headerText = string.Join(" | ", payload.TableCols);
//             detail.Controls.Add(new Label
//             {
//                 Text = headerText,
//                 Top = top,
//                 Left = 0.2f,
//                 Height = 0.25f,
//                 Width = 5.8f,
//                 Style = "font-weight:bold; border-bottom:1px solid #333;"
//             });
//             top += 0.3f;

//             // Thêm từng dòng dữ liệu
//             foreach (var row in payload.TableData)
//             {
//                 detail.Controls.Add(new TextBox
//                 {
//                     Text = $"{row.Name} | {row.Value}",
//                     Top = top,
//                     Left = 0.2f,
//                     Height = 0.22f,
//                     Width = 5.8f
//                 });
//                 top += 0.25f;
//             }

//             report.Sections.Add(detail);

//             var pdfExport = new PdfExport();
//             using var msOut = new MemoryStream();

//             try
//             {
//                 report.Run();
//                 pdfExport.Export(report.Document, msOut);
//                 var arr = msOut.ToArray();
//                 log?.Invoke($"Kết quả PDF bytes: {arr.Length} byte");
//                 return arr;
//             }
//             catch (Exception ex)
//             {
//                 log?.Invoke("Lỗi khi xuất PDF Chart: " + ex);
//                 throw;
//             }
//         }

//         private static byte[] ExtractBase64(string dataUrl)
//         {
//             var match = Regex.Match(dataUrl, @"^data:image\/png;base64,(.+)$");
//             var b64 = match.Success ? match.Groups[1].Value : dataUrl;
//             return Convert.FromBase64String(b64);
//         }

//         private static string StripHtmlTags(string input)
//         {
//             return Regex.Replace(input, "<.*?>", string.Empty);
//         }
//     }

//     // Payload cho dashboard tổng quan
//     public class DashboardExportPayload
//     {
//         public List<ChartImageDto> Charts { get; set; } = new();
//     }

//     public class ChartImageDto
//     {
//         public string Id { get; set; } = "";
//         public string ImageBase64 { get; set; } = "";
//     }
// }

using System;
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using GrapeCity.ActiveReports.SectionReportModel;
using GrapeCity.ActiveReports.Export.Pdf.Section;
using GrapeCity.ActiveReports.Document.Drawing;
using PlantInfo.Services;
using PlantInfo.DTOs;

namespace PlantInfo.Pages.Admin.Dashboard
{
    public static class ReportBuilder
    {
        // Xuất PDF tổng quan Dashboard
        public static byte[] BuildDashboardPdf(DashboardSummaryDto dto, DashboardExportPayload payload, Action<string>? log = null)
        {
            if (dto == null || payload == null)
                throw new ArgumentNullException("Input data is null!");

            var report = new GrapeCity.ActiveReports.SectionReport();
            var header = (PageHeader)report.Sections["PageHeader"];
            var detail = (Detail)report.Sections["Detail"];
            detail.Controls.Clear();

            // Header
            var title = new Label
            {
                Text = "Báo cáo Dashboard",
                Top = 0.1f,
                Left = 0.1f,
                Height = 0.3f,
                Width = 6f,
                Style = "font-weight:bold; font-size:16pt"
            };
            header.Controls.Add(title);

            float top = 0.0f;

            // Thêm ảnh chart từ base64
            if (payload.Charts != null)
            {
                foreach (var ch in payload.Charts)
                {
                    if (string.IsNullOrWhiteSpace(ch.ImageBase64))
                        continue;
                    try
                    {
                        var imgBytes = ExtractBase64(ch.ImageBase64);
                        using var ms = new MemoryStream(imgBytes);
                        var gcImage = GrapeCity.ActiveReports.Document.Drawing.Image.FromStream(ms);

                        var picture = new Picture
                        {
                            Image = gcImage,
                            Top = top,
                            Left = 0.1f,
                            Height = 3.0f,
                            Width = 6.0f,
                            SizeMode = SizeModes.Zoom
                        };
                        detail.Controls.Add(picture);
                        top += 3.2f;
                    }
                    catch (Exception ex)
                    {
                        log?.Invoke($"Lỗi chart {ch.Id}: {ex}");
                    }
                }
            }

            // Thêm bảng tóm tắt Top Favorites
            var lbl = new Label
            {
                Text = "Top Cây Yêu Thích",
                Top = top + 0.1f,
                Left = 0.1f,
                Height = 0.2f,
                Width = 3.0f,
                Style = "font-weight:bold"
            };
            detail.Controls.Add(lbl);
            top += 0.4f;

            if (dto.TopFavoritePlantLabels != null && dto.TopFavoritePlantValues != null)
            {
                for (int i = 0; i < dto.TopFavoritePlantLabels.Count; i++)
                {
                    var text = $"{i + 1}. {dto.TopFavoritePlantLabels[i]} - {dto.TopFavoritePlantValues[i]}";
                    detail.Controls.Add(new TextBox
                    {
                        Text = text,
                        Top = top,
                        Left = 0.2f,
                        Height = 0.2f,
                        Width = 5.5f
                    });
                    top += 0.25f;
                }
            }

            var pdfExport = new PdfExport();
            using var msOut = new MemoryStream();
            report.Run();
            pdfExport.Export(report.Document, msOut);
            return msOut.ToArray();
        }

        // Xuất PDF drilldown (hiển thị plain text)
        public static byte[] BuildDrilldownPdf(string html, Action<string>? log = null)
        {
            if (string.IsNullOrWhiteSpace(html))
                throw new ArgumentNullException("Input HTML is null!");

            var report = new GrapeCity.ActiveReports.SectionReport();
            var detail = (Detail)report.Sections["Detail"];
            detail.Controls.Clear();

            var tb = new TextBox
            {
                Top = 0.1f,
                Left = 0.1f,
                Height = 6.0f,
                Width = 6.0f,
                Text = StripHtmlTags(html)
            };
            detail.Controls.Add(tb);

            var pdfExport = new PdfExport();
            using var ms = new MemoryStream();
            report.Run();
            pdfExport.Export(report.Document, ms);
            return ms.ToArray();
        }

        // Xuất PDF cho từng biểu đồ riêng biệt (ảnh + bảng dữ liệu)
        public static byte[] BuildSingleChartPdf(ExportChartPdfPayload payload, Action<string>? log = null)
        {
            var report = new GrapeCity.ActiveReports.SectionReport();
            var detail = (Detail)report.Sections["Detail"];
            detail.Controls.Clear();

            float top = 0.1f;

            // Thêm ảnh chart
            if (!string.IsNullOrWhiteSpace(payload.ImageBase64))
            {
                try
                {
                    var imgBytes = ExtractBase64(payload.ImageBase64);
                    using var ms = new MemoryStream(imgBytes);
                    var gcImage = GrapeCity.ActiveReports.Document.Drawing.Image.FromStream(ms);

                    var picture = new Picture
                    {
                        Image = gcImage,
                        Top = top,
                        Left = 0.1f,
                        Height = 3.0f,
                        Width = 6.0f,
                        SizeMode = SizeModes.Zoom
                    };
                    detail.Controls.Add(picture);
                    top += 3.2f;
                }
                catch (Exception ex)
                {
                    log?.Invoke($"Lỗi ảnh: {ex}");
                }
            }

            // Thêm tiêu đề bảng
            var lbl = new Label
            {
                Text = "Bảng dữ liệu " + payload.ChartId,
                Top = top + 0.1f,
                Left = 0.1f,
                Height = 0.3f,
                Width = 6.0f,
                Style = "font-weight:bold; font-size:14pt"
            };
            detail.Controls.Add(lbl);
            top += 0.4f;

            // Thêm dòng tiêu đề cột
            if (payload.TableCols != null)
            {
                string headerText = string.Join(" | ", payload.TableCols);
                detail.Controls.Add(new Label
                {
                    Text = headerText,
                    Top = top,
                    Left = 0.2f,
                    Height = 0.25f,
                    Width = 5.8f,
                    Style = "font-weight:bold; border-bottom:1px solid #333;"
                });
                top += 0.3f;
            }

            // Thêm từng dòng dữ liệu
            if (payload.TableData != null)
            {
                foreach (var row in payload.TableData)
                {
                    detail.Controls.Add(new TextBox
                    {
                        Text = $"{row.Name} | {row.Value}",
                        Top = top,
                        Left = 0.2f,
                        Height = 0.22f,
                        Width = 5.8f
                    });
                    top += 0.25f;
                }
            }

            var pdfExport = new PdfExport();
            using var msOut = new MemoryStream();
            report.Run();
            pdfExport.Export(report.Document, msOut);
            return msOut.ToArray();
        }

        private static byte[] ExtractBase64(string dataUrl)
        {
            var match = Regex.Match(dataUrl, @"^data:image\/[a-zA-Z]+;base64,(.+)$");
            var b64 = match.Success ? match.Groups[1].Value : dataUrl;
            return Convert.FromBase64String(b64);
        }

        private static string StripHtmlTags(string input)
        {
            return Regex.Replace(input, "<.*?>", string.Empty);
        }
    }

    // Payload cho dashboard tổng quan
    public class DashboardExportPayload
    {
        public List<ChartImageDto> Charts { get; set; } = new();
    }

    public class ChartImageDto
    {
        public string Id { get; set; } = "";
        public string ImageBase64 { get; set; } = "";
    }
}
