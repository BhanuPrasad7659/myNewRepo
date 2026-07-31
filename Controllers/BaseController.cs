using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CogMediHospitalManagementSystem.Controllers
{
    public class BaseController : Controller
    {
        protected async Task<T?> GetAsync<T>(string path)
        {
            using (var client = new HttpClient())
            {
                if (Request.Headers.TryGetValue("Cookie", out var cookie))
                {
                    client.DefaultRequestHeaders.Add("Cookie", cookie.ToString());
                }
                var url = $"{Request.Scheme}://{Request.Host}/{path.TrimStart('/')}";
                try
                {
                    return await client.GetFromJsonAsync<T>(url);
                }
                catch
                {
                    return default;
                }
            }
        }

        protected async Task<HttpResponseMessage?> SendAsync(string path, HttpMethod method, object? payload = null)
        {
            using (var client = new HttpClient())
            {
                if (Request.Headers.TryGetValue("Cookie", out var cookie))
                {
                    client.DefaultRequestHeaders.Add("Cookie", cookie.ToString());
                }
                var url = $"{Request.Scheme}://{Request.Host}/{path.TrimStart('/')}";
                try
                {
                    if (method == HttpMethod.Post)
                    {
                        return await client.PostAsJsonAsync(url, payload);
                    }
                    if (method == HttpMethod.Put)
                    {
                        return await client.PutAsync(url, null);
                    }
                    if (method == HttpMethod.Delete)
                    {
                        return await client.DeleteAsync(url);
                    }
                }
                catch {}
                return null;
            }
        }
    }
}
