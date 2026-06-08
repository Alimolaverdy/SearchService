using System.Text;

namespace NobParts.SearchService.WorkerService.Helpers
{
    public class StringNormalizer
    {
        public static string NormalizePersianText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Define Arabic and Persian characters to normalize
            string[] arabicPersianNumbers = { "٠", "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩", "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };
            string[] englishNumbers = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

            char[] arabicPersianChars = { 'ي', 'ك', 'ة' };
            char[] persianChars = { 'ی', 'ک', 'ه' };

            StringBuilder normalizedText = new StringBuilder(input);

            // Replace Arabic and Persian numbers with English numbers
            for (int i = 0; i < arabicPersianNumbers.Length; i++)
            {
                normalizedText.Replace(arabicPersianNumbers[i], englishNumbers[i]);
            }

            // Normalize Arabic characters to Persian characters
            for (int i = 0; i < arabicPersianChars.Length; i++)
            {
                normalizedText.Replace(arabicPersianChars[i].ToString(), persianChars[i].ToString());
            }

            return normalizedText.ToString();
        }
    }
}
