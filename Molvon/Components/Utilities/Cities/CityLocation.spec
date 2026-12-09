Id: 20ddb236-69c9-48f9-bd92-e1632d43cf5c

Simple: Look up a city's latitude, longitude and standard UTC offset.

**Input**

- **City (Ci)** — Text city name. Select a built-in preset on this input or connect text. Defaults to London, United Kingdom. There are 129 city presets, sorted alphabetically.

**Outputs**

- **Latitude (La)** — WGS84 angle; north positive, south negative.
- **Longitude (Lo)** — WGS84 angle; east positive, west negative.
- **UTC Offset (Ut)** — Standard UTC offset as a time duration, without seasonal daylight-saving adjustments. Fractional hours are retained: Tehran is 3.5, Kathmandu is 5.75, and Adelaide is 9.5 in this catalog.

Advanced: **Names and presets**

Names are case-insensitive and ignore accents, spaces and punctuation. Common aliases such as NYC, New York, Bangalore and Munich are supported. Use a preset for an unambiguous city, country value. Country names and two-letter country codes are accepted; UK, USA and UAE are also supported.

London exists in both Canada and the United Kingdom. Enter London, UK or London, Canada; London alone reports an ambiguity error. Unknown cities report an error instead of selecting a nearby match. Only the bundled cities are supported; no online geocoding is performed.

**Time zone convention**

UTC Offset is a time duration, not a zone name and not the current clock offset during seasonal daylight-saving time. It comes from the standard rawOffset field of the bundled GeoNames time-zone table. It is independent of the computer's local timezone, date and operating-system timezone database. The dataset was retrieved on 2026-12-07 and does not update automatically.

Permanent changes to standard time are included. For example, Edmonton is -6 in this snapshot after Alberta adopted permanent Alberta Time in 2026; older tables may show -7.

**Data source**

City reference coordinates and time zones are derived from GeoNames, https://www.geonames.org/, under CC BY 4.0, https://creativecommons.org/licenses/by/4.0/. The catalog is a selected and reformatted subset of cities15000, countryInfo and timeZones. See Data/GeoNames.txt for provenance. Coordinates are representative city locations, not address-level positions.

Keywords: city, location, latitude, longitude, timezone, UTC, geography

Examples:

Internal:

External: https://www.geonames.org/

Author: Molvon

Notes:

State: Finished
