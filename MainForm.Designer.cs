namespace _2022245132_LeeShinBeom_Winprog_Final
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblMonthlyIncome = new System.Windows.Forms.Label();
            this.lblRegularTotal = new System.Windows.Forms.Label();
            this.lblLivingBudget = new System.Windows.Forms.Label();
            this.lblTotalEatingOutBudget = new System.Windows.Forms.Label();
            this.lblExpenseTotal = new System.Windows.Forms.Label();
            this.lblRemainingEatingOut = new System.Windows.Forms.Label();
            this.lblRemainingLivingBudget = new System.Windows.Forms.Label();
            this.lblDailyAvailable = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.progressBudget = new System.Windows.Forms.ProgressBar();
            this.lblUsageRate = new System.Windows.Forms.Label();
            this.lblMonthProgress = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblProgressTitle = new System.Windows.Forms.Label();
            this.btnManageBudget = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.사용방법ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.Location = new System.Drawing.Point(0, 48);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(994, 133);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "월 예산 자동 관리 프로그램";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDailyAvailable);
            this.groupBox1.Controls.Add(this.lblRemainingLivingBudget);
            this.groupBox1.Controls.Add(this.lblRemainingEatingOut);
            this.groupBox1.Controls.Add(this.lblExpenseTotal);
            this.groupBox1.Controls.Add(this.lblTotalEatingOutBudget);
            this.groupBox1.Controls.Add(this.lblLivingBudget);
            this.groupBox1.Controls.Add(this.lblRegularTotal);
            this.groupBox1.Controls.Add(this.lblMonthlyIncome);
            this.groupBox1.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(120, 180);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(760, 300);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "이번 달 예산 요약";
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.AutoSize = true;
            this.lblMonthlyIncome.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMonthlyIncome.Location = new System.Drawing.Point(30, 35);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(178, 29);
            this.lblMonthlyIncome.TabIndex = 0;
            this.lblMonthlyIncome.Text = "이번 달 수입";
            this.lblMonthlyIncome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRegularTotal
            // 
            this.lblRegularTotal.AutoSize = true;
            this.lblRegularTotal.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRegularTotal.Location = new System.Drawing.Point(30, 65);
            this.lblRegularTotal.Name = "lblRegularTotal";
            this.lblRegularTotal.Size = new System.Drawing.Size(207, 29);
            this.lblRegularTotal.TabIndex = 1;
            this.lblRegularTotal.Text = "정기 지출 합계";
            this.lblRegularTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLivingBudget
            // 
            this.lblLivingBudget.AutoSize = true;
            this.lblLivingBudget.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLivingBudget.Location = new System.Drawing.Point(30, 95);
            this.lblLivingBudget.Name = "lblLivingBudget";
            this.lblLivingBudget.Size = new System.Drawing.Size(207, 29);
            this.lblLivingBudget.TabIndex = 2;
            this.lblLivingBudget.Text = "생활 가용 예산";
            this.lblLivingBudget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalEatingOutBudget
            // 
            this.lblTotalEatingOutBudget.AutoSize = true;
            this.lblTotalEatingOutBudget.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTotalEatingOutBudget.Location = new System.Drawing.Point(30, 125);
            this.lblTotalEatingOutBudget.Name = "lblTotalEatingOutBudget";
            this.lblTotalEatingOutBudget.Size = new System.Drawing.Size(236, 29);
            this.lblTotalEatingOutBudget.TabIndex = 3;
            this.lblTotalEatingOutBudget.Text = "전체 예상 외식비";
            this.lblTotalEatingOutBudget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpenseTotal
            // 
            this.lblExpenseTotal.AutoSize = true;
            this.lblExpenseTotal.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTotal.Location = new System.Drawing.Point(30, 155);
            this.lblExpenseTotal.Name = "lblExpenseTotal";
            this.lblExpenseTotal.Size = new System.Drawing.Size(265, 29);
            this.lblExpenseTotal.TabIndex = 4;
            this.lblExpenseTotal.Text = "현재까지 실제 소비";
            this.lblExpenseTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingEatingOut
            // 
            this.lblRemainingEatingOut.AutoSize = true;
            this.lblRemainingEatingOut.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRemainingEatingOut.Location = new System.Drawing.Point(30, 185);
            this.lblRemainingEatingOut.Name = "lblRemainingEatingOut";
            this.lblRemainingEatingOut.Size = new System.Drawing.Size(275, 29);
            this.lblRemainingEatingOut.TabIndex = 5;
            this.lblRemainingEatingOut.Text = "남은 외식 예정 예산";
            this.lblRemainingEatingOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemainingLivingBudget
            // 
            this.lblRemainingLivingBudget.AutoSize = true;
            this.lblRemainingLivingBudget.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRemainingLivingBudget.Location = new System.Drawing.Point(30, 215);
            this.lblRemainingLivingBudget.Name = "lblRemainingLivingBudget";
            this.lblRemainingLivingBudget.Size = new System.Drawing.Size(207, 29);
            this.lblRemainingLivingBudget.TabIndex = 6;
            this.lblRemainingLivingBudget.Text = "남은 생활 예산";
            this.lblRemainingLivingBudget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDailyAvailable
            // 
            this.lblDailyAvailable.AutoSize = true;
            this.lblDailyAvailable.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblDailyAvailable.Location = new System.Drawing.Point(30, 245);
            this.lblDailyAvailable.Name = "lblDailyAvailable";
            this.lblDailyAvailable.Size = new System.Drawing.Size(275, 29);
            this.lblDailyAvailable.TabIndex = 7;
            this.lblDailyAvailable.Text = "하루 사용 가능 금액";
            this.lblDailyAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblProgressTitle);
            this.groupBox2.Controls.Add(this.lblStatus);
            this.groupBox2.Controls.Add(this.lblMonthProgress);
            this.groupBox2.Controls.Add(this.lblUsageRate);
            this.groupBox2.Controls.Add(this.progressBudget);
            this.groupBox2.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(120, 510);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(760, 220);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "예산 상태";
            // 
            // progressBudget
            // 
            this.progressBudget.Location = new System.Drawing.Point(30, 70);
            this.progressBudget.Name = "progressBudget";
            this.progressBudget.Size = new System.Drawing.Size(680, 25);
            this.progressBudget.TabIndex = 0;
            // 
            // lblUsageRate
            // 
            this.lblUsageRate.AutoSize = true;
            this.lblUsageRate.Font = new System.Drawing.Font("굴림", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblUsageRate.Location = new System.Drawing.Point(30, 110);
            this.lblUsageRate.Name = "lblUsageRate";
            this.lblUsageRate.Size = new System.Drawing.Size(298, 29);
            this.lblUsageRate.TabIndex = 1;
            this.lblUsageRate.Text = "가용 예산 사용률: 0%";
            // 
            // lblMonthProgress
            // 
            this.lblMonthProgress.AutoSize = true;
            this.lblMonthProgress.Location = new System.Drawing.Point(30, 140);
            this.lblMonthProgress.Name = "lblMonthProgress";
            this.lblMonthProgress.Size = new System.Drawing.Size(356, 29);
            this.lblMonthProgress.TabIndex = 2;
            this.lblMonthProgress.Text = "오늘까지 권장 소비율: 0%";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(30, 170);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(680, 30);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "상태: ";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressTitle
            // 
            this.lblProgressTitle.AutoSize = true;
            this.lblProgressTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblProgressTitle.Location = new System.Drawing.Point(512, 37);
            this.lblProgressTitle.Name = "lblProgressTitle";
            this.lblProgressTitle.Size = new System.Drawing.Size(198, 32);
            this.lblProgressTitle.TabIndex = 5;
            this.lblProgressTitle.Text = "가용 예산 사용률";
            // 
            // btnManageBudget
            // 
            this.btnManageBudget.AutoSize = true;
            this.btnManageBudget.Location = new System.Drawing.Point(200, 760);
            this.btnManageBudget.Name = "btnManageBudget";
            this.btnManageBudget.Size = new System.Drawing.Size(180, 50);
            this.btnManageBudget.TabIndex = 3;
            this.btnManageBudget.Text = "월 예산 관리";
            this.btnManageBudget.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.Location = new System.Drawing.Point(410, 760);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 50);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "지출 추가";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            this.btnLoad.AutoSize = true;
            this.btnLoad.Location = new System.Drawing.Point(620, 760);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(180, 50);
            this.btnLoad.TabIndex = 5;
            this.btnLoad.Text = "소비 기록";
            this.btnLoad.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(994, 48);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.사용방법ToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(106, 44);
            this.toolStripMenuItem1.Text = "도움말";
            // 
            // 사용방법ToolStripMenuItem
            // 
            this.사용방법ToolStripMenuItem.Name = "사용방법ToolStripMenuItem";
            this.사용방법ToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.사용방법ToolStripMenuItem.Text = "사용방법";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(994, 869);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnManageBudget);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "월 예산 자동 관리 프로그램";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblMonthlyIncome;
        private System.Windows.Forms.Label lblDailyAvailable;
        private System.Windows.Forms.Label lblRemainingLivingBudget;
        private System.Windows.Forms.Label lblRemainingEatingOut;
        private System.Windows.Forms.Label lblExpenseTotal;
        private System.Windows.Forms.Label lblTotalEatingOutBudget;
        private System.Windows.Forms.Label lblLivingBudget;
        private System.Windows.Forms.Label lblRegularTotal;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblMonthProgress;
        private System.Windows.Forms.Label lblUsageRate;
        private System.Windows.Forms.ProgressBar progressBudget;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblProgressTitle;
        private System.Windows.Forms.Button btnManageBudget;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 사용방법ToolStripMenuItem;
    }
}