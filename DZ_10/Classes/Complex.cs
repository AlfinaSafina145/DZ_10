using System;

namespace DZ_10.Classes
{
    internal class Complex
    {
        private double real;
        private double imaginary;

        // Конструктор
        public Complex(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        //Сложение: (a+bi) + (c+di) = (a+c) + (b+d)i
        public static Complex operator +(Complex left, Complex right)
        {
            return new Complex(left.real + right.real, left.imaginary + right.imaginary);
        }

        //Вычитание: (a+bi) - (c+di) = (a-c) + (b-d)i
        public static Complex operator -(Complex left, Complex right)
        {
            return new Complex(left.real - right.real, left.imaginary - right.imaginary);
        }

        //Умножение: (a+bi)(c+di) = (ac - bd) + (ad + bc)i
        public static Complex operator *(Complex left, Complex right)
        {
            double newReal = left.real * right.real - left.imaginary * right.imaginary;
            double newImag = left.real * right.imaginary + left.imaginary * right.real;
            return new Complex(newReal, newImag);
        }

        //Равенство
        public static bool operator ==(Complex left, Complex right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.real == right.real && left.imaginary == right.imaginary;
        }

        public static bool operator !=(Complex left, Complex right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj is Complex other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return real.GetHashCode() ^ imaginary.GetHashCode();
        }

        public override string ToString()
        {
            if (imaginary >= 0)
            {
                return $"{real} + {imaginary}i";
            }
            return $"{real} - {-imaginary}i";
        }
    }
}