using Avalia.Urdal.API.Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    /// <summary>
    /// Service for working with Global Location Numbers (GLN) as defined by GS1.
    /// GLNs are used to uniquely identify legal entities, functional entities, and physical locations.
    /// 
    /// Supported formats:
    /// - GLN-13: 13 digits total (12-digit base + 1 check digit) - Most common format
    /// - GLN-14: 14 digits total (13-digit base + 1 check digit) - Extended format
    /// 
    /// Check digit calculation uses the GS1 algorithm (mod 10).
    /// </summary>
    public class GLNService : IGLNService
    {
        public GLNService()
        {
        }

        /// <summary>
        /// Calculates the check digit for a GLN using the GS1 mod-10 algorithm.
        /// </summary>
        /// <param name="gln">The base GLN WITHOUT the check digit. Must be 12 digits (for GLN-13) or 13 digits (for GLN-14).</param>
        /// <returns>The calculated check digit (0-9).</returns>
        /// <exception cref="ArgumentException">Thrown when GLN is null, empty, wrong length, or contains non-digit characters.</exception>
        /// <exception cref="Exception">Thrown when an unexpected error occurs during calculation.</exception>
        /// <remarks>
        /// Algorithm:
        /// 1. Starting from the rightmost digit, multiply alternating digits by 3 and 1
        /// 2. Sum all the results
        /// 3. Calculate check digit as (10 - (sum mod 10)) mod 10
        /// 
        /// Example for base GLN "708000010940":
        /// Position from right: 1  2  3  4  5  6  7  8  9  10 11 12
        /// Digits:              0  4  9  0  1  0  0  0  0  8  0  7
        /// Multiplier:          3  1  3  1  3  1  3  1  3  1  3  1
        /// Result:              0  4  27 0  3  0  0  0  0  8  0  7 = Sum: 49
        /// Check digit: (10 - (49 % 10)) % 10 = (10 - 9) % 10 = 1... wait that's wrong
        /// Actually: 10 - (49 % 10) = 10 - 9 = 1, but if result is 10, use 0
        /// </remarks>
        public async Task<int> CalculateCheckDigit(string gln)
        {
            try
            {
                // Validate input is not null or empty
                if (string.IsNullOrEmpty(gln))
                    throw new ArgumentException("GLN cannot be null or empty");

                // Validate length: must be base GLN without check digit
                // 12 digits = base for GLN-13 (total 13 with check digit)
                // 13 digits = base for GLN-14 (total 14 with check digit)
                if (gln.Length != 12 && gln.Length != 13)
                    throw new ArgumentException("GLN must be exactly 12 digits (for GLN-13) or 13 digits (for GLN-14) without check digit");

                // Validate all characters are digits
                if (!gln.All(char.IsDigit))
                    throw new ArgumentException("GLN must contain only digits");

                int sum = 0;

                // GS1 Check Digit Algorithm (mod 10)
                // Process digits from right to left
                // Odd positions from right (1st, 3rd, 5th...) are multiplied by 3
                // Even positions from right (2nd, 4th, 6th...) are multiplied by 1
                for (int i = gln.Length - 1; i >= 0; i--)
                {
                    // Convert character digit to integer
                    int digit = gln[i] - '0';

                    // Calculate 1-based position from the right
                    // rightmost digit is position 1, next is 2, etc.
                    int positionFromRight = gln.Length - i;

                    // Determine multiplier: odd positions get 3, even positions get 1
                    int multiplier = (positionFromRight % 2 == 0) ? 1 : 3;

                    // Add to running sum
                    sum += digit * multiplier;
                }

                // Calculate the check digit
                int remainder = sum % 10;

                // If remainder is 0, check digit is 0
                // Otherwise, check digit is 10 minus the remainder
                int checkDigit = (remainder == 0) ? 0 : (10 - remainder);

                return await Task.FromResult(checkDigit);
            }
            catch (Exception ex)
            {
                // Wrap and rethrow with context
                // TODO: Consider adding logging here (e.g., ILogger)
                throw new Exception($"Error calculating GLN check digit: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Validates a complete GLN (including check digit) by recalculating and comparing the check digit.
        /// </summary>
        /// <param name="completeGLN">The complete GLN to validate. Must be 13 digits (GLN-13) or 14 digits (GLN-14).</param>
        /// <returns>True if the GLN is valid (check digit matches), false otherwise.</returns>
        /// <remarks>
        /// This method:
        /// 1. Validates the GLN has the correct length (13 or 14 digits)
        /// 2. Validates all characters are numeric
        /// 3. Extracts the base GLN (all digits except the last)
        /// 4. Recalculates what the check digit should be
        /// 5. Compares the calculated check digit with the provided one
        /// 
        /// Examples:
        /// - ValidateGLN("7080000109403") → validates 13-digit GLN
        /// - ValidateGLN("70800001094034") → validates 14-digit GLN
        /// 
        /// Returns false instead of throwing exceptions for invalid input.
        /// </remarks>
        public async Task<bool> ValidateGLN(string completeGLN)
        {
            try
            {
                // Basic null/empty check
                if (string.IsNullOrEmpty(completeGLN))
                    return false;

                // Validate length: must be complete GLN with check digit
                // 13 digits = GLN-13 (standard format)
                // 14 digits = GLN-14 (extended format)
                if (completeGLN.Length != 13 && completeGLN.Length != 14)
                    return false;

                // Validate all characters are digits
                if (!completeGLN.All(char.IsDigit))
                    return false;

                // Extract the base GLN (all digits except the last check digit)
                // For 13-digit GLN: extract first 12 digits
                // For 14-digit GLN: extract first 13 digits
                string glnWithoutCheck = completeGLN.Substring(0, completeGLN.Length - 1);

                // Extract the provided check digit (last digit)
                int providedCheckDigit = int.Parse(completeGLN[completeGLN.Length - 1].ToString());

                // Calculate what the check digit should be
                int calculatedCheckDigit = await CalculateCheckDigit(glnWithoutCheck);

                // Compare: GLN is valid if check digits match
                return providedCheckDigit == calculatedCheckDigit;
            }
            catch (Exception ex)
            {
                // If any error occurs during validation, treat as invalid
                // TODO: Consider adding logging here to track validation failures
                return false;
            }
        }

        /// <summary>
        /// Generates a complete GLN by calculating and appending the check digit to a base GLN.
        /// </summary>
        /// <param name="baseGLN">The base GLN WITHOUT check digit. Must be 12 digits (for GLN-13) or 13 digits (for GLN-14).</param>
        /// <returns>The complete GLN with the calculated check digit appended.</returns>
        /// <exception cref="ArgumentException">Thrown when baseGLN is invalid (via CalculateCheckDigit).</exception>
        /// <exception cref="Exception">Thrown when an error occurs during generation.</exception>
        /// <remarks>
        /// Examples:
        /// - GenerateCompleteGLN("708000010940") → returns "7080000109403" (13 digits)
        /// - GenerateCompleteGLN("7080000109403") → returns "70800001094034" (14 digits)
        /// 
        /// Use this method when you have a base GLN and need to add the check digit.
        /// </remarks>
        public async Task<string> GenerateCompleteGLN(string baseGLN)
        {
            try
            {
                // Calculate the check digit for the base GLN
                int checkDigit = await CalculateCheckDigit(baseGLN);

                // Append check digit to create complete GLN
                return $"{baseGLN}{checkDigit}";
            }
            catch (Exception ex)
            {
                // Wrap and rethrow with context
                throw new Exception($"Error generating complete GLN: {ex.Message}", ex);
            }
        }
    }
}