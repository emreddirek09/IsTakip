
using System.Text;
namespace IsTakip.Services;

public static class TextSecurityService
{
    // Maksimum metin uzunluğu
    public static int MaxLength = 250;

    // Yalnızca harf, rakam ve normal boşluk
    private static bool IsAllowed(char c)
    {
        return char.IsLetterOrDigit(c) || c == ' ';
    }

    // Metni temizle
    public static string Clean(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        StringBuilder result = new StringBuilder();

        foreach (char c in input)
        {
            if (result.Length >= MaxLength)
                break;

            if (IsAllowed(c))
                result.Append(c);
        }

        return result.ToString();
    }

    // Metnin geçerli olup olmadığını kontrol et
    public static bool IsValid(string input)
    {
        if (input == null || input.Length > MaxLength)
            return false;

        foreach (char c in input)
        {
            if (!IsAllowed(c))
                return false;
        }

        return true;
    }

    // TextBox'a güvenlik kontrolü ekle
    public static void Protect(TextBox textBox)
    {
       
        textBox.MaxLength = MaxLength;

        textBox.KeyPress += (sender, e) =>
        {
            // Backspace gibi düzenleme tuşları
            if (e.KeyChar == '\b')
                return;

            if (!IsAllowed(e.KeyChar))
                e.Handled = true;
        };

        // Yapıştırma ve programatik değişiklikleri de kontrol et
        textBox.TextChanged += (sender, e) =>
        {
            string original = textBox.Text;
            string cleaned = Clean(original);

            if (original == cleaned)
                return;

            int cursorPosition = textBox.SelectionStart;

            string beforeCursor = original.Substring(
                0,
                Math.Min(cursorPosition, original.Length)
            );

            int newCursorPosition = Clean(beforeCursor).Length;

            textBox.Text = cleaned;

            textBox.SelectionStart = Math.Min(
                newCursorPosition,
                textBox.Text.Length
            );
        };

        // Başlangıçtaki metni de temizle
        textBox.Text = Clean(textBox.Text);
    }

    public static void Protect(RichTextBox richTextBox)
    {
        richTextBox.MaxLength = MaxLength;
        richTextBox.KeyPress += (sender, e) =>
        {
            // Backspace gibi düzenleme tuşları
            if (e.KeyChar == '\b')
                return;
            if (!IsAllowed(e.KeyChar))
                e.Handled = true;
        };
        // Yapıştırma ve programatik değişiklikleri de kontrol et
        richTextBox.TextChanged += (sender, e) =>
        {
            string original = richTextBox.Text;
            string cleaned = Clean(original);
            if (original == cleaned)
                return;
            int cursorPosition = richTextBox.SelectionStart;
            string beforeCursor = original.Substring(
                0,
                Math.Min(cursorPosition, original.Length)
            );
            int newCursorPosition = Clean(beforeCursor).Length;
            richTextBox.Text = cleaned;
            richTextBox.SelectionStart = Math.Min(
                newCursorPosition,
                richTextBox.Text.Length
            );
        };
        // Başlangıçtaki metni de temizle
        richTextBox.Text = Clean(richTextBox.Text);
    }
}
