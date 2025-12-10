using System;
using ProyectoBackend.Entities;
using ProyectoBackend.Infrastructure;

namespace ProyectoBackend.Patterns.Behavioral.ChainOfResponsibility
{
    // Contrato para los manejadores de la cadena
    public interface IOrderHandler
    {
        IOrderHandler SetNext(IOrderHandler next);
        bool Handle(Order order);
    }

    // Clase base que implementa la lógica de encadenamiento
    public abstract class OrderHandler : IOrderHandler
    {
        private IOrderHandler? _next;

        public IOrderHandler SetNext(IOrderHandler next)
        {
            _next = next;
            return next;
        }

        public virtual bool Handle(Order order)
        {
            // Por defecto solo pasa al siguiente
            return _next?.Handle(order) ?? true;
        }
    }

    // Valida que haya stock suficiente para todos los productos de la orden
    public class StockValidationHandler : OrderHandler
    {
        public override bool Handle(Order order)
        {
            foreach (var item in order.Items)
            {
                // *** AGREGADO: Si el item NO es un componente real, NO se valida stock ***
                if (!ComponentInventory.Instance.HasComponent(item.ProductName))
                    continue;

                var stock = ComponentInventory.Instance.GetStock(item.ProductName);
                if (stock < item.Quantity)
                {
                    Console.WriteLine(
                        $"[VALIDACIÓN] No hay stock suficiente para {item.ProductName}. " +
                        $"Disponible: {stock}, solicitado: {item.Quantity}");
                    return false;
                }
            }

            return base.Handle(order);
        }
    }

    // Valida que el total de la orden alcance un mínimo
    public class MinimumAmountHandler : OrderHandler
    {
        private readonly double _minimum;

        public MinimumAmountHandler(double minimum) => _minimum = minimum;

        public override bool Handle(Order order)
        {
            var total = order.TotalPrice();
            if (total < _minimum)
            {
                Console.WriteLine(
                    $"[VALIDACIÓN] El monto mínimo para generar una orden es de {_minimum:C}. " +
                    $"Total actual: {total:C}");
                return false;
            }

            return base.Handle(order);
        }
    }
}
