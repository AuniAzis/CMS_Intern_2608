using CMS_Models;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CMS_Common
{
    public class VisitorLibrary
    {
        //live
        public const string BaseUrl = "https://vitrox.v-one.my";
        public const string ApiKey = "3a24d73a769665257479438323069991f3b7cb4f";

        //public const string BaseUrl = "https://dev-mis.v-one.ai";
        //public const string ApiKey = "fac4faf416e21dcb22504c9564b14c9684d7c1d8";

        //public static async Task<List<VisitorRegisterToAddDTO>> GetEnergyDataAsync(DateTime dateTime, string stationcode, EnergyRangeDataType rangeType)
        //{
        //    Params parameter = new() { stationCodes = stationcode, DateTime = dateTime };
        //    RestClient client = new($"https://sg5.fusionsolar.huawei.com/thirdData/getKpiStation{rangeType}") { Timeout = -1 };
        //    RestRequest request = new(Method.POST);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("XSRF-TOKEN", await GetToken());
        //    string body = JsonSerializer.Serialize(parameter);
        //    request.AddParameter("application/json", body, ParameterType.RequestBody);
        //    IRestResponse response = await client.ExecuteAsync(request);
        //    KpiStationRootResponse kpiStationRootResponse = JsonSerializer.Deserialize<KpiStationRootResponse>(response.Content);
        //    return kpiStationRootResponse.data.ToList();
        //}

        public static async Task<string> GetToken()
        {
            CookieContainer cookies = new();
            using HttpClient httpclient = new();
            httpclient.BaseAddress = new(BaseUrl);
            string json = JsonSerializer.Serialize(new Visitor());
            using StringContent content = new(json, Encoding.UTF8, "application/json");
            var response = await httpclient.PostAsync("thirdData/login", content);
            cookies.SetCookies(new(BaseUrl), response.Headers.GetValues("Set-Cookie").First());
            return cookies.GetCookies(new(BaseUrl)).First().Value;
        }

        public class Visitor
        {
            //live
            public string ApiKey { get; set; } = "3a24d73a769665257479438323069991f3b7cb4f";
            //public string ApiKey { get; set; } = "fac4faf416e21dcb22504c9564b14c9684d7c1d8";
        }
    }
}
