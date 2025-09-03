namespace MK2silvia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtsaldoawal = new TextBox();
            lblsaldoawal = new Label();
            lbljumlahuang = new Label();
            txtjumlahuang = new TextBox();
            btnsetor = new Button();
            btntarik = new Button();
            btnreset = new Button();
            groupBox1 = new GroupBox();
            txtsaldoakhir = new TextBox();
            lblsaldoakhir = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtsaldoawal
            // 
            txtsaldoawal.Location = new Point(172, 109);
            txtsaldoawal.Name = "txtsaldoawal";
            txtsaldoawal.Size = new Size(274, 31);
            txtsaldoawal.TabIndex = 0;
            txtsaldoawal.TextChanged += textBox1_TextChanged;
            // 
            // lblsaldoawal
            // 
            lblsaldoawal.AutoSize = true;
            lblsaldoawal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsaldoawal.Location = new Point(38, 112);
            lblsaldoawal.Name = "lblsaldoawal";
            lblsaldoawal.Size = new Size(126, 25);
            lblsaldoawal.TabIndex = 3;
            lblsaldoawal.Text = "Saldo Awal   :";
            // 
            // lbljumlahuang
            // 
            lbljumlahuang.AutoSize = true;
            lbljumlahuang.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbljumlahuang.Location = new Point(29, 165);
            lbljumlahuang.Name = "lbljumlahuang";
            lbljumlahuang.Size = new Size(138, 25);
            lbljumlahuang.TabIndex = 4;
            lbljumlahuang.Text = "Jumlah Uang  :";
            // 
            // txtjumlahuang
            // 
            txtjumlahuang.Location = new Point(172, 159);
            txtjumlahuang.Name = "txtjumlahuang";
            txtjumlahuang.Size = new Size(274, 31);
            txtjumlahuang.TabIndex = 5;
            txtjumlahuang.TextChanged += textBox2_TextChanged;
            // 
            // btnsetor
            // 
            btnsetor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsetor.Location = new Point(94, 236);
            btnsetor.Name = "btnsetor";
            btnsetor.Size = new Size(112, 34);
            btnsetor.TabIndex = 6;
            btnsetor.Text = "Setor";
            btnsetor.UseVisualStyleBackColor = true;
            btnsetor.Click += btnsetor_Click_1;
            // 
            // btntarik
            // 
            btntarik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btntarik.Location = new Point(274, 236);
            btntarik.Name = "btntarik";
            btntarik.Size = new Size(112, 34);
            btntarik.TabIndex = 7;
            btntarik.Text = "Tarik";
            btntarik.UseVisualStyleBackColor = true;
            btntarik.Click += button2_Click;
            // 
            // btnreset
            // 
            btnreset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnreset.Location = new Point(473, 236);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(112, 34);
            btnreset.TabIndex = 8;
            btnreset.Text = "Reset";
            btnreset.UseVisualStyleBackColor = true;
            btnreset.Click += btnreset_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtsaldoakhir);
            groupBox1.Controls.Add(lblsaldoakhir);
            groupBox1.Location = new Point(29, 293);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(556, 133);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // txtsaldoakhir
            // 
            txtsaldoakhir.Location = new Point(156, 70);
            txtsaldoakhir.Name = "txtsaldoakhir";
            txtsaldoakhir.Size = new Size(317, 31);
            txtsaldoakhir.TabIndex = 11;
            txtsaldoakhir.TextChanged += txtsaldoakhir_TextChanged;
            // 
            // lblsaldoakhir
            // 
            lblsaldoakhir.AutoSize = true;
            lblsaldoakhir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsaldoakhir.Location = new Point(9, 71);
            lblsaldoakhir.Name = "lblsaldoakhir";
            lblsaldoakhir.Size = new Size(125, 25);
            lblsaldoakhir.TabIndex = 10;
            lblsaldoakhir.Text = "Saldo Akhir  :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(274, 18);
            label2.Name = "label2";
            label2.Size = new Size(200, 45);
            label2.TabIndex = 10;
            label2.Text = "TABUNGAN";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(groupBox1);
            Controls.Add(btnreset);
            Controls.Add(btntarik);
            Controls.Add(btnsetor);
            Controls.Add(txtjumlahuang);
            Controls.Add(lbljumlahuang);
            Controls.Add(lblsaldoawal);
            Controls.Add(txtsaldoawal);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtsaldoawal;
        private Label lblsaldoawal;
        private Label lbljumlahuang;
        private TextBox txtjumlahuang;
        private Button btnsetor;
        private Button btntarik;
        private Button btnreset;
        private GroupBox groupBox1;
        private Label lblsaldoakhir;
        private TextBox txtsaldoakhir;
        private Label label2;
    }
}
