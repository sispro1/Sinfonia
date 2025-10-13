namespace FunGenerales
{
    partial class Calendario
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
            this.calMes = new System.Windows.Forms.MonthCalendar();
            this.SuspendLayout();
            // 
            // calMes
            // 
            this.calMes.Location = new System.Drawing.Point(0, 0);
            this.calMes.Name = "calMes";
            this.calMes.TabIndex = 0;
            this.calMes.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.calMes_DateSelected);
            // 
            // Calendario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(248, 163);
            this.Controls.Add(this.calMes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Calendario";
            this.Text = "Calendario";
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.MonthCalendar calMes;



    }
}