namespace projetopizzaria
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
            this.cmbTamanho = new System.Windows.Forms.ComboBox();
            this.lblValorpizza = new System.Windows.Forms.Label();
            this.lblValorAdc = new System.Windows.Forms.Label();
            this.chkborda = new System.Windows.Forms.CheckBox();
            this.chkcebola = new System.Windows.Forms.CheckBox();
            this.chkcatupiry = new System.Windows.Forms.CheckBox();
            this.chktempero = new System.Windows.Forms.CheckBox();
            this.lblescolha = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txtpesquisar = new System.Windows.Forms.TextBox();
            this.lblvalortotal = new System.Windows.Forms.Label();
            this.lblpesquisa = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.txtTotal = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbTamanho
            // 
            this.cmbTamanho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cmbTamanho.FormattingEnabled = true;
            this.cmbTamanho.Location = new System.Drawing.Point(35, 65);
            this.cmbTamanho.Name = "cmbTamanho";
            this.cmbTamanho.Size = new System.Drawing.Size(173, 28);
            this.cmbTamanho.TabIndex = 0;
            this.cmbTamanho.Text = "Tamanho da pizza";
            this.cmbTamanho.SelectedIndexChanged += new System.EventHandler(this.cmbTamanho_SelectedIndexChanged);
            // 
            // lblValorpizza
            // 
            this.lblValorpizza.AutoSize = true;
            this.lblValorpizza.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblValorpizza.Location = new System.Drawing.Point(313, 49);
            this.lblValorpizza.Name = "lblValorpizza";
            this.lblValorpizza.Size = new System.Drawing.Size(109, 20);
            this.lblValorpizza.TabIndex = 1;
            this.lblValorpizza.Text = "Valor da pizza";
            // 
            // lblValorAdc
            // 
            this.lblValorAdc.AutoSize = true;
            this.lblValorAdc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblValorAdc.Location = new System.Drawing.Point(487, 49);
            this.lblValorAdc.Name = "lblValorAdc";
            this.lblValorAdc.Size = new System.Drawing.Size(150, 20);
            this.lblValorAdc.TabIndex = 2;
            this.lblValorAdc.Text = "Valor dos adicionais";
            this.lblValorAdc.Click += new System.EventHandler(this.lblValorAdc_Click);
            // 
            // chkborda
            // 
            this.chkborda.AutoSize = true;
            this.chkborda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkborda.Location = new System.Drawing.Point(70, 190);
            this.chkborda.Name = "chkborda";
            this.chkborda.Size = new System.Drawing.Size(147, 24);
            this.chkborda.TabIndex = 4;
            this.chkborda.Text = "Borda Adicionais";
            this.chkborda.UseVisualStyleBackColor = true;
            this.chkborda.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // chkcebola
            // 
            this.chkcebola.AutoSize = true;
            this.chkcebola.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkcebola.Location = new System.Drawing.Point(70, 230);
            this.chkcebola.Name = "chkcebola";
            this.chkcebola.Size = new System.Drawing.Size(156, 24);
            this.chkcebola.TabIndex = 5;
            this.chkcebola.Text = "Cebola sem choro";
            this.chkcebola.UseVisualStyleBackColor = true;
            // 
            // chkcatupiry
            // 
            this.chkcatupiry.AutoSize = true;
            this.chkcatupiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkcatupiry.Location = new System.Drawing.Point(70, 270);
            this.chkcatupiry.Name = "chkcatupiry";
            this.chkcatupiry.Size = new System.Drawing.Size(143, 24);
            this.chkcatupiry.TabIndex = 6;
            this.chkcatupiry.Text = "Catupiry Original";
            this.chkcatupiry.UseVisualStyleBackColor = true;
            this.chkcatupiry.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // chktempero
            // 
            this.chktempero.AutoSize = true;
            this.chktempero.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chktempero.Location = new System.Drawing.Point(70, 307);
            this.chktempero.Name = "chktempero";
            this.chktempero.Size = new System.Drawing.Size(151, 24);
            this.chktempero.TabIndex = 7;
            this.chktempero.Text = "Tempero do Chef";
            this.chktempero.UseVisualStyleBackColor = true;
            this.chktempero.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // lblescolha
            // 
            this.lblescolha.AutoSize = true;
            this.lblescolha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblescolha.Location = new System.Drawing.Point(66, 149);
            this.lblescolha.Name = "lblescolha";
            this.lblescolha.Size = new System.Drawing.Size(142, 20);
            this.lblescolha.TabIndex = 8;
            this.lblescolha.Text = "Escolha Adicionais";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(317, 78);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(105, 20);
            this.textBox1.TabIndex = 9;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(491, 78);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(146, 20);
            this.textBox2.TabIndex = 10;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtpesquisar
            // 
            this.txtpesquisar.Location = new System.Drawing.Point(547, 190);
            this.txtpesquisar.Name = "txtpesquisar";
            this.txtpesquisar.Size = new System.Drawing.Size(99, 20);
            this.txtpesquisar.TabIndex = 11;
            // 
            // lblvalortotal
            // 
            this.lblvalortotal.AutoSize = true;
            this.lblvalortotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblvalortotal.Location = new System.Drawing.Point(714, 49);
            this.lblvalortotal.Name = "lblvalortotal";
            this.lblvalortotal.Size = new System.Drawing.Size(103, 20);
            this.lblvalortotal.TabIndex = 12;
            this.lblvalortotal.Text = "Total a Pagar";
            this.lblvalortotal.Click += new System.EventHandler(this.lblvalortotal_Click);
            // 
            // lblpesquisa
            // 
            this.lblpesquisa.AutoSize = true;
            this.lblpesquisa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblpesquisa.Location = new System.Drawing.Point(450, 190);
            this.lblpesquisa.Name = "lblpesquisa";
            this.lblpesquisa.Size = new System.Drawing.Size(83, 20);
            this.lblpesquisa.TabIndex = 13;
            this.lblpesquisa.Text = "Pesquisar:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(70, 346);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(932, 216);
            this.dataGridView1.TabIndex = 14;
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(70, 590);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(219, 23);
            this.btnNovo.TabIndex = 16;
            this.btnNovo.Text = "NOVO";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(295, 590);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(211, 23);
            this.btnSalvar.TabIndex = 17;
            this.btnSalvar.Text = "SALVAR";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(512, 590);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(242, 23);
            this.btnCalcular.TabIndex = 18;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(760, 590);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(242, 23);
            this.btnSair.TabIndex = 19;
            this.btnSair.Text = "SAIR";
            this.btnSair.UseVisualStyleBackColor = true;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(699, 78);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(146, 20);
            this.txtTotal.TabIndex = 20;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 635);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblpesquisa);
            this.Controls.Add(this.lblvalortotal);
            this.Controls.Add(this.txtpesquisar);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblescolha);
            this.Controls.Add(this.chktempero);
            this.Controls.Add(this.chkcatupiry);
            this.Controls.Add(this.chkcebola);
            this.Controls.Add(this.chkborda);
            this.Controls.Add(this.lblValorAdc);
            this.Controls.Add(this.lblValorpizza);
            this.Controls.Add(this.cmbTamanho);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTamanho;
        private System.Windows.Forms.Label lblValorpizza;
        private System.Windows.Forms.Label lblValorAdc;
        private System.Windows.Forms.CheckBox chkborda;
        private System.Windows.Forms.CheckBox chkcebola;
        private System.Windows.Forms.CheckBox chkcatupiry;
        private System.Windows.Forms.CheckBox chktempero;
        private System.Windows.Forms.Label lblescolha;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtpesquisar;
        private System.Windows.Forms.Label lblvalortotal;
        private System.Windows.Forms.Label lblpesquisa;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.TextBox txtTotal;
    }
}

