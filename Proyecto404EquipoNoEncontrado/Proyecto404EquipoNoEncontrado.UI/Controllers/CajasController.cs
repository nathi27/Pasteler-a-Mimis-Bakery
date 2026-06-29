using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class CajasController : Controller
    {


        public CajasController() { }
       

        public ActionResult Create(int idComercio)
        {

            return View();
        }

        [HttpPost]
        public ActionResult Create(CajaDto laCajaParaRegistrar)
        {
            try
            {
                

                return View();
            }
            catch 
            {
            
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            
            return View();
        }

        [HttpPost]
        public ActionResult Edit(int id, CajaDto laCajaParaEditar)
        {
            try
            {
               

                return View();
            }
            catch 
            {
               
                return View();
            }
        }
    }
}