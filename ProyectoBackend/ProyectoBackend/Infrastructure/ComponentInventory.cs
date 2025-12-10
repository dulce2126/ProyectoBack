using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoBackend.Patterns.Behavioral.Observer;
using ProyectoBackend.Entities;

namespace ProyectoBackend.Infrastructure
{
    // Maneja el inventario de componentes utilizando el patrón Singleton.
    // Permite consultar y actualizar existencias, y notifica a observadores cuando hay cambios.
    public class ComponentInventory
    {
        private static ComponentInventory? _instance;

        // Diccionario interno: Nombre → Stock
        private readonly Dictionary<string, int> _stock = new();

        // Observadores del patrón Observer
        private readonly List<IStockObserver> _observers = new();

        // Constructor privado (Singleton)
        private ComponentInventory()
        {
            var comps = JsonDataStore.LoadComponents();

            // Cargar componentes desde JSON
            foreach (var c in comps)
                _stock[c.Name] = c.Stock;
        }

        // Instance Singleton
        public static ComponentInventory Instance =>
            _instance ??= new ComponentInventory();

        // Agrega un observador para recibir notificaciones.
        public void Attach(IStockObserver o) => _observers.Add(o);
        public void Detach(IStockObserver o) => _observers.Remove(o);

        private void Notify(string name, int quantity)
        {
            foreach (var obs in _observers)
                obs.UpdateName(name, quantity);
        }

        // CONSULTAS

        public int GetStock(string productName) =>
            _stock.TryGetValue(productName, out var q) ? q : 0;

        // *** AGREGADO: Saber si el producto existe como componente ***
        public bool HasComponent(string productName) =>
            _stock.ContainsKey(productName);

        // ACTUALIZACIÓN DIRECTA DE STOCK

        public void SetStock(string productName, int quantity)
        {
            _stock[productName] = quantity;
            Notify(productName, quantity);

            SaveStockToJson(productName, quantity);
        }

        // Disminuye el stock al comprar
        public void ReduceStock(string productName, int quantity)
        {
            if (!_stock.ContainsKey(productName))
                return;

            int newQty = Math.Max(0, _stock[productName] - quantity);
            _stock[productName] = newQty;

            Notify(productName, newQty);
            SaveStockToJson(productName, newQty);
        }

        // Por si quieres reponer inventario con un Command
        public void IncreaseStock(string productName, int quantity)
        {
            if (!_stock.ContainsKey(productName))
                _stock[productName] = 0;

            _stock[productName] += quantity;

            Notify(productName, _stock[productName]);
            SaveStockToJson(productName, _stock[productName]);
        }

        // GUARDAR JSON

        private void SaveStockToJson(string productName, int quantity)
        {
            try
            {
                var all = JsonDataStore.LoadComponents();

                // Encontrar el componente original
                var found = all.FirstOrDefault(c => c.Name == productName);
                if (found != null)
                {
                    // Crear nueva instancia usando el constructor del DTO
                    var updated = new JsonDataStore.ComponentDto(
                        found.Category,
                        found.Name,
                        found.Price,
                        quantity
                    );

                    // Reemplazar en la lista sin desordenar
                    int index = all.IndexOf(found);
                    all[index] = updated;

                    // Guardar el JSON actualizado
                    JsonDataStore.SaveComponents(all);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error guardando inventario: {ex.Message}");
            }
        }
    }
}
