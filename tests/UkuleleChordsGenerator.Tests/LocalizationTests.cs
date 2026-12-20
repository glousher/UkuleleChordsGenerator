using System.Collections;
using System.Globalization;
using System.Resources;

namespace UkuleleChordsGenerator.Tests;

public class LocalizationTests
{
    [Theory]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("de")]
    [InlineData("it")]
    [InlineData("pt")]
    public void EveryTranslationContainsAllResources(string language)
    {
        var resources = new ResourceManager("UkuleleChordsGenerator.Resources.Strings", typeof(Strings).Assembly);
        ResourceSet neutral = resources.GetResourceSet(CultureInfo.InvariantCulture, true, false)!;
        ResourceSet? translation = resources.GetResourceSet(CultureInfo.GetCultureInfo(language), true, false);
        Assert.NotNull(translation);
        string[] expectedKeys = neutral.Cast<DictionaryEntry>().Select(item => (string)item.Key).Order().ToArray();
        string[] actualKeys = translation.Cast<DictionaryEntry>().Select(item => (string)item.Key).Order().ToArray();
        Assert.Equal(expectedKeys, actualKeys);
        Assert.Contains("{0}", translation.GetString(nameof(Strings.ExportError)));
    }
}
