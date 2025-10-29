namespace Topic_12_GUI___Radio_Buttons_and_Group_Boxes
{
    partial class FormRadioDemo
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
            this.grpSaber = new System.Windows.Forms.GroupBox();
            this.radRed = new System.Windows.Forms.RadioButton();
            this.radBlue = new System.Windows.Forms.RadioButton();
            this.radGreen = new System.Windows.Forms.RadioButton();
            this.grpShip = new System.Windows.Forms.GroupBox();
            this.radTitanic = new System.Windows.Forms.RadioButton();
            this.radFalcon = new System.Windows.Forms.RadioButton();
            this.radEnterprise = new System.Windows.Forms.RadioButton();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblAnswer = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.imgShip = new System.Windows.Forms.PictureBox();
            this.imgSaber = new System.Windows.Forms.PictureBox();
            this.grpSaber.SuspendLayout();
            this.grpShip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgShip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSaber)).BeginInit();
            this.SuspendLayout();
            // 
            // grpSaber
            // 
            this.grpSaber.Controls.Add(this.radGreen);
            this.grpSaber.Controls.Add(this.radBlue);
            this.grpSaber.Controls.Add(this.radRed);
            this.grpSaber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSaber.Location = new System.Drawing.Point(23, 24);
            this.grpSaber.Name = "grpSaber";
            this.grpSaber.Size = new System.Drawing.Size(250, 158);
            this.grpSaber.TabIndex = 0;
            this.grpSaber.TabStop = false;
            this.grpSaber.Text = "Choose Saber";
            // 
            // radRed
            // 
            this.radRed.AutoSize = true;
            this.radRed.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radRed.Location = new System.Drawing.Point(16, 39);
            this.radRed.Name = "radRed";
            this.radRed.Size = new System.Drawing.Size(63, 26);
            this.radRed.TabIndex = 0;
            this.radRed.TabStop = true;
            this.radRed.Text = "Red";
            this.radRed.UseVisualStyleBackColor = true;
            this.radRed.CheckedChanged += new System.EventHandler(this.radRed_CheckedChanged);
            // 
            // radBlue
            // 
            this.radBlue.AutoSize = true;
            this.radBlue.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radBlue.Location = new System.Drawing.Point(16, 74);
            this.radBlue.Name = "radBlue";
            this.radBlue.Size = new System.Drawing.Size(68, 26);
            this.radBlue.TabIndex = 1;
            this.radBlue.TabStop = true;
            this.radBlue.Text = "Blue";
            this.radBlue.UseVisualStyleBackColor = true;
            this.radBlue.CheckedChanged += new System.EventHandler(this.radBlue_CheckedChanged);
            // 
            // radGreen
            // 
            this.radGreen.AutoSize = true;
            this.radGreen.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGreen.Location = new System.Drawing.Point(16, 109);
            this.radGreen.Name = "radGreen";
            this.radGreen.Size = new System.Drawing.Size(79, 26);
            this.radGreen.TabIndex = 2;
            this.radGreen.TabStop = true;
            this.radGreen.Text = "Green";
            this.radGreen.UseVisualStyleBackColor = true;
            this.radGreen.CheckedChanged += new System.EventHandler(this.radGreen_CheckedChanged);
            // 
            // grpShip
            // 
            this.grpShip.Controls.Add(this.lblResult);
            this.grpShip.Controls.Add(this.lblAnswer);
            this.grpShip.Controls.Add(this.btnSubmit);
            this.grpShip.Controls.Add(this.radTitanic);
            this.grpShip.Controls.Add(this.radFalcon);
            this.grpShip.Controls.Add(this.radEnterprise);
            this.grpShip.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpShip.Location = new System.Drawing.Point(23, 209);
            this.grpShip.Name = "grpShip";
            this.grpShip.Size = new System.Drawing.Size(375, 306);
            this.grpShip.TabIndex = 3;
            this.grpShip.TabStop = false;
            this.grpShip.Text = "What is this ship called?";
            // 
            // radTitanic
            // 
            this.radTitanic.AutoSize = true;
            this.radTitanic.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radTitanic.Location = new System.Drawing.Point(16, 109);
            this.radTitanic.Name = "radTitanic";
            this.radTitanic.Size = new System.Drawing.Size(121, 26);
            this.radTitanic.TabIndex = 2;
            this.radTitanic.TabStop = true;
            this.radTitanic.Text = "The Titanic";
            this.radTitanic.UseVisualStyleBackColor = true;
            // 
            // radFalcon
            // 
            this.radFalcon.AutoSize = true;
            this.radFalcon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radFalcon.Location = new System.Drawing.Point(16, 74);
            this.radFalcon.Name = "radFalcon";
            this.radFalcon.Size = new System.Drawing.Size(216, 26);
            this.radFalcon.TabIndex = 1;
            this.radFalcon.TabStop = true;
            this.radFalcon.Text = "The Millennium Falcon";
            this.radFalcon.UseVisualStyleBackColor = true;
            // 
            // radEnterprise
            // 
            this.radEnterprise.AutoSize = true;
            this.radEnterprise.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radEnterprise.Location = new System.Drawing.Point(16, 39);
            this.radEnterprise.Name = "radEnterprise";
            this.radEnterprise.Size = new System.Drawing.Size(148, 26);
            this.radEnterprise.TabIndex = 0;
            this.radEnterprise.TabStop = true;
            this.radEnterprise.Text = "The Enterprise";
            this.radEnterprise.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.Location = new System.Drawing.Point(16, 158);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(340, 32);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit Guess";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblAnswer
            // 
            this.lblAnswer.AutoSize = true;
            this.lblAnswer.Location = new System.Drawing.Point(19, 206);
            this.lblAnswer.Name = "lblAnswer";
            this.lblAnswer.Size = new System.Drawing.Size(84, 25);
            this.lblAnswer.TabIndex = 4;
            this.lblAnswer.Text = "Answer:";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(19, 240);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(60, 22);
            this.lblResult.TabIndex = 5;
            this.lblResult.Text = "Result";
            this.lblResult.Visible = false;
            // 
            // imgShip
            // 
            this.imgShip.Image = global::Topic_12_GUI___Radio_Buttons_and_Group_Boxes.Properties.Resources.Enterprise;
            this.imgShip.Location = new System.Drawing.Point(430, 209);
            this.imgShip.Name = "imgShip";
            this.imgShip.Size = new System.Drawing.Size(402, 305);
            this.imgShip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgShip.TabIndex = 5;
            this.imgShip.TabStop = false;
            // 
            // imgSaber
            // 
            this.imgSaber.Location = new System.Drawing.Point(305, 24);
            this.imgSaber.Name = "imgSaber";
            this.imgSaber.Size = new System.Drawing.Size(528, 157);
            this.imgSaber.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgSaber.TabIndex = 4;
            this.imgSaber.TabStop = false;
            // 
            // FormRadioDemo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(864, 548);
            this.Controls.Add(this.imgShip);
            this.Controls.Add(this.imgSaber);
            this.Controls.Add(this.grpShip);
            this.Controls.Add(this.grpSaber);
            this.Name = "FormRadioDemo";
            this.Text = "Radio Buttons & Group Boxes Demo";
            this.Load += new System.EventHandler(this.FormRadioDemo_Load);
            this.grpSaber.ResumeLayout(false);
            this.grpSaber.PerformLayout();
            this.grpShip.ResumeLayout(false);
            this.grpShip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgShip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgSaber)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSaber;
        private System.Windows.Forms.RadioButton radGreen;
        private System.Windows.Forms.RadioButton radBlue;
        private System.Windows.Forms.RadioButton radRed;
        private System.Windows.Forms.GroupBox grpShip;
        private System.Windows.Forms.RadioButton radTitanic;
        private System.Windows.Forms.RadioButton radFalcon;
        private System.Windows.Forms.RadioButton radEnterprise;
        private System.Windows.Forms.PictureBox imgSaber;
        private System.Windows.Forms.PictureBox imgShip;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblAnswer;
        private System.Windows.Forms.Button btnSubmit;
    }
}

