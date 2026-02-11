using HtmlAgilityPack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PhilipsHue
{
    class PhilipsHue
    {
        private CookieContainer _cookieContainer { get; set; }
        private string _username { get; set; }
        private string _password { get; set; }
        private string _accessToken { get; set;}
        private string _idBridge { get; set; }
        private int _countDevices { get; set; }

        public PhilipsHue(string username,string password)
        {
            _username = username;
            _password = password;
            authentificate();
    
        }

        private void authentificate()
        {

            _cookieContainer = new CookieContainer();
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://www.meethue.com/fr-fr/api/gettoken?deviceid=Browser&devicename=Chrome&appid=myhue");
            request.CookieContainer = _cookieContainer;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                // Do stuff with response
            }
            byte[] buffer = Encoding.ASCII.GetBytes("email="+_username+"&password="+_password);
            //Initialization
            HttpWebRequest webReq =
            (HttpWebRequest)WebRequest.Create("https://www.meethue.com/fr-fr/api/getaccesstokengivepermission");
            //Our method is post, otherwise the buffer (postvars) would be useless
            webReq.Method = "POST";
            //We use form contentType, for the postvars.
            webReq.ContentType = "application/x-www-form-urlencoded";
            //The length of the buffer (postvars) is used as contentlength.
            webReq.ContentLength = buffer.Length;
            //We open a stream for writing the postvars
            Stream PostData = webReq.GetRequestStream();
            //Now we write, and afterwards, we close. Closing is always important!
            PostData.Write(buffer, 0, buffer.Length);
            PostData.Close();

            webReq.AllowAutoRedirect = true;
            webReq.CookieContainer = _cookieContainer;
            //Get the response handle, we have no true response yet!
            using (HttpWebResponse response = (HttpWebResponse)webReq.GetResponse())
            {
                Stream answer = response.GetResponseStream();
                StreamReader answerReader = new StreamReader(answer);
                string resp_html = answerReader.ReadToEnd();
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(resp_html);
                var formNode = doc.DocumentNode.SelectSingleNode("//form[@id='bridge-rename-form']");
                _accessToken = formNode.Attributes["data-token"].Value;
                _idBridge = formNode.Attributes["data-bridge"].Value;
            }

        }

        private void preREquestAuthorisation(string requestUrl)
        {
            HttpWebRequest webReq =
           (HttpWebRequest)WebRequest.Create(requestUrl);
            //Our method is post, otherwise the buffer (postvars) would be useless
            webReq.Method = "OPTIONS";
            //We use form contentType, for the postvars.
            webReq.Headers["access-control-request-headers"] = "accept, content-type, x-token";
            webReq.Headers["access-control-request-method"] = "PUT";
            webReq.Accept = "*/*";
            webReq.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/49.0.2623.112 Safari/537.36";
            webReq.Referer = "https://my.meethue.com/fr-fr/my-devices";
            using (HttpWebResponse response = (HttpWebResponse)webReq.GetResponse())
            {
                var foo = response.StatusCode;
            }
        }

        public int CountDevices()
        {
        
            //Initialization
            HttpWebRequest webReq =
            (HttpWebRequest)WebRequest.Create("https://client.meethue.com/api/0");
            //Our method is post, otherwise the buffer (postvars) would be useless
            webReq.Method = "GET";
            //We use form contentType, for the postvars.

            webReq.AllowAutoRedirect = true;
            webReq.CookieContainer = _cookieContainer;
            webReq.Headers.Add("x-token", _accessToken);
            webReq.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/49.0.2623.112 Safari/537.36";
            webReq.Accept = "application/json, text/plain, */*";
            webReq.Referer = "https://my.meethue.com/fr-fr/my-devices";
            //Get the response handle, we have no true response yet!
            using (HttpWebResponse response = (HttpWebResponse)webReq.GetResponse())
            {
                Stream answer = response.GetResponseStream();
                StreamReader answerReader = new StreamReader(answer);
                string respJson = answerReader.ReadToEnd();
                dynamic jsonObj = JsonConvert.DeserializeObject(respJson);
                JObject jObj = jsonObj.lights;
                _countDevices = jObj.Count;
                return _countDevices;
            }
        }


        public void LightOn(int num)
        {

            var link = "https://client.meethue.com/api/0/lights/"+num+"/state";
            preREquestAuthorisation(link);
            //Initialization
            HttpWebRequest webReq =
            (HttpWebRequest)WebRequest.Create(link);
            //Our method is post, otherwise the buffer (postvars) would be useless
            webReq.Method = "PUT";
            //We use form contentType, for the postvars.
            webReq.ContentType = "application/json";
     
            using (var streamWriter = new StreamWriter(webReq.GetRequestStream()))
            {
                string json = "{ \"on\":true,\"bri\":254}";

                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }



            webReq.AllowAutoRedirect = true;
            webReq.CookieContainer = _cookieContainer;
            webReq.Headers.Add("x-token", _accessToken);
            webReq.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/49.0.2623.112 Safari/537.36";
            webReq.Accept = "application/json, text/plain, */*";
            webReq.Referer = "https://my.meethue.com/fr-fr/my-devices";
            //Get the response handle, we have no true response yet!
            using (HttpWebResponse response = (HttpWebResponse)webReq.GetResponse())
            {
                Stream answer = response.GetResponseStream();
                StreamReader answerReader = new StreamReader(answer);
                string resp_json = answerReader.ReadToEnd();
            
            }

        }
        public void LightOff(int num)
        {
            var link = "https://client.meethue.com/api/0/lights/" + num + "/state";
            preREquestAuthorisation(link);

            //Initialization
            HttpWebRequest webReq =
            (HttpWebRequest)WebRequest.Create(link);
            //Our method is post, otherwise the buffer (postvars) would be useless
            webReq.Method = "PUT";
            //We use form contentType, for the postvars.
            webReq.ContentType = "application/json";

            using (var streamWriter = new StreamWriter(webReq.GetRequestStream()))
            {
                string json = "{ \"on\":false}";

                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }



            webReq.AllowAutoRedirect = true;
            webReq.CookieContainer = _cookieContainer;
            webReq.Headers.Add("x-token", _accessToken);
            webReq.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/49.0.2623.112 Safari/537.36";
            webReq.Accept = "application/json, text/plain, */*";
            webReq.Referer = "https://my.meethue.com/fr-fr/my-devices";
            //Get the response handle, we have no true response yet!
            using (HttpWebResponse response = (HttpWebResponse)webReq.GetResponse())
            {
                Stream answer = response.GetResponseStream();
                StreamReader answerReader = new StreamReader(answer);
                string resp_json = answerReader.ReadToEnd();

            }
        }



    }
}
