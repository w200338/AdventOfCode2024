namespace AdventOfCode2024.Tools.Mathematics._2DShapes;

using System.Numerics;
using Vectors;

public class LineLong
{
    public Vector2Long A { get; set; }

    public Vector2Long B { get; set; }

    public IEnumerable<Vector2Long> GetAllPosition()
    {
        if (A.Y == B.Y)
        {
            if (A.X < B.X)
            {
                for (long i = A.X; i <= B.X; i++)
                {
                    yield return new Vector2Long(i, A.Y);
                }
            }
            else
            {
                for (long i = B.X; i <= A.X; i++)
                {
                    yield return new Vector2Long(i, A.Y);
                }
            }
        }
        else
        {
            if (A.Y < B.Y)
            {
                for (long i = A.Y; i <= B.Y; i++)
                {
                    yield return new Vector2Long(A.X, i);
                }
            }
            else
            {
                for (long i = B.Y; i <= A.Y; i++)
                {
                    yield return new Vector2Long(A.X, i);
                }
            }
        }
    }

    /// <summary>
    /// Check if two lines intersect
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public Vector2Long? Intersect(LineLong other, RectangleLong region)
    {
        return null;

        /*
        var xDiff = new Vector2Long(A.X - B.X, other.A.X - other.B.X);
        var yDiff = new Vector2Long(A.Y - B.Y, other.A.Y - other.B.Y);

        BigInteger div = Determinant(xDiff.X, xDiff.Y, yDiff.X, yDiff.Y);

        if (div == 0)
        {
            return null;
        }

        BigInteger d1 = Determinant(A.X, A.Y, B.X, B.Y);
        BigInteger d2 = Determinant(other.A.X, other.A.Y, other.B.X, other.B.Y);
        //var d = new Vector2Long(d1, Determinant(other.A, other.B));
        //decimal x = Determinant(d, xDiff) / div;
        //decimal y = Determinant(d, yDiff) / div;

        var x = new BigDecimal(Determinant(d1, d2, xDiff.X, xDiff.Y), 0) / new BigDecimal(div, 0);
        var y = new BigDecimal(Determinant(d1, d2, xDiff.X, xDiff.Y), 0) / new BigDecimal(div, 0);

        if (x >= new BigDecimal(region.Position.X, 0) && x <= new BigDecimal((region.Position + region.Size).X, 0) &&
            y >= new BigDecimal(region.Position.Y, 0) && y <= new BigDecimal((region.Position + region.Size).Y, 0))
        {
            return new Vector2Long(1, 1);
        }

        return null;
        //return new Vector2(x, y);
        */

        /*
        checked
        {
            long deltaACy = (A.Y - other.A.Y);
            long deltaDCx = (other.B.X - other.A.X);
            long deltaACx = (A.X - other.A.X);
            long deltaDCy = (other.B.Y - other.A.Y);
            long deltaBAx = (B.X - A.X);
            long deltaBAy = (B.Y - A.Y);

            BigInteger denominator = new BigInteger(deltaBAx) * new BigInteger(deltaDCy) - new BigInteger(deltaBAy) * new BigInteger(deltaDCx);
            BigInteger numerator = new BigInteger(deltaACy) * new BigInteger(deltaDCx) - new BigInteger(deltaACx) * new BigInteger(deltaDCy);

            //decimal denominator = deltaBAx * deltaDCy - deltaBAy * deltaDCx;
            //decimal numerator = deltaACy * deltaDCx - deltaACx * deltaDCy;

            if (denominator == 0)
            {
                if (numerator == 0)
                {
                    // collinear. Potentially infinite intersection points.
                    // Check and return one of them.
                    if (A.X >= other.A.X && A.X <= other.B.X)
                    {
                        return A;
                    }
                    else if (other.A.X >= A.X && other.A.X <= B.X)
                    {
                        return other.A;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                { // parallel
                    return null;
                }
            }

            //decimal r = numerator / denominator;
            var r = new BigDecimal(numerator, 0) / new BigDecimal(denominator, 0);
            if (r < 0 || r > 1)
            {
                return null;
            }

            //decimal s = (deltaACy * deltaBAx - deltaACx * deltaBAy) / denominator;
            var s = new BigDecimal((new BigInteger(deltaACy) * new BigInteger(deltaBAx) - new BigInteger(deltaACx) * new BigInteger(deltaBAy)), 0) / new BigDecimal(denominator, 0);
            if (s < 0 || s > 1)
            {
                return null;
            }

            var x = ((decimal)A.X + (r * new BigDecimal(new BigInteger(deltaBAx), 0)));
            var y = ((decimal)A.Y + r * (decimal)deltaBAy);

            if (x >= new BigDecimal(region.Position.X, 0) && x <= new BigDecimal((region.Position + region.Size).X, 0) &&
                y >= new BigDecimal(region.Position.Y, 0) && y <= new BigDecimal((region.Position + region.Size).Y, 0))
            {
                return new Vector2Long(1, 1);
            }

            return new Vector2Long(1, 1);
            //return new Vector2Long((long) (A.X + r * deltaBAx), (long) (A.Y + r * deltaBAy));
        }
        */
    }

