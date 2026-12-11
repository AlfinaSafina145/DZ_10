using System;

namespace DZ_10.Classes
{
    internal class Rational
    {
        private int numerator;
        private int denominator;

        // наибольший общий делитель
        private static int Gcd(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }
            return a;
        }

        // Конструктор
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                Console.WriteLine("Ошибка: знаменатель не может быть нулем. Ставлю знаменатель 1.");
                denominator = 1;
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            // Сокращаем дробь
            int gcd = Gcd(numerator, denominator);
            if (gcd > 0)
            {
                numerator = numerator / gcd;
                denominator = denominator / gcd;
            }

            this.numerator = numerator;
            this.denominator = denominator;
        }


        public static bool operator ==(Rational left, Rational right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.numerator == right.numerator && left.denominator == right.denominator;
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj is Rational other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return numerator.GetHashCode() ^ denominator.GetHashCode();
        }


        public static bool operator >(Rational left, Rational right)
        {
            return left.numerator * right.denominator > right.numerator * left.denominator;
        }

        public static bool operator <(Rational left, Rational right)
        {
            return left.numerator * right.denominator < right.numerator * left.denominator;
        }

        public static bool operator >=(Rational left, Rational right)
        {
            return !(left < right);
        }

        public static bool operator <=(Rational left, Rational right)
        {
            return !(left > right);
        }


        public static Rational operator +(Rational left, Rational right)
        {
            int num = left.numerator * right.denominator + right.numerator * left.denominator;
            int den = left.denominator * right.denominator;
            return new Rational(num, den);
        }

        public static Rational operator -(Rational left, Rational right)
        {
            int num = left.numerator * right.denominator - right.numerator * left.denominator;
            int den = left.denominator * right.denominator;
            return new Rational(num, den);
        }

        public static Rational operator *(Rational left, Rational right)
        {
            return new Rational(left.numerator * right.numerator, left.denominator * right.denominator);
        }

        public static Rational operator /(Rational left, Rational right)
        {
            if (right.numerator == 0)
            {
                Console.WriteLine("Ошибка: деление на нулевую дробь!");
                return new Rational(0, 1);
            }
            return new Rational(left.numerator * right.denominator, left.denominator * right.numerator);
        }

        public static Rational operator %(Rational left, Rational right)
        {
            int num = (left.numerator * right.denominator) % (right.numerator * left.denominator);
            int den = left.denominator * right.denominator;
            return new Rational(num, den);
        }


        public static Rational operator ++(Rational r)
        {
            return new Rational(r.numerator + r.denominator, r.denominator);
        }

        public static Rational operator --(Rational r)
        {
            return new Rational(r.numerator - r.denominator, r.denominator);
        }


        public static implicit operator float(Rational r)
        {
            return (float)r.numerator / r.denominator;
        }

        public static explicit operator int(Rational r)
        {
            return r.numerator / r.denominator;
        }

        public static implicit operator Rational(int value)
        {
            return new Rational(value, 1);
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }
}