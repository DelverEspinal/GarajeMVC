namespace GarajeMVC.Models
{
    public class Garage
    {

        public int NumeroGaraje { get; set; }
        public string Descripcion { get; set; }
        public int Capacidad { get; set; }
        public int EspaciosOcupados { get; set; }

        public List<Auto> autos { get; set; }

        //Constructor para inicializar todas las variables
        public Garage(int numeroGaraje, string descripcion, int capacidad, int espaciosOcupados)
        {
            NumeroGaraje = numeroGaraje;
            Descripcion = descripcion;
            Capacidad = capacidad;
            EspaciosOcupados = espaciosOcupados;
            autos = new List<Auto>();
        }

        public void IngresarAuto(Auto auto)
        {
            this.autos.Add(auto);
            EspaciosOcupados = EspaciosOcupados + 1;
        }

        public List<Auto> GetAutos()
        {
            return this.autos;
        }

        public string GetDescripcion()
        {
            return Descripcion;
        }
    }
}
