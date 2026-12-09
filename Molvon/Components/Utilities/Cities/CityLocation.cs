using System;
using Grasshopper2.Components;
using Grasshopper2.Types.Numeric;
using Grasshopper2.UI;
using GrasshopperIO;
namespace Molvon.Components.Utilities.Cities
{
    [IoId("20ddb236-69c9-48f9-bd92-e1632d43cf5c")]
    public sealed class CityLocation : Component
    {
        public CityLocation() : base(new Nomen("City Location", "Find the latitude, longitude and standard UTC offset of a city.", "Molvon", "Utilities")) {}
        public CityLocation(IReader reader) : base(reader) {}
        protected override void AddInputs(InputAdder inputs)
        {
            var city = inputs.AddText("City", "Ci", "City to locate. Include the country for ambiguous names.").Set("London, United Kingdom");
            foreach (var entry in CityCatalog.Presets)
            {
                string info = FormattableString.Invariant($"{entry.Label}: latitude {entry.Latitude}, longitude {entry.Longitude}; standard UTC offset {entry.StandardUtcOffsetHours:+0.##;-0.##;0} hours. GeoNames.");
                city.Presets.Add(entry.Name + " (" + entry.CountryCode + ")", info, entry.Label);
            }
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddAngle("Latitude", "La", "Latitude of position. North is positive.");
            outputs.AddAngle("Longitude", "Lo", "Longitude of position. East is positive.");
            outputs.AddTimeSpan("UTC Offset", "Ut", "Standard time offset from UTC, excluding daylight saving time.");
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out string name);
            if (!CityCatalog.TryFind(name, out var city, out string error))
            {
                access.AddError("City lookup failed.", error);
                return;
            }
            access.SetItem(0, Angle.FromDegrees(city.Latitude));
            access.SetItem(1, Angle.FromDegrees(city.Longitude));
            access.SetItem(2, TimeSpan.FromHours(city.StandardUtcOffsetHours));
        }
    }
}
