using OhSpotted;

using var client = new OhSpottedClient(); // reads OHSPOTTED_API_KEY
try
{
    var response = await client.RequestAsync("GET", "/account");
    Console.WriteLine(response.Text);
}
catch (OhSpottedApiException exception)
{
    Console.Error.WriteLine($"HTTP {exception.StatusCode}: {exception.Message}");
}
