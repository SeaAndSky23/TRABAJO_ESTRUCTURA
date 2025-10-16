namespace TRABAJO_ESTRUCTURA
{
    internal static class Program
    {
        public static ColaReportes ColaReportesGLOBAL = new ColaReportes();
        public static ListaEnlazadaReportesAtendidos ListaReportesGlobal = new ListaEnlazadaReportesAtendidos();
        public static PilaReportes PilaReportesGlobal = new PilaReportes();
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new ROLES()); 
        }
    }
}