using System;
using System.Windows.Forms;
using System.Drawing;

namespace laba_3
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
            this.txtA1 = new System.Windows.Forms.TextBox();
            this.txtA2 = new System.Windows.Forms.TextBox();
            this.cmbOperation = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtB1 = new System.Windows.Forms.TextBox();
            this.txtB2 = new System.Windows.Forms.TextBox();
            this.rbComplex = new System.Windows.Forms.RadioButton();
            this.rbRational = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblHintA = new System.Windows.Forms.Label();
            this.lblHintB = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.clearBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtA1
            // 
            this.txtA1.BackColor = System.Drawing.Color.LightBlue;
            this.txtA1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtA1.Location = new System.Drawing.Point(225, 243);
            this.txtA1.Name = "txtA1";
            this.txtA1.Size = new System.Drawing.Size(204, 32);
            this.txtA1.TabIndex = 0;
            this.txtA1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
            // 
            // txtA2
            // 
            this.txtA2.BackColor = System.Drawing.Color.LightBlue;
            this.txtA2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtA2.Location = new System.Drawing.Point(225, 281);
            this.txtA2.Name = "txtA2";
            this.txtA2.Size = new System.Drawing.Size(205, 32);
            this.txtA2.TabIndex = 1;
            this.txtA2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
            // 
            // cmbOperation
            // 
            this.cmbOperation.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbOperation.FormattingEnabled = true;
            this.cmbOperation.Location = new System.Drawing.Point(318, 158);
            this.cmbOperation.Name = "cmbOperation";
            this.cmbOperation.Size = new System.Drawing.Size(94, 31);
            this.cmbOperation.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(285, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Число A:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.LightGreen;
            this.btnCalculate.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalculate.Location = new System.Drawing.Point(354, 322);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(197, 44);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Обчислити";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // txtB1
            // 
            this.txtB1.BackColor = System.Drawing.Color.Gold;
            this.txtB1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtB1.Location = new System.Drawing.Point(479, 243);
            this.txtB1.Name = "txtB1";
            this.txtB1.Size = new System.Drawing.Size(205, 32);
            this.txtB1.TabIndex = 5;
            this.txtB1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
            // 
            // txtB2
            // 
            this.txtB2.BackColor = System.Drawing.Color.Gold;
            this.txtB2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtB2.Location = new System.Drawing.Point(479, 284);
            this.txtB2.Name = "txtB2";
            this.txtB2.Size = new System.Drawing.Size(205, 32);
            this.txtB2.TabIndex = 6;
            this.txtB2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
            // 
            // rbComplex
            // 
            this.rbComplex.AutoSize = true;
            this.rbComplex.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbComplex.Location = new System.Drawing.Point(436, 144);
            this.rbComplex.Name = "rbComplex";
            this.rbComplex.Size = new System.Drawing.Size(185, 27);
            this.rbComplex.TabIndex = 7;
            this.rbComplex.TabStop = true;
            this.rbComplex.Text = "Комплексні числа";
            this.rbComplex.UseVisualStyleBackColor = true;
            // 
            // rbRational
            // 
            this.rbRational.AutoSize = true;
            this.rbRational.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbRational.Location = new System.Drawing.Point(436, 177);
            this.rbRational.Name = "rbRational";
            this.rbRational.Size = new System.Drawing.Size(193, 27);
            this.rbRational.TabIndex = 8;
            this.rbRational.TabStop = true;
            this.rbRational.Text = "Раціональні дроби";
            this.rbRational.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(532, 217);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "Число B:";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(260, 405);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(130, 27);
            this.lblResult.TabIndex = 10;
            this.lblResult.Text = "*результат*";
            // 
            // lblHintA
            // 
            this.lblHintA.AutoSize = true;
            this.lblHintA.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHintA.Location = new System.Drawing.Point(89, 246);
            this.lblHintA.Name = "lblHintA";
            this.lblHintA.Size = new System.Drawing.Size(102, 23);
            this.lblHintA.TabIndex = 11;
            this.lblHintA.Text = "чисельник";
            // 
            // lblHintB
            // 
            this.lblHintB.AutoSize = true;
            this.lblHintB.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHintB.Location = new System.Drawing.Point(89, 284);
            this.lblHintB.Name = "lblHintB";
            this.lblHintB.Size = new System.Drawing.Size(103, 23);
            this.lblHintB.TabIndex = 12;
            this.lblHintB.Text = "знаменник";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(776, 118);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(69, 398);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 36);
            this.label3.TabIndex = 14;
            this.label3.Text = "РЕЗУЛЬТАТ:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(255, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 31);
            this.label4.TabIndex = 15;
            this.label4.Text = "Дія:";
            // 
            // clearBtn
            // 
            this.clearBtn.BackColor = System.Drawing.Color.LightCoral;
            this.clearBtn.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clearBtn.Location = new System.Drawing.Point(83, 437);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(147, 41);
            this.clearBtn.TabIndex = 16;
            this.clearBtn.Text = "Очистити";
            this.clearBtn.UseVisualStyleBackColor = false;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 484);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblHintB);
            this.Controls.Add(this.lblHintA);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbRational);
            this.Controls.Add(this.rbComplex);
            this.Controls.Add(this.txtB2);
            this.Controls.Add(this.txtB1);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbOperation);
            this.Controls.Add(this.txtA2);
            this.Controls.Add(this.txtA1);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Лабораторна робота 3 - Зубко Олександр 201-ТК (9 варіант)";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtA1;
        private System.Windows.Forms.TextBox txtA2;
        private System.Windows.Forms.ComboBox cmbOperation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtB1;
        private System.Windows.Forms.TextBox txtB2;
        private System.Windows.Forms.RadioButton rbComplex;
        private System.Windows.Forms.RadioButton rbRational;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblHintA;
        private System.Windows.Forms.Label lblHintB;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label4;
        private Button clearBtn;
    }
}

