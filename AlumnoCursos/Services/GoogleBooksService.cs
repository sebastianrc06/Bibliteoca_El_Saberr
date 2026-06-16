using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Configuration;

namespace BibliotecaElSaber.Services
{
    public class GoogleBooksService
    {
        private readonly string apiKey;
        private readonly string urlBase = "https://www.googleapis.com/books/v1/volumes?q=";

        public GoogleBooksService()
        {
            // 🔥 LEER DESDE APPSETTINGS
            apiKey = ConfigurationManager.AppSettings["GoogleBooksApiKey"];
        }

        public async Task<List<dynamic>> BuscarLibros(string query)
        {
            using (HttpClient client = new HttpClient())
            {
                string q = PrepararQuery(query);

                var url = $"{urlBase}{q}&key={apiKey}";

                var json = await client.GetStringAsync(url);

                JObject data = JObject.Parse(json);

                List<dynamic> libros = new List<dynamic>();

                var items = data["items"];

                if (items != null)
                {
                    foreach (var item in items)
                    {
                        var volume = item["volumeInfo"];

                        // 🔥 ISBN seguro
                        string isbn = "";

                        var ids = volume["industryIdentifiers"];
                        if (ids != null)
                        {
                            foreach (var i in ids)
                            {
                                isbn = i["identifier"]?.ToString();
                                if (!string.IsNullOrEmpty(isbn))
                                    break;
                            }
                        }

                        // 🔥 AÑO LIMPIO
                        string fecha = volume?["publishedDate"]?.ToString();
                        string anio = !string.IsNullOrEmpty(fecha) && fecha.Length >= 4
                            ? fecha.Substring(0, 4)
                            : "";

                        libros.Add(new
                        {
                            titulo = volume?["title"]?.ToString(),
                            autores = volume?["authors"] != null
                                ? string.Join(", ", volume["authors"])
                                : "Sin autor",
                            editorial = volume?["publisher"]?.ToString(),
                            anio = anio,
                            isbn = isbn,
                            imagen = volume?["imageLinks"]?["thumbnail"]?.ToString(),
                            link = volume?["infoLink"]?.ToString()
                        });
                    }
                }

                return libros;
            }
        }

        // 🔥 QUERY INTELIGENTE
        private string PrepararQuery(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return "";

            q = q.ToLower();

            if (q.Contains("isbn"))
                return q;

            if (q.Contains("vallejo") || q.Contains("garcia") || q.Contains("tolkien"))
                return "inauthor:" + q;

            return "intitle:" + q;
        }
    }
}