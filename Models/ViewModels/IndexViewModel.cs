namespace U2.Actividad.Models.ViewModels
{
    public class IndexViewModel
    {
        public List<CivilizacionModelIndex> Civilizaciones { get; set; } = null!;
    }
    public class CivilizacionModelIndex
    {
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
    }
}
