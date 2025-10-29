using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Reqnroll;
using RestSharp;
using RevenueTests.API.ApiExecution;


namespace RevenueTests.StepDefinitions
{
    [Binding]
    public class OpenLibraryStepDefinitions
    {
        private readonly ApiRestClient _apiRestClient = new ApiRestClient();
        private Property _property; 
        private RestResponse _response;
        private JObject _responseBody;


        [Given("I have the base URL")]
        public void GivenIHaveTheBaseURL()
        {
            // This step can be used to set up the base URL if needed
        }

        [StepDefinition("I use (.*) method for the (.*)")]
        public void WhenIUseGETMethodForTheHttpsOpenlibrary_OrgAuthorsOLA_Json(string methodType, string URL)
        {
            var authorId = ExtractAuthorIdFromUrl(URL);
            _response = _apiRestClient.ExecuteRequest(authorId);
            if (_response.IsSuccessful && !string.IsNullOrEmpty(_response.Content))
            {
                var property = JsonConvert.DeserializeObject<Property>(_response.Content);
                if (property is not null)
                {
                    _property = property;
                }
                else
                {
                    throw new InvalidOperationException("Deserialized Property is null.");
                }
            }
        }

        [StepDefinition("I should get (.*) response code")]
        public void ThenIShouldGetResponseCode(int responseCode)
        {
            ((int)_response.StatusCode).Should().Be(responseCode);

        }

        [StepDefinition("I verify (.*) value is (.*)")]
        public void ThenIVerifyValueIs(string keyText, string valueText)
        {
            switch (keyText)
            {
                case "personal_name":
                    _property.PersonalName.Should().Be(valueText);
                    break;
                case "alternate_names":
                    _property.AlternateNames.Should().Contain(name => name.Contains("Yugashrashta", StringComparison.OrdinalIgnoreCase));
                    break;
                default:
                    throw new ArgumentException($"Unsupported field: {keyText}");

            }

        }

        [StepDefinition("the response should not have (.*)")]
        public void ThenTheResponseShouldNotHave(string strNode)
        {
            _responseBody.ContainsKey(strNode).Should().BeFalse();
        }


        private string ExtractAuthorIdFromUrl(string url)
        {
            var segments = new Uri(url).Segments;
            return segments.Last().Replace(".json", "");
        }

    }
}
