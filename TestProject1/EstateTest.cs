
using System.Net;

namespace TestProject1
{
    public class EstateTest
    {
        [Fact]
        public void ValidateCorrectAddress()
        {
            Estate estate = new Estate("ясна€ 4", 90000, 74);
            bool result = IsValid(estate);
            Assert.True(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_EmptyAddress()
        {
            Estate estate = new Estate("", 90000, 74);
            bool result = IsValid(estate);
            Assert.False(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_NegativeCost()
        {
            Estate estate = new Estate("ясна€ 4", -1562, 74);
            bool result = IsValid(estate);
            Assert.False(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_NegativeArea()
        {
            Estate estate = new Estate("ясна€ 4", 90000, -74);
            bool result = IsValid(estate);
            Assert.False(result);
        }

        [Fact]
        public void TestCorrectGetInfoOutput()
        {
            Estate estate = new Estate("ясна€ 4", 90000, 54);
            string expected = "јдрес: ясна€ 4, стоимость за квадратный метр: 90000, площадь: 54";
            string result = GetInfo(estate);
            Assert.Equal(expected, result);
        }

        // Q = estate_area_m2 * estate_cost_for_m2 * 0.1;

        [Fact]
        public void TestCorrectQCalculation()
        {
            Estate estate = new Estate("ясна€ 4", 90000, 54);
            double expected = 54 * 90000 * 0.1;
            double result = CalculateQ(estate);
            Assert.Equal(expected, result);
        }
    }
}