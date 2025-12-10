using System;
using System.Linq;
using System.Collections.Generic;
using ProyectoBackend.Entities;

namespace ProyectoBackend.Patterns.Creational.Prototype
{
    // Patrón Prototype: encapsula la lógica para clonar órdenes
    public interface IOrderPrototype
    {
        Order CloneShallow();
        Order CloneWithItems();
    }

    public class OrderPrototype : IOrderPrototype
    {
        private readonly Order _source;

        public OrderPrototype(Order source)
        {
            _source = source;
        }

        // Crea una copia con nuevo Id y estado pendiente, pero sin ítems
        public Order CloneShallow()
        {
            return new Order
            {
                UserId = _source.UserId,
                PaymentType = _source.PaymentType,
                ShippingType = _source.ShippingType
            };
        }

        // Crea una copia con nuevo Id y todos los ítems clonados
        public Order CloneWithItems()
        {
            var clone = CloneShallow();
            clone.Items = _source.Items
                .Select(i => new OrderItem
                {
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                })
                .ToList();

            return clone;
        }
    }
}
