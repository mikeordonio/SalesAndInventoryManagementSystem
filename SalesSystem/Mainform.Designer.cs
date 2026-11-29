namespace SalesSystem
{
    partial class MainformForm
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
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.dashBtn = new System.Windows.Forms.PictureBox();
            this.salesBtn = new System.Windows.Forms.PictureBox();
            this.inventoryBtn = new System.Windows.Forms.PictureBox();
            this.usersBtn = new System.Windows.Forms.PictureBox();
            this.logoutBtn = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCategories = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dashBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoutBtn)).BeginInit();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Image = global::SalesSystem.Properties.Resources.icons8_close_60;
            this.btnClose.Location = new System.Drawing.Point(1027, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 12;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dashBtn
            // 
            this.dashBtn.BackColor = System.Drawing.Color.Transparent;
            this.dashBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture1;
            this.dashBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.dashBtn.Location = new System.Drawing.Point(30, 140);
            this.dashBtn.Name = "dashBtn";
            this.dashBtn.Size = new System.Drawing.Size(162, 47);
            this.dashBtn.TabIndex = 13;
            this.dashBtn.TabStop = false;
            this.dashBtn.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // salesBtn
            // 
            this.salesBtn.BackColor = System.Drawing.Color.Transparent;
            this.salesBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture2;
            this.salesBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.salesBtn.Location = new System.Drawing.Point(30, 193);
            this.salesBtn.Name = "salesBtn";
            this.salesBtn.Size = new System.Drawing.Size(162, 44);
            this.salesBtn.TabIndex = 14;
            this.salesBtn.TabStop = false;
            this.salesBtn.Click += new System.EventHandler(this.pictureBox2_Click_1);
            // 
            // inventoryBtn
            // 
            this.inventoryBtn.BackColor = System.Drawing.Color.Transparent;
            this.inventoryBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture3;
            this.inventoryBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.inventoryBtn.Location = new System.Drawing.Point(30, 243);
            this.inventoryBtn.Name = "inventoryBtn";
            this.inventoryBtn.Size = new System.Drawing.Size(162, 46);
            this.inventoryBtn.TabIndex = 15;
            this.inventoryBtn.TabStop = false;
            this.inventoryBtn.Click += new System.EventHandler(this.pictureBox3_Click_1);
            // 
            // usersBtn
            // 
            this.usersBtn.BackColor = System.Drawing.Color.Transparent;
            this.usersBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture12;
            this.usersBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.usersBtn.Location = new System.Drawing.Point(30, 348);
            this.usersBtn.Name = "usersBtn";
            this.usersBtn.Size = new System.Drawing.Size(162, 49);
            this.usersBtn.TabIndex = 16;
            this.usersBtn.TabStop = false;
            this.usersBtn.Click += new System.EventHandler(this.pictureBox4_Click_1);
            // 
            // logoutBtn
            // 
            this.logoutBtn.BackColor = System.Drawing.Color.Transparent;
            this.logoutBtn.BackgroundImage = global::SalesSystem.Properties.Resources.Picture5;
            this.logoutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logoutBtn.Location = new System.Drawing.Point(30, 605);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(162, 49);
            this.logoutBtn.TabIndex = 17;
            this.logoutBtn.TabStop = false;
            this.logoutBtn.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Transparent;
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Location = new System.Drawing.Point(236, 35);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(819, 635);
            this.panelMain.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(192)))), ((int)(((byte)(194)))));
            this.label1.Font = new System.Drawing.Font("Montserrat", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(588, 78);
            this.label1.TabIndex = 27;
            this.label1.Text = "Welcome Admin!";
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.Transparent;
            this.btnCategories.BackgroundImage = global::SalesSystem.Properties.Resources.categories;
            this.btnCategories.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCategories.Location = new System.Drawing.Point(30, 295);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(162, 46);
            this.btnCategories.TabIndex = 19;
            this.btnCategories.TabStop = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // MainformForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(46)))), ((int)(((byte)(51)))));
            this.BackgroundImage = global::SalesSystem.Properties.Resources._10;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1058, 700);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.logoutBtn);
            this.Controls.Add(this.usersBtn);
            this.Controls.Add(this.inventoryBtn);
            this.Controls.Add(this.salesBtn);
            this.Controls.Add(this.dashBtn);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "MainformForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mainform Window";
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dashBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoutBtn)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.PictureBox dashBtn;
        private System.Windows.Forms.PictureBox salesBtn;
        private System.Windows.Forms.PictureBox inventoryBtn;
        private System.Windows.Forms.PictureBox usersBtn;
        private System.Windows.Forms.PictureBox logoutBtn;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.PictureBox btnCategories;
        private System.Windows.Forms.Label label1;
    }
}