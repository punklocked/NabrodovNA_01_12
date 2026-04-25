namespace ClassLibrary1
{
    public class Estate
    {
        private static List<Estate> estates = new(); // Статический список недвижимости
        public Estate(string address, double estate_cost_for_m2, int estate_area_m2) // Конструктор
        {
            this.address = address;
            this.estate_cost_for_m2 = estate_cost_for_m2;
            this.estate_area_m2 = estate_area_m2;
        }

        private string address; // Поле адреса
        private double estate_cost_for_m2; // Поле стоимости за квадратный метр
        private int estate_area_m2; // Поле площади

        public double Q; // Поле качества Q

        public virtual bool IsValid() // Метод валидации
        {
            if (estate_cost_for_m2 <= 0) // Если стоимость за квадратный метр <= 0
                return false;
            if (estate_area_m2 <= 0) // Если площадь недвижимости <= 0
                return false;
            if (address.Length == 0) // Если строка адреса пустая
                return false;
            return true;
        }

        public string GetInfo(Estate estate) // Метод вывода информации
        {
            return $"Адрес: {address}, стоимость за квадратный метр: {estate_cost_for_m2}, площадь: {estate_area_m2}";
        }

        public void AddToList(Estate estate) // Метод добавления недвижимости в список
        {
            if (IsValid()) 
            {
                estates.Add(estate);
            }
        }

        public void RemoveAt(int index) // Метод удаления недвижимости из списка
        {
            if (estates.Count > 0)
            {
                estates.RemoveAt(index);
            }
        }

        public void RemoveAt(int[] index) // Метод удаления нескольких недвижимостей из списка
        {
            if (estates.Count > 0 && estates.Count > index.Length)
            {
                for (int i = 0; i < index.Length; i++)
                {
                    estates.RemoveAt(index[i]);
                }
            }
        }

        // Q=площадь *стоимость_за_ м 2 *0.1

        public virtual double CalculateQ(Estate estate) // Метод расчета качества Q
        {
            if (IsValid())
            {
                Q = estate_area_m2 * estate_cost_for_m2 * 0.1;
                return Q;
            }
            else
                return 1;
        }

        public double CalculateAverageQ() // Метод расчета среднего качества Q
        {
            double sum = 0;
            for (int i = 0; i < estates.Count; i++)
            {
                sum += CalculateQ(estates[i]);
            }

            return sum;
        }
    }
}
