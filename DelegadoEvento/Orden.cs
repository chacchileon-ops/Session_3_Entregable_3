
namespace DelegadoEvento
{
    public class Orden
    {
        public int Numero { get; }
        public string Producto { get; }

        public Orden(int numero, string producto)
        {
            Numero = numero;
            Producto = producto;
        }
    }
}
