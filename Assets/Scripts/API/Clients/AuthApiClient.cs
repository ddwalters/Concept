using System.Threading.Tasks;

public class AuthApiClient
{
    private readonly ApiConnection _connection;

    public AuthApiClient(ApiConnection connection)
    {
        _connection = connection;
    }

    public Task<AuthResponseDTO> AuthenticateWithGoogle(string googleIdToken) =>
        _connection.PostAsync<AuthResponseDTO>("/auth/google", new GoogleAuthRequestDTO { IdToken = googleIdToken });
}