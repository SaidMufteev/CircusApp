using System;

namespace CircusApp
{
    public class CircusLogic
    {
        //границы
        public const int MinTickets = 1;
        public const int MaxTickets = 10;
        public const int MinRow = 1;
        public const int MaxRow = 20;
        public const int MinSeat = 1;
        public const int MaxSeat = 50;

        //проверка кол-ва билетов
        public bool IsValidTicketCount(string input, out int count)
        {
            if (int.TryParse(input, out count))
            {
                return count >= MinTickets && count <= MaxTickets;
            }
            return false;
        }

        //проверка рядов
        public bool IsValidRow(string input, out int row)
        {
            if (int.TryParse(input, out row))
            {
                return row >= MinRow && row <= MaxRow;
            }
            return false;
        }

        //проверка мест
        public bool IsValidSeat(string input, out int seat)
        {
            if (int.TryParse(input, out seat))
            {
                return seat >= MinSeat && seat <= MaxSeat;
            }
            return false;
        }

        //рассчет стоимости заказа
        public decimal CalculateTotalPrice(decimal price, int count)
        {
            if (price <= 0 || !IsValidTicketCount(count.ToString(), out _)) return 0;
            return price * count;
        }
    }
}