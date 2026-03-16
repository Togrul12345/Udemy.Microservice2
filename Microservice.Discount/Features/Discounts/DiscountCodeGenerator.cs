using System.Security.Cryptography;

namespace Microservice.Discount.Features.Discounts
{
    public class DiscountCodeGenerator
    {
        private const string Allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private readonly Random _random = new();
        public static string Generate(int length = 10)
        {
            if (length <= 0) throw new ArgumentException("Length must be greater than 0.", nameof(length));
            char[] buffer = new char[length];
            for (int i = 0; i < length; i++)
            {
                int idx = RandomNumberGenerator.GetInt32(Allowed.Length);
                buffer[i] = Allowed[idx];
            }
            return new string(buffer);
        }
    }
}
