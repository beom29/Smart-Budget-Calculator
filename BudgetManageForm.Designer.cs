namespace _2022245132_LeeShinBeom_Winprog_Final
{
    partial class BudgetManageForm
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
            this.tabManage = new System.Windows.Forms.TabControl();
            this.tabPageMonthlySetting = new System.Windows.Forms.TabPage();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSaveMonthlySetting = new System.Windows.Forms.Button();
            this.chkSun = new System.Windows.Forms.CheckBox();
            this.chkSat = new System.Windows.Forms.CheckBox();
            this.chkFri = new System.Windows.Forms.CheckBox();
            this.chkThu = new System.Windows.Forms.CheckBox();
            this.chkWed = new System.Windows.Forms.CheckBox();
            this.chkTue = new System.Windows.Forms.CheckBox();
            this.chkMon = new System.Windows.Forms.CheckBox();
            this.numEatingOutBudget = new System.Windows.Forms.NumericUpDown();
            this.numMonthlyIncome = new System.Windows.Forms.NumericUpDown();
            this.numMonth = new System.Windows.Forms.NumericUpDown();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageRegularExpense = new System.Windows.Forms.TabPage();
            this.btnUpdateRegular = new System.Windows.Forms.Button();
            this.btnDeleteRegular = new System.Windows.Forms.Button();
            this.btnAddRegular = new System.Windows.Forms.Button();
            this.dgvRegularExpenses = new System.Windows.Forms.DataGridView();
            this.rdoTotalAmount = new System.Windows.Forms.RadioButton();
            this.rdoMonthlyAmount = new System.Windows.Forms.RadioButton();
            this.label12 = new System.Windows.Forms.Label();
            this.txtRegularName = new System.Windows.Forms.TextBox();
            this.numRegularAmount = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.numEndMonth = new System.Windows.Forms.NumericUpDown();
            this.numStartMonth = new System.Windows.Forms.NumericUpDown();
            this.numEndYear = new System.Windows.Forms.NumericUpDown();
            this.numStartYear = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPageExcludedDate = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpExcludedDate = new System.Windows.Forms.DateTimePicker();
            this.btnDeleteExcludedDate = new System.Windows.Forms.Button();
            this.chkUseExcludedDates = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtExcludedReason = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.btnAddExcludedDate = new System.Windows.Forms.Button();
            this.dgvExcludedDates = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.도움말ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.설명ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip3 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tabManage.SuspendLayout();
            this.tabPageMonthlySetting.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEatingOutBudget)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonthlyIncome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            this.tabPageRegularExpense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegularExpenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRegularAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEndMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEndYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartYear)).BeginInit();
            this.tabPageExcludedDate.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExcludedDates)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.menuStrip3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabManage
            // 
            this.tabManage.Controls.Add(this.tabPageMonthlySetting);
            this.tabManage.Controls.Add(this.tabPageRegularExpense);
            this.tabManage.Controls.Add(this.tabPageExcludedDate);
            this.tabManage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabManage.Location = new System.Drawing.Point(0, 0);
            this.tabManage.Name = "tabManage";
            this.tabManage.SelectedIndex = 0;
            this.tabManage.Size = new System.Drawing.Size(1187, 929);
            this.tabManage.TabIndex = 0;
            // 
            // tabPageMonthlySetting
            // 
            this.tabPageMonthlySetting.Controls.Add(this.menuStrip2);
            this.tabPageMonthlySetting.Controls.Add(this.btnSaveMonthlySetting);
            this.tabPageMonthlySetting.Controls.Add(this.chkSun);
            this.tabPageMonthlySetting.Controls.Add(this.chkSat);
            this.tabPageMonthlySetting.Controls.Add(this.chkFri);
            this.tabPageMonthlySetting.Controls.Add(this.chkThu);
            this.tabPageMonthlySetting.Controls.Add(this.chkWed);
            this.tabPageMonthlySetting.Controls.Add(this.chkTue);
            this.tabPageMonthlySetting.Controls.Add(this.chkMon);
            this.tabPageMonthlySetting.Controls.Add(this.numEatingOutBudget);
            this.tabPageMonthlySetting.Controls.Add(this.numMonthlyIncome);
            this.tabPageMonthlySetting.Controls.Add(this.numMonth);
            this.tabPageMonthlySetting.Controls.Add(this.numYear);
            this.tabPageMonthlySetting.Controls.Add(this.label5);
            this.tabPageMonthlySetting.Controls.Add(this.label4);
            this.tabPageMonthlySetting.Controls.Add(this.label3);
            this.tabPageMonthlySetting.Controls.Add(this.label2);
            this.tabPageMonthlySetting.Controls.Add(this.label1);
            this.tabPageMonthlySetting.Location = new System.Drawing.Point(8, 39);
            this.tabPageMonthlySetting.Name = "tabPageMonthlySetting";
            this.tabPageMonthlySetting.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMonthlySetting.Size = new System.Drawing.Size(1171, 984);
            this.tabPageMonthlySetting.TabIndex = 0;
            this.tabPageMonthlySetting.Text = "월 설정";
            this.tabPageMonthlySetting.UseVisualStyleBackColor = true;
            // 
            // menuStrip2
            // 
            this.menuStrip2.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip2.Location = new System.Drawing.Point(3, 3);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1165, 40);
            this.menuStrip2.TabIndex = 17;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(130, 36);
            this.toolStripMenuItem1.Text = "사용방법";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(195, 44);
            this.toolStripMenuItem2.Text = "설명";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // btnSaveMonthlySetting
            // 
            this.btnSaveMonthlySetting.AutoSize = true;
            this.btnSaveMonthlySetting.Location = new System.Drawing.Point(36, 412);
            this.btnSaveMonthlySetting.Name = "btnSaveMonthlySetting";
            this.btnSaveMonthlySetting.Size = new System.Drawing.Size(498, 72);
            this.btnSaveMonthlySetting.TabIndex = 16;
            this.btnSaveMonthlySetting.Text = "월 설정 저장";
            this.btnSaveMonthlySetting.UseVisualStyleBackColor = true;
            // 
            // chkSun
            // 
            this.chkSun.AutoSize = true;
            this.chkSun.Location = new System.Drawing.Point(468, 358);
            this.chkSun.Name = "chkSun";
            this.chkSun.Size = new System.Drawing.Size(66, 28);
            this.chkSun.TabIndex = 15;
            this.chkSun.Text = "일";
            this.chkSun.UseVisualStyleBackColor = true;
            // 
            // chkSat
            // 
            this.chkSat.AutoSize = true;
            this.chkSat.Location = new System.Drawing.Point(396, 358);
            this.chkSat.Name = "chkSat";
            this.chkSat.Size = new System.Drawing.Size(66, 28);
            this.chkSat.TabIndex = 14;
            this.chkSat.Text = "토";
            this.chkSat.UseVisualStyleBackColor = true;
            // 
            // chkFri
            // 
            this.chkFri.AutoSize = true;
            this.chkFri.Location = new System.Drawing.Point(324, 358);
            this.chkFri.Name = "chkFri";
            this.chkFri.Size = new System.Drawing.Size(66, 28);
            this.chkFri.TabIndex = 13;
            this.chkFri.Text = "금";
            this.chkFri.UseVisualStyleBackColor = true;
            // 
            // chkThu
            // 
            this.chkThu.AutoSize = true;
            this.chkThu.Location = new System.Drawing.Point(252, 358);
            this.chkThu.Name = "chkThu";
            this.chkThu.Size = new System.Drawing.Size(66, 28);
            this.chkThu.TabIndex = 12;
            this.chkThu.Text = "목";
            this.chkThu.UseVisualStyleBackColor = true;
            // 
            // chkWed
            // 
            this.chkWed.AutoSize = true;
            this.chkWed.Location = new System.Drawing.Point(180, 358);
            this.chkWed.Name = "chkWed";
            this.chkWed.Size = new System.Drawing.Size(66, 28);
            this.chkWed.TabIndex = 11;
            this.chkWed.Text = "수";
            this.chkWed.UseVisualStyleBackColor = true;
            // 
            // chkTue
            // 
            this.chkTue.AutoSize = true;
            this.chkTue.Location = new System.Drawing.Point(108, 358);
            this.chkTue.Name = "chkTue";
            this.chkTue.Size = new System.Drawing.Size(66, 28);
            this.chkTue.TabIndex = 10;
            this.chkTue.Text = "화";
            this.chkTue.UseVisualStyleBackColor = true;
            // 
            // chkMon
            // 
            this.chkMon.AutoSize = true;
            this.chkMon.Location = new System.Drawing.Point(36, 358);
            this.chkMon.Name = "chkMon";
            this.chkMon.Size = new System.Drawing.Size(66, 28);
            this.chkMon.TabIndex = 9;
            this.chkMon.Text = "월";
            this.chkMon.UseVisualStyleBackColor = true;
            // 
            // numEatingOutBudget
            // 
            this.numEatingOutBudget.Location = new System.Drawing.Point(309, 190);
            this.numEatingOutBudget.Name = "numEatingOutBudget";
            this.numEatingOutBudget.Size = new System.Drawing.Size(120, 35);
            this.numEatingOutBudget.TabIndex = 8;
            this.numEatingOutBudget.ThousandsSeparator = true;
            // 
            // numMonthlyIncome
            // 
            this.numMonthlyIncome.Location = new System.Drawing.Point(309, 150);
            this.numMonthlyIncome.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numMonthlyIncome.Name = "numMonthlyIncome";
            this.numMonthlyIncome.Size = new System.Drawing.Size(120, 35);
            this.numMonthlyIncome.TabIndex = 7;
            this.numMonthlyIncome.ThousandsSeparator = true;
            // 
            // numMonth
            // 
            this.numMonth.Location = new System.Drawing.Point(309, 110);
            this.numMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMonth.Name = "numMonth";
            this.numMonth.Size = new System.Drawing.Size(120, 35);
            this.numMonth.TabIndex = 6;
            this.numMonth.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // numYear
            // 
            this.numYear.Location = new System.Drawing.Point(309, 70);
            this.numYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numYear.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(120, 35);
            this.numYear.TabIndex = 5;
            this.numYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(32, 305);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "외식 요일";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(271, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "고정 외식 1회 예상 금액";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "이번 달 수입:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "월:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "연도:";
            // 
            // tabPageRegularExpense
            // 
            this.tabPageRegularExpense.Controls.Add(this.groupBox2);
            this.tabPageRegularExpense.Controls.Add(this.menuStrip3);
            this.tabPageRegularExpense.Controls.Add(this.dgvRegularExpenses);
            this.tabPageRegularExpense.Location = new System.Drawing.Point(8, 39);
            this.tabPageRegularExpense.Name = "tabPageRegularExpense";
            this.tabPageRegularExpense.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRegularExpense.Size = new System.Drawing.Size(1171, 882);
            this.tabPageRegularExpense.TabIndex = 1;
            this.tabPageRegularExpense.Text = "정기 지출";
            this.tabPageRegularExpense.UseVisualStyleBackColor = true;
            // 
            // btnUpdateRegular
            // 
            this.btnUpdateRegular.AutoSize = true;
            this.btnUpdateRegular.Location = new System.Drawing.Point(452, 397);
            this.btnUpdateRegular.Name = "btnUpdateRegular";
            this.btnUpdateRegular.Size = new System.Drawing.Size(75, 35);
            this.btnUpdateRegular.TabIndex = 22;
            this.btnUpdateRegular.Text = "수정";
            this.btnUpdateRegular.UseVisualStyleBackColor = true;
            // 
            // btnDeleteRegular
            // 
            this.btnDeleteRegular.AutoSize = true;
            this.btnDeleteRegular.Location = new System.Drawing.Point(562, 397);
            this.btnDeleteRegular.Name = "btnDeleteRegular";
            this.btnDeleteRegular.Size = new System.Drawing.Size(75, 35);
            this.btnDeleteRegular.TabIndex = 21;
            this.btnDeleteRegular.Text = "삭제";
            this.btnDeleteRegular.UseVisualStyleBackColor = true;
            // 
            // btnAddRegular
            // 
            this.btnAddRegular.AutoSize = true;
            this.btnAddRegular.Location = new System.Drawing.Point(342, 397);
            this.btnAddRegular.Name = "btnAddRegular";
            this.btnAddRegular.Size = new System.Drawing.Size(75, 35);
            this.btnAddRegular.TabIndex = 20;
            this.btnAddRegular.Text = "추가";
            this.btnAddRegular.UseVisualStyleBackColor = true;
            // 
            // dgvRegularExpenses
            // 
            this.dgvRegularExpenses.AllowUserToAddRows = false;
            this.dgvRegularExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRegularExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegularExpenses.Location = new System.Drawing.Point(24, 77);
            this.dgvRegularExpenses.Name = "dgvRegularExpenses";
            this.dgvRegularExpenses.ReadOnly = true;
            this.dgvRegularExpenses.RowHeadersWidth = 82;
            this.dgvRegularExpenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRegularExpenses.Size = new System.Drawing.Size(1084, 254);
            this.dgvRegularExpenses.TabIndex = 19;
            // 
            // rdoTotalAmount
            // 
            this.rdoTotalAmount.AutoSize = true;
            this.rdoTotalAmount.Location = new System.Drawing.Point(346, 331);
            this.rdoTotalAmount.Name = "rdoTotalAmount";
            this.rdoTotalAmount.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoTotalAmount.Size = new System.Drawing.Size(201, 28);
            this.rdoTotalAmount.TabIndex = 18;
            this.rdoTotalAmount.Text = "기간 전체 금액";
            this.rdoTotalAmount.UseVisualStyleBackColor = true;
            // 
            // rdoMonthlyAmount
            // 
            this.rdoMonthlyAmount.AutoSize = true;
            this.rdoMonthlyAmount.Checked = true;
            this.rdoMonthlyAmount.Location = new System.Drawing.Point(346, 297);
            this.rdoMonthlyAmount.Name = "rdoMonthlyAmount";
            this.rdoMonthlyAmount.Size = new System.Drawing.Size(145, 28);
            this.rdoMonthlyAmount.TabIndex = 17;
            this.rdoMonthlyAmount.TabStop = true;
            this.rdoMonthlyAmount.Text = "월별 금액";
            this.rdoMonthlyAmount.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(564, 198);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(34, 24);
            this.label12.TabIndex = 16;
            this.label12.Text = "원";
            // 
            // txtRegularName
            // 
            this.txtRegularName.Location = new System.Drawing.Point(438, 24);
            this.txtRegularName.Name = "txtRegularName";
            this.txtRegularName.Size = new System.Drawing.Size(335, 35);
            this.txtRegularName.TabIndex = 15;
            // 
            // numRegularAmount
            // 
            this.numRegularAmount.Location = new System.Drawing.Point(438, 187);
            this.numRegularAmount.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numRegularAmount.Name = "numRegularAmount";
            this.numRegularAmount.Size = new System.Drawing.Size(120, 35);
            this.numRegularAmount.TabIndex = 14;
            this.numRegularAmount.ThousandsSeparator = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(739, 127);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(34, 24);
            this.label15.TabIndex = 13;
            this.label15.Text = "월";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(739, 87);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(34, 24);
            this.label14.TabIndex = 12;
            this.label14.Text = "월";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(564, 127);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(34, 24);
            this.label13.TabIndex = 11;
            this.label13.Text = "년";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(564, 87);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 24);
            this.label11.TabIndex = 9;
            this.label11.Text = "년";
            // 
            // numEndMonth
            // 
            this.numEndMonth.Location = new System.Drawing.Point(613, 116);
            this.numEndMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numEndMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numEndMonth.Name = "numEndMonth";
            this.numEndMonth.Size = new System.Drawing.Size(120, 35);
            this.numEndMonth.TabIndex = 8;
            this.numEndMonth.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // numStartMonth
            // 
            this.numStartMonth.Location = new System.Drawing.Point(613, 76);
            this.numStartMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numStartMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numStartMonth.Name = "numStartMonth";
            this.numStartMonth.Size = new System.Drawing.Size(120, 35);
            this.numStartMonth.TabIndex = 7;
            this.numStartMonth.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // numEndYear
            // 
            this.numEndYear.Location = new System.Drawing.Point(438, 116);
            this.numEndYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numEndYear.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.numEndYear.Name = "numEndYear";
            this.numEndYear.Size = new System.Drawing.Size(120, 35);
            this.numEndYear.TabIndex = 6;
            this.numEndYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // numStartYear
            // 
            this.numStartYear.Location = new System.Drawing.Point(438, 76);
            this.numStartYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numStartYear.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.numStartYear.Name = "numStartYear";
            this.numStartYear.Size = new System.Drawing.Size(120, 35);
            this.numStartYear.TabIndex = 5;
            this.numStartYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(342, 270);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 24);
            this.label10.TabIndex = 4;
            this.label10.Text = "금액 유형:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(342, 198);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 24);
            this.label9.TabIndex = 3;
            this.label9.Text = "금액:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(342, 127);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 24);
            this.label8.TabIndex = 2;
            this.label8.Text = "종료:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(342, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 24);
            this.label7.TabIndex = 1;
            this.label7.Text = "시작:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(342, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 24);
            this.label6.TabIndex = 0;
            this.label6.Text = "항목명:";
            // 
            // tabPageExcludedDate
            // 
            this.tabPageExcludedDate.Controls.Add(this.groupBox1);
            this.tabPageExcludedDate.Controls.Add(this.dgvExcludedDates);
            this.tabPageExcludedDate.Controls.Add(this.menuStrip1);
            this.tabPageExcludedDate.Location = new System.Drawing.Point(8, 39);
            this.tabPageExcludedDate.Name = "tabPageExcludedDate";
            this.tabPageExcludedDate.Size = new System.Drawing.Size(1171, 984);
            this.tabPageExcludedDate.TabIndex = 2;
            this.tabPageExcludedDate.Text = "외식 제외일";
            this.tabPageExcludedDate.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpExcludedDate);
            this.groupBox1.Controls.Add(this.btnDeleteExcludedDate);
            this.groupBox1.Controls.Add(this.chkUseExcludedDates);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txtExcludedReason);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.btnAddExcludedDate);
            this.groupBox1.Location = new System.Drawing.Point(20, 430);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1113, 348);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            // 
            // dtpExcludedDate
            // 
            this.dtpExcludedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExcludedDate.Location = new System.Drawing.Point(524, 125);
            this.dtpExcludedDate.Name = "dtpExcludedDate";
            this.dtpExcludedDate.Size = new System.Drawing.Size(200, 35);
            this.dtpExcludedDate.TabIndex = 4;
            // 
            // btnDeleteExcludedDate
            // 
            this.btnDeleteExcludedDate.AutoSize = true;
            this.btnDeleteExcludedDate.Location = new System.Drawing.Point(570, 265);
            this.btnDeleteExcludedDate.Name = "btnDeleteExcludedDate";
            this.btnDeleteExcludedDate.Size = new System.Drawing.Size(154, 34);
            this.btnDeleteExcludedDate.TabIndex = 7;
            this.btnDeleteExcludedDate.Text = "삭제";
            this.btnDeleteExcludedDate.UseVisualStyleBackColor = true;
            // 
            // chkUseExcludedDates
            // 
            this.chkUseExcludedDates.Location = new System.Drawing.Point(407, 72);
            this.chkUseExcludedDates.Name = "chkUseExcludedDates";
            this.chkUseExcludedDates.Size = new System.Drawing.Size(317, 34);
            this.chkUseExcludedDates.TabIndex = 0;
            this.chkUseExcludedDates.Text = "외식 제외일 적용";
            this.chkUseExcludedDates.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkUseExcludedDates.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(407, 132);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(90, 24);
            this.label16.TabIndex = 1;
            this.label16.Text = "제외일:";
            // 
            // txtExcludedReason
            // 
            this.txtExcludedReason.Location = new System.Drawing.Point(524, 167);
            this.txtExcludedReason.Name = "txtExcludedReason";
            this.txtExcludedReason.Size = new System.Drawing.Size(200, 35);
            this.txtExcludedReason.TabIndex = 5;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(407, 170);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(66, 24);
            this.label17.TabIndex = 2;
            this.label17.Text = "사유:";
            // 
            // btnAddExcludedDate
            // 
            this.btnAddExcludedDate.AutoSize = true;
            this.btnAddExcludedDate.Location = new System.Drawing.Point(411, 265);
            this.btnAddExcludedDate.Name = "btnAddExcludedDate";
            this.btnAddExcludedDate.Size = new System.Drawing.Size(154, 34);
            this.btnAddExcludedDate.TabIndex = 3;
            this.btnAddExcludedDate.Text = "추가";
            this.btnAddExcludedDate.UseVisualStyleBackColor = true;
            // 
            // dgvExcludedDates
            // 
            this.dgvExcludedDates.AllowUserToAddRows = false;
            this.dgvExcludedDates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExcludedDates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExcludedDates.Location = new System.Drawing.Point(20, 66);
            this.dgvExcludedDates.MultiSelect = false;
            this.dgvExcludedDates.Name = "dgvExcludedDates";
            this.dgvExcludedDates.ReadOnly = true;
            this.dgvExcludedDates.RowHeadersWidth = 82;
            this.dgvExcludedDates.RowTemplate.Height = 37;
            this.dgvExcludedDates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExcludedDates.Size = new System.Drawing.Size(1113, 316);
            this.dgvExcludedDates.TabIndex = 6;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.도움말ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1171, 40);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 도움말ToolStripMenuItem
            // 
            this.도움말ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.설명ToolStripMenuItem});
            this.도움말ToolStripMenuItem.Name = "도움말ToolStripMenuItem";
            this.도움말ToolStripMenuItem.Size = new System.Drawing.Size(130, 36);
            this.도움말ToolStripMenuItem.Text = "사용방법";
            // 
            // 설명ToolStripMenuItem
            // 
            this.설명ToolStripMenuItem.Name = "설명ToolStripMenuItem";
            this.설명ToolStripMenuItem.Size = new System.Drawing.Size(195, 44);
            this.설명ToolStripMenuItem.Text = "설명";
            this.설명ToolStripMenuItem.Click += new System.EventHandler(this.설명ToolStripMenuItem_Click);
            // 
            // menuStrip3
            // 
            this.menuStrip3.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip3.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem3});
            this.menuStrip3.Location = new System.Drawing.Point(3, 3);
            this.menuStrip3.Name = "menuStrip3";
            this.menuStrip3.Size = new System.Drawing.Size(1165, 40);
            this.menuStrip3.TabIndex = 23;
            this.menuStrip3.Text = "menuStrip3";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem4});
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(130, 38);
            this.toolStripMenuItem3.Text = "사용방법";
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(359, 44);
            this.toolStripMenuItem4.Text = "설명";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.numEndYear);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.btnUpdateRegular);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.btnDeleteRegular);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.btnAddRegular);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.rdoTotalAmount);
            this.groupBox2.Controls.Add(this.numStartYear);
            this.groupBox2.Controls.Add(this.rdoMonthlyAmount);
            this.groupBox2.Controls.Add(this.numStartMonth);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.numEndMonth);
            this.groupBox2.Controls.Add(this.txtRegularName);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.numRegularAmount);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Location = new System.Drawing.Point(24, 346);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1084, 460);
            this.groupBox2.TabIndex = 24;
            this.groupBox2.TabStop = false;
            // 
            // BudgetManageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1187, 929);
            this.Controls.Add(this.tabManage);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "BudgetManageForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "월 예산 관리";
            this.tabManage.ResumeLayout(false);
            this.tabPageMonthlySetting.ResumeLayout(false);
            this.tabPageMonthlySetting.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEatingOutBudget)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonthlyIncome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            this.tabPageRegularExpense.ResumeLayout(false);
            this.tabPageRegularExpense.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegularExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRegularAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEndMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEndYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStartYear)).EndInit();
            this.tabPageExcludedDate.ResumeLayout(false);
            this.tabPageExcludedDate.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExcludedDates)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.menuStrip3.ResumeLayout(false);
            this.menuStrip3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabManage;
        private System.Windows.Forms.TabPage tabPageMonthlySetting;
        private System.Windows.Forms.TabPage tabPageRegularExpense;
        private System.Windows.Forms.TabPage tabPageExcludedDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numEatingOutBudget;
        private System.Windows.Forms.NumericUpDown numMonthlyIncome;
        private System.Windows.Forms.NumericUpDown numMonth;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Button btnSaveMonthlySetting;
        private System.Windows.Forms.CheckBox chkSun;
        private System.Windows.Forms.CheckBox chkSat;
        private System.Windows.Forms.CheckBox chkFri;
        private System.Windows.Forms.CheckBox chkThu;
        private System.Windows.Forms.CheckBox chkWed;
        private System.Windows.Forms.CheckBox chkTue;
        private System.Windows.Forms.CheckBox chkMon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numRegularAmount;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numEndMonth;
        private System.Windows.Forms.NumericUpDown numStartMonth;
        private System.Windows.Forms.NumericUpDown numEndYear;
        private System.Windows.Forms.NumericUpDown numStartYear;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvRegularExpenses;
        private System.Windows.Forms.RadioButton rdoTotalAmount;
        private System.Windows.Forms.RadioButton rdoMonthlyAmount;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtRegularName;
        private System.Windows.Forms.Button btnUpdateRegular;
        private System.Windows.Forms.Button btnDeleteRegular;
        private System.Windows.Forms.Button btnAddRegular;
        private System.Windows.Forms.DataGridView dgvExcludedDates;
        private System.Windows.Forms.TextBox txtExcludedReason;
        private System.Windows.Forms.DateTimePicker dtpExcludedDate;
        private System.Windows.Forms.Button btnAddExcludedDate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox chkUseExcludedDates;
        private System.Windows.Forms.Button btnDeleteExcludedDate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 도움말ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 설명ToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.MenuStrip menuStrip3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}