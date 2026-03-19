using API_Consumer;
using Libreria.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Libreria.MVC.Controllers
{
    public class LibrosController : Controller
    {
        // GET: LibrosController
        public ActionResult Index()
        {
            var libros = Crud<Libro>.GetAll();
            return View(libros);
        }

        // GET: LibrosController/Details/5
        public ActionResult Details(int id)
        {
            var libro = Crud<Libro>.GetById(id);
            if(libro== null)
            {
                return NotFound();
            }
            return View();
        }

        private List<SelectListItem> GetAutores()
        {
            var autores = Crud<Autor>.GetAll();
            return autores.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Nombres_Autor +" "+a.Apellidos_Autor
               
            }).ToList();
        }


        private List<SelectListItem> GetBibliotecas()
        {
            var bibliotecas = Crud<Biblioteca>.GetAll();
            return bibliotecas.Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Nombre_Biblioteca+"\n"+b.Direccion

            }).ToList();
        }

        // GET: LibrosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LibrosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: LibrosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: LibrosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: LibrosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: LibrosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
