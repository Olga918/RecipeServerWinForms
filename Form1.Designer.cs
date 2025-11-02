namespace RecipeServerWinForms
{
    partial class Form1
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
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lstClients = new System.Windows.Forms.ListBox();
            this.numMaxClients = new System.Windows.Forms.NumericUpDown();
            this.numMaxRequests = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(102, 87);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(475, 324);
            this.txtLog.TabIndex = 0;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(305, 43);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Запустить сервер";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(436, 43);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Остановить";
            this.btnStop.UseVisualStyleBackColor = true;
            // 
            // lstClients
            // 
            this.lstClients.FormattingEnabled = true;
            this.lstClients.Location = new System.Drawing.Point(593, 77);
            this.lstClients.Name = "lstClients";
            this.lstClients.Size = new System.Drawing.Size(141, 290);
            this.lstClients.TabIndex = 3;
            // 
            // numMaxClients
            // 
            this.numMaxClients.Location = new System.Drawing.Point(593, 373);
            this.numMaxClients.Name = "numMaxClients";
            this.numMaxClients.Size = new System.Drawing.Size(120, 20);
            this.numMaxClients.TabIndex = 4;
            // 
            // numMaxRequests
            // 
            this.numMaxRequests.Location = new System.Drawing.Point(593, 391);
            this.numMaxRequests.Name = "numMaxRequests";
            this.numMaxRequests.Size = new System.Drawing.Size(120, 20);
            this.numMaxRequests.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.numMaxRequests);
            this.Controls.Add(this.numMaxClients);
            this.Controls.Add(this.lstClients);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtLog);
            this.Name = "Form1";
            this.Text = "RecipeServer";
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.ListBox lstClients;
        private System.Windows.Forms.NumericUpDown numMaxClients;
        private System.Windows.Forms.NumericUpDown numMaxRequests;
    }
}

