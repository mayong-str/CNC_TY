using System.Collections.Generic;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text;

namespace CNC_TY
{
    /// <summary>  
    /// 提供基于 HttpListener 的 HTTP 服务。  
    /// </summary>  
    public class HttpListenerService
    {
        private readonly string mUrl; // 服务器监听的URL  
        private readonly HttpListener HttpListener; // HttpListener实例  
        private readonly Dictionary<string, Func<HttpListenerContext, Task<string>>> mRoutes; // 路由映射字典  
        private bool isClosing = false; // 是否正在关闭服务的标志  

        /// <summary>  
        /// 初始化 HttpListenerService 类的新实例。  
        /// </summary>  
        /// <param name="Prefixes">要监听的 URL 前缀数组。</param>  
        public HttpListenerService(string[] Prefixes)
        {
            HttpListener = new HttpListener(); // 初始化HttpListener实例  
            mRoutes = new Dictionary<string, Func<HttpListenerContext, Task<string>>>(); // 初始化路由映射字典  

            // 为服务器添加监听地址和端口  
            foreach (string prefix in Prefixes)
            {
                HttpListener.Prefixes.Add(prefix);
            }

            mUrl = Prefixes[0]; // 记录第一个监听地址  
            Debug.WriteLine("HttpListenerService: " + mUrl); // 输出监听地址  
        }

        /// <summary>  
        /// 添加路由。  
        /// </summary>  
        /// <param name="route">路由路径。</param>  
        /// <param name="handler">处理该路由的处理程序。</param>  
        public void AddRoute(string route, Func<HttpListenerContext, Task<string>> handler)
        {
            mRoutes.Add(route, handler);
        }

        /// <summary>  
        /// 启动 HTTP 服务。  
        /// </summary>  
        public void Start()
        {
            HttpListener.Start(); // 启动HttpListener  
            if (!isClosing) HttpListener.BeginGetContext(ProcessRequestCallback, HttpListener); // 开始异步获取请求  
        }

        /// <summary>  
        /// 停止 HTTP 服务。  
        /// </summary>  
        public void Stop()
        {
            isClosing = true; // 设置正在关闭的标志  
            HttpListener.Stop(); // 停止HttpListener  
            HttpListener.Close(); // 关闭HttpListener  
        }

        /// <summary>  
        /// 处理请求的回调函数。  
        /// </summary>  
        /// <param name="result">异步操作的结果。</param>  
        private async void ProcessRequestCallback(IAsyncResult result)
        {
            if (isClosing)
            {
                return;
            }

            try
            {
                HttpListener listener = (HttpListener)result.AsyncState;

                // 开始下一个请求的监听  
                listener.BeginGetContext(ProcessRequestCallback, listener);
                // 获取传入的请求  
                HttpListenerContext context = listener.EndGetContext(result);

                // 获取请求方法和URL路径  
                string httpMethod = context.Request.HttpMethod;
                string responseString = "No Data!"; // 默认响应字符串  
                string url = context.Request.Url.AbsolutePath;
                Func<HttpListenerContext, Task<string>> handler;

                // 如果请求路径存在于路由映射中，执行相应的处理程序  
                if (mRoutes.TryGetValue(url, out handler)) 
                {
                    responseString = await handler(context); // 获取处理程序返回的响应数据  

                    // 将响应数据编码成字节数组  
                    byte[] buffer = Encoding.UTF8.GetBytes(responseString);

                    // 设置响应的内容长度和状态码  
                    context.Response.ContentLength64 = buffer.Length;
                    context.Response.StatusCode = (int)HttpStatusCode.OK;

                    // 将响应写入输出流并关闭输出流  
                    context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                    context.Response.OutputStream.Close();
                }
                else
                {
                    // 如果请求路径不存在于路由映射中，返回404 Not Found  
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    context.Response.Close();
                }
            }
            catch (ObjectDisposedException ode)
            {
                Debug.WriteLine($"ObjectDisposedException: {ode.Message}"); // 输出异常信息  
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error handling request: {ex.Message}");
            }
        }
    }
}
