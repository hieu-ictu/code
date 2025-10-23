
namespace passLDB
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTDN = new System.Windows.Forms.TextBox();
            this.TBNCHEC = new System.Windows.Forms.Button();
            this.TBNPAS = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.TBNPAS);
            this.panel1.Controls.Add(this.TBNCHEC);
            this.panel1.Controls.Add(this.TXTDN);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(60, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(687, 53);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(17, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "DN_NO :";
            // 
            // TXTDN
            // 
            this.TXTDN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTDN.Location = new System.Drawing.Point(71, 14);
            this.TXTDN.Name = "TXTDN";
            this.TXTDN.Size = new System.Drawing.Size(116, 20);
            this.TXTDN.TabIndex = 1;
            this.TXTDN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TXTDN_KeyPress);
            // 
            // TBNCHEC
            // 
            this.TBNCHEC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TBNCHEC.Enabled = false;
            this.TBNCHEC.Location = new System.Drawing.Point(272, 12);
            this.TBNCHEC.Name = "TBNCHEC";
            this.TBNCHEC.Size = new System.Drawing.Size(75, 23);
            this.TBNCHEC.TabIndex = 2;
            this.TBNCHEC.Text = "CheckDN";
            this.TBNCHEC.UseVisualStyleBackColor = false;
            this.TBNCHEC.Click += new System.EventHandler(this.TBNCHEC_Click);
            // 
            // TBNPAS
            // 
            this.TBNPAS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.TBNPAS.Enabled = false;
            this.TBNPAS.Location = new System.Drawing.Point(465, 12);
            this.TBNPAS.Name = "TBNPAS";
            this.TBNPAS.Size = new System.Drawing.Size(75, 23);
            this.TBNPAS.TabIndex = 3;
            this.TBNPAS.Text = "PassDN";
            this.TBNPAS.UseVisualStyleBackColor = false;
            this.TBNPAS.Click += new System.EventHandler(this.TBNPAS_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(60, 122);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(687, 60);
            this.dataGridView1.TabIndex = 1;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(60, 188);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(687, 215);
            this.dataGridView2.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "iconcutes";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button TBNPAS;
        private System.Windows.Forms.Button TBNCHEC;
        private System.Windows.Forms.TextBox TXTDN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}

