using System;
using TestAppExam;

namespace TestExamApp
{
    public class Test
    {
        [Theory]
        [InlineData(2, 3, 5)]
        [InlineData(-1, 1, 0)]
        [InlineData(0, 0, 0)]
        public void TestAdd(int a, int b, int expected)
        {
            Calculator calculator = new Calculator();
            int result = calculator.Add(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(2, 3, -1)]
        [InlineData(-1, 1, -2)]
        [InlineData(0, 0, 0)]
        public void TestSubtract(int a, int b, int expected)
        {
            Calculator calculator = new Calculator();
            int result = calculator.Subtract(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(2, 3, 6)]
        [InlineData(-1, 1, -1)]
        [InlineData(0, 0, 0)]
        public void TestMultiply(int a, int b, int expected)
        {
            Calculator calculator = new Calculator();
            int result = calculator.Multiply(a, b);
            Assert.Equal(expected, result);
        }
    }
}
