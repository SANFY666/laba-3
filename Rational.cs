using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace laba_3
{
    public class Rational : Pair
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може бути 0");

            Numerator = numerator;
            Denominator = denominator;
        }

        int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

        Rational Simplify()
        {
            int g = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            return new Rational(Numerator / g, Denominator / g);
        }

        public override Pair Add(Pair other)
        {
            var r = (Rational)other;
            int newNum = Numerator * r.Denominator + r.Numerator * Denominator;
            int newDen = Denominator * r.Denominator;
            return new Rational(newNum, newDen).Simplify();
        }

        public override Pair Subtract(Pair other)
        {
            var r = (Rational)other;
            int newNum = Numerator * r.Denominator - r.Numerator * Denominator;
            int newDen = Denominator * r.Denominator;
            return new Rational(newNum, newDen).Simplify();
        }

        public override Pair Multiply(Pair other)
        {
            var r = (Rational)other;
            return new Rational(Numerator * r.Numerator, Denominator * r.Denominator).Simplify();
        }

        public override Pair Divide(Pair other)
        {
            var r = (Rational)other;
            return new Rational(Numerator * r.Denominator, Denominator * r.Numerator).Simplify();
        }

        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            return Numerator + "/" + Denominator;
        }
    }
}