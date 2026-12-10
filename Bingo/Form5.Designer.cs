namespace Bingo
{
    partial class Form5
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
            this.play = new System.Windows.Forms.Button();
            this.guide = new System.Windows.Forms.Button();
            this.exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // play
            // 
            this.play.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            this.play.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.play.FlatAppearance.BorderSize = 2;
            this.play.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.play.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.play.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(210)))));
            this.play.Location = new System.Drawing.Point(524, 394);
            this.play.Name = "play";
            this.play.Size = new System.Drawing.Size(250, 55);
            this.play.TabIndex = 10;
            this.play.Text = "MAIN MENU";
            this.play.UseVisualStyleBackColor = false;
            // 
            // guide
            // 
            this.guide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            this.guide.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.guide.FlatAppearance.BorderSize = 2;
            this.guide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.guide.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(210)))));
            this.guide.Location = new System.Drawing.Point(524, 475);
            this.guide.Name = "guide";
            this.guide.Size = new System.Drawing.Size(250, 55);
            this.guide.TabIndex = 12;
            this.guide.Text = "RETRY";
            this.guide.UseVisualStyleBackColor = false;
            // 
            // exit
            // 
            this.exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            this.exit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.exit.FlatAppearance.BorderSize = 2;
            this.exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exit.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(232)))), ((int)(((byte)(210)))));
            this.exit.Location = new System.Drawing.Point(524, 554);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(250, 55);
            this.exit.TabIndex = 13;
            this.exit.Text = "EXIT";
            this.exit.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.guide);
            this.Controls.Add(this.play);
            this.Name = "Form5";
            this.Text = "ROYAL BINGO GAME (GAME OVER :\'( )";
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Button play;
        public System.Windows.Forms.Button guide;
        public System.Windows.Forms.Button exit;
    }
}