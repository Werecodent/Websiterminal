using System.Text;

namespace Werecodent.Websiterminal.Site.Layout;

/// <summary>Handles casual scrambling to help prevent bot scraping.</summary>
/// <remarks>WARNING: Not secure, use only with publicly available information.</remarks>
public static class Scrambler
{
    /// <summary>Makes text hard to read.</summary>
    /// <param name="text">Original text to scramble.</param>
    /// <returns>The scrambled text.</returns>
    /// <remarks>WARNING: Not secure, use only with publicly available information.</remarks>
    internal static string Scramble(string text)
    {
        return Convert.ToBase64String([.. Shift(Encoding.UTF8.GetBytes(text), false)]);
    }

    /// <summary>Reverses scrambled text.</summary>
    /// <param name="text">Scrambled text to descramble.</param>
    /// <returns>The original text.</returns>
    /// <remarks>WARNING: Not secure, use only with publicly available information.</remarks>
    public static string Descramble(string text)
    {
        return Encoding.UTF8.GetString([.. Shift(Convert.FromBase64String(text), true)]);
    }

    /// <summary>Shifts the <paramref name="data"/> for additional scrambling.</summary>
    /// <param name="data">Data to shift.</param>
    /// <param name="reverse">If the algorithm is being reversed.</param>
    /// <returns>The shifted data.</returns>
    private static IEnumerable<byte> Shift(byte[] data, bool reverse)
    {
        for (int i = 0; i < data.Length; i++)
        {
            yield return (byte)(data[i] + (i + 5) % 9 * (i % 2 - 1) * (reverse ? -1 : 1));
        }
    }
}
