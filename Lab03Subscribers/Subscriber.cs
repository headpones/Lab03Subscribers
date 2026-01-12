namespace Lab03Subscribers
{
    public class Subscriber
    {
        public string FullName;                 // ПІБ
        public string PhoneNumber;             // Номер телефону
        public string Operator;                // Мобільний оператор
        public string Tariff;                  // Назва тарифу
        public int CallMinutesPerMonth;        // Кількість хвилин на місяць
        public double MonthlyFee;              // Абонплата
        public string Address;                 // Адреса абонента
        public bool HasInternet;               // Чи підключено інтернет
        public bool HasInternationalCalls;     // Чи дозволено міжнародні дзвінки

        public Subscriber()
        {
        }

        // Метод, який згідно вимог лабораторної показуємо в головному вікні
        public double GetCostPerMinute()
        {
            if (CallMinutesPerMonth <= 0) return 0;
            return MonthlyFee / CallMinutesPerMonth;
        }
    }
}
