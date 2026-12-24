using DelegadoEvento;

var servicio = new ServicioOrdenes();

void NotificarPorConsola(string mensaje) => Console.WriteLine($"[Notificación] {mensaje}");

servicio.OrdenCreada += NotificarPorConsola;

Console.WriteLine("=== Sistema de órdenes ===");

servicio.CrearOrden("Laptop");
servicio.CrearOrden("Monitor");
servicio.CrearOrden("Teclado");
