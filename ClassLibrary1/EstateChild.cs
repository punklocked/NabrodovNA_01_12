using ClassLibrary1;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateClass
{
    public class EstateChild : Estate
    {
        public EstateChild(string address, double estate_cost_for_m2, int estate_area_m2, double P) : base(address, estate_cost_for_m2, estate_area_m2) // Конструктор класса
        {
            this.address = address;
            this.estate_cost_for_m2 = estate_cost_for_m2;
            this.estate_area_m2 = estate_area_m2;
            this.P = P; // Дополнительное поле налога на роскошь
        }

        private string address;
        private double estate_cost_for_m2;
        private int estate_area_m2;
        private double P;

        private double Qp;

        public override bool IsValid() // Метод валидации
        {
            if (estate_cost_for_m2 <= 0) // Если стоимость за квадратный метр <= 0
                return false;
            if (estate_area_m2 <= 0) // Если площадь недвижимости <= 0
                return false;
            if (address.Length == 0) // Если строка адреса пустая
                return false;
            if (P < 0.2 || P > 0.5) // Если налог не в диапазоне от 0.2 до 0.5
                return false;
            return true;
        }

        public virtual double CalculateQ(EstateChild estate) // Метод расчета качества Q
        {
            if (IsValid())
            {
                if (estate_area_m2 > 200 && estate_area_m2 < 500)
                    Qp = Q * P * 2;
                else if (estate_area_m2 > 500)
                    Qp = Q * P * 4;

                return Qp;
            }

            return 1;
        }
    }
}
