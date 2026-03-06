using api.service;

namespace Tests
{
    public class UnitTest1
    {


        [Fact]
        public void AdditionTest()
        {
            calcService c = new calcService();

            int nb1 = 10;
            int nb2 = 20;
            int expected = 30;
            int actual = c.Addition(nb1, nb2);
            Assert.Equal(expected, actual);
        }
        
    }
}
