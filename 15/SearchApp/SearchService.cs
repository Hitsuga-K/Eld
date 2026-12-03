using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SearchApp
{
    // В этом классе находятся запросы к поисковым API.
    public class SearchService
    {
        private JavaScriptSerializer json = new JavaScriptSerializer();

        public string SearchText(string query, bool brave, string braveKey, bool google, string googleKey)
        {
            StringBuilder output = new StringBuilder();
            if (brave)
            {
                output.AppendLine("===== Brave Search =====");
                try { output.AppendLine(GetBraveText(query, braveKey)); }
                catch (Exception error) { output.AppendLine("Ошибка Brave: " + error.Message); }
                output.AppendLine();
            }
            if (google)
            {
                output.AppendLine("===== Google через SerpApi =====");
                try { output.AppendLine(GetGoogleText(query, googleKey)); }
                catch (Exception error) { output.AppendLine("Ошибка Google: " + error.Message); }
            }
            return output.ToString();
        }

        public List<SearchImage> SearchImages(string query, bool brave, string braveKey, bool google, string googleKey)
        {
            List<SearchImage> images = new List<SearchImage>();
            if (brave)
            {
                try { GetBraveImages(query, braveKey, images); }
                catch (Exception error) { images.Add(new SearchImage { Provider = "Brave", Title = "Ошибка поиска: " + error.Message }); }
            }
            if (google)
            {
                try { GetGoogleImages(query, googleKey, images); }
                catch (Exception error) { images.Add(new SearchImage { Provider = "Google", Title = "Ошибка поиска: " + error.Message }); }
            }
            return images;
        }

        private string GetBraveText(string query, string key)
        {
            CheckKey(key, "Brave");
            string url = "https://api.search.brave.com/res/v1/web/search?q=" + Uri.EscapeDataString(query) + "&count=10&country=RU&search_lang=ru&ui_lang=ru-RU";
            Dictionary<string, object> answer = GetJson(url, "X-Subscription-Token", key);
            Dictionary<string, object> web = AsDictionary(answer["web"]);
            ArrayList results = AsArray(web["results"]);
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < results.Count; i++)
            {
                Dictionary<string, object> item = AsDictionary(results[i]);
                text.AppendLine((i + 1) + ". " + Text(item, "title"));
                text.AppendLine(Text(item, "url"));
                text.AppendLine(Text(item, "description"));
                text.AppendLine();
            }
            if (results.Count == 0) text.AppendLine("Результатов нет.");
            return text.ToString();
        }

        private string GetGoogleText(string query, string key)
        {
            CheckKey(key, "SerpApi");
            string url = "https://serpapi.com/search.json?engine=google&q=" + Uri.EscapeDataString(query) + "&api_key=" + Uri.EscapeDataString(key) + "&num=10&hl=ru&gl=ru";
            Dictionary<string, object> answer = GetJson(url, null, null);
            if (answer.ContainsKey("error")) throw new Exception(Convert.ToString(answer["error"]));
            ArrayList results = answer.ContainsKey("organic_results") ? AsArray(answer["organic_results"]) : new ArrayList();
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < results.Count; i++)
            {
                Dictionary<string, object> item = AsDictionary(results[i]);
                text.AppendLine((i + 1) + ". " + Text(item, "title"));
                text.AppendLine(Text(item, "link"));
                text.AppendLine(Text(item, "snippet"));
                text.AppendLine();
            }
            if (results.Count == 0) text.AppendLine("Результатов нет.");
            return text.ToString();
        }

        private void GetBraveImages(string query, string key, List<SearchImage> images)
        {
            CheckKey(key, "Brave");
            string url = "https://api.search.brave.com/res/v1/images/search?q=" + Uri.EscapeDataString(query) + "&count=30&country=RU&search_lang=ru&safesearch=strict";
            Dictionary<string, object> answer = GetJson(url, "X-Subscription-Token", key);
            ArrayList results = AsArray(answer["results"]);
            foreach (object value in results)
            {
                Dictionary<string, object> item = AsDictionary(value);
                string thumbnail = "";
                string imageUrl = "";
                if (item.ContainsKey("thumbnail") && item["thumbnail"] != null)
                    thumbnail = Text(AsDictionary(item["thumbnail"]), "src");
                if (item.ContainsKey("properties") && item["properties"] != null)
                    imageUrl = Text(AsDictionary(item["properties"]), "url");
                images.Add(new SearchImage { Provider = "Brave", Title = Text(item, "title"), ThumbnailUrl = thumbnail, ImageUrl = imageUrl, PageUrl = Text(item, "url") });
            }
        }

        private void GetGoogleImages(string query, string key, List<SearchImage> images)
        {
            CheckKey(key, "SerpApi");
            string url = "https://serpapi.com/search.json?engine=google_images&q=" + Uri.EscapeDataString(query) + "&api_key=" + Uri.EscapeDataString(key) + "&hl=ru&gl=ru";
            Dictionary<string, object> answer = GetJson(url, null, null);
            if (answer.ContainsKey("error")) throw new Exception(Convert.ToString(answer["error"]));
            ArrayList results = answer.ContainsKey("images_results") ? AsArray(answer["images_results"]) : new ArrayList();
            foreach (object value in results)
            {
                Dictionary<string, object> item = AsDictionary(value);
                images.Add(new SearchImage { Provider = "Google", Title = Text(item, "title"), ThumbnailUrl = Text(item, "thumbnail"), ImageUrl = Text(item, "original"), PageUrl = Text(item, "link") });
            }
        }

        private Dictionary<string, object> GetJson(string url, string header, string key)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (WebClient client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.Accept] = "application/json";
                if (header != null) client.Headers.Add(header, key);
                string response;
                try { response = client.DownloadString(url); }
                catch (WebException error)
                {
                    if (error.Response != null)
                    {
                        using (var stream = error.Response.GetResponseStream())
                        using (var reader = new System.IO.StreamReader(stream))
                        {
                            string message = reader.ReadToEnd();
                            if (message != "") throw new Exception(message);
                        }
                    }
                    throw new Exception("Не удалось связаться с поисковиком. Проверьте интернет и API-ключ.");
                }
                Dictionary<string, object> result = json.Deserialize<Dictionary<string, object>>(response);
                if (result.ContainsKey("error") && result["error"] != null) throw new Exception(Convert.ToString(result["error"]));
                return result;
            }
        }

        private void CheckKey(string key, string name)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new Exception("Введите API-ключ для " + name + ".");
        }
        private Dictionary<string, object> AsDictionary(object value) { return (Dictionary<string, object>)value; }
        private ArrayList AsArray(object value) { return (ArrayList)value; }
        private string Text(Dictionary<string, object> item, string name)
        {
            if (item.ContainsKey(name) && item[name] != null) return Convert.ToString(item[name]);
            return "";
        }
    }

    public class SearchImage
    {
        public string Provider;
        public string Title;
        public string ThumbnailUrl;
        public string ImageUrl;
        public string PageUrl;
    }
}
