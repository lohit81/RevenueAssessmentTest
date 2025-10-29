using Newtonsoft.Json;


namespace RevenueTests.API.ApiExecution
{
    public class Property
    {
        [JsonProperty("personal_name")]
        public string PersonalName { get; set; }

        [JsonProperty("alternate_names")]
        public List<string> AlternateNames { get; set; }

    }
}
