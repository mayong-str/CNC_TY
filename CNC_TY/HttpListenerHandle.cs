using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static CNC_TY.ClassDefine;

namespace CNC_TY
{
    public class HttpListenerHandle
    {
        public static async Task<string> ReadNcParameter(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                ReadParameterConfig readNc = JsonConvert.DeserializeObject<ReadParameterConfig>(requestBody);
                                Debug.WriteLine("请求参数：" + DateTime.Now.ToString("yyyy-MM-dd") + requestBody);
                                responsedata = ReadNcParameterOperate(readNc);
                                Debug.WriteLine("响应参数：" + DateTime.Now.ToString("yyyy-MM-dd") + responsedata);
                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        public static string ReadNcParameterOperate(ReadParameterConfig read)
        {
            ReadResponseData response = new ReadResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                
                int lResult = nCHandle.SetTCPIPProtocol(read.ip, Convert.ToInt32(read.port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult); //port:683
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response); // Fix: Serialize the response object to a string
                }
                Enum.TryParse<SYSTEMTYPE>(read.type, out SYSTEMTYPE sysNCType); //获取 NC 类型
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    SerializeResponse(response);
                }
                Dictionary<object,object> results = new Dictionary<object, object>();
                foreach (var param in read.parameter)
                {
                    lResult = nCHandle.Parameter_GetData3(0, Convert.ToInt32(param), 1, 0, out object strData);
                    ErrorCheck.CheckError("Parameter_GetData3", lResult);
                    if (lResult != 0)
                    {
                        response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                        response.message = $"Parameter_SetData3 failed for parameter {param}";

                        return SerializeResponse(response);
                    }

                    string[] data = (string[])strData;
                    string result = data[0];
                    results.Add(param, result);
                    response.code = "0";
                    response.message = "Success";
                    response.result = results;
                    Debug.WriteLine($"参数 {param} 的值是: {result}");
                }
                string str = SerializeResponse(response);
                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;
                
