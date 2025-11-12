using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using OfficeOpenXml;
using System.IO;
using System;
using System.Collections.Generic;
using SysInventarioDeploy.Models;
using SysInventarioDeploy.Data; // Asumo que ClienteLFMP está aquí
// Nota: Tu código original no incluye 'Inventario.Data' ni 'Inventario.Models', 
// pero se asume para que el código compile.

namespace InventarioDeploy.Controllers
{
    public class ClienteLFMPController : Controller
    {
        private readonly InventarioContext _context;

        public ClienteLFMPController(InventarioContext context)
        {
            _context = context;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Necesario para EPPlus
        }

        public IActionResult Index()
        {
            // Se usa ToList() en el controlador, lo cual está bien para una tabla pequeña.
            var clientes = _context.ClienteLFMP.ToList();
            return View(clientes);
        }

        [HttpPost]
        public IActionResult Actualizar(int id, string nombre, string telefono, string correo, DateTime fechaNacimiento)
        {
            var cliente = _context.ClienteLFMP.Find(id);
            if (cliente != null)
            {
                cliente.Nombre = nombre;
                cliente.Correo = correo;
                cliente.Telefono = telefono;
                cliente.FechaNacimiento = fechaNacimiento;
                _context.SaveChanges();
            }
            // Agregamos un mensaje de éxito usando TempData
            TempData["Alerta"] = $"Cliente {id} actualizado correctamente.";
            return RedirectToAction("Index");
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(ClienteLFMP cliente)
        {
            if (ModelState.IsValid)
            {
                _context.ClienteLFMP.Add(cliente);
                _context.SaveChanges();
                TempData["Alerta"] = $"Cliente '{cliente.Nombre}' creado exitosamente.";
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // Acción GET para confirmar eliminación
        public IActionResult Eliminar(int id)
        {
            var cliente = _context.ClienteLFMP.Find(id);
            if (cliente == null)
            {
                return NotFound();
            }
            // Aquí retornarías una vista de confirmación (Eliminar.cshtml)
            return View(cliente); 
        }

        // Acción POST para confirmar eliminación
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            var cliente = _context.ClienteLFMP.Find(id);
            if (cliente != null)
            {
                _context.ClienteLFMP.Remove(cliente);
                _context.SaveChanges();
                TempData["Alerta"] = $"Cliente '{cliente.Nombre}' eliminado correctamente.";
            }
            else
            {
                 TempData["Alerta"] = "Error: Cliente no encontrado para eliminar.";
            }
            return RedirectToAction("Index");
        }

        public IActionResult ExportarExcel()
        {
            var clientes = _context.ClienteLFMP.ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Clientes");

                // ... (El código de ExportarExcel es correcto y se mantiene) ...
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Nombre";
                worksheet.Cells[1, 3].Value = "Correo";
                worksheet.Cells[1, 4].Value = "Telefono";
                worksheet.Cells[1, 5].Value = "Fecha Nacimiento";

                // Aplicar estilo al encabezado
                using (var range = worksheet.Cells[1, 1, 1, 5]) // Corregido a 5 columnas
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.DarkBlue);
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                // Agregar los datos
                int row = 2;
                foreach (var cliente in clientes)
                {
                    worksheet.Cells[row, 1].Value = cliente.Id;
                    worksheet.Cells[row, 2].Value = cliente.Nombre;
                    worksheet.Cells[row, 3].Value = cliente.Correo;
                    worksheet.Cells[row, 4].Value =cliente.Telefono;
                    // Formato de fecha explícito para Excel
                    worksheet.Cells[row, 5].Value = cliente.FechaNacimiento.ToString("yyyy-MM-dd"); 
                    row++;
                }

                // Aplicar bordes a toda la tabla
                using (var range = worksheet.Cells[1, 1, row - 1, 5]) // Corregido a 5 columnas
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
                string excelName = $"Clientes{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}