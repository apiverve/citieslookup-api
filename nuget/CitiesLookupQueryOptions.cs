using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CitiesLookup
{
    /// <summary>
    /// Query options for the Cities Lookup API
    /// </summary>
    public class CitiesLookupQueryOptions
    {
        /// <summary>
        /// The city name to look up (e.g., New York). Accents are optional (Zurich finds Zürich), common former and informal names work (Bombay, Saigon, NYC), and a trailing ", ST" or ", Country" narrows the match (Dallas, TX or London, Canada)
        /// </summary>
        [JsonProperty("city")]
        public string City { get; set; }

        /// <summary>
        /// Two-letter ISO country code to restrict matches to one country (e.g., US)
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Limit number of cities that match your search criteria
        /// </summary>
        [JsonProperty("limit")]
        public int? Limit { get; set; }
    }
}
