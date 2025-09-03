using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CNC_TY
{
    public class ParametersClass
    {
        
    }

    public class ReadParameterConfig
    {
        public string ip { get; set; }
        public string port { get; set; }
        public string type { get; set; }
        public List<string> parameter { get; set; }
    }

    public class WriteParameterConfig
    {
        [JsonProperty("ip")]
        public string Ip { get; set; }

        [JsonProperty("port")]
        public string Port { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("parameters")]
        public List<Dictionary<string, string>> Parameters { get; set; }
    }

    public class ErrorCheck
    {
        //ErrorCode的输出（16进制）
        public static void CheckError(string strMethod, int lResult)
        {
            if (lResult != 0)
            {
                int lBase = 16;

                Debug.WriteLine(strMethod + " failed. " + "0x" + Convert.ToString(lResult, lBase).ToUpper());
            }
        }
    }
    public class ReadResponseData
    {
        public string code { get; set; }
        public string message { get; set; }
        public Dictionary<object, object> result { get; set; }
    }
    public class WriteResponseData
    {
        public string code { get; set; }
        public string message { get; set; }
    }
}
