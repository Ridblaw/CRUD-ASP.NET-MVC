using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Prueba10.Models;
using Prueba10.Datos;

namespace Prueba10.Controllers
{
    public class ComprasController : Controller
    {
        // GET: Compras
        public ActionResult Index()
        {
            return View();
        }
        BDCompras _compras = new BDCompras();
        public JsonResult Guardar(BECompras compras)
        {
            var rpst = _compras.Guardar(compras);
            return Json(new { resultado = rpst }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Editar(BECompras compras)
        {
            var rpst = _compras.Editar(compras);
            return Json(new { resultado = rpst }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Eliminar(BECompras compras)
        {
            var rpst = _compras.Eliminar(compras);
            return Json(new { resultado = rpst }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Listar()
        {
            var rpst = _compras.Listar();
            return Json(new[] { rpst }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Selecionar(BECompras compras)
        {
            var rpst = _compras.Selecionar(compras);
            return Json(new[] { rpst }, JsonRequestBehavior.AllowGet);
        }
    }
}