using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace laba_3
{
    public class Complex : Pair
    {
        public double Real { get; private set; }
        public double Imaginary { get; private set; }

        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public override Pair Add(Pair other)
        {
            var c = (Complex)other;
            return new Complex(Real + c.Real, Imaginary + c.Imaginary);
        }

        public override Pair Subtract(Pair other)
        {
            var c = (Complex)other;
            return new Complex(Real - c.Real, Imaginary - c.Imaginary);
        }

        public override Pair Multiply(Pair other)
        {
            var c = (Complex)other;
            return new Complex(
                Real * c.Real - Imaginary * c.Imaginary,
                Real * c.Imaginary + Imaginary * c.Real
            );
        }

        public override Pair Divide(Pair other)
        {
            var c = (Complex)other;
            double denominator = c.Real * c.Real + c.Imaginary * c.Imaginary;
            return new Complex(
                (Real * c.Real + Imaginary * c.Imaginary) / denominator,
                (Imaginary * c.Real - Real * c.Imaginary) / denominator
            );
        }

        public override string ToString()
        {
            if (Imaginary == 0)
                return Real.ToString();
            if (Real == 0)
                return $"{Imaginary}i";
            if (Imaginary < 0)
                return $"{Real}{Imaginary}i";
            return $"{Real}+{Imaginary}i";
        }
    }
}