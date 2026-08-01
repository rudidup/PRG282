namespace ProjectPRG282.presentationLayer
{
    partial class SummaryReport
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalNumSupsLable = new System.Windows.Forms.Label();
            this.lblHerosPerRank = new System.Windows.Forms.Label();
            this.lblAverageExamScoreLable = new System.Windows.Forms.Label();
            this.lblAverageAgeLable = new System.Windows.Forms.Label();
            this.dgvRankings = new System.Windows.Forms.DataGridView();
            this.lblNumSups = new System.Windows.Forms.Label();
            this.lblAvgExamScore = new System.Windows.Forms.Label();
            this.lblAvgAge = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankings)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F);
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(183, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Summary Report";
            // 
            // lblTotalNumSupsLable
            // 
            this.lblTotalNumSupsLable.AutoSize = true;
            this.lblTotalNumSupsLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNumSupsLable.Location = new System.Drawing.Point(12, 63);
            this.lblTotalNumSupsLable.Name = "lblTotalNumSupsLable";
            this.lblTotalNumSupsLable.Size = new System.Drawing.Size(217, 20);
            this.lblTotalNumSupsLable.TabIndex = 1;
            this.lblTotalNumSupsLable.Text = "Total Number of Superheros :";
            // 
            // lblHerosPerRank
            // 
            this.lblHerosPerRank.AutoSize = true;
            this.lblHerosPerRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHerosPerRank.Location = new System.Drawing.Point(22, 162);
            this.lblHerosPerRank.Name = "lblHerosPerRank";
            this.lblHerosPerRank.Size = new System.Drawing.Size(207, 20);
            this.lblHerosPerRank.TabIndex = 2;
            this.lblHerosPerRank.Text = "Number of Heros per Rank :";
            // 
            // lblAverageExamScoreLable
            // 
            this.lblAverageExamScoreLable.AutoSize = true;
            this.lblAverageExamScoreLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageExamScoreLable.Location = new System.Drawing.Point(63, 130);
            this.lblAverageExamScoreLable.Name = "lblAverageExamScoreLable";
            this.lblAverageExamScoreLable.Size = new System.Drawing.Size(166, 20);
            this.lblAverageExamScoreLable.TabIndex = 3;
            this.lblAverageExamScoreLable.Text = "Average Exam Score :";
            // 
            // lblAverageAgeLable
            // 
            this.lblAverageAgeLable.AutoSize = true;
            this.lblAverageAgeLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageAgeLable.Location = new System.Drawing.Point(120, 96);
            this.lblAverageAgeLable.Name = "lblAverageAgeLable";
            this.lblAverageAgeLable.Size = new System.Drawing.Size(109, 20);
            this.lblAverageAgeLable.TabIndex = 4;
            this.lblAverageAgeLable.Text = "Average Age :";
            // 
            // dgvRankings
            // 
            this.dgvRankings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(160)))), ((int)(((byte)(170)))));
            this.dgvRankings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvRankings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRankings.Location = new System.Drawing.Point(0, 185);
            this.dgvRankings.Name = "dgvRankings";
            this.dgvRankings.Size = new System.Drawing.Size(546, 184);
            this.dgvRankings.TabIndex = 5;
            // 
            // lblNumSups
            // 
            this.lblNumSups.AutoSize = true;
            this.lblNumSups.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumSups.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(70)))), ((int)(((byte)(86)))));
            this.lblNumSups.Location = new System.Drawing.Point(224, 63);
            this.lblNumSups.Name = "lblNumSups";
            this.lblNumSups.Size = new System.Drawing.Size(0, 20);
            this.lblNumSups.TabIndex = 6;
            // 
            // lblAvgExamScore
            // 
            this.lblAvgExamScore.AutoSize = true;
            this.lblAvgExamScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgExamScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(70)))), ((int)(((byte)(86)))));
            this.lblAvgExamScore.Location = new System.Drawing.Point(224, 130);
            this.lblAvgExamScore.Name = "lblAvgExamScore";
            this.lblAvgExamScore.Size = new System.Drawing.Size(0, 20);
            this.lblAvgExamScore.TabIndex = 8;
            // 
            // lblAvgAge
            // 
            this.lblAvgAge.AutoSize = true;
            this.lblAvgAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(70)))), ((int)(((byte)(86)))));
            this.lblAvgAge.Location = new System.Drawing.Point(224, 96);
            this.lblAvgAge.Name = "lblAvgAge";
            this.lblAvgAge.Size = new System.Drawing.Size(0, 20);
            this.lblAvgAge.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(70)))), ((int)(((byte)(86)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-16, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(615, 49);
            this.panel1.TabIndex = 10;
            // 
            // SummaryReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(546, 369);
            this.Controls.Add(this.lblAvgAge);
            this.Controls.Add(this.lblAvgExamScore);
            this.Controls.Add(this.lblNumSups);
            this.Controls.Add(this.dgvRankings);
            this.Controls.Add(this.lblAverageAgeLable);
            this.Controls.Add(this.lblAverageExamScoreLable);
            this.Controls.Add(this.lblHerosPerRank);
            this.Controls.Add(this.lblTotalNumSupsLable);
            this.Controls.Add(this.panel1);
            this.Name = "SummaryReport";
            this.Text = "Summary Report ";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRankings)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalNumSupsLable;
        private System.Windows.Forms.Label lblHerosPerRank;
        private System.Windows.Forms.Label lblAverageExamScoreLable;
        private System.Windows.Forms.Label lblAverageAgeLable;
        private System.Windows.Forms.DataGridView dgvRankings;
        private System.Windows.Forms.Label lblNumSups;
        private System.Windows.Forms.Label lblAvgExamScore;
        private System.Windows.Forms.Label lblAvgAge;
        private System.Windows.Forms.Panel panel1;
    }
}