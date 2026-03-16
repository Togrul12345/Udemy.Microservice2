using Duende.IdentityModel.Client;
using Microservice.Shared;
using System.Text.Json.Serialization;
using UdemyMicroservice.Web.Options;

namespace UdemyMicroservice.Web.Pages.Auth.SignUp
{public record KeyCloackErrorResponse(string errorMessage);
    public record UserCreateRequest(
     [property: JsonPropertyName("username")] string UserName,
     [property: JsonPropertyName("enabled")] bool Enabled,
     [property: JsonPropertyName("firstName")] string FirstName,
     [property: JsonPropertyName("lastName")] string LastName,
     [property: JsonPropertyName("email")] string Email,
     [property: JsonPropertyName("credentials")] List<Credential> Credentials
 );
    public record Credential(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("temporary")] bool Temporary
);
    public class SignUpService(IdentityOption identityOption, HttpClient httpClient, ILogger<SignUpService> logger)
    {
        public async Task<string> GetClientCredentialTokenAsAdmin()
        {
            var discoveryRequest = new Duende.IdentityModel.Client.DiscoveryDocumentRequest
            {
                Address = identityOption.Address,
                Policy =
                {
                    RequireHttps = false
                }
            };
            httpClient.BaseAddress = new Uri(identityOption.Address);
            var discoveryResponse = await httpClient.GetDiscoveryDocumentAsync();
            if (discoveryResponse.IsError)
            {
                throw new Exception("Failed to retrieve discovery document: " + discoveryResponse.Error);
            }
            var tokenResponse = await httpClient.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            {
                Address = discoveryResponse.TokenEndpoint,
                ClientId = identityOption.Admin.ClientId,
                ClientSecret = identityOption.Admin.ClientSecret
            });
            if (tokenResponse.IsError)
            {
                throw new Exception("Failed to retrieve access token: " + tokenResponse.Error);
            }
            return tokenResponse.AccessToken!;
        }
        private static UserCreateRequest CreateUserCreateRequest(SignUpViewModel model)
        {
            return new UserCreateRequest(
                model.UserName,
                true,
                model.FirstName,

                model.LastName,

                model.Email,

                new List<Credential>
                {
                    new Credential("password", model.Password, false)
                }
            );
        }
        public async Task<ServiceResult> CreateAccount(SignUpViewModel model)
        {
            var token = await GetClientCredentialTokenAsAdmin();
            httpClient.SetBearerToken(token);

            var address = $"{identityOption.BaseAddress}/admin/realms/UdemyTenant/users";
            var userCreateRequest = CreateUserCreateRequest(model);
            var response = await httpClient.PostAsJsonAsync(address, userCreateRequest);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode != System.Net.HttpStatusCode.InternalServerError)
                {
                    var keycloackErrorResponse = await response.Content.ReadFromJsonAsync<KeyCloackErrorResponse>();
                    return ServiceResult.Error(keycloackErrorResponse.errorMessage);
                }
               var error = await response.Content.ReadAsStringAsync();
                logger.LogError(error);
                return ServiceResult.Error("An unexpected error occurred while creating the user account.");

            }
            return ServiceResult.Success();
        }
    }
}
