using Avalia.Urdal.API.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class GLNService : IGLNService
    {
        public GLNService()
        {
        }

        public async Task<int> CalculateCheckDigit(string gln)
        {
            try
            {
                if (string.IsNullOrEmpty(gln))
                    throw new ArgumentException("GLN cannot be null or empty");

                if (gln.Length != 12)
                    throw new ArgumentException("GLN must be exactly 12 digits (without check digit)");

                if (!gln.All(char.IsDigit))
                    throw new ArgumentException("GLN must contain only digits");

                int sum = 0;

                // Multiply digits by 3 or 1 alternating from right to left
                // Odd positions (1st, 3rd, 5th, etc.) multiply by 3
                // Even positions (2nd, 4th, 6th, etc.) multiply by 1
                for (int i = gln.Length - 1; i >= 0; i--)
                {
                    int digit = gln[i] - '0';
                    int positionFromRight = gln.Length - i; // 1-based
                    int multiplier = (positionFromRight % 2 == 0) ? 1 : 3;
                    sum += digit * multiplier;
                }

                // Calculate check digit
                int remainder = sum % 10;
                int checkDigit = (remainder == 0) ? 0 : (10 - remainder);

                return await Task.FromResult(checkDigit);
            }
            catch (Exception ex)
            {
                // Log exception if logging is available
                throw new Exception($"Error calculating GLN check digit: {ex.Message}", ex);
            }
        }

        public async Task<bool> ValidateGLN(string completeGLN)
        {
            try
            {
                if (string.IsNullOrEmpty(completeGLN) || completeGLN.Length != 13)
                    return false;

                if (!completeGLN.All(char.IsDigit))
                    return false;

                string glnWithoutCheck = completeGLN.Substring(0, 12);
                int providedCheckDigit = int.Parse(completeGLN[12].ToString());
                int calculatedCheckDigit = await CalculateCheckDigit(glnWithoutCheck);

                return providedCheckDigit == calculatedCheckDigit;
            }
            catch (Exception ex)
            {
                // Log exception if logging is available
                // Return false for validation failure
                return false;
            }
        }

        public async Task<string> GenerateCompleteGLN(string baseGLN)
        {
            try
            {
                int checkDigit = await CalculateCheckDigit(baseGLN);
                return $"{baseGLN}{checkDigit}";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating complete GLN: {ex.Message}", ex);
            }
        }
    }
}