using System.Security.Cryptography.X509Certificates;


namespace GarajeMVC.Models
{
    public class Garaje
    {
      
        public int numeroGaraje { get; set; }
        public string descripcion { get; set; }
        public int capacidadEspacios { get; set; }
        public int espaciosocupados { get; set; }
        public List<Auto> autos { get; set; } = new List<Auto>();

        
        
        
        public Garaje(int numeroGaraje, string descripcion, int capacidadEspacios, int espaciosOcupados)
        {
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidadEspacios = capacidadEspacios;
            this.espaciosocupados = espaciosOcupados;
            this.autos = new List<Auto>();
            
        }
        
        public string getDescripcion()
        {
            return this.descripcion;
        }
      
        public void ingresarAuto(Auto auto)
        {
            if (this.espaciosocupados < this.capacidadEspacios)
            {
                this.autos.Add(auto);
                this.espaciosocupados++;
            }
            else
            {
                Console.WriteLine("No hay espacios disponibles en el garaje");
            }
        }
        public List<Auto> getAutos()
        {
            return this.autos;
        }
        
        }

    }
