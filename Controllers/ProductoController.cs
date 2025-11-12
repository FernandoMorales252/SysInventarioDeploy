using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using SysInventarioDeploy.Data;
using SysInventarioDeploy.Models;

public class ProductoController : Controller
{
    private readonly InventarioContext _context;

    public ProductoController(InventarioContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var productos = _context.Producto.ToList();
        return View(productos);
    }

    [HttpPost]
    public IActionResult ActualizarStock(int id, int cantidad)
    {
        var producto = _context.Producto.Find(id);
        if (producto != null)
        {
            producto.Cantidad = cantidad;
            _context.SaveChanges();

            if (producto.Cantidad < producto.StockMinimo)
            {
                TempData["Alerta"] = $"El producto {producto.Nombre} está por debajo del stock mínimo.";
            }
        }
        return RedirectToAction("Index");
    }
    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Crear(Producto producto)
    {
        
            _context.Producto.Add(producto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        
    }

    public IActionResult ExportarExcel()
    {
        var productos = _context.Producto.ToList();

        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Productos");

            // Agregar encabezados
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Nombre";
            worksheet.Cells[1, 3].Value = "Descripción";
            worksheet.Cells[1, 4].Value = "Precio";
            worksheet.Cells[1, 5].Value = "Cantidad";
            worksheet.Cells[1, 6].Value = "Stock Mínimo";

            // Aplicar estilo al encabezado
            using (var range = worksheet.Cells[1, 1, 1, 6])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.DarkBlue);
                range.Style.Font.Color.SetColor(System.Drawing.Color.White);
            }

            // Agregar los datos
            int row = 2;
            foreach (var producto in productos)
            {
                worksheet.Cells[row, 1].Value = producto.Id;
                worksheet.Cells[row, 2].Value = producto.Nombre;
                worksheet.Cells[row, 3].Value = producto.Descripcion;
                worksheet.Cells[row, 4].Value = producto.Precio;
                worksheet.Cells[row, 5].Value = producto.Cantidad;
                worksheet.Cells[row, 6].Value = producto.StockMinimo;
                row++;
            }

            // Aplicar bordes a toda la tabla
            using (var range = worksheet.Cells[1, 1, row - 1, 6])
            {
                range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            }

            // Ajustar el ancho de las columnas
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Establecer el formato de la respuesta HTTP para la descarga
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;
            string excelName = $"Productos_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
    }

}
