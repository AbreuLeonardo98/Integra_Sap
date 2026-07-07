namespace TI_Palm
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCaptura = new System.Windows.Forms.Button();
            this.cbxSepara = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPedido = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSetor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtVolume = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtViagem = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pgbPedidos = new System.Windows.Forms.ProgressBar();
            this.lblContabiliza = new System.Windows.Forms.Label();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Razao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Inclusao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Setor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSBO = new System.Windows.Forms.Button();
            this.btnSelecionados = new System.Windows.Forms.Button();
            this.dgvProd = new System.Windows.Forms.DataGridView();
            this.btnImport = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnListaPedPre = new System.Windows.Forms.Button();
            this.lblConexao = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProd)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCaptura
            // 
            this.btnCaptura.Location = new System.Drawing.Point(15, 11);
            this.btnCaptura.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCaptura.Name = "btnCaptura";
            this.btnCaptura.Size = new System.Drawing.Size(499, 55);
            this.btnCaptura.TabIndex = 1;
            this.btnCaptura.Text = "Listar Pedidos";
            this.btnCaptura.UseVisualStyleBackColor = true;
            this.btnCaptura.Click += new System.EventHandler(this.btnCaptura_Click);
            // 
            // cbxSepara
            // 
            this.cbxSepara.AutoSize = true;
            this.cbxSepara.Location = new System.Drawing.Point(5, 26);
            this.cbxSepara.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbxSepara.Name = "cbxSepara";
            this.cbxSepara.Size = new System.Drawing.Size(131, 20);
            this.cbxSepara.TabIndex = 4;
            this.cbxSepara.Text = "Bloq. Separação";
            this.cbxSepara.UseVisualStyleBackColor = true;
            this.cbxSepara.CheckedChanged += new System.EventHandler(this.cbxSepara_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtPedido);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtSetor);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(536, -1);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(336, 129);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filtrar Pedidos :";
            // 
            // txtPedido
            // 
            this.txtPedido.Location = new System.Drawing.Point(72, 69);
            this.txtPedido.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPedido.Name = "txtPedido";
            this.txtPedido.Size = new System.Drawing.Size(233, 22);
            this.txtPedido.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Pedido :";
            // 
            // txtSetor
            // 
            this.txtSetor.Location = new System.Drawing.Point(72, 31);
            this.txtSetor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSetor.Name = "txtSetor";
            this.txtSetor.Size = new System.Drawing.Size(233, 22);
            this.txtSetor.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Setor :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtVolume);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtViagem);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cbxSepara);
            this.groupBox2.Location = new System.Drawing.Point(905, 2);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(405, 126);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Config.";
            // 
            // txtVolume
            // 
            this.txtVolume.Location = new System.Drawing.Point(99, 97);
            this.txtVolume.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtVolume.Name = "txtVolume";
            this.txtVolume.Size = new System.Drawing.Size(91, 22);
            this.txtVolume.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Volume Fixo :";
            // 
            // txtViagem
            // 
            this.txtViagem.Location = new System.Drawing.Point(99, 62);
            this.txtViagem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtViagem.Name = "txtViagem";
            this.txtViagem.Size = new System.Drawing.Size(91, 22);
            this.txtViagem.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Viagem Fixa :";
            // 
            // pgbPedidos
            // 
            this.pgbPedidos.Location = new System.Drawing.Point(96, 478);
            this.pgbPedidos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pgbPedidos.Name = "pgbPedidos";
            this.pgbPedidos.Size = new System.Drawing.Size(1505, 46);
            this.pgbPedidos.TabIndex = 7;
            // 
            // lblContabiliza
            // 
            this.lblContabiliza.AutoSize = true;
            this.lblContabiliza.Location = new System.Drawing.Point(100, 526);
            this.lblContabiliza.Name = "lblContabiliza";
            this.lblContabiliza.Size = new System.Drawing.Size(0, 16);
            this.lblContabiliza.TabIndex = 8;
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.AllowUserToAddRows = false;
            this.dgvPedidos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvPedidos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Cliente,
            this.Razao,
            this.Cidade,
            this.Pedido,
            this.Inclusao,
            this.Valor,
            this.Setor,
            this.Status});
            this.dgvPedidos.Location = new System.Drawing.Point(15, 142);
            this.dgvPedidos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.RowHeadersWidth = 51;
            this.dgvPedidos.RowTemplate.Height = 24;
            this.dgvPedidos.ShowEditingIcon = false;
            this.dgvPedidos.Size = new System.Drawing.Size(1803, 306);
            this.dgvPedidos.TabIndex = 11;
            this.dgvPedidos.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvPedidos_CellMouseClick);
            this.dgvPedidos.SelectionChanged += new System.EventHandler(this.dgvPedidos_SelectionChanged);
            // 
            // ID
            // 
            this.ID.HeaderText = "#";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // Cliente
            // 
            this.Cliente.HeaderText = "Cliente";
            this.Cliente.MinimumWidth = 6;
            this.Cliente.Name = "Cliente";
            this.Cliente.Width = 125;
            // 
            // Razao
            // 
            this.Razao.HeaderText = "Razão";
            this.Razao.MinimumWidth = 6;
            this.Razao.Name = "Razao";
            this.Razao.Width = 125;
            // 
            // Cidade
            // 
            this.Cidade.HeaderText = "Cidade";
            this.Cidade.MinimumWidth = 6;
            this.Cidade.Name = "Cidade";
            this.Cidade.Width = 125;
            // 
            // Pedido
            // 
            this.Pedido.HeaderText = "Pedido";
            this.Pedido.MinimumWidth = 6;
            this.Pedido.Name = "Pedido";
            this.Pedido.Width = 125;
            // 
            // Inclusao
            // 
            this.Inclusao.HeaderText = "Inclusão";
            this.Inclusao.MinimumWidth = 6;
            this.Inclusao.Name = "Inclusao";
            this.Inclusao.Width = 125;
            // 
            // Valor
            // 
            this.Valor.HeaderText = "Valor";
            this.Valor.MinimumWidth = 6;
            this.Valor.Name = "Valor";
            this.Valor.Width = 125;
            // 
            // Setor
            // 
            this.Setor.HeaderText = "Setor";
            this.Setor.MinimumWidth = 6;
            this.Setor.Name = "Setor";
            this.Setor.Width = 125;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.Width = 125;
            // 
            // btnSBO
            // 
            this.btnSBO.Location = new System.Drawing.Point(1571, 14);
            this.btnSBO.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSBO.Name = "btnSBO";
            this.btnSBO.Size = new System.Drawing.Size(245, 54);
            this.btnSBO.TabIndex = 12;
            this.btnSBO.Text = "SBO TRAVADA";
            this.btnSBO.UseVisualStyleBackColor = true;
            this.btnSBO.Click += new System.EventHandler(this.btnSBO_Click);
            // 
            // btnSelecionados
            // 
            this.btnSelecionados.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnSelecionados.Location = new System.Drawing.Point(1101, 554);
            this.btnSelecionados.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSelecionados.Name = "btnSelecionados";
            this.btnSelecionados.Size = new System.Drawing.Size(499, 71);
            this.btnSelecionados.TabIndex = 13;
            this.btnSelecionados.Text = "Importar Pedidos Selecionados";
            this.btnSelecionados.UseVisualStyleBackColor = true;
            this.btnSelecionados.Click += new System.EventHandler(this.btnSelecionados_Click);
            // 
            // dgvProd
            // 
            this.dgvProd.AllowUserToAddRows = false;
            this.dgvProd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProd.Location = new System.Drawing.Point(15, 656);
            this.dgvProd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvProd.Name = "dgvProd";
            this.dgvProd.RowHeadersWidth = 51;
            this.dgvProd.RowTemplate.Height = 24;
            this.dgvProd.Size = new System.Drawing.Size(1045, 242);
            this.dgvProd.TabIndex = 15;
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(91, 554);
            this.btnImport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(499, 71);
            this.btnImport.TabIndex = 17;
            this.btnImport.Text = "Importar Pedidos";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1348, 14);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 57);
            this.button1.TabIndex = 18;
            this.button1.Text = "Botão Escondido pra Arrumar possiveis problemas ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1568, 81);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 19;
            this.label5.Text = "label5";
            this.label5.Visible = false;
            // 
            // btnListaPedPre
            // 
            this.btnListaPedPre.BackColor = System.Drawing.Color.Red;
            this.btnListaPedPre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListaPedPre.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnListaPedPre.Location = new System.Drawing.Point(12, 81);
            this.btnListaPedPre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnListaPedPre.Name = "btnListaPedPre";
            this.btnListaPedPre.Size = new System.Drawing.Size(499, 55);
            this.btnListaPedPre.TabIndex = 20;
            this.btnListaPedPre.Text = "Listar Pedidos Pré Venda";
            this.btnListaPedPre.UseVisualStyleBackColor = false;
            this.btnListaPedPre.Click += new System.EventHandler(this.btnListaPedPre_Click);
            // 
            // lblConexao
            // 
            this.lblConexao.AutoSize = true;
            this.lblConexao.Location = new System.Drawing.Point(1345, 112);
            this.lblConexao.Name = "lblConexao";
            this.lblConexao.Size = new System.Drawing.Size(88, 16);
            this.lblConexao.TabIndex = 0;
            this.lblConexao.Text = "Carregando...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 949);
            this.Controls.Add(this.btnListaPedPre);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.dgvProd);
            this.Controls.Add(this.btnSelecionados);
            this.Controls.Add(this.btnSBO);
            this.Controls.Add(this.dgvPedidos);
            this.Controls.Add(this.lblContabiliza);
            this.Controls.Add(this.pgbPedidos);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCaptura);
            this.Controls.Add(this.lblConexao);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "|";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProd)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCaptura;
        private System.Windows.Forms.CheckBox cbxSepara;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPedido;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSetor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtVolume;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtViagem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ProgressBar pgbPedidos;
        private System.Windows.Forms.Label lblContabiliza;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn Razao;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inclusao;
        private System.Windows.Forms.DataGridViewTextBoxColumn Valor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Setor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Button btnSBO;
        private System.Windows.Forms.Button btnSelecionados;
        private System.Windows.Forms.DataGridView dgvProd;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnListaPedPre;
        private System.Windows.Forms.Label lblConexao;
    }
}

