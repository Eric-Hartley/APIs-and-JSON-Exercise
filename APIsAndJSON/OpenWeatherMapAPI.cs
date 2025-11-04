using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIsAndJSON
{
    internal class OpenWeatherMapAPI
    {
        public static void GetWeatherForecast()
        {
            var client = new HttpClient();
            Console.Write("Enter API key: ");
            // Makes request for the internet

            var key = Console.ReadLine().Trim();
            var city = "Birmingham";



            //var forecastURL = $"api.openweathermap.org/data/2.5/forecast?q={city}&appid={key}";
            //var response = client.GetStringAsync(forecastURL).Result;

            //JObject formattedResponse = JObject.Parse(response);
            //var temp = formattedResponse["list"][0]["main"]["temp"];
            //Console.WriteLine(temp);



            while (true)
            {
                Console.WriteLine();
                //Console.Write("Please enter the city latitude: ");
                var lat = 33.51;
                //Console.Write("Please enter the city longitude: ");
                var lon = 86.81;
                Console.WriteLine();

                try
                {
                    var forecastURL = $"https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&units=imperial&appid={key}";
                    var response = client.GetStringAsync(forecastURL).Result;
                    var formattedResponse = JObject.Parse(response).GetValue("current").ToString();
                    var temp = JObject.Parse(formattedResponse).GetValue("temp");
                    Console.WriteLine($"The current temperature is {temp} degrees F in {city}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                Console.WriteLine("Would you like to exit? y/n");
                var userInput = Console.ReadLine();
                
                if(userInput.ToLower().Trim() == "y")
                {
                    break;
                }

            }

        }
    }
}
