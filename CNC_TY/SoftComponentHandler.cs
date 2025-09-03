using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CNC_TY
{
    class SoftComponentHandler
    {
        // 导入用于释放非托管内存的CoTaskMemFree函数
        [DllImport("ole32.dll")]
        private static extern void CoTaskMemFree(IntPtr ptr);
        // 释放非托管内存的方法
        public static void ReleaseUnmanagedMemory(object value)
        {
            if (value == null) return;

            // 处理不同类型的非托管内存
            if (value is IntPtr ptr)
            {
                // 释放指针指向的非托管内存
                if (ptr != IntPtr.Zero)
                {
                    CoTaskMemFree(ptr);
                    // 不需要设置ptr = IntPtr.Zero，因为是值类型
                }
            }
            else if (Marshal.IsComObject(value))
            {
                // 如果是COM对象，释放其引用
                Marshal.ReleaseComObject(value);
            }
            else if (value is Array array)
            {
                // 如果是数组，检查并释放数组中的非托管资源
                foreach (var element in array)
                {
                    ReleaseUnmanagedMemory(element);
                }
            }
        }
    }
}
