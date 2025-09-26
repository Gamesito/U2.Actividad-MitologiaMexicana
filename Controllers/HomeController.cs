using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using U2.Actividad.Models.Entities;
using U2.Actividad.Models.ViewModels;

namespace U2.Actividad.Controllers
{
    public class HomeController : Controller
    {
        MitologiaMexicanaContext context = new();

        public IActionResult Index()
        {
            IndexViewModel vm = new();

            vm.Civilizaciones = context.Civilizaciones.OrderBy(x => EF.Functions.Random()).Take(3)
                .Select(x => new CivilizacionModelIndex
                {
                    Nombre = x.Nombre,
                    Descripcion = x.Descripcion
                }).ToList();

            return View(vm);
        }

        public IActionResult Civilizaciones()
        {
            CivilizacionViewModel vm = new();

            vm.ListaCivilizaciones = context.Civilizaciones.Select(x => new CivilizacionModel
            {
                Nombre = x.Nombre,
                Region = x.Region,
                Capital = x.Capital,
                Lengua = x.Lengua,
                Descripcion = x.Descripcion,
                PeriodoGeneral = $"{Math.Abs((double)x.PeriodoInicio)}{(x.PeriodoInicio < 0 ? "a.C." : "d.C")} - " +
                $"{Math.Abs((double)x.PeriodoFin)} {(x.PeriodoFin < 0 ? "a.C" : "d.C")}"
            }).ToList();

            return View(vm);
        }

        public IActionResult Dioses(string? id)
        {
            DiosesViewModel vm = new();



            vm.CivilizacionesLista = context.Civilizaciones
                .Select(x => x.Nombre).ToList();

            var todoslosdioses = context.CivilizacionDios.Include(d => d.IdDiosNavigation)
                         .Select(c => new DiosModel
                         {
                             NombreGeneral = c.IdDiosNavigation.NombreGeneral,
                             Genero = c.IdDiosNavigation.Genero,
                             Dominio = c.IdDiosNavigation.Dominio,
                             Descripcion = c.IdDiosNavigation.Descripcion,
                             NombreCivilizacion = c.IdCivilizacionNavigation.Nombre,
                             Id = c.IdDiosNavigation.Id
                         });

            if (id == null)
            {
                todoslosdioses = todoslosdioses.Where(d => d.NombreCivilizacion == vm.CivilizacionesLista.First());
                vm.NomCivilizacion = vm.CivilizacionesLista.First();
            }

            else
            {
                todoslosdioses = todoslosdioses.Where(d => d.NombreCivilizacion == id);
                vm.NomCivilizacion = id;
            }

            vm.ListaDioses = todoslosdioses.ToList();

            return View(vm);
        }
    }
}
