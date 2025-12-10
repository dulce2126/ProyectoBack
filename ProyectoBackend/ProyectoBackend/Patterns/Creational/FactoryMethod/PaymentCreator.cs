using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::ProyectoBackend.Patterns.Behavioral.Strategy;

namespace ProyectoBackend.Patterns.Creational.FactoryMethod
{
    // Patrón Factory Method:
    // Define un método de creación que delega en una subclase qué objeto concreto devolver.
    public abstract class PaymentCreator
    {
        public abstract IPaymentStrategy CreatePayment(string option);
    }

    // Creador concreto que sabe cómo instanciar las estrategias de pago de tu sistema.
    public class SimplePaymentCreator : PaymentCreator
    {
        public override IPaymentStrategy CreatePayment(string option)
        {
            return option switch
            {
                "1" => new CreditCardPayment(),
                "2" => new PayPalPayment(),
                _ => new CreditCardPayment()
            };
        }
    }
}

