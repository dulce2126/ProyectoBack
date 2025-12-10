using System;
using System.Linq;
using ProyectoBackend.Entities;
using ProyectoBackend.Patterns.Structural.Bridge;

namespace ProyectoBackend.Patterns.Structural.Adapter
{
    // Servicio "externo" simulando una librería de envío legada
    // con una interfaz incompatible con IShippingPlatform.
    public class LegacyLocalShippingService
    {
        public void EnviarPaquete(string referenciaGuia, string destino, double pesoAproximado)
        {
            Console.WriteLine($"[LEGACY] Enviando paquete {referenciaGuia} a {destino} (peso aprox. {pesoAproximado} kg).");
        }
    }

    // Adaptador que implementa la interfaz esperada por el sistema (IShippingPlatform)
    // y delega el trabajo real al servicio legado
    public class LegacyShippingAdapter : IShippingPlatform
    {
        private readonly LegacyLocalShippingService _legacy = new();

        public string GenerateGuide(Order order)
            => $"LEG-{order.Id.ToString().Substring(0, 8)}";

        public void SendPackage(string guide, Order order)
        {
            // Como no tenemos dirección, usamos el Id del usuario solo a modo demostrativo
            var destino = $"User-{order.UserId}";
            var pesoAprox = order.Items.Sum(i => (double)i.Quantity); // 1kg por unidad, por ejemplo

            _legacy.EnviarPaquete(guide, destino, pesoAprox);
        }
    }
}
