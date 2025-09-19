namespace GarajeMVC.Models
{
    public class Auto
    {
        public int numeroAuto { get; set; }
        public string Marca { get; set; }
        public string Placa { get; set; }

       
        public Auto(int numeroAuto, string Marca, string Placa)
        {
            this.numeroAuto = numeroAuto;
            this.Marca = Marca;
            this.Placa = Placa;
        }

        
        public string getAutos()
        {
            return this.getAutos();
        }
    }
}
