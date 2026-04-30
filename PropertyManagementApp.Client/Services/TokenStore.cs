using Microsoft.JSInterop;

public class TokenStore
{
    private readonly IJSRuntime _js;

    public TokenStore(IJSRuntime js)
    {
        _js = js;
    }

    public ValueTask SaveToken(string token)
    {
        return _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
    }

    public ValueTask<string?> GetToken()
    {
        return _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
    }

    public ValueTask ClearToken()
    {
        return _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
    }
}