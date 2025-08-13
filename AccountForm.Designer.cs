namespace NEA_PROTOTYPE._2._0
{
    partial class AccountForm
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
            this.lbAccountwlc = new System.Windows.Forms.Label();
            this.btnSignUP = new System.Windows.Forms.Button();
            this.btnLogIN = new System.Windows.Forms.Button();
            this.groupBox_Account = new System.Windows.Forms.GroupBox();
            this.groupBox_Account.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbAccountwlc
            // 
            this.lbAccountwlc.AutoSize = true;
            this.lbAccountwlc.Font = new System.Drawing.Font("Microsoft YaHei", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAccountwlc.Location = new System.Drawing.Point(215, 27);
            this.lbAccountwlc.Name = "lbAccountwlc";
            this.lbAccountwlc.Size = new System.Drawing.Size(323, 42);
            this.lbAccountwlc.TabIndex = 0;
            this.lbAccountwlc.Text = "Account Prototype";
            // 
            // btnSignUP
            // 
            this.btnSignUP.BackColor = System.Drawing.Color.LightGray;
            this.btnSignUP.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignUP.Location = new System.Drawing.Point(242, 125);
            this.btnSignUP.Name = "btnSignUP";
            this.btnSignUP.Size = new System.Drawing.Size(265, 107);
            this.btnSignUP.TabIndex = 1;
            this.btnSignUP.Text = "Sign Up";
            this.btnSignUP.UseVisualStyleBackColor = false;
            this.btnSignUP.Click += new System.EventHandler(this.btnSignUP_Click);
            // 
            // btnLogIN
            // 
            this.btnLogIN.BackColor = System.Drawing.Color.LightGray;
            this.btnLogIN.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogIN.Location = new System.Drawing.Point(242, 278);
            this.btnLogIN.Name = "btnLogIN";
            this.btnLogIN.Size = new System.Drawing.Size(265, 107);
            this.btnLogIN.TabIndex = 2;
            this.btnLogIN.Text = "Log In";
            this.btnLogIN.UseVisualStyleBackColor = false;
            this.btnLogIN.Click += new System.EventHandler(this.btnLogIN_Click);
            // 
            // groupBox_Account
            // 
            this.groupBox_Account.BackColor = System.Drawing.Color.White;
            this.groupBox_Account.Controls.Add(this.btnLogIN);
            this.groupBox_Account.Controls.Add(this.btnSignUP);
            this.groupBox_Account.Controls.Add(this.lbAccountwlc);
            this.groupBox_Account.Location = new System.Drawing.Point(26, 22);
            this.groupBox_Account.Name = "groupBox_Account";
            this.groupBox_Account.Size = new System.Drawing.Size(741, 404);
            this.groupBox_Account.TabIndex = 3;
            this.groupBox_Account.TabStop = false;
            // 
            // AccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox_Account);
            this.Name = "AccountForm";
            this.Text = "AccountForm";
            this.groupBox_Account.ResumeLayout(false);
            this.groupBox_Account.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbAccountwlc;
        private System.Windows.Forms.Button btnSignUP;
        private System.Windows.Forms.Button btnLogIN;
        private System.Windows.Forms.GroupBox groupBox_Account;
    }
}

