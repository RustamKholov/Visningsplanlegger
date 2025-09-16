using System.Security.Cryptography;
using System.Text;

namespace ViewingPlanner.Domain.Services;

public static class SlugGenerator
{
    private static readonly string[] Words = new[]
    {
        "apple", "beach", "cloud", "dance", "eagle", "flame", "green", "happy",
        "island", "jazzy", "lucky", "magic", "night", "ocean", "peace", "quick",
        "river", "sunny", "tulip", "ultra", "villa", "water", "amber", "brave",
        "coral", "dream", "earth", "frost", "globe", "honey", "ivory", "jolly"
    };

    public static string GenerateSlug()
    {
        var random = new Random();
        var word1 = Words[random.Next(Words.Length)];
        var word2 = Words[random.Next(Words.Length)];
        var number = random.Next(100, 999);

        return $"{word1}-{word2}-{number}";
    }

    public static string GenerateSecureSlug()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[6];
        rng.GetBytes(bytes);

        var word1 = Words[bytes[0] % Words.Length];
        var word2 = Words[bytes[1] % Words.Length];
        var number = (bytes[2] << 8 | bytes[3]) % 900 + 100;

        return $"{word1}-{word2}-{number}";
    }
}
