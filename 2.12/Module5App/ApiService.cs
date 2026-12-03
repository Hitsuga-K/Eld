using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Module5App
{
    // Методы для запросов к OpenWeatherMap и OMDb.
    public class ApiService
    {
        private JavaScriptSerializer serializer = new JavaScriptSerializer();

        public string GetWeather(string city, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(city)) throw new Exception("Введите название города.");
            if (string.IsNullOrWhiteSpace(apiKey)) throw new Exception("Введите ключ OpenWeatherMap.");

            string geoUrl = "https://api.openweathermap.org/geo/1.0/direct?q=" + Uri.EscapeDataString(city) + "&limit=1&appid=" + Uri.EscapeDataString(apiKey);
            ArrayList places = serializer.Deserialize<ArrayList>(GetJson(geoUrl));
            if (places == null || places.Count == 0) throw new Exception("Город не найден.");
            Dictionary<string, object> place = ToDictionary(places[0]);
            string latitude = Convert.ToString(place["lat"], CultureInfo.InvariantCulture);
            string longitude = Convert.ToString(place["lon"], CultureInfo.InvariantCulture);
            string cityName = Convert.ToString(place["name"]);
            string country = place.ContainsKey("country") ? Convert.ToString(place["country"]) : "";

            string nowUrl = "https://api.openweathermap.org/data/2.5/weather?lat=" + latitude + "&lon=" + longitude + "&units=metric&lang=ru&appid=" + Uri.EscapeDataString(apiKey);
            Dictionary<string, object> now = serializer.Deserialize<Dictionary<string, object>>(GetJson(nowUrl));
            Dictionary<string, object> main = ToDictionary(now["main"]);
            Dictionary<string, object> wind = ToDictionary(now["wind"]);
            Dictionary<string, object> weather = ToDictionary(ToArray(now["weather"])[0]);

            StringBuilder result = new StringBuilder();
            result.AppendLine("Погода в городе: " + cityName + (country == "" ? "" : ", " + country));
            result.AppendLine("Сегодня: " + Convert.ToString(weather["description"]));
            result.AppendLine("Температура: " + Convert.ToString(main["temp"]) + " °C");
            result.AppendLine("Ощущается как: " + Convert.ToString(main["feels_like"]) + " °C");
            result.AppendLine("Влажность: " + Convert.ToString(main["humidity"]) + "%");
            result.AppendLine("Ветер: " + Convert.ToString(wind["speed"]) + " м/с");
            result.AppendLine();
            result.AppendLine("Прогноз на ближайшие 7 дней:");
            try
            {
                string oneCallUrl = "https://api.openweathermap.org/data/3.0/onecall?lat=" + latitude + "&lon=" + longitude + "&exclude=minutely,hourly,alerts&units=metric&lang=ru&appid=" + Uri.EscapeDataString(apiKey);
                Dictionary<string, object> forecast = serializer.Deserialize<Dictionary<string, object>>(GetJson(oneCallUrl));
                ArrayList days = ToArray(forecast["daily"]);
                int offset = forecast.ContainsKey("timezone_offset") ? Convert.ToInt32(forecast["timezone_offset"]) : 0;
                int daysToShow = Math.Min(7, days.Count);
                for (int i = 0; i < daysToShow; i++)
                {
                    Dictionary<string, object> day = ToDictionary(days[i]);
                    Dictionary<string, object> temperatures = ToDictionary(day["temp"]);
                    Dictionary<string, object> dayWeather = ToDictionary(ToArray(day["weather"])[0]);
                    long timestamp = Convert.ToInt64(day["dt"]);
                    DateTime date = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime.AddSeconds(offset);
                    result.AppendLine(date.ToString("dd.MM") + ": " + Convert.ToString(dayWeather["description"]) +
                        ", от " + Convert.ToString(temperatures["min"]) + " до " + Convert.ToString(temperatures["max"]) + " °C");
                }
            }
            catch { result.AppendLine("Прогноз не получен. Для него нужен активный доступ OpenWeather One Call 3.0."); }
            return result.ToString();
        }

        public string GetMovie(string title, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new Exception("Введите название фильма.");
            if (string.IsNullOrWhiteSpace(apiKey)) throw new Exception("Введите ключ OMDb.");

            string url = "https://www.omdbapi.com/?apikey=" + Uri.EscapeDataString(apiKey) + "&t=" + Uri.EscapeDataString(title) + "&plot=full&r=json";
            Dictionary<string, object> movie = serializer.Deserialize<Dictionary<string, object>>(GetJson(url));
            if (movie.ContainsKey("Response") && Convert.ToString(movie["Response"]) == "False")
                throw new Exception(Convert.ToString(movie["Error"]));

            StringBuilder result = new StringBuilder();
            AddMovieLine(result, movie, "Title", "Название");
            AddMovieLine(result, movie, "Year", "Год");
            AddMovieLine(result, movie, "Genre", "Жанр");
            AddMovieLine(result, movie, "Runtime", "Длительность");
            AddMovieLine(result, movie, "Director", "Режиссёр");
            AddMovieLine(result, movie, "Actors", "Актёры");
            AddMovieLine(result, movie, "imdbRating", "Рейтинг IMDb");
            AddMovieLine(result, movie, "Plot", "Описание");
            return result.ToString();
        }

        private string GetJson(string url)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (WebClient client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                try { return client.DownloadString(url); }
                catch (WebException error)
                {
                    if (error.Response != null)
                    {
                        using (var stream = error.Response.GetResponseStream())
                        using (var reader = new System.IO.StreamReader(stream))
                        {
                            string text = reader.ReadToEnd();
                            if (text != "") throw new Exception(text);
                        }
                    }
                    throw new Exception("Не удалось получить ответ от сайта. Проверьте интернет и API-ключ.");
                }
            }
        }

        private Dictionary<string, object> ToDictionary(object value) { return (Dictionary<string, object>)value; }
        private ArrayList ToArray(object value) { return (ArrayList)value; }
        private void AddMovieLine(StringBuilder text, Dictionary<string, object> movie, string key, string caption)
        {
            if (movie.ContainsKey(key)) text.AppendLine(caption + ": " + Convert.ToString(movie[key]));
        }
    }
}
