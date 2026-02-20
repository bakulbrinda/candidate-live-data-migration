using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iMocha.Common
{
   public class IMTimeZone
    {

        public static IReadOnlyCollection<TimeZoneInfo> GetTimeZone()
        {
            return TimeZoneInfo.GetSystemTimeZones();
        }

        public static DateTime ConvertUTCToTimeZone(string TimeZone, DateTime UTCDate)
        {
            try
            {
                UTCDate = DateTime.SpecifyKind(UTCDate, DateTimeKind.Utc);

                var timeZone = System.TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
                var ConvertedTime = TimeZoneInfo.ConvertTimeFromUtc(UTCDate, timeZone);

                return ConvertedTime;
            }
            catch (Exception ex)
            {
                var a = ex.ToString();
            }

            return new DateTime();
        }

        public static DateTime ConvertTimeZoneToUTC(string TimeZone, DateTime TimeZoneDate)
        {
            try
            {
                TimeZoneDate = DateTime.SpecifyKind(TimeZoneDate, DateTimeKind.Unspecified);

                var timeZone = System.TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
                var ConvertedTime = TimeZoneInfo.ConvertTimeToUtc(TimeZoneDate, timeZone);

                return ConvertedTime;
            }
            catch (Exception Ex)
            {

            }
            return new DateTime();
        }

        public static string ConvertToIMFormat(DateTime Date)
        {
            var timeZoneName = TimeZoneEnum.TimeZone[110];

            return Date.ToString("dd-MMM-yyyy hh:mm tt");
        }

        public static string ShowDateOnly(DateTime Date)
        {
            return Date.ToString("dd-MMM-yyyy");

        }

        public static string ConvertToIMFormatDate(DateTime Date)
        {
            string a = Date.ToString("dd-MMM-yyyy hh:mm tt");

            a = a.Substring(0, 11);

            return a;
        }
    }

    public class TimeZoneEnum
    {
        public static Dictionary<long, string> TimeZone;

        static TimeZoneEnum()
        {
            TimeZone = new Dictionary<long, string>();

            TimeZone.Add(0, "Dateline Standard Time");
            TimeZone.Add(110, "UTC-11");
            TimeZone.Add(200, "Hawaiian Standard Time");
            TimeZone.Add(300, "Alaskan Standard Time");
            TimeZone.Add(400, "Pacific Standard Time");
            TimeZone.Add(410, "Pacific Standard Time (Mexico)");
            TimeZone.Add(500, "Mountain Standard Time");
            TimeZone.Add(510, "Mountain Standard Time (Mexico)");
            TimeZone.Add(520, "US Mountain Standard Time");
            TimeZone.Add(600, "Canada Central Standard Time");
            TimeZone.Add(610, "Central America Standard Time");
            TimeZone.Add(620, "Central Standard Time");
            TimeZone.Add(630, "Central Standard Time (Mexico)");
            TimeZone.Add(700, "Eastern Standard Time");
            TimeZone.Add(710, "SA Pacific Standard Time");
            TimeZone.Add(720, "US Eastern Standard Time");
            TimeZone.Add(840, "Venezuela Standard Time");
            TimeZone.Add(800, "Atlantic Standard Time");
            TimeZone.Add(810, "Central Brazilian Standard Time");
            TimeZone.Add(820, "Pacific SA Standard Time");
            TimeZone.Add(830, "SA Western Standard Time");
            TimeZone.Add(850, "Paraguay Standard Time");
            TimeZone.Add(900, "Newfoundland Standard Time");
            TimeZone.Add(910, "E. South America Standard Time");
            TimeZone.Add(920, "Greenland Standard Time");
            TimeZone.Add(930, "Montevideo Standard Time");
            TimeZone.Add(940, "SA Eastern Standard Time");
            TimeZone.Add(950, "Argentina Standard Time");
            TimeZone.Add(1000, "Mid-Atlantic Standard Time");
            TimeZone.Add(1010, "UTC-2");
            TimeZone.Add(1100, "Azores Standard Time");
            TimeZone.Add(1110, "Cape Verde Standard Time");
            TimeZone.Add(1200, "GMT Standard Time");
            TimeZone.Add(1210, "Greenwich Standard Time");
            TimeZone.Add(1220, "Morocco Standard Time");
            TimeZone.Add(1230, "UTC");
            TimeZone.Add(1300, "Central Europe Standard Time");
            TimeZone.Add(1310, "Central European Standard Time");
            TimeZone.Add(1320, "Romance Standard Time");
            TimeZone.Add(1330, "W. Central Africa Standard Time");
            TimeZone.Add(1340, "W. Europe Standard Time");
            TimeZone.Add(1350, "Namibia Standard Time");
            TimeZone.Add(1400, "E. Europe Standard Time");
            TimeZone.Add(1410, "Egypt Standard Time");
            TimeZone.Add(1420, "FLE Standard Time");
            TimeZone.Add(1430, "GTB Standard Time");
            TimeZone.Add(1440, "Israel Standard Time");
            TimeZone.Add(1450, "Jordan Standard Time");
            TimeZone.Add(1460, "Middle East Standard Time");
            TimeZone.Add(1470, "South Africa Standard Time");
            TimeZone.Add(1480, "Syria Standard Time");
            TimeZone.Add(1490, "Turkey Standard Time");
            TimeZone.Add(1500, "Arab Standard Time");
            TimeZone.Add(1510, "Arabic Standard Time");
            TimeZone.Add(1520, "E. Africa Standard Time");
            TimeZone.Add(1530, "Kaliningrad Standard Time");
            TimeZone.Add(1550, "Iran Standard Time");
            TimeZone.Add(1540, "Russian Standard Time");
            TimeZone.Add(1600, "Arabian Standard Time");
            TimeZone.Add(1610, "Azerbaijan Standard Time");
            TimeZone.Add(1620, "Caucasus Standard Time");
            TimeZone.Add(1640, "Georgian Standard Time");
            TimeZone.Add(1650, "Mauritius Standard Time");
            TimeZone.Add(1630, "Afghanistan Standard Time");
            TimeZone.Add(1710, "West Asia Standard Time");
            TimeZone.Add(1750, "Pakistan Standard Time");
            TimeZone.Add(1720, "India Standard Time");
            TimeZone.Add(1730, "Sri Lanka Standard Time");
            TimeZone.Add(1740, "Nepal Standard Time");
            TimeZone.Add(1700, "Ekaterinburg Standard Time");
            TimeZone.Add(1800, "Central Asia Standard Time");
            TimeZone.Add(1830, "Bangladesh Standard Time");
            TimeZone.Add(1820, "Myanmar Standard Time");
            TimeZone.Add(1810, "N. Central Asia Standard Time");
            TimeZone.Add(1910, "SE Asia Standard Time");
            TimeZone.Add(1900, "North Asia Standard Time");
            TimeZone.Add(2000, "China Standard Time");
            TimeZone.Add(2020, "Singapore Standard Time");
            TimeZone.Add(2030, "Taipei Standard Time");
            TimeZone.Add(2040, "W. Australia Standard Time");
            TimeZone.Add(2050, "Ulaanbaatar Standard Time");
            TimeZone.Add(2010, "North Asia East Standard Time");
            TimeZone.Add(2100, "Korea Standard Time");
            TimeZone.Add(2110, "Tokyo Standard Time");
            TimeZone.Add(2130, "AUS Central Standard Time");
            TimeZone.Add(2140, "Cen. Australia Standard Time");
            TimeZone.Add(2120, "Yakutsk Standard Time");
            TimeZone.Add(2200, "AUS Eastern Standard Time");
            TimeZone.Add(2210, "E. Australia Standard Time");
            TimeZone.Add(2220, "Tasmania Standard Time");
            TimeZone.Add(2240, "West Pacific Standard Time");
            TimeZone.Add(2230, "Vladivostok Standard Time");
            TimeZone.Add(2300, "Central Pacific Standard Time");
            TimeZone.Add(2310, "Magadan Standard Time");
            TimeZone.Add(2400, "Fiji Standard Time");
            TimeZone.Add(2410, "New Zealand Standard Time");
            TimeZone.Add(2430, "UTC+12");
            TimeZone.Add(2500, "Tonga Standard Time");
            TimeZone.Add(2510, "Samoa Standard Time");


            TimeZone.Add(2600, "Saratov Standard Time");
            TimeZone.Add(2610, "Libya Standard Time");
            TimeZone.Add(2620, "Saint Pierre Standard Time");
            TimeZone.Add(2630, "Altai Standard Time");
            TimeZone.Add(2640, "Sakhalin Standard Time");
            TimeZone.Add(2650, "Russia Time Zone 3");
            TimeZone.Add(2660, "Kamchatka Standard Time");
            TimeZone.Add(2670, "W. Mongolia Standard Time");
            TimeZone.Add(2680, "Aleutian Standard Time");
            TimeZone.Add(2690, "Tocantins Standard Time");
            TimeZone.Add(2700, "Belarus Standard Time");
            TimeZone.Add(2710, "Russia Time Zone 10");
            TimeZone.Add(2720, "Volgograd Standard Time");
            TimeZone.Add(2730, "Tomsk Standard Time");
            TimeZone.Add(2740, "Aus Central W. Standard Time");
            TimeZone.Add(2750, "UTC-08");
            TimeZone.Add(2760, "Sudan Standard Time");
            TimeZone.Add(2770, "Magallanes Standard Time");
            TimeZone.Add(2780, "Easter Island Standard Time");
            TimeZone.Add(2790, "West Bank Standard Time");
            TimeZone.Add(2800, "Russia Time Zone 11");
            TimeZone.Add(2810, "Haiti Standard Time");
            TimeZone.Add(2820, "Sao Tome Standard Time");
            TimeZone.Add(2830, "Astrakhan Standard Time");
            TimeZone.Add(2840, "UTC+13");
            TimeZone.Add(2850, "Bahia Standard Time");
            TimeZone.Add(2860, "Cuba Standard Time");
            TimeZone.Add(2870, "Qyzylorda Standard Time");
            TimeZone.Add(2880, "Turks And Caicos Standard Time");
            TimeZone.Add(2890, "Chatham Islands Standard Time");
            TimeZone.Add(2900, "Marquesas Standard Time");
            TimeZone.Add(2910, "Bougainville Standard Time");
            TimeZone.Add(2920, "UTC-09");
            TimeZone.Add(2930, "Eastern Standard Time (Mexico)");
            TimeZone.Add(2940, "North Korea Standard Time");
            TimeZone.Add(2950, "Norfolk Standard Time");
            TimeZone.Add(2960, "Omsk Standard Time");
            TimeZone.Add(2970, "Lord Howe Standard Time");
            TimeZone.Add(2980, "Line Islands Standard Time");
            TimeZone.Add(2990, "Transbaikal Standard Time");
            TimeZone.Add(3000, "South Sudan Standard Time");

        }
    }
}

