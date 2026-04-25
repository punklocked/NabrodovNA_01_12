using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateTests
{
    public class EstateChildTest
    {
        [Fact]
        public void ValidateCorrectAddress()
        {
            EstateChild estate = new EstateChild("Ясная 4", 90000, 214, 0.3);
            bool result = IsValid(estate);
            Assert.True(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_EmptyAddress()
        {
            EstateChild estate = new EstateChild("", 90000, 214, 0.3);
            bool result = IsValid(estate);
            Assert.False(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_NegativeCost()
        {
            EstateChild estate = new EstateChild("Ясная 4", -1562, 214, 0.3);
            bool result = IsValid(estate);
            Assert.False(result);
        }

        [Fact]
        public void ValidateIncorrectAddress_NegativeArea()
        {
            EstateChild estate = new EstateChild("Ясная 4", 90000, -214, 0.3);
            bool result = IsValid(estate);
            Assert.False(result);
        }
    }
}
