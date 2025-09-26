namespace U2.Actividad.Models.ViewModels
{
    public class CivilizacionViewModel
    {
        public List<CivilizacionModel> ListaCivilizaciones = null!;
    }
    public class CivilizacionModel
    {
        public string Nombre { get; set; } = null!;

        public int? PeriodoInicio { get; set; }

        public int? PeriodoFin { get; set; }
        public string PeriodoGeneral { get; set; } = "";

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }

    }
}
