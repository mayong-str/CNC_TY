using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static CNC_TY.ClassDefine;

namespace CNC_TY
{
    public class NCHandle
    {
        EZNCAUTLib.DispEZNcCommunication oEZNcAutCom;
       
        public NCHandle() 
        {
            oEZNcAutCom = new EZNCAUTLib.DispEZNcCommunication();
        }
        //TCPIP通信设置
        public int SetTCPIPProtocol(string bstrIPAddress, int lPort)
        {
            return oEZNcAutCom.SetTCPIPProtocol(bstrIPAddress, lPort);
        }
        /// <summary>
        /// 打开通信线路
        /// </summary>
        /// <param name="lSystemType">NC类型</param>
        /// <param name="lTimeOut">超时时间</param>
        /// <param name="bstrHostName">默认值：EZNC_LOCALHOST</param>
        public int Open(int lSystemType, int lTimeOut, string bstrHostName)
        {
            return oEZNcAutCom.Open3(lSystemType, 1, lTimeOut, bstrHostName);
        }
        /// <summary>
        /// 关闭通信线路
        /// </summary>
        public int Close()
        {
            return oEZNcAutCom.Close();
        }
        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="lGroup">默认值：0</param>
        /// <param name="lItem">默认值：0</param>
        /// <param name="lSize">NC上的参数编号</param>
        /// <param name="lAxis">返回数组大小</param>
        /// <param name="strData">输出值</param>
        public int Parameter_GetData3(int lGroup, int lItem, int lSize, int lAxis,  out object strData)
        {
            return oEZNcAutCom.Parameter_GetData3(lGroup, lItem, lSize, lAxis, out strData);
        }
        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="lGroup">默认值：0</param>
        /// <param name="lItem">默认值：0</param>
        /// <param name="lAxis">NC上的参数编号</param>
        /// <param name="strData">输出值</param>
        public int Parameter_SetData3(int lGroup, int lItem, int lAxis, object strData) 
        {
            return oEZNcAutCom.Parameter_SetData3(lGroup, lItem, lAxis, strData);
        }
        /// <summary>
        /// 写入位元件,数组元素个数必须和软元件个数匹配，否则动作不正确
        /// </summary>
        /// <param name="lLength"></param>
        /// <param name="bstrDevice"></param>
        /// <param name="lDataType"></param>
        /// <param name="pvValues"></param>
        /// <returns></returns>
        public int Device_WriteBlock(int lLength, string bstrDevice, int lDataType, object pvValues)
        {
            return oEZNcAutCom.Device_WriteBlock(lLength, bstrDevice, lDataType, pvValues);        
        }
        /// <summary>
        /// 获取自动运行时间
        /// </summary>
        /// <param name="plTime"></param>
        /// <returns></returns>
        public int Time_GetRunTime(out int plTime)
        {
            return oEZNcAutCom.Time_GetRunTime(out plTime);
        }
        /// <summary>
        /// 获取日期、时间
        /// </summary>
        /// <param name="plDate"></param>
        /// <param name="plTime"></param>
        /// <returns></returns>
        public int Time_ClockData(out int plDate, out int plTime)
        {
            return oEZNcAutCom.Time_GetClockData(out plDate, out plTime);
        }