    private BigInteger Determinant(BigInteger x1, BigInteger y1, BigInteger x2, BigInteger y2)
    {
        checked
        {
            return x1 * y2 - y1 * x2;

            //return (long)(new BigInteger(left.X) * new BigInteger(right.Y) - new BigInteger(left.Y) * new BigInteger(right.X));

            //return (long)((decimal)left.X * (decimal)right.Y - (decimal)left.Y * (decimal)right.X);
        }
    }

    /// <summary>
    /// Arbitrary precision decimal.
    /// All operations are exact, except for division. Division never determines more digits than the given precision.
    /// Source: https://gist.github.com/JcBernack/0b4eef59ca97ee931a2f45542b9ff06d
    /// Based on https://stackoverflow.com/a/4524254
    /// Author: Jan Christoph Bernack (contact: jc.bernack at gmail.com)
    /// License: public domain
    /// </summary>
    public struct BigDecimal
        : IComparable
        , IComparable<BigDecimal>
    {
        /// <summary>
        /// Specifies whether the significant digits should be truncated to the given precision after each operation.
        /// </summary>
        public static bool AlwaysTruncate = false;

        /// <summary>
        /// Sets the maximum precision of division operations.
        /// If AlwaysTruncate is set to true all operations are affected.
        /// </summary>
        public static int Precision = 50;

        public BigInteger Mantissa { get; set; }
        public int Exponent { get; set; }

        public BigDecimal(BigInteger mantissa, int exponent)
            : this()
        {
            Mantissa = mantissa;
            Exponent = exponent;
            Normalize();
            if (AlwaysTruncate)
            {
                Truncate();
            }
        }

        /// <summary>
        /// Removes trailing zeros on the mantissa
        /// </summary>
        public void Normalize()
        {
            if (Mantissa.IsZero)
            {
                Exponent = 0;
            }
            else
            {
                BigInteger remainder = 0;
                while (remainder == 0)
                {
                    var shortened = BigInteger.DivRem(Mantissa, 10, out remainder);
                    if (remainder == 0)
                    {
                        Mantissa = shortened;
                        Exponent++;
                    }
                }
            }
        }

        /// <summary>
        /// Truncate the number to the given precision by removing the least significant digits.
        /// </summary>
        /// <returns>The truncated number</returns>
        public BigDecimal Truncate(int precision)
        {
            // copy this instance (remember it's a struct)
            var shortened = this;
            // save some time because the number of digits is not needed to remove trailing zeros
            shortened.Normalize();
            // remove the least significant digits, as long as the number of digits is higher than the given Precision
            while (NumberOfDigits(shortened.Mantissa) > precision)
            {
                shortened.Mantissa /= 10;
                shortened.Exponent++;
            }
            // normalize again to make sure there are no trailing zeros left
            shortened.Normalize();
            return shortened;
        }

        public BigDecimal Truncate()
        {
            return Truncate(Precision);
        }

        public BigDecimal Floor()
        {
            return Truncate(BigDecimal.NumberOfDigits(Mantissa) + Exponent);
        }

        public static int NumberOfDigits(BigInteger value)
        {
            // do not count the sign
            //return (value * value.Sign).ToString().Length;
            // faster version
            return (int)Math.Ceiling(BigInteger.Log10(value * value.Sign));
        }

        #region Conversions

        public static implicit operator BigDecimal(int value)
        {
            return new BigDecimal(value, 0);
        }

        public static implicit operator BigDecimal(double value)
        {
            var mantissa = (BigInteger)value;
            var exponent = 0;
            double scaleFactor = 1;
            while (Math.Abs(value * scaleFactor - (double)mantissa) > 0)
            {
                exponent -= 1;
                scaleFactor *= 10;
                mantissa = (BigInteger)(value * scaleFactor);
            }
            return new BigDecimal(mantissa, exponent);
        }

        public static implicit operator BigDecimal(decimal value)
        {
            var mantissa = (BigInteger)value;
            var exponent = 0;
            decimal scaleFactor = 1;
            while ((decimal)mantissa != value * scaleFactor)
            {
                exponent -= 1;
                scaleFactor *= 10;
                mantissa = (BigInteger)(value * scaleFactor);
            }
            return new BigDecimal(mantissa, exponent);
        }

        public static explicit operator double(BigDecimal value)
        {
            return (double)value.Mantissa * Math.Pow(10, value.Exponent);
        }

        public static explicit operator float(BigDecimal value)
        {
            return Convert.ToSingle((double)value);
        }

        public static explicit operator decimal(BigDecimal value)
        {
            return (decimal)value.Mantissa * (decimal)Math.Pow(10, value.Exponent);
        }

        public static explicit operator int(BigDecimal value)
        {
            return (int)(value.Mantissa * BigInteger.Pow(10, value.Exponent));
        }

        public static explicit operator uint(BigDecimal value)
        {
            return (uint)(value.Mantissa * BigInteger.Pow(10, value.Exponent));
        }

        public static explicit operator long(BigDecimal value)
        {
            if (value.Exponent < 0)
            {
                var newMantissa = value.Mantissa + BigInteger.Zero;

                for (int i = value.Exponent; i <= 0; i++)
                {
                    newMantissa /= new BigInteger(10);
                }

                return (long)newMantissa;
            }
            

            return (long)(value.Mantissa * BigInteger.Pow(10, value.Exponent));
        }

        #endregion

        #region Operators

        public static BigDecimal operator +(BigDecimal value)
        {
            return value;
        }

        public static BigDecimal operator -(BigDecimal value)
        {
            value.Mantissa *= -1;
            return value;
        }

        public static BigDecimal operator ++(BigDecimal value)
        {
            return value + 1;
        }

        public static BigDecimal operator --(BigDecimal value)
        {
            return value - 1;
        }

        public static BigDecimal operator +(BigDecimal left, BigDecimal right)
        {
            return Add(left, right);
        }

        public static BigDecimal operator -(BigDecimal left, BigDecimal right)
        {
            return Add(left, -right);
        }

        private static BigDecimal Add(BigDecimal left, BigDecimal right)
        {
            return left.Exponent > right.Exponent
                ? new BigDecimal(AlignExponent(left, right) + right.Mantissa, right.Exponent)
                : new BigDecimal(AlignExponent(right, left) + left.Mantissa, left.Exponent);
        }

        public static BigDecimal operator *(BigDecimal left, BigDecimal right)
        {
            return new BigDecimal(left.Mantissa * right.Mantissa, left.Exponent + right.Exponent);
        }

        public static BigDecimal operator /(BigDecimal dividend, BigDecimal divisor)
        {
            var exponentChange = Precision - (NumberOfDigits(dividend.Mantissa) - NumberOfDigits(divisor.Mantissa));
            if (exponentChange < 0)
            {
                exponentChange = 0;
            }
            dividend.Mantissa *= BigInteger.Pow(10, exponentChange);
            return new BigDecimal(dividend.Mantissa / divisor.Mantissa, dividend.Exponent - divisor.Exponent - exponentChange);
        }

        public static BigDecimal operator %(BigDecimal left, BigDecimal right)
        {
            return left - right * (left / right).Floor();
        }

        public static bool operator ==(BigDecimal left, BigDecimal right)
        {
            return left.Exponent == right.Exponent && left.Mantissa == right.Mantissa;
        }

        public static bool operator !=(BigDecimal left, BigDecimal right)
        {
            return left.Exponent != right.Exponent || left.Mantissa != right.Mantissa;
        }

        public static bool operator <(BigDecimal left, BigDecimal right)
        {
            return left.Exponent > right.Exponent ? AlignExponent(left, right) < right.Mantissa : left.Mantissa < AlignExponent(right, left);
        }

        public static bool operator >(BigDecimal left, BigDecimal right)
        {
            return left.Exponent > right.Exponent ? AlignExponent(left, right) > right.Mantissa : left.Mantissa > AlignExponent(right, left);
        }

        public static bool operator <=(BigDecimal left, BigDecimal right)
        {
            return left.Exponent > right.Exponent ? AlignExponent(left, right) <= right.Mantissa : left.Mantissa <= AlignExponent(right, left);
        }

        public static bool operator >=(BigDecimal left, BigDecimal right)
        {
            return left.Exponent > right.Exponent ? AlignExponent(left, right) >= right.Mantissa : left.Mantissa >= AlignExponent(right, left);
        }

        /// <summary>
        /// Returns the mantissa of value, aligned to the exponent of reference.
        /// Assumes the exponent of value is larger than of reference.
        /// </summary>
        private static BigInteger AlignExponent(BigDecimal value, BigDecimal reference)
        {
            return value.Mantissa * BigInteger.Pow(10, value.Exponent - reference.Exponent);
        }

        #endregion

        #region Additional mathematical functions

        public static BigDecimal Exp(double exponent)
        {
            var tmp = (BigDecimal)1;
            while (Math.Abs(exponent) > 100)
            {
                var diff = exponent > 0 ? 100 : -100;
                tmp *= Math.Exp(diff);
                exponent -= diff;
            }
            return tmp * Math.Exp(exponent);
        }

        public static BigDecimal Pow(double basis, double exponent)
        {
            var tmp = (BigDecimal)1;
            while (Math.Abs(exponent) > 100)
            {
                var diff = exponent > 0 ? 100 : -100;
                tmp *= Math.Pow(basis, diff);
                exponent -= diff;
            }
            return tmp * Math.Pow(basis, exponent);
        }

        #endregion

        public override string ToString()
        {
            return string.Concat(Mantissa.ToString(), "E", Exponent);
        }

        public bool Equals(BigDecimal other)
        {
            return other.Mantissa.Equals(Mantissa) && other.Exponent == Exponent;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
            {
                return false;
            }
            return obj is BigDecimal && Equals((BigDecimal)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (Mantissa.GetHashCode() * 397) ^ Exponent;
            }
        }

        public int CompareTo(object obj)
        {
            if (ReferenceEquals(obj, null) || !(obj is BigDecimal))
            {
                throw new ArgumentException();
            }
            return CompareTo((BigDecimal)obj);
        }

        public int CompareTo(BigDecimal other)
        {
            return this < other ? -1 : (this > other ? 1 : 0);
        }
    }
}
