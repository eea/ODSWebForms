using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace ODSForms.Objects
{
    public static class HTTPCaller
    {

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
            var resp = client.GetAsync(pAction).Result;

            if (resp.IsSuccessStatusCode)
            {
                // by calling .Result you are synchronously reading the result
                jObject = Newtonsoft.Json.Linq.JObject.Parse(resp.Content.ReadAsStringAsync().Result);
            }
            else
            {

            }
            return jObject;
        }

        



    }
}