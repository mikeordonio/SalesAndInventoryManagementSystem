namespace SalesSystem
{
    partial class ManagerHome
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCategories = new System.Windows.Forms.PictureBox();
            this.logoutBtn = new System.Windows.Forms.PictureBox();
            this.inventoryBtn = new System.Windows.Forms.PictureBox();
            this.salesBtn = new System.Windows.Forms.PictureBox();
            this.dashBtn = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoutBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dashBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Transparent;
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Location = new System.Drawing.Point(236, 35);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(821, 639);
            this.panelMain.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Montserrat", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(662, 78);
            this.label1.TabIndex = 26;
            this.label1.Text = "Welcome Manager!";
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.Transparent;
            this.btnCategories.BackgroundImage = global::SalesSystem.Properties.Resources.categories;
            this.btnCategories.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCategories.Location = new System.Drawing.Point(30, 295);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(162, 46);
            this.btnCategories.TabIndex = 25;
            this.btnCategories.TabStop = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // logoutBtn
            // 
            this.logoutBtn.BackColor = System.Drawing.Color.Transparent;
            this.logoutBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture5;
            this.logoutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logoutBtn.Location = new System.Drawing.Point(30, 605);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(162, 49);
            this.logoutBtn.TabIndex = 24;
            this.logoutBtn.TabStop = false;
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            // 
            // inventoryBtn
            // 
            this.inventoryBtn.BackColor = System.Drawing.Color.Transparent;
            this.inventoryBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture3;
            this.inventoryBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.inventoryBtn.Location = new System.Drawing.Point(30, 243);
            this.inventoryBtn.Name = "inventoryBtn";
            this.inventoryBtn.Size = new System.Drawing.Size(162, 46);
            this.inventoryBtn.TabIndex = 22;
            this.inventoryBtn.TabStop = false;
            this.inventoryBtn.Click += new System.EventHandler(this.inventoryBtn_Click);
            // 
            // salesBtn
            // 
            this.salesBtn.BackColor = System.Drawing.Color.Transparent;
            this.salesBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture2;
            this.salesBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.salesBtn.Location = new System.Drawing.Point(30, 193);
            this.salesBtn.Name = "salesBtn";
            this.salesBtn.Size = new System.Drawing.Size(162, 44);
            this.salesBtn.TabIndex = 21;
            this.salesBtn.TabStop = false;
            this.salesBtn.Click += new System.EventHandler(this.salesBtn_Click);
            // 
            // dashBtn
            // 
            this.dashBtn.BackColor = System.Drawing.Color.Transparent;
            this.dashBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture1;
            this.dashBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.dashBtn.Location = new System.Drawing.Point(30, 140);
            this.dashBtn.Name = "dashBtn";
            this.dashBtn.Size = new System.Drawing.Size(162, 47);
            this.dashBtn.TabIndex = 20;
            this.dashBtn.TabStop = false;
            this.dashBtn.Click += new System.EventHandler(this.dashBtn_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Image = global::SalesSystem.Properties.Resources.icons8_close_60;
            this.btnClose.Location = new System.Drawing.Point(1027, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 13;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ManagerHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(46)))), ((int)(((byte)(51)))));
            this.BackgroundImage = global::SalesSystem.Properties.Resources._10;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1058, 700);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.logoutBtn);
            this.Controls.Add(this.dashBtn);
            this.Controls.Add(this.salesBtn);
            this.Controls.Add(this.inventoryBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ManagerHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageHome";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoutBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dashBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.PictureBox btnCategories;
        private System.Windows.Forms.PictureBox logoutBtn;
        private System.Windows.Forms.PictureBox inventoryBtn;
        private System.Windows.Forms.PictureBox salesBtn;
        private System.Windows.Forms.PictureBox dashBtn;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.Label label1;
    }
}