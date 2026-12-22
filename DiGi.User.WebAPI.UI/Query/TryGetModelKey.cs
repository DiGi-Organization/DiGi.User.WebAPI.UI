using System.Diagnostics.CodeAnalysis;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Checks an API key a visitor typed before it is sealed, without the blanks around it.
        /// <para>A key with a control character, shorter than <see cref="Constants.UserModel.KeyCharacterCount_Minimum"/> characters or longer than <see cref="Constants.UserModel.KeyByteCount_Maximum"/> UTF-8 bytes is refused.</para>
        /// </summary>
        /// <param name="value">The key as typed.</param>
        /// <param name="key">The key without the blanks around it, or null when it is refused.</param>
        /// <returns>True when the key can be sealed; otherwise, false.</returns>
        public static bool TryGetModelKey(this string? value, [NotNullWhen(true)] out string? key)
        {
            key = null;

            string? key_Temp = value?.Trim();

            if (string.IsNullOrEmpty(key_Temp))
            {
                return false;
            }

            foreach (char character in key_Temp)
            {
                if (char.IsControl(character))
                {
                    return false;
                }
            }

            if (key_Temp.Length < Constants.UserModel.KeyCharacterCount_Minimum)
            {
                return false;
            }

            if (System.Text.Encoding.UTF8.GetByteCount(key_Temp) > Constants.UserModel.KeyByteCount_Maximum)
            {
                return false;
            }

            key = key_Temp;
            return true;
        }
    }
}
