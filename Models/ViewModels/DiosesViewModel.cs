namespace U2.Actividad.Models.ViewModels
{
    public class DiosesViewModel
    {
        public List<string> CivilizacionesLista { get; set; } = null!;
        public List<DiosModel> ListaDioses { get; set; } = null!;
        public string NomCivilizacion { get; set; } = null!;

    }

    public class DiosModel
    {
        public int Id { get; set; }

        public string NombreGeneral { get; set; } = null!;

        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }
        public string NombreCivilizacion { get; set; } = null!;
    }

}
