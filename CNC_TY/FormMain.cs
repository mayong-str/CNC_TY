using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CNC_TY.ClassDefine;

namespace CNC_TY
{
    public partial class FormMain : Form
    {
        int lResult;
        private readonly NCHandle nCHandle = new NCHandle();
        private HttpListenerService httpListenerService;
        public FormMain()
        {
            InitializeComponent();
            UpdateControl(false);
           
            foreach (string stType in Enum.GetNames(typeof(SYSTEMTYPE)))
            {
                if ((stType != "EZNC_SYS_MELDASC70") && (stType != "EZNC_SYS_CNCC80"))  //NC类型注册（不包括C70/C80）
                {
                    dropdownNCType.Items.Add(stType);
                }
            }
            string[] prefixes = new string[] { "http://192.168.122.117:8082/" }; // 监听地址和端口
            HttpListenerService(prefixes); // 启动HttpListener服务
        }
        /// <summary>
        /// HttpListener服务
        /// </summary>
        /// <param name="prefixes"></param>
        public void HttpListenerService(string[] prefixes)
        {
            // 创建HttpListener实例
            httpListenerService = new HttpListenerService(prefixes);
            // 添加路由
            httpListenerService.AddRoute("/cnc/services/rest/readNcParameter", HttpListenerHandle.ReadNcParameter);
            httpListenerService.AddRoute("/cnc/services/rest/writeNcParameter", HttpListenerHandle.WriteNcParameter);
            httpListenerService.AddRoute("/cnc/services/rest/readNcCommonVariable", HttpListenerHandle.ReadNcCommonVariable);
            httpListenerService.AddRoute("/cnc/services/rest/writeNcCommonVariable", HttpListenerHandle.writeNcCommonVariable);
            httpListenerService.AddRoute("/cnc/services/rest/readNcDevice", HttpListenerHandle.ReadNcDevice);
            httpListenerService.AddRoute("/cnc/services/rest/writeNcDevice", HttpListenerHandle.WriteNcDevice);
            // 启动服务
            httpListenerService.Start();
        }



        bool bConnect = false;
        private void buttonConnect_Click(object sender, EventArgs e)
        {
            bConnect = !bConnect;
            if (bConnect)
            {
                lResult = nCHandle.SetTCPIPProtocol(inputIPAddress.Text, 683); CheckError("SetTCPIPProtocol", lResult);
                Enum.TryParse<SYSTEMTYPE>(dropdownNCType.Text, out SYSTEMTYPE sysNCType); //获取 NC 类型
                lResult = nCHandle.Open((int)sysNCType | EZNC_SYS_MULTI, 50, "EZNC_LOCALHOST"); CheckError("Open", lResult);
                //lResult = nCHandle.Parameter_GetData3(0, 8001, 3, 0, out object strData); CheckError("Parameter_GetData3", lResult);
                if (lResult == 0) { UpdateControl(true); bConnect = true; /*timer1.Enabled = true;*/  } else { bConnect = false; }
                
            }
            else
            {
                lResult = nCHandle.Close(); CheckError("Close", lResult);
                if (lResult == 0) { UpdateControl(false); bConnect = false; } else { bConnect = true; }
            }
            
        }