        /// <summary> 
        /// 将保存在PC中的加工文件下载到NC中，并改为指定的文件名
        /// </summary>
        /// <param name="srcName">保存的加工文件的全路径名</param>
        /// <param name="dstName">下载到NC中后的文件名</param>
        /// <returns>true:正常完成；false:异常完成</returns>
        public bool downloadMachiningProgram(string srcName, string dstName)
        {
            //所有加工程序下载到NC后，都改名为“100”
            //lResult = ncCom.File_Copy2(@"M01:\PRG\USER\100", @"M01:\IC1\100");
            //lResult = ncCom.File_Copy2(@"M01:\IC1\100",@"M01:\PRG\USER\100" );
            //lResult = ncCom.File_Copy2(@"M01:\IC1\100", @"D:\100");
            //lResult = ncCom.File_Copy2(@"E:\MES\台业\gcode\300", @"M01:\PRG\USER\300");
            //lResult = ncCom.File_Copy2(@"E:\MES\台业\gcode\300", @"M01:\IC1\PRG\300");
            string srcPath = @"D:\台业\GCodeFiles\" + srcName;
            string dstPath = @"M01:\PRG\USER\" + dstName;
            int lResult = oEZNcAutCom.File_Copy2(srcPath, dstPath);
            return true;
        }
        /// <summary>
        /// 获取运行状态
        /// </summary>
        /// <param name="plStatus"></param>
        /// <returns></returns>
        public int Status_GetRunStatus(out int plStatus)
        {
            return oEZNcAutCom.Status_GetRunStatus(2, out plStatus);
        }
        /// <summary>
        /// 获取报警信息
        /// </summary>
        /// <param name="lMessageNumber"></param>
        /// <param name="lAlarmType"></param>
        /// <param name="psaSystem"></param>
        /// <param name="psaWarning"></param>
        /// <param name="psaAlaramType"></param>
        /// <param name="pbstrBuffer"></param>
        /// <returns></returns>
        public int System_GetAlarm3(int lMessageNumber, int lAlarmType, ref Array psaSystem,ref Array psaWarning, ref Array psaAlaramType, out string pbstrBuffer)
        {
            return oEZNcAutCom.System_GetAlarm3(lMessageNumber,lAlarmType, ref psaSystem,ref psaWarning, ref psaAlaramType,out pbstrBuffer);
        }
        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <param name="lAxis"></param>
        /// <param name="pdValue"></param>
        /// <returns></returns>
        public int Position_GetCurrentPosition(int lAxis, out double pdValue)
        {
            return oEZNcAutCom.Position_GetCurrentPosition(lAxis, out pdValue);
        }


        /// <summary>
        /// 在NC内部程序空间中搜索并调用指定加工程序
        /// </summary>
        /// <param name="name">加工程序名字</param>
        /// <param name="productType">加工工件名或执行的动作名</param>
        /// <returns></returns>
        public bool SetMachiningProgram(string name)
        {
            string srcPath = @"M01:\PRG\USER\" + name;
            int lResult = oEZNcAutCom.Operation_Search(srcPath, 0, 0);//搜索程序，准备自动加工
            switch ((UInt32)lResult)
            {
                case 0:
                    return true;
                case (uint)OPENSEARCHTYPE.EZNC_OPE_SELECTPRG_RUNNING:
                    break;
                case (uint)OPENSEARCHTYPE.EZNC_OPE_SELECTPRG_NOPRG:
                    break;
            }
            return false;
        }
        /// <summary>
        /// 读取公共变量
        /// </summary>
        /// <param name="lIndex">指定要读取的共变量编号</param>
        /// <param name="pdData">返回指定共变量编号的共变量值</param>
        /// <param name="plType">lType：指定类型。(对M700/M800系列有效。) 1：数值 0：未设定</param>
        /// <returns></returns>
        public int CommonVariable_Read(int lIndex, out double pdData, out int plType)
        {
            return oEZNcAutCom.CommonVariable_Read2(lIndex, out pdData, out plType);
        }
        /// <summary>
        /// 写入公共变量
        /// </summary>
        /// <param name="lIndex">指定要写入的共变量编号</param>
        /// <param name="pdData">指定要写入指定共变量编号的共变量值</param>
        /// <param name="plType">lType：指定类型。(对M700/M800系列有效。) 1：数值 0：未设定</param>
        /// <returns></returns>
        public int CommonVariable_Write(int lIndex, double pdData, int plType)
        {
            return oEZNcAutCom.CommonVariable_Write2(lIndex, pdData, plType);
        }
        /// <summary>
        /// 随机读取软元件
        /// </summary>
        /// <param name="lProjectNo"></param>
        /// <param name="lLength">指定要获取的软元件点数</param>
        /// <param name="vDevices">指定获取对象的软元件字符串数组</param>
        /// <param name="pvValues">返回保存了软元件值的数组</param>
        /// <returns></returns>
        public int Device_ReadRandom(int lProjectNo, int lLength, object vDevices, out object pvValues)
        {
            return oEZNcAutCom.Device_ReadRandom2(lProjectNo, lLength, vDevices, out pvValues);
        }
        /// <summary>
        /// 随机写入软元件
        /// </summary>
        /// <param name="lLength"></param>
        /// <param name="vDevices"></param>
        /// <param name="pvValues"></param>
        /// <returns></returns>

        public int Device_WriteRandom(int lLength, object vDevices,  object pvValues)
        {
            return oEZNcAutCom.Device_WriteRandom(lLength, vDevices,  pvValues);
        }
    }
}
