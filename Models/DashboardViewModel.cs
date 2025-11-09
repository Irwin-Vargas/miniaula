namespace MiniAula.Web.Models
{
    public class DashboardViewModel
    {
        public string Role { get; set; } = "";
        public string NombreUsuario { get; set; } = "";


        public int CursosDocente { get; set; }
        public int TareasActivasDocente { get; set; }
        public int SesionesHoyDocente { get; set; }


        public int CursosAlumno { get; set; }
        public int TareasPendientesAlumno { get; set; }
        public double AsistenciaGeneralAlumno { get; set; }


        public int TotalUsuarios { get; set; }
        public int TotalCursos { get; set; }
        public int TotalTareas { get; set; }
    }
}