        //ErrorCode的输出（16进制）
        private void CheckError(string strMethod, int lResult)
        {
            if (lResult != 0)
            {
                int lBase = 16;

                Debug.WriteLine(strMethod + " failed. " + "0x" + Convert.ToString(lResult, lBase).ToUpper());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            buttonConnect.DefaultBack = bConnect ? Color.GreenYellow : Color.Red;


            nCHandle.Position_GetCurrentPosition(1, out double pdValue); CheckError("Position_GetCurrentPosition_X", lResult);
            inputPositionX.Text = pdValue.ToString("F3");
            nCHandle.Position_GetCurrentPosition(2, out pdValue);        CheckError("Position_GetCurrentPosition_Y", lResult);
            inputPositionY.Text = pdValue.ToString("F3");
            nCHandle.Position_GetCurrentPosition(3, out pdValue);        CheckError("Position_GetCurrentPosition_Z", lResult);
            inputPositionZ.Text = pdValue.ToString("F3");
            timer1.Enabled = true;
        }

        private void buttonRunStatus_Click(object sender, EventArgs e)
        {
            nCHandle.Status_GetRunStatus(out int status);               CheckError("Status_GetRunStatus", lResult);
            inputRunStatus.Text = status.ToString();
        }

        private void buttonAlarm_Click(object sender, EventArgs e)
        {
            int lMessageNumber = 3;
            Array lSystem = Array.CreateInstance(typeof(Int32), lMessageNumber);
            Array lWarning = Array.CreateInstance(typeof(Int32), lMessageNumber);
            Array lAlarmType = Array.CreateInstance(typeof(Int32), lMessageNumber);

            nCHandle.System_GetAlarm3(lMessageNumber, (int)ALARMTYPE.M_ALM_NC_ALARM, ref lSystem, ref lWarning, ref lAlarmType, out string pbstrBuffer); CheckError("System_GetAlarm3", lResult);

            //输出报警信息
            if ((lResult == 0) && (pbstrBuffer != ""))
            {
                //将换行符作为分隔符分割字符串
                String[] strAlarmMsgArray = pbstrBuffer.Split(new[] { "\r\n" }, StringSplitOptions.None);

                for (Int32 i = 0; i < strAlarmMsgArray.Length; i++)
                {
                    //输出报警消息（如果是 NC 警告消息，则附加“Waring”字符串）
                    if (Int32.Parse(lWarning.GetValue(i).ToString()) != 0)
                    {
                        inputAlarm.Text = inputAlarm.Text + "(Warning)"
                            + strAlarmMsgArray[i] + Environment.NewLine;
                    }
                    else
                    {
                        inputAlarm.Text = inputAlarm.Text
                            + strAlarmMsgArray[i] + Environment.NewLine;
                    }
                }
            }
        }

        private void buttonPieces_Click(object sender, EventArgs e)
        {
            nCHandle.Parameter_GetData3(0, Convert.ToInt32(inputItem.Text), 1, 0, out object strData);      CheckError("Parameter_GetData3", lResult);
            string[] data = (string[])strData;
            inputPieces.Text = data[0];
        }

        public void UpdateControl(bool enable)
        {
            buttonPieces.Enabled = enable;
            buttonRunStatus.Enabled = enable;
            buttonAlarm.Enabled = enable;
            buttonRunTime.Enabled = enable;
        }

        private void buttonRunTime_Click(object sender, EventArgs e)
        {
            nCHandle.Time_GetRunTime(out int pITime);       CheckError("Time_GetRunTime", lResult);
            inputRunTime.Text = pITime.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region 写入参数  
            //string[] data = new string[] { "2" };
            //int result = nCHandle.Parameter_SetData3(0, 8002, 0, data);
            //CheckError("Parameter_SetData3", result);
            #endregion

            #region 读取共变量  
            //int result = nCHandle.CommonVariable_Read(500, out double strData, out int plType);
            //Debug.WriteLine(strData);
            //CheckError("Parameter_SetData3", result);
            #endregion

            #region 写入共变量  
            //int result = nCHandle.CommonVariable_Write(500, 500.1, 1);
            //Debug.WriteLine(result);
            //CheckError("Parameter_SetData3", result);
            #endregion

            #region 随机读取软元件  
            //string[] data = new string[] { "D4" };
            //int result = nCHandle.Device_ReadRandom(0, 1, data, out object pvValues);
            //int[] ints = (int[])pvValues;
            //Debug.WriteLine(ints[0]);
            //CheckError("Parameter_SetData3", result);
            #endregion
            #region 随机写入软元件  
            object[] data = new object[] { "D4" };
            object[] values = new object[] { 33 };
            int result = nCHandle.Device_WriteRandom(1, data, values);
            CheckError("Device_WriteRandom", result);
            SoftComponentHandler.ReleaseUnmanagedMemory(values);
            //Can not allocate $hare memory
            #endregion
        }
    }
}
