using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        RepositoryDepartamentos repo;
        
        public DepartamentosController()
        {
            this.repo = new RepositoryDepartamentos();
        }

        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }
        public async Task<IActionResult> Details(int deptNo)
        {
            Departamento departamento = await this.repo.FindDepartamentoAsync(deptNo);
            return View(departamento);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Departamento departamento)
        {
            await this.repo.InsertDepartamentoAsync(departamento.deptNo, departamento.dNombre, departamento.localidad);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int deptNo)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(deptNo);
            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync(departamento.deptNo, departamento.dNombre, departamento.localidad);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int deptNo)
        {
            await this.repo.DeleteDepartamentoAsync(deptNo);
            return RedirectToAction("Index");
        }
    }
}
