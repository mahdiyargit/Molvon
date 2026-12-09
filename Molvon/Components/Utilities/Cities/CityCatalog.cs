using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System;
namespace Molvon.Components.Utilities.Cities
{
    internal sealed class CityRecord
    {
        internal readonly string Name, CountryCode, Country;
        internal readonly double Latitude, Longitude, StandardUtcOffsetHours;
        internal readonly string[] Aliases;
        internal string Label => Name + ", " + Country;
        internal CityRecord(string[] fields)
        {
            Name = fields[1];
            CountryCode = fields[2];
            Country = fields[3];
            Latitude = double.Parse(fields[4], CultureInfo.InvariantCulture);
            Longitude = double.Parse(fields[5], CultureInfo.InvariantCulture);
            StandardUtcOffsetHours = double.Parse(fields[7], CultureInfo.InvariantCulture);
            Aliases = fields[8].Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (!(Latitude >= -90 && Latitude <= 90) || !(Longitude >= -180 && Longitude <= 180)
                || !(StandardUtcOffsetHours >= -12 && StandardUtcOffsetHours <= 14))
                throw new InvalidDataException("Invalid coordinates or UTC offset in the city catalog: " + Label);
        }
    }
    internal static class CityCatalog
    {
        internal static readonly IReadOnlyList<CityRecord> All = Load();
        internal static readonly IReadOnlyList<CityRecord> Presets = All.OrderBy(entry => entry.Name, StringComparer.InvariantCulture).ThenBy(entry => entry.Country, StringComparer.InvariantCulture).ToArray();
        private static readonly Dictionary<string, List<CityRecord>> Index = BuildIndex();
        private static IReadOnlyList<CityRecord> Load()
        {
            var result = new List<CityRecord>();
            using (var stream = typeof(CityCatalog).Assembly.GetManifestResourceStream("Molvon.Components.Utilities.Cities.Cities.tsv"))
            {
                if (stream == null) throw new InvalidDataException("The embedded city catalog is missing.");
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    reader.ReadLine(); // Column header; provenance is in GeoNames.txt.
                    while (reader.ReadLine() is string line)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var fields = line.Split('\t');
                        if (fields.Length != 10) throw new InvalidDataException("Invalid city catalog row.");
                        result.Add(new CityRecord(fields));
                    }
                }
            }
            return result.AsReadOnly();
        }
        private static Dictionary<string, List<CityRecord>> BuildIndex()
        {
            var index = new Dictionary<string, List<CityRecord>>(StringComparer.Ordinal);
            foreach (var city in All)
            {
                var countries = new List<string> { city.Country, city.CountryCode };
                if (city.CountryCode == "GB") countries.AddRange(new[] { "UK", "Great Britain" });
                if (city.CountryCode == "US") countries.AddRange(new[] { "USA", "United States of America" });
                if (city.CountryCode == "AE") countries.Add("UAE");
                foreach (string name in new[] { city.Name }.Concat(city.Aliases))
                {
                    Add(index, name, city);
                    foreach (string country in countries) Add(index, name + ", " + country, city);
                }
            }
            return index;
        }
        private static void Add(Dictionary<string, List<CityRecord>> index, string name, CityRecord city)
        {
            string key = Normalize(name);
            if (key.Length == 0) return;
            if (!index.TryGetValue(key, out var matches)) index.Add(key, matches = new List<CityRecord>());
            if (!matches.Contains(city)) matches.Add(city);
        }
        internal static bool TryFind(string name, out CityRecord city, out string error)
        {
            city = null;
            string key = Normalize(name);
            if (key.Length == 0)
            {
                error = "Enter a city name or select a preset on the City input.";
                return false;
            }
            if (!Index.TryGetValue(key, out var matches))
            {
                error = "City '" + name + "' is not in the built-in catalog. Select a City input preset or use a supported city, country name.";
                return false;
            }
            if (matches.Count != 1)
            {
                error = "The city name is ambiguous. Specify one of: " + string.Join("; ", matches.Select(match => match.Label)) + ".";
                return false;
            }
            city = matches[0];
            error = null;
            return true;
        }
        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var result = new StringBuilder();
            foreach (char character in text.Normalize(NormalizationForm.FormD))
                if (char.IsLetterOrDigit(character)) result.Append(char.ToUpperInvariant(character));
            return result.ToString();
        }
    }
}