                return SerializeResponse(response);
            }
            finally
            {
                // 确保关闭连接
                nCHandle.Close();
            }
        }

        public static async Task<string> WriteNcParameter(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                WriteParameterConfig readNc = JsonConvert.DeserializeObject<WriteParameterConfig>(requestBody);

                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        public static string WriteNcParameterOperate(WriteParameterConfig read)
        {
            WriteResponseData response = new WriteResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                
                int lResult = nCHandle.SetTCPIPProtocol(read.Ip, Convert.ToInt32(read.Port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response);
                }
                Enum.TryParse<SYSTEMTYPE>(read.Type, out SYSTEMTYPE sysNCType);
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    return SerializeResponse(response);
                }
                foreach (var param in read.Parameters)
                {
                    foreach (var kvp in param)
                    {
                        int lIteam = Convert.ToInt32(kvp.Key);
                        string[] strData = { kvp.Value };
                        lResult = nCHandle.Parameter_SetData3(0, lIteam, 0, strData);
                        ErrorCheck.CheckError("Parameter_SetData3", lResult);
                        if (lResult != 0)
                        {
                            response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                            response.message = $"Parameter_SetData3 failed for parameter {kvp.Key}";
                            return SerializeResponse(response);
                        }
                    }
                }
                response.code = "0";
                response.message = "Success";
                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;

                return SerializeResponse(response);
            }
            finally
            {
                // 确保关闭连接
                nCHandle.Close();
            }
        }

        internal static async Task<string> ReadNcCommonVariable(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                ReadParameterConfig readNc = JsonConvert.DeserializeObject<ReadParameterConfig>(requestBody);
                                Debug.WriteLine("请求参数：" + DateTime.Now.ToString("yyyy-MM-dd") + requestBody);
                                responsedata = ReadNcCommonVariableOperate(readNc);
                                Debug.WriteLine("响应参数：" + DateTime.Now.ToString("yyyy-MM-dd") + responsedata);
                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        private static string ReadNcCommonVariableOperate(ReadParameterConfig read)
        {
            ReadResponseData response = new ReadResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                int lResult = nCHandle.SetTCPIPProtocol(read.ip, Convert.ToInt32(read.port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult); //port:683
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response);
                }
                Enum.TryParse<SYSTEMTYPE>(read.type, out SYSTEMTYPE sysNCType); //获取 NC 类型
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    return SerializeResponse(response);
                }
                Dictionary<object,object> results = new Dictionary<object, object>();
                foreach (var param in read.parameter)
                {
                    lResult = nCHandle.CommonVariable_Read(Convert.ToInt32(param), out double strData, out int plType);
                    ErrorCheck.CheckError("CommonVariable_Read", lResult);
                    if (lResult != 0)
                    {
                        response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                        response.message = $"CommonVariable_Read failed for parameter {param}";

                        return SerializeResponse(response);
                    }

                    results.Add(param, strData);
                    response.code = "0";
                    response.message = "Success";
                    response.result = results;
                    Debug.WriteLine($"参数 {param} 的值是: {strData}");
                }

                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;
                return SerializeResponse(response);
            }
            finally
            {
                nCHandle.Close();
            }
        }

        internal static async Task<string> writeNcCommonVariable(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                WriteParameterConfig readNc = JsonConvert.DeserializeObject<WriteParameterConfig>(requestBody);
                                Debug.WriteLine("请求参数：" + DateTime.Now.ToString("yyyy-MM-dd") + requestBody);
                                responsedata = WriteNcCommonVariableOperate(readNc);
                                Debug.WriteLine("响应参数：" + DateTime.Now.ToString("yyyy-MM-dd") + responsedata);
                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        private static string WriteNcCommonVariableOperate(WriteParameterConfig read)
        {
            WriteResponseData response = new WriteResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                int lResult = nCHandle.SetTCPIPProtocol(read.Ip, Convert.ToInt32(read.Port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response);
                }
                Enum.TryParse<SYSTEMTYPE>(read.Type, out SYSTEMTYPE sysNCType);
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    return SerializeResponse(response);
                }
                foreach (var param in read.Parameters)
                {
                    foreach (var kvp in param)
                    {
                        int lIndex = Convert.ToInt32(kvp.Key);
                        double pdData = Convert.ToDouble(kvp.Value);
                        lResult = nCHandle.CommonVariable_Write(lIndex, pdData, 1);
                        ErrorCheck.CheckError("CommonVariable_Write", lResult);
                        if (lResult != 0)
                        {
                            response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                            response.message = $"CommonVariable_Write failed for parameter {kvp.Key}";
                            return SerializeResponse(response);
                        }
                    }
                }
                response.code = "0";
                response.message = "Success";
                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;
                return SerializeResponse(response);
            }
            finally
            {
                nCHandle.Close();
            }
        }
        public static async Task<string> ReadNcDevice(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                ReadParameterConfig readNc = JsonConvert.DeserializeObject<ReadParameterConfig>(requestBody);
                                Debug.WriteLine("请求参数：" + DateTime.Now.ToString("yyyy-MM-dd") + requestBody);
                                responsedata = ReadNcDeviceOperate(readNc);
                                Debug.WriteLine("响应参数：" + DateTime.Now.ToString("yyyy-MM-dd") + responsedata);
                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        private static string ReadNcDeviceOperate(ReadParameterConfig read)
        {
            ReadResponseData response = new ReadResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                int lResult = nCHandle.SetTCPIPProtocol(read.ip, Convert.ToInt32(read.port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult); //port:683
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response);
                }
                Enum.TryParse<SYSTEMTYPE>(read.type, out SYSTEMTYPE sysNCType); //获取 NC 类型
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    return SerializeResponse(response);
                }
                Dictionary<object,object> results = new Dictionary<object, object>();
                foreach (var param in read.parameter)
                {
                    string[] vDevices = new string[] { param };
                    lResult = nCHandle.Device_ReadRandom(0, 1, vDevices, out object pvValues);
                    ErrorCheck.CheckError("Device_ReadRandom", lResult);
                    if (lResult != 0)
                    {
                        response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                        response.message = $"Device_ReadRandom failed for parameter {param}";

                        return SerializeResponse(response);
                    }
                    int[] ints = (int[])pvValues;
                    results.Add(param, ints[0]);
                    response.code = "0";
                    response.message = "Success";
                    response.result = results;
                    Debug.WriteLine($"参数 {param} 的值是: {ints[0]}");
                }

                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;
                return SerializeResponse(response);
            }
            finally
            {
                nCHandle.Close();
            }
        }

        public static async Task<string> WriteNcDevice(HttpListenerContext context)
        {
            string responsedata = string.Empty;
            try
            {
                await Task.Run(() =>
                {
                    if (context.Request.HttpMethod == "POST")
                    {
                        using (Stream body = context.Request.InputStream)
                        {
                            using (StreamReader reader = new StreamReader(body, context.Request.ContentEncoding))
                            {
                                string requestBody = reader.ReadToEnd(); // 读取请求体
                                WriteParameterConfig readNc = JsonConvert.DeserializeObject<WriteParameterConfig>(requestBody);
                                Debug.WriteLine("请求参数：" + DateTime.Now.ToString("yyyy-MM-dd") + requestBody);
                                responsedata = WriteNcDeviceOperate(readNc);
                                Debug.WriteLine("响应参数：" + DateTime.Now.ToString("yyyy-MM-dd") + responsedata);
                            }
                        }
                    }
                });
                return responsedata;
            }
            catch (Exception ex)
            {
                return await Task.Run(() =>
                {
                    return JsonConvert.SerializeObject(new { code = -1, msg = ex.Message });
                });
            }
        }

        private static string WriteNcDeviceOperate(WriteParameterConfig read)
        {
            WriteResponseData response = new WriteResponseData();
            NCHandle nCHandle = new NCHandle();
            try
            {
                int lResult = nCHandle.SetTCPIPProtocol(read.Ip, Convert.ToInt32(read.Port));
                ErrorCheck.CheckError("SetTCPIPProtocol", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "SetTCPIPProtocol failed";
                    return SerializeResponse(response);
                }
                Enum.TryParse<SYSTEMTYPE>(read.Type, out SYSTEMTYPE sysNCType);
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST");
                ErrorCheck.CheckError("Open", lResult);
                if (lResult != 0)
                {
                    response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                    response.message = "Open failed";
                    return SerializeResponse(response);
                }
                foreach (var param in read.Parameters)
                {
                    foreach (var kvp in param)
                    {
                        object[] vDevices = new object[] { kvp.Key };
                        object[] pvValues = new object[] { Convert.ToInt32(kvp.Value) };
                        lResult = nCHandle.Device_WriteRandom(1, vDevices, pvValues);
                        ErrorCheck.CheckError("Device_WriteRandom", lResult);
                        if (lResult != 0)
                        {
                            response.code = "0x" + Convert.ToString(lResult, 16).ToUpper();
                            response.message = $"Device_WriteRandom failed for parameter {kvp.Key}";
                            return SerializeResponse(response);
                        }
                    }
                }
                response.code = "0";
                response.message = "Success";
                return SerializeResponse(response);
            }
            catch (Exception ex)
            {
                response.code = "-1";
                response.message = ex.Message;
                return SerializeResponse(response);
            }
            finally
            {
                nCHandle.Close();
            }
        }

        /// <summary>
        /// 序列化响应对象为字符串
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static string SerializeResponse(object response)
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(response);
        }

       
    }
}
