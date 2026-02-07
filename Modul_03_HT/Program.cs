using System;

namespace DesignPrinciples
{
    // 1 SRP 
    public class Order
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

    // расчет стоимости заказа
    public class OrderCalculator
    {
        public double CalculateTotalPrice(Order order)
        {
            //Hассчет стоимости с учетом скидок
            return order.Quantity * order.Price * 0.9;
        }
    }

    // обработка платежа
    public class PaymentProcessor
    {
        public void ProcessPayment(string paymentDetails)
        {
            Console.WriteLine("Payment processed using: " + paymentDetails);
        }
    }

    // оотправка уведомлений
    public class NotificationSender
    {
        public void SendConfirmationEmail(string email)
        {
            Console.WriteLine("Confirmation email sent to: " + email);
        }
    }

    // 2 OCP 
    public abstract class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public abstract double CalculateSalary();
    }

    //расчет зарплаты для постоянного сотрудника
    public class PermanentEmployee : Employee
    {
        public override double CalculateSalary()
        {
            return BaseSalary * 1.2;
        }
    }

    // для контрактного сотрудника
    public class ContractEmployee : Employee
    {
        public override double CalculateSalary()
        {
            return BaseSalary * 1.1;
        }
    }

    // для стажера
    public class Intern : Employee
    {
        public override double CalculateSalary()
        {
            return BaseSalary * 0.8;
        }
    }

    // 3.ISP 
    public interface IPrinter
    {
        void Print(string content);
    }

    public interface IScanner
    {
        void Scan(string content);
    }

    public interface IFax
    {
        void Fax(string content);
    }

    // реализует все интерфейсы
    public class AllInOnePrinter : IPrinter, IScanner, IFax
    {
        public void Print(string content)
        {
            Console.WriteLine("Printing: " + content);
        }

        public void Scan(string content)
        {
            Console.WriteLine("Scanning: " + content);
        }

        public void Fax(string content)
        {
            Console.WriteLine("Faxing: " + content);
        }
    }

    // реализует только интерфейс IPrinter
    public class BasicPrinter : IPrinter
    {
        public void Print(string content)
        {
            Console.WriteLine("Printing: " + content);
        }
    }

    // 4. DIP 
    public interface INotificationSender
    {
        void Send(string message);
    }

    // реализует интерфейс INotificationSender
    public class EmailSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }

    // реализует интерфейс INotificationSender
    public class SmsSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }
    public class NotificationService
    {
        private readonly INotificationSender[] _notificationSenders;

        public NotificationService(params INotificationSender[] notificationSenders)
        {
            _notificationSenders = notificationSenders;
        }

        public void SendNotification(string message)
        {
            foreach (var sender in _notificationSenders)
            {
                sender.Send(message);
            }
        }
    }
}