using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CNC_TY
{
    public class ClassDefine
    {
        public const String APPLICATION_NAME = "FCSB1224W000 "; //应用程序名称 16个字符 末尾添加空格 例：FCSB1224W000

        public enum SYSTEMTYPE
        {
            EZNC_SYS_MELDAS700L = 5,    //M700L
            EZNC_SYS_MELDAS700M = 6,    //M700M
            EZNC_SYS_MELDASC70 = 7,	//C70
            EZNC_SYS_MELDAS800L = 8,    //M800L
            EZNC_SYS_MELDAS800M = 9,    //M800M
            EZNC_SYS_CNCC80 = 10,	//C80
        }

        public const Int32 EZNC_SYS_MULTI = 0x00010000;   //多线程指定 0x00010000 为多线程指定 0x00000000 为单线程指定 0x00000000 为默认值

        public const Int32 EZNC_PLCAXIS = 255;          //PLC軸指定 0 为NC軸指定 255 为PLC軸指定

        public enum PROGRAMTYPE
        {
            EZNC_MAINPRG = 0,    //主程序
            EZNC_SUBPRG = 1,    //子程序
        }

        public enum MSTBTYPE
        {
            EZNC_M = 0,    //M指令
            EZNC_S = 1,    //S指令
            EZNC_T = 2,    //T指令
            EZNC_B = 3,    //B指令
        }

        public enum PRGNUMTYPE
        {
            EZNC_PRG_MAXNUM = 0,    //可注册的最大数量
            EZNC_PRG_CURNUM = 1,    //目前已注册的数量
            EZNC_PRG_RESTNUM = 2,    //可登记的剩余数量
            EZNC_PRG_CHARNUM = 3,    //已注册字符数
            EZNC_PRG_RESTCHARNUM = 4,    //可注册的剩余字符数
        }

        public enum DISKREADTYPE
        {
            EZNC_DISK_DIRTYPE = 0x10000,  //读取目录信息 0x10000 为目录信息读取 0x00000 为文件信息读取 0x00000 为默认值 
            EZNC_DISK_COMMENT = 0x04,     //读取评论信息 0x04 为读取文件信息 0x00 为读取目录信息 0x00 为默认值
            EZNC_DISK_DATE = 0x02,     //读取日期信息 0x02 为读取文件信息 0x00 为读取目录信息 0x00 为默认值
            EZNC_DISK_SIZE = 0x01,     //读取大小信息 0x01 为读取文件信息 0x00 为读取目录信息 0x00 为默认值
        }

        public enum ALARMTYPE
        {
            M_ALM_ALL_ALARM = 0x000,    //所有类型的报警
            M_ALM_NC_ALARM = 0x100,	//NC报警
            M_ALM_STOP_CODE = 0x200,	//停止代码
            M_ALM_PLC_ALARM = 0x300,	//PLC报警消息
            M_ALM_OPE_MSG = 0x400,	//操作员消息
            M_ALM_WARNING = 0x500,	//警告
        }

        public enum DEVICEDATATYPE
        {
            EZNC_PLC_BIT = 0x11, //位型
            EZNC_PLC_BYTE = 0x12, //字节型
            EZNC_PLC_WORD = 0x14, //字型
            EZNC_PLC_DWORD = 0x18, //双字型
        }

        public enum RESETTYPE
        {
            EZNC_RESET_NONE = 0,    //NC系统不复位
            EZNC_RESET_SIMPLE = 1,    //NC系统复位
            EZNC_RESET_ALL = 2,    //所有NC系统复位
        }

        public enum OPENFILETYPE
        {
            EZNC_FILE_READ = 1,    //读取模式
            EZNC_FILE_WRITE = 2,    //写入模式
            EZNC_FILE_OVERWRITE = 3,    //强制覆盖模式
            EZNC_FILE_OPEN = 1,    //写入打开模式
            EZNC_FILE_CREATE = 2,    //写入新建模式
        }

        public enum OPENSEARCHTYPE
        {
            EZNC_OPE_SELECTPRG_ADDR, //系统指定不正确
            EZNC_OPE_SELECTPRG_FILESYSTEM, //文件系统存在异常
            EZNC_OPE_SELECTPRG_NOPRG, //无程序文件
            EZNC_OPE_SELECTPRG_PRGFORMAT, //程序文件名格式不正确
            EZNC_OPE_SELECTPRG_RUNNING, //程序运行中
        }
    }
}
