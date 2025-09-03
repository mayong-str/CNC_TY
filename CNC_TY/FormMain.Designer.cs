namespace CNC_TY
{
    partial class FormMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.inputIPAddress = new AntdUI.Input();
            this.labelIPAddress = new AntdUI.Label();
            this.labelSystemType = new AntdUI.Label();
            this.buttonConnect = new AntdUI.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelItem = new AntdUI.Label();
            this.groupBoxCommunication = new System.Windows.Forms.GroupBox();
            this.dropdownNCType = new AntdUI.Dropdown();
            this.groupBoxPieces = new System.Windows.Forms.GroupBox();
            this.buttonPieces = new AntdUI.Button();
            this.inputPieces = new AntdUI.Input();
            this.labelPieces = new AntdUI.Label();
            this.inputItem = new AntdUI.Input();
            this.labelRunStatus = new AntdUI.Label();
            this.inputRunStatus = new AntdUI.Input();
            this.buttonRunStatus = new AntdUI.Button();
            this.inputAlarm = new AntdUI.Input();
            this.labelAlarm = new AntdUI.Label();
            this.buttonAlarm = new AntdUI.Button();
            this.inputRunTime = new AntdUI.Input();
            this.labelRunTime = new AntdUI.Label();
            this.buttonRunTime = new AntdUI.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.inputPositionZ = new AntdUI.Input();
            this.inputPositionY = new AntdUI.Input();
            this.inputPositionX = new AntdUI.Input();
            this.labelPositionZ = new System.Windows.Forms.Label();
            this.labelPositionY = new System.Windows.Forms.Label();
            this.labelPositionX = new System.Windows.Forms.Label();
            this.groupBoxSystemParameter = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBoxCommunication.SuspendLayout();
            this.groupBoxPieces.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBoxSystemParameter.SuspendLayout();
            this.SuspendLayout();
            // 
            // inputIPAddress
            // 
            this.inputIPAddress.Location = new System.Drawing.Point(106, 35);
            this.inputIPAddress.Name = "inputIPAddress";
            this.inputIPAddress.Size = new System.Drawing.Size(230, 40);
            this.inputIPAddress.TabIndex = 0;
            this.inputIPAddress.Text = "192.168.3.6";
            this.inputIPAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelIPAddress
            // 
            this.labelIPAddress.Location = new System.Drawing.Point(17, 38);
            this.labelIPAddress.Name = "labelIPAddress";
            this.labelIPAddress.Size = new System.Drawing.Size(87, 35);
            this.labelIPAddress.TabIndex = 1;
            this.labelIPAddress.Text = "IP 地址";
            this.labelIPAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSystemType
            // 
            this.labelSystemType.Location = new System.Drawing.Point(17, 95);
            this.labelSystemType.Name = "labelSystemType";
            this.labelSystemType.Size = new System.Drawing.Size(87, 35);
            this.labelSystemType.TabIndex = 2;
            this.labelSystemType.Text = "NC 类型";
            this.labelSystemType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonConnect
            // 
            this.buttonConnect.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(169)))), ((int)(((byte)(244)))));
            this.buttonConnect.Location = new System.Drawing.Point(354, 40);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(95, 35);
            this.buttonConnect.TabIndex = 4;
            this.buttonConnect.Text = "连接";
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelItem
            // 
            this.labelItem.Location = new System.Drawing.Point(15, 37);
            this.labelItem.Name = "labelItem";
            this.labelItem.Size = new System.Drawing.Size(100, 35);
            this.labelItem.TabIndex = 7;
            this.labelItem.Text = "参数编号";
            this.labelItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxCommunication
            // 
            this.groupBoxCommunication.Controls.Add(this.dropdownNCType);
            this.groupBoxCommunication.Controls.Add(this.labelIPAddress);
            this.groupBoxCommunication.Controls.Add(this.inputIPAddress);
            this.groupBoxCommunication.Controls.Add(this.labelSystemType);
            this.groupBoxCommunication.Controls.Add(this.buttonConnect);
            this.groupBoxCommunication.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBoxCommunication.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCommunication.Name = "groupBoxCommunication";
            this.groupBoxCommunication.Size = new System.Drawing.Size(455, 143);
            this.groupBoxCommunication.TabIndex = 8;
            this.groupBoxCommunication.TabStop = false;
            this.groupBoxCommunication.Text = "NC通讯";
            // 
            // dropdownNCType
            // 
            this.dropdownNCType.Location = new System.Drawing.Point(106, 90);
            this.dropdownNCType.Name = "dropdownNCType";
            this.dropdownNCType.Size = new System.Drawing.Size(230, 40);
            this.dropdownNCType.TabIndex = 20;
            this.dropdownNCType.Text = "EZNC_SYS_MELDAS800L";
            // 
            // groupBoxPieces
            // 
            this.groupBoxPieces.Controls.Add(this.buttonPieces);
            this.groupBoxPieces.Controls.Add(this.inputPieces);
            this.groupBoxPieces.Controls.Add(this.labelPieces);
            this.groupBoxPieces.Controls.Add(this.inputItem);
            this.groupBoxPieces.Controls.Add(this.labelItem);
            this.groupBoxPieces.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBoxPieces.Location = new System.Drawing.Point(12, 176);
            this.groupBoxPieces.Name = "groupBoxPieces";
            this.groupBoxPieces.Size = new System.Drawing.Size(455, 139);
            this.groupBoxPieces.TabIndex = 9;
            this.groupBoxPieces.TabStop = false;
            this.groupBoxPieces.Text = "获取参数";
            // 
            // buttonPieces
            // 
            this.buttonPieces.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(169)))), ((int)(((byte)(244)))));
            this.buttonPieces.Location = new System.Drawing.Point(354, 42);
            this.buttonPieces.Name = "buttonPieces";
            this.buttonPieces.Size = new System.Drawing.Size(95, 35);
            this.buttonPieces.TabIndex = 11;
            this.buttonPieces.Text = "执行";
            this.buttonPieces.Click += new System.EventHandler(this.buttonPieces_Click);
            // 
            // inputPieces
            // 
            this.inputPieces.Location = new System.Drawing.Point(106, 87);
            this.inputPieces.Name = "inputPieces";
            this.inputPieces.Size = new System.Drawing.Size(230, 40);
            this.inputPieces.TabIndex = 10;
            this.inputPieces.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelPieces
            // 
            this.labelPieces.Location = new System.Drawing.Point(15, 87);
            this.labelPieces.Name = "labelPieces";
            this.labelPieces.Size = new System.Drawing.Size(100, 35);
            this.labelPieces.TabIndex = 9;
            this.labelPieces.Text = "加工件数";
            this.labelPieces.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // inputItem
            // 
            this.inputItem.Location = new System.Drawing.Point(106, 37);
            this.inputItem.Name = "inputItem";
            this.inputItem.Size = new System.Drawing.Size(230, 40);
            this.inputItem.TabIndex = 8;
            this.inputItem.Text = "8002";
            this.inputItem.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelRunStatus
            // 
            this.labelRunStatus.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelRunStatus.Location = new System.Drawing.Point(15, 29);
            this.labelRunStatus.Name = "labelRunStatus";
            this.labelRunStatus.Size = new System.Drawing.Size(100, 35);
            this.labelRunStatus.TabIndex = 0;
            this.labelRunStatus.Text = "运行状态";
            this.labelRunStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // inputRunStatus
            // 
            this.inputRunStatus.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputRunStatus.Location = new System.Drawing.Point(106, 27);
            this.inputRunStatus.Name = "inputRunStatus";
            this.inputRunStatus.Size = new System.Drawing.Size(230, 40);
            this.inputRunStatus.TabIndex = 10;
            this.inputRunStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // buttonRunStatus
            // 
            this.buttonRunStatus.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(169)))), ((int)(((byte)(244)))));
            this.buttonRunStatus.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRunStatus.Location = new System.Drawing.Point(354, 32);
            this.buttonRunStatus.Name = "buttonRunStatus";
            this.buttonRunStatus.Size = new System.Drawing.Size(95, 35);
            this.buttonRunStatus.TabIndex = 11;
            this.buttonRunStatus.Text = "执行";
            this.buttonRunStatus.Click += new System.EventHandler(this.buttonRunStatus_Click);
            // 
            // inputAlarm
            // 
            this.inputAlarm.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputAlarm.Location = new System.Drawing.Point(106, 82);
            this.inputAlarm.Name = "inputAlarm";
            this.inputAlarm.Size = new System.Drawing.Size(230, 40);
            this.inputAlarm.TabIndex = 12;
            this.inputAlarm.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelAlarm
            // 
            this.labelAlarm.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelAlarm.Location = new System.Drawing.Point(15, 85);
            this.labelAlarm.Name = "labelAlarm";
            this.labelAlarm.Size = new System.Drawing.Size(100, 35);
            this.labelAlarm.TabIndex = 13;
            this.labelAlarm.Text = "报警信息";
            this.labelAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonAlarm
            // 
            this.buttonAlarm.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(169)))), ((int)(((byte)(244)))));
            this.buttonAlarm.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonAlarm.Location = new System.Drawing.Point(354, 85);
            this.buttonAlarm.Name = "buttonAlarm";
            this.buttonAlarm.Size = new System.Drawing.Size(95, 35);
            this.buttonAlarm.TabIndex = 14;
            this.buttonAlarm.Text = "执行";
            this.buttonAlarm.Click += new System.EventHandler(this.buttonAlarm_Click);
            // 
            // inputRunTime
            // 
            this.inputRunTime.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputRunTime.Location = new System.Drawing.Point(106, 138);
            this.inputRunTime.Name = "inputRunTime";
            this.inputRunTime.Size = new System.Drawing.Size(230, 40);
            this.inputRunTime.TabIndex = 15;
            this.inputRunTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelRunTime
            // 
            this.labelRunTime.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelRunTime.Location = new System.Drawing.Point(15, 141);
            this.labelRunTime.Name = "labelRunTime";
            this.labelRunTime.Size = new System.Drawing.Size(100, 35);
            this.labelRunTime.TabIndex = 16;
            this.labelRunTime.Text = "运行时间";
            this.labelRunTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonRunTime
            // 
            this.buttonRunTime.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(169)))), ((int)(((byte)(244)))));
            this.buttonRunTime.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonRunTime.Location = new System.Drawing.Point(354, 141);
            this.buttonRunTime.Name = "buttonRunTime";
            this.buttonRunTime.Size = new System.Drawing.Size(95, 35);
            this.buttonRunTime.TabIndex = 17;
            this.buttonRunTime.Text = "执行";
            this.buttonRunTime.Click += new System.EventHandler(this.buttonRunTime_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.inputPositionZ);
            this.groupBox1.Controls.Add(this.inputPositionY);
            this.groupBox1.Controls.Add(this.inputPositionX);
            this.groupBox1.Controls.Add(this.labelPositionZ);
            this.groupBox1.Controls.Add(this.labelPositionY);
            this.groupBox1.Controls.Add(this.labelPositionX);
            this.groupBox1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(515, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(337, 437);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "当前位置";
            // 
            // inputPositionZ
            // 
            this.inputPositionZ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.inputPositionZ.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputPositionZ.Location = new System.Drawing.Point(177, 282);
            this.inputPositionZ.Name = "inputPositionZ";
            this.inputPositionZ.Size = new System.Drawing.Size(116, 116);
            this.inputPositionZ.TabIndex = 5;
            this.inputPositionZ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inputPositionY
            // 
            this.inputPositionY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.inputPositionY.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputPositionY.Location = new System.Drawing.Point(177, 157);
            this.inputPositionY.Name = "inputPositionY";
            this.inputPositionY.Size = new System.Drawing.Size(116, 116);
            this.inputPositionY.TabIndex = 4;
            this.inputPositionY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inputPositionX
            // 
            this.inputPositionX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.inputPositionX.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.inputPositionX.Location = new System.Drawing.Point(177, 24);
            this.inputPositionX.Name = "inputPositionX";
            this.inputPositionX.Size = new System.Drawing.Size(116, 116);
            this.inputPositionX.TabIndex = 3;
            this.inputPositionX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelPositionZ
            // 
            this.labelPositionZ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelPositionZ.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPositionZ.Location = new System.Drawing.Point(28, 290);
            this.labelPositionZ.Name = "labelPositionZ";
            this.labelPositionZ.Size = new System.Drawing.Size(100, 100);
            this.labelPositionZ.TabIndex = 2;
            this.labelPositionZ.Text = "Z";
            this.labelPositionZ.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelPositionY
            // 
            this.labelPositionY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelPositionY.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPositionY.Location = new System.Drawing.Point(28, 161);
            this.labelPositionY.Name = "labelPositionY";
            this.labelPositionY.Size = new System.Drawing.Size(100, 100);
            this.labelPositionY.TabIndex = 1;
            this.labelPositionY.Text = "Y";
            this.labelPositionY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelPositionX
            // 
            this.labelPositionX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelPositionX.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelPositionX.Location = new System.Drawing.Point(28, 32);
            this.labelPositionX.Name = "labelPositionX";
            this.labelPositionX.Size = new System.Drawing.Size(100, 100);
            this.labelPositionX.TabIndex = 0;
            this.labelPositionX.Text = "X";
            this.labelPositionX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxSystemParameter
            // 
            this.groupBoxSystemParameter.Controls.Add(this.inputRunStatus);
            this.groupBoxSystemParameter.Controls.Add(this.labelRunStatus);
            this.groupBoxSystemParameter.Controls.Add(this.buttonRunTime);
            this.groupBoxSystemParameter.Controls.Add(this.buttonRunStatus);
            this.groupBoxSystemParameter.Controls.Add(this.labelRunTime);
            this.groupBoxSystemParameter.Controls.Add(this.inputAlarm);
            this.groupBoxSystemParameter.Controls.Add(this.inputRunTime);
            this.groupBoxSystemParameter.Controls.Add(this.labelAlarm);
            this.groupBoxSystemParameter.Controls.Add(this.buttonAlarm);
            this.groupBoxSystemParameter.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBoxSystemParameter.Location = new System.Drawing.Point(12, 338);
            this.groupBoxSystemParameter.Name = "groupBoxSystemParameter";
            this.groupBoxSystemParameter.Size = new System.Drawing.Size(455, 195);
            this.groupBoxSystemParameter.TabIndex = 19;
            this.groupBoxSystemParameter.TabStop = false;
            this.groupBoxSystemParameter.Text = "系统参数";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(577, 491);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 20;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 568);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBoxSystemParameter);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxPieces);
            this.Controls.Add(this.groupBoxCommunication);
            this.Name = "FormMain";
            this.Text = "NC Device";
            this.groupBoxCommunication.ResumeLayout(false);
            this.groupBoxPieces.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBoxSystemParameter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input inputIPAddress;
        private AntdUI.Label labelIPAddress;
        private AntdUI.Label labelSystemType;
        private AntdUI.Button buttonConnect;
        private System.Windows.Forms.Timer timer1;
        private AntdUI.Label labelItem;
        private System.Windows.Forms.GroupBox groupBoxCommunication;
        private System.Windows.Forms.GroupBox groupBoxPieces;
        private AntdUI.Input inputItem;
        private AntdUI.Label labelPieces;
        private AntdUI.Input inputPieces;
        private AntdUI.Button buttonPieces;
        private AntdUI.Label labelRunStatus;
        private AntdUI.Input inputRunStatus;
        private AntdUI.Button buttonRunStatus;
        private AntdUI.Input inputAlarm;
        private AntdUI.Label labelAlarm;
        private AntdUI.Button buttonAlarm;
        private AntdUI.Input inputRunTime;
        private AntdUI.Label labelRunTime;
        private AntdUI.Button buttonRunTime;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelPositionY;
        private System.Windows.Forms.Label labelPositionX;
        private System.Windows.Forms.Label labelPositionZ;
        private AntdUI.Input inputPositionX;
        private AntdUI.Input inputPositionZ;
        private AntdUI.Input inputPositionY;
        private System.Windows.Forms.GroupBox groupBoxSystemParameter;
        private AntdUI.Dropdown dropdownNCType;
        private System.Windows.Forms.Button button1;
    }
}

