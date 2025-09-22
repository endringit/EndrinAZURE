using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using BesoksApi.Repository;

namespace BesoksApi.Functions
{
    public class VisitorFunctions
    {
        private readonly VisitorRepository _repo = new();

        [Function("PostVisitor")]
        public async Task<HttpResponseData> PostVisitor([HttpTrigger(AuthorizationLevel.Function, "post", Route = "visitors")] HttpRequestData req)
        {
            var json = await new StreamReader(req.Body).ReadToEndAsync();
            var dto = JsonSerializer.Deserialize<RegisterDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (dto is null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.HostEmail))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("name, email och hostEmail krävs");
                return bad;
            }

            var id = await _repo.RegisterVisitAsync(dto.Name, dto.Email, dto.Company ?? "", dto.HostEmail, dto.Purpose ?? "");
            var ok = req.CreateResponse(HttpStatusCode.Created);
            await ok.WriteAsJsonAsync(new { visitId = id });
            return ok;
        }

        [Function("Checkout")]
        public async Task<HttpResponseData> Checkout([HttpTrigger(AuthorizationLevel.Function, "post", Route = "visits/{id:int}/checkout")] HttpRequestData req, int id)
        {
            var success = await _repo.CheckoutAsync(id);
            var resp = req.CreateResponse(success ? HttpStatusCode.OK : HttpStatusCode.NotFound);
            if (!success) await resp.WriteStringAsync("Hittade ej aktivt besök");
            return resp;
        }

        [Function("GetActive")]
        public async Task<HttpResponseData> GetActive([HttpTrigger(AuthorizationLevel.Function, "get", Route = "visits")] HttpRequestData req)
        {
            var query = System.Web.HttpUtility.ParseQueryString(new Uri(req.Url.ToString()).Query);
            var activeOnly = string.Equals(query.Get("active"), "true", StringComparison.OrdinalIgnoreCase);
            var list = await _repo.GetActiveVisitsAsync();
            var filtered = activeOnly ? list.Where(v => v.CheckOutUtc is null).ToList() : list;
            var ok = req.CreateResponse(HttpStatusCode.OK);
            await ok.WriteAsJsonAsync(filtered);
            return ok;
        }

        private record RegisterDto(string Name, string Email, string? Company, string HostEmail, string? Purpose);
    }
}
