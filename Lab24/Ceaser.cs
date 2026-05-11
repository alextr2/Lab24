using System.Text;

namespace Lab24
{
    public class CaesarCipher
    {
        private const string LowerAlphabet = "abcdefghijklmnopqrstuvwxyz";
        private const string UpperAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public string Encrypt(string text, int shift) // Шифрування за допомогою алгоритму Цезаря
        {
            StringBuilder result = new StringBuilder();

            foreach (char ch in text)
            {
                if (LowerAlphabet.Contains(ch.ToString()))  // Перевірка, чи є символ у нижньому регістрі
                {
                    int index = LowerAlphabet.IndexOf(ch); // Знаходження індексу символу в алфавіті
                    int newIndex = (index + shift) % LowerAlphabet.Length;  // Обчислення нового індексу з урахуванням зсуву

                    if (newIndex < 0)
                        newIndex += LowerAlphabet.Length;

                    result.Append(LowerAlphabet[newIndex]);
                }
                else if (UpperAlphabet.Contains(ch.ToString())) // Перевірка, чи є символ у верхньому регістрі
                {
                    int index = UpperAlphabet.IndexOf(ch); // Знаходження індексу символу в алфавіті
                    int newIndex = (index + shift) % UpperAlphabet.Length; // Обчислення нового індексу з урахуванням зсуву

                    if (newIndex < 0)
                        newIndex += UpperAlphabet.Length;

                    result.Append(UpperAlphabet[newIndex]); // Додавання зашифрованого символу до результату
                }
                else
                {
                    result.Append(ch); // Якщо символ не є літерою, додаємо його без змін
                }
            }

            return result.ToString();
        }
    }
}