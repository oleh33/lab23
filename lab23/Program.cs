using System;

namespace lab23
{
    // ===============================
    // 1. ПОЧАТКОВА ВЕРСІЯ (ПОРУШУЄ ISP та DIP)
    // Варіант: Payment System
    // ===============================

    class CreditCardGateway
    {
        public void ProcessCard(decimal amount)
        {
            Console.WriteLine($"Processing credit card payment: {amount}");
        }
    }

    class PayPalService
    {
        public void ProcessPayPal(decimal amount)
        {
            Console.WriteLine($"Processing PayPal payment: {amount}");
        }
    }

    class CryptoExchange
    {
        public void ProcessCrypto(decimal amount)
        {
            Console.WriteLine($"Processing crypto payment: {amount}");
        }
    }

    // Порушення DIP: створює залежності всередині себе
    // Порушення ISP: залежить від усіх способів оплати одразу
    class PaymentHandler
    {
        private CreditCardGateway _card = new CreditCardGateway();
        private PayPalService _paypal = new PayPalService();
        private CryptoExchange _crypto = new CryptoExchange();

        public void PayWithCard(decimal amount)
        {
            _card.ProcessCard(amount);
        }

        public void PayWithPayPal(decimal amount)
        {
            _paypal.ProcessPayPal(amount);
        }

        public void PayWithCrypto(decimal amount)
        {
            _crypto.ProcessCrypto(amount);
        }
    }

    // ===============================
    // 2. РЕФАКТОРИНГ (ISP + DIP + DI)
    // ===============================

    interface IPaymentMethod
    {
        void Process(decimal amount);
    }

    class CreditCardPayment : IPaymentMethod
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"[Card] Payment processed: {amount}");
        }
    }

    class PayPalPayment : IPaymentMethod
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"[PayPal] Payment processed: {amount}");
        }
    }

    class CryptoPayment : IPaymentMethod
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"[Crypto] Payment processed: {amount}");
        }
    }

    // Тепер клас залежить від абстракції (DIP)
    class BetterPaymentHandler
    {
        private readonly IPaymentMethod _paymentMethod;

        public BetterPaymentHandler(IPaymentMethod paymentMethod)
        {
            _paymentMethod = paymentMethod;
        }

        public void Pay(decimal amount)
        {
            _paymentMethod.Process(amount);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДО РЕФАКТОРИНГУ ===");
            var oldHandler = new PaymentHandler();
            oldHandler.PayWithCard(100);

            Console.WriteLine();
            Console.WriteLine("=== ПІСЛЯ РЕФАКТОРИНГУ ===");

            IPaymentMethod card = new CreditCardPayment();
            var handler = new BetterPaymentHandler(card);
            handler.Pay(200);

            IPaymentMethod crypto = new CryptoPayment();
            var handler2 = new BetterPaymentHandler(crypto);
            handler2.Pay(300);
        }
    }
}
