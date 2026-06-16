using System;
using System.Linq;
using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;

namespace BibliotecaElSaber.Controllers
{
    public class ReporteController : Controller
    {
        PrestamoDAO dao = new PrestamoDAO();

        // =========================
        // DASHBOARD
        // =========================
        public ActionResult Prestamos(DateTime? desde, DateTime? hasta)
        {
            var lista = dao.Listar() ?? new List<Models.Prestamo>();

            if (desde.HasValue)
                lista = lista.Where(x => x.FechaPrestamo >= desde).ToList();

            if (hasta.HasValue)
                lista = lista.Where(x => x.FechaPrestamo <= hasta).ToList();

            return View(lista);
        }

        // =========================
        // EXPORTAR EXCEL PRO
        // =========================
        public ActionResult ExportarExcel()
        {
            var lista = dao.Listar();

            var grid = new GridView();
            grid.DataSource = lista.Select(x => new
            {
                Codigo = x.CodigoPrestamo,
                Usuario = x.NombreUsuario,
                Prestamo = x.FechaPrestamo.ToString("dd/MM/yyyy"),
                Vencimiento = x.FechaVencimiento.ToString("dd/MM/yyyy"),
                Estado = x.Estado
            }).ToList();

            grid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Prestamos.xls");
            Response.ContentType = "application/ms-excel";
            Response.ContentEncoding = Encoding.UTF8;

            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Write(sw.ToString());
            Response.End();

            return RedirectToAction("Prestamos");
        }

        // =========================
        // EXPORTAR PDF PRO (iTextSharp)
        // =========================
        public ActionResult ExportarPDF()
        {
            var lista = dao.Listar();

            MemoryStream ms = new MemoryStream();
            Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
            PdfWriter.GetInstance(doc, ms);

            doc.Open();

            Paragraph titulo = new Paragraph("REPORTE DE PRÉSTAMOS\n\n");
            titulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(titulo);

            PdfPTable table = new PdfPTable(5);
            table.WidthPercentage = 100;

            table.AddCell("Código");
            table.AddCell("Usuario");
            table.AddCell("Préstamo");
            table.AddCell("Vencimiento");
            table.AddCell("Estado");

            foreach (var p in lista)
            {
                table.AddCell(p.CodigoPrestamo);
                table.AddCell(p.NombreUsuario);
                table.AddCell(p.FechaPrestamo.ToShortDateString());
                table.AddCell(p.FechaVencimiento.ToShortDateString());
                table.AddCell(p.Estado);
            }

            doc.Add(table);
            doc.Close();

            byte[] bytes = ms.ToArray();
            ms = new MemoryStream(bytes);

            return File(bytes, "application/pdf", "Prestamos.pdf");
        }
    }
}