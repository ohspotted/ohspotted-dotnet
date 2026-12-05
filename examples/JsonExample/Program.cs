using OhSpotted;

using var client = new OhSpottedClient(); // reads OHSPOTTED_API_KEY
var response = await client.AddTargetAsync(new AddTargetParams { Url = "https://www.linkedin.com/company/linkedin" });
Console.WriteLine(response.Json);
