namespace DelegadoEvento
{
    public delegate void ProcesarMensaje(string mensaje);

    public class ServicioOrdenes
    {
        private int _contador;

        public event ProcesarMensaje? OrdenCreada;

        public Orden CrearOrden(string producto)
        {
            var orden = new Orden(++_contador, producto);

            // Se dispara el evento (solo si hay suscriptores)
            OrdenCreada?.Invoke($"Orden #{orden.Numero} creada: {orden.Producto}");

            return orden;
        }
    }

}
