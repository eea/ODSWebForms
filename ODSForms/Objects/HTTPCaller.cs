using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace ODSForms.Objects
{
    public static class HTTPCaller
    {
        static HttpClient client = new HttpClient();

        public static Newtonsoft.Json.Linq.JObject callTo(string pAction, string pUser, string pPass)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            var client = new HttpClient();
            Newtonsoft.Json.Linq.JObject jObject = null;
            //Get the user and passwaor and create a encode string in order to make the proper authoritation
            var byteArray = System.Text.Encoding.ASCII.GetBytes(pUser + ":" + pPass);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            //MOC looks like the caller is a navigator
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
            var resp = client.GetAsync(pAction).Result;

            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                string json = resp.Content.ReadAsStringAsync().Result;
                //json = "{\"blas\":" + json + "}";
                jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
            }
            else
            {

            }
            return jObject;
        }

        public static Newtonsoft.Json.Linq.JObject callToGet(string pAction)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            var client = new HttpClient();
            Newtonsoft.Json.Linq.JObject jObject = null;
            //MOC looks like the caller is a navigator
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
            var resp = client.GetAsync(pAction).Result;

            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                string json = resp.Content.ReadAsStringAsync().Result;
                //json = "{\"blas\":" + json + "}";
                jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
            }
            else
            {

            }
            return jObject;
        }

        public static Newtonsoft.Json.Linq.JObject callToPost(string pAction, string pGoTo, string pUser, string pPass)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            HttpClient client = new HttpClient();
            Newtonsoft.Json.Linq.JObject jObject = null;
            //Get the user and passwaor and create a encode string in order to make the proper authoritation
            var byteArray = System.Text.Encoding.ASCII.GetBytes(pUser + ":" + pPass);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
            var stringContent = new StringContent("{\"came_from\":\"" + pGoTo + "\",\"__ac_name\":\"" + pUser + "\",\"__ac_password\":\"" + pPass + "\"}", System.Text.Encoding.UTF8, "application/json");
            var resp = client.PostAsync(pAction, stringContent).Result;
            //var resp = client.GetAsync(pAction).Result;


            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                string json = resp.Content.ReadAsStringAsync().Result;
                //json = "{\"blas\":" + json + "}";
                jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
            }
            else
            {

            }
            return jObject;
        }

        public static Newtonsoft.Json.Linq.JObject callToSecureGet(string pAction, string pGingerSnap, string pBeakerSession)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            var baseAddress = new Uri(pAction);
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
           
            client = new HttpClient(handler) { BaseAddress = baseAddress };
            client.Timeout = TimeSpan.FromMinutes(10);
            if (pGingerSnap != "")
            {
                cookieContainer.Add(baseAddress, new Cookie("__ginger_snap", pGingerSnap));
            }
            if (pBeakerSession != "")
            {
                cookieContainer.Add(baseAddress, new Cookie("beaker.session", pBeakerSession));
            }

            Newtonsoft.Json.Linq.JObject jObject = null;
            //MOC looks like the caller is a navigator
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
            Log.info("HTTPCaller callToSecureGet starting " + pAction + " (" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ")");
            var resp = client.GetAsync(pAction).Result;

            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                string json = resp.Content.ReadAsStringAsync().Result;
                //json = "{\"blas\":" + json + "}";
                jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
            }
            else
            {

            }
            Log.info("HTTPCaller callToSecureGet returning the data for " + pAction + " (" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ")");
            return jObject;
        }

        public static string callToSecureGet2(string pAction, string pGingerSnap, string pBeakerSession)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            var baseAddress = new Uri(pAction);
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };

            client = new HttpClient(handler) { BaseAddress = baseAddress };
            client.Timeout = TimeSpan.FromMinutes(10);
            if (pGingerSnap != "")
            {
                cookieContainer.Add(baseAddress, new Cookie("__ginger_snap", pGingerSnap));
            }
            if (pBeakerSession != "")
            {
                cookieContainer.Add(baseAddress, new Cookie("beaker.session", pBeakerSession));
            }
            string json = "";
            //Newtonsoft.Json.Linq.JObject jObject = null;
            //MOC looks like the caller is a navigator
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
            Log.info("HTTPCaller callToSecureGet2 starting " + pAction + " (" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ")");
            var resp = client.GetAsync(pAction).Result;

            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                json = resp.Content.ReadAsStringAsync().Result;
                //json = "{\"blas\":" + json + "}";
                //jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
            }
            else
            {

            }
            Log.info("HTTPCaller callToSecureGet2 returning the data for " + pAction + " (" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ")");
            return json;
        }

        public static Newtonsoft.Json.Linq.JObject callToSaveXML(string pAction, string pGingerSnap, string pBeakerSession, MemoryStream pFile)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            Log.debug("Starting the call");
            Log.debug("URL to upload: " + pAction);
            var baseAddress = new Uri(pAction);
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            Log.debug("Cookies: ");
            HttpClient client = new HttpClient(handler) { BaseAddress = baseAddress };
            if (pGingerSnap != "")
            {
                Log.debug("__ginger_snap ok " );
                cookieContainer.Add(baseAddress, new Cookie("__ginger_snap", pGingerSnap));
            }
            if (pBeakerSession != "")
            {
                Log.debug("baker.session ok ");
                cookieContainer.Add(baseAddress, new Cookie("baker.session", pBeakerSession));
            }

            try
            {
                var content = new MultipartFormDataContent();
                Log.debug("Adding the file ");
                content.Add(new StreamContent(pFile), "file", "Ozone_Depleting_Substances.xml");
                content.Add(new StringContent("-1"), "file_id");
                Log.debug("File added");
                //Get the user and passwaor and create a encode string in order to make the proper authoritation
                //MOC looks like the caller is a navigator
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                HttpResponseMessage resp = getTask2(client, baseAddress, content).Result;
                Newtonsoft.Json.Linq.JObject jObject = null;
                if (resp.IsSuccessStatusCode)
                {
                    // by calling .Result you are synchronously reading the result
                    string json = resp.Content.ReadAsStringAsync().Result;
                    Log.debug("Response: " + json);
                    //json = "{\"blas\":" + json + "}";
                    jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
                }
                else
                {
                    Log.debug("Response error: " + resp.IsSuccessStatusCode + ", " + resp.ReasonPhrase);
                    Log.debug("Response error: " + resp.Content.ReadAsStringAsync().Result);
                    throw new Exception(resp.Content.ReadAsStringAsync().Result);
                }
                return jObject;
            }
            catch (Exception ex) {
                Log.debug("Httpcaller error: " + ex.Message);
                throw ex;
            }
        }

        public static Newtonsoft.Json.Linq.JObject callToSaveXML(string pAction, string pGingerSnap, string pBeakerSession, MemoryStream pFile, string pFileName)
        {
            //Open the Secutity protocols
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                    | System.Net.SecurityProtocolType.Tls
                    | System.Net.SecurityProtocolType.Tls11
                    | System.Net.SecurityProtocolType.Tls12;

            Log.debug("Starting the call");
            Log.debug("URL to upload: " + pAction);
            var baseAddress = new Uri(pAction);
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            Log.debug("Cookies: ");
            HttpClient client = new HttpClient(handler) { BaseAddress = baseAddress };
            if (pGingerSnap != "")
            {
                Log.debug("__ginger_snap ok ");
                cookieContainer.Add(baseAddress, new Cookie("__ginger_snap", pGingerSnap));
            }
            if (pBeakerSession != "")
            {
                Log.debug("baker.session ok ");
                cookieContainer.Add(baseAddress, new Cookie("baker.session", pBeakerSession));
            }

            try
            {
                var content = new MultipartFormDataContent();
                Log.debug("Adding the file ");
                content.Add(new StreamContent(pFile), "file", pFileName);
                content.Add(new StringContent(pFileName), "file_id");
                Log.debug("File added");
                //Get the user and passwaor and create a encode string in order to make the proper authoritation
                //MOC looks like the caller is a navigator
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                HttpResponseMessage resp = getTask2(client, baseAddress, content).Result;
                Log.debug("baseAddress: " + baseAddress);
                Newtonsoft.Json.Linq.JObject jObject = null;
                if (resp.IsSuccessStatusCode)
                {
                    // by calling .Result you are synchronously reading the result
                    string json = resp.Content.ReadAsStringAsync().Result;
                    Log.debug("Response: " + json);
                    //json = "{\"blas\":" + json + "}";
                    jObject = Newtonsoft.Json.Linq.JObject.Parse(json);
                }
                else
                {
                    Log.debug("Response error: " + resp.IsSuccessStatusCode + ", " + resp.ReasonPhrase);
                    Log.debug("Response error: " + resp.Content.ReadAsStringAsync().Result);
                    throw new Exception(resp.Content.ReadAsStringAsync().Result);
                }
                return jObject;
            }
            catch (Exception ex)
            {
                Log.debug("Httpcaller error: " + ex.Message);
                throw ex;
            }
        }


        public static async Task<HttpResponseMessage> getTask(HttpClient pClient,Uri pAction, MultipartFormDataContent pContent) {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                   | System.Net.SecurityProtocolType.Tls
                   | System.Net.SecurityProtocolType.Tls11
                   | System.Net.SecurityProtocolType.Tls12;

            HttpResponseMessage response = await pClient.PostAsync(pAction, pContent).ConfigureAwait(false); ;
            response.EnsureSuccessStatusCode();
            return response;
        }

        public static async Task<HttpResponseMessage> getTask2(HttpClient pClient, Uri pAction, MultipartFormDataContent pContent)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                   | System.Net.SecurityProtocolType.Tls
                   | System.Net.SecurityProtocolType.Tls11
                   | System.Net.SecurityProtocolType.Tls12;

            var response = pClient.PostAsync(pAction, pContent);
            response.Wait();
            
            return response.Result;
        }

    }
}