namespace ProjetoProdutos
{
    partial class FrmFilho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFilho));
            toolStrip1 = new ToolStrip();
            BtnSalvar = new ToolStripButton();
            BtnListar = new ToolStripButton();
            BtnExcluir = new ToolStripButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            DgvProdutos = new DataGridView();
            ColumnID = new DataGridViewTextBoxColumn();
            NomeColumn = new DataGridViewTextBoxColumn();
            ColumnCategoria = new DataGridViewTextBoxColumn();
            ColumnQuantidade = new DataGridViewTextBoxColumn();
            ColumnPreço = new DataGridViewTextBoxColumn();
            ColumnStatus = new DataGridViewTextBoxColumn();
            ColumnPromocao = new DataGridViewTextBoxColumn();
            TxtNome = new TextBox();
            NudQuantidade = new NumericUpDown();
            CmbCategoria = new ComboBox();
            GrbPromocao = new GroupBox();
            RdbNao = new RadioButton();
            RdbSim = new RadioButton();
            ChkPacote = new CheckBox();
            ChkUnitario = new CheckBox();
            groupBox1 = new GroupBox();
            TxtIdProduto = new TextBox();
            label5 = new Label();
            TxtPreco = new TextBox();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvProdutos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudQuantidade).BeginInit();
            GrbPromocao.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { BtnSalvar, BtnListar, BtnExcluir });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(882, 71);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // BtnSalvar
            // 
            BtnSalvar.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BtnSalvar.Image = (Image)resources.GetObject("BtnSalvar.Image");
            BtnSalvar.ImageScaling = ToolStripItemImageScaling.None;
            BtnSalvar.ImageTransparentColor = Color.Magenta;
            BtnSalvar.Name = "BtnSalvar";
            BtnSalvar.Size = new Size(68, 68);
            BtnSalvar.Text = "Salvar";
            BtnSalvar.Click += BtnSalvar_Click_1;
            // 
            // BtnListar
            // 
            BtnListar.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BtnListar.Image = (Image)resources.GetObject("BtnListar.Image");
            BtnListar.ImageScaling = ToolStripItemImageScaling.None;
            BtnListar.ImageTransparentColor = Color.Magenta;
            BtnListar.Name = "BtnListar";
            BtnListar.Size = new Size(55, 68);
            BtnListar.Text = "Listar";
            BtnListar.Click += BtnListar_Click;
            // 
            // BtnExcluir
            // 
            BtnExcluir.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BtnExcluir.Image = (Image)resources.GetObject("BtnExcluir.Image");
            BtnExcluir.ImageScaling = ToolStripItemImageScaling.None;
            BtnExcluir.ImageTransparentColor = Color.Magenta;
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Size = new Size(60, 68);
            BtnExcluir.Text = "Excluir";
            BtnExcluir.Click += BtnExcluir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 110);
            label1.Name = "label1";
            label1.Size = new Size(70, 24);
            label1.TabIndex = 1;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(34, 156);
            label2.Name = "label2";
            label2.Size = new Size(108, 24);
            label2.TabIndex = 2;
            label2.Text = "Categoria:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(34, 201);
            label3.Name = "label3";
            label3.Size = new Size(123, 24);
            label3.TabIndex = 3;
            label3.Text = "Quantidade:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(34, 241);
            label4.Name = "label4";
            label4.Size = new Size(72, 24);
            label4.TabIndex = 4;
            label4.Text = "Preço:";
            // 
            // DgvProdutos
            // 
            DgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvProdutos.Columns.AddRange(new DataGridViewColumn[] { ColumnID, NomeColumn, ColumnCategoria, ColumnQuantidade, ColumnPreço, ColumnStatus, ColumnPromocao });
            DgvProdutos.Location = new Point(0, 349);
            DgvProdutos.Name = "DgvProdutos";
            DgvProdutos.RowHeadersWidth = 51;
            DgvProdutos.Size = new Size(882, 208);
            DgvProdutos.TabIndex = 5;
            DgvProdutos.CellContentDoubleClick += DgvProdutos_CellContentDoubleClick;
            // 
            // ColumnID
            // 
            ColumnID.HeaderText = "ID";
            ColumnID.MinimumWidth = 6;
            ColumnID.Name = "ColumnID";
            ColumnID.ReadOnly = true;
            ColumnID.Width = 125;
            // 
            // NomeColumn
            // 
            NomeColumn.HeaderText = "Nome";
            NomeColumn.MinimumWidth = 6;
            NomeColumn.Name = "NomeColumn";
            NomeColumn.ReadOnly = true;
            NomeColumn.Width = 125;
            // 
            // ColumnCategoria
            // 
            ColumnCategoria.HeaderText = "Categoria";
            ColumnCategoria.MinimumWidth = 6;
            ColumnCategoria.Name = "ColumnCategoria";
            ColumnCategoria.ReadOnly = true;
            ColumnCategoria.Width = 220;
            // 
            // ColumnQuantidade
            // 
            ColumnQuantidade.HeaderText = "Quantidade";
            ColumnQuantidade.MinimumWidth = 6;
            ColumnQuantidade.Name = "ColumnQuantidade";
            ColumnQuantidade.ReadOnly = true;
            ColumnQuantidade.Width = 120;
            // 
            // ColumnPreço
            // 
            ColumnPreço.HeaderText = "Preço";
            ColumnPreço.MinimumWidth = 6;
            ColumnPreço.Name = "ColumnPreço";
            ColumnPreço.ReadOnly = true;
            ColumnPreço.Width = 120;
            // 
            // ColumnStatus
            // 
            ColumnStatus.HeaderText = "Status";
            ColumnStatus.MinimumWidth = 6;
            ColumnStatus.Name = "ColumnStatus";
            ColumnStatus.ReadOnly = true;
            ColumnStatus.Width = 150;
            // 
            // ColumnPromocao
            // 
            ColumnPromocao.HeaderText = "Promoção";
            ColumnPromocao.MinimumWidth = 6;
            ColumnPromocao.Name = "ColumnPromocao";
            ColumnPromocao.ReadOnly = true;
            ColumnPromocao.Width = 125;
            // 
            // TxtNome
            // 
            TxtNome.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtNome.Location = new Point(180, 110);
            TxtNome.Name = "TxtNome";
            TxtNome.Size = new Size(238, 32);
            TxtNome.TabIndex = 6;
            // 
            // NudQuantidade
            // 
            NudQuantidade.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NudQuantidade.Location = new Point(180, 201);
            NudQuantidade.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            NudQuantidade.Name = "NudQuantidade";
            NudQuantidade.Size = new Size(238, 32);
            NudQuantidade.TabIndex = 7;
            // 
            // CmbCategoria
            // 
            CmbCategoria.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbCategoria.FormattingEnabled = true;
            CmbCategoria.Items.AddRange(new object[] { "Higiene Pessoal", "Doce", "Limpeza", "Frios", "Lacticinios", "Hortifruti", "Bebidas", "Padaria", "Farmacia", "Artigos para o lar" });
            CmbCategoria.Location = new Point(179, 156);
            CmbCategoria.Name = "CmbCategoria";
            CmbCategoria.Size = new Size(239, 32);
            CmbCategoria.TabIndex = 9;
            // 
            // GrbPromocao
            // 
            GrbPromocao.Controls.Add(RdbNao);
            GrbPromocao.Controls.Add(RdbSim);
            GrbPromocao.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GrbPromocao.Location = new Point(466, 191);
            GrbPromocao.Name = "GrbPromocao";
            GrbPromocao.Size = new Size(351, 82);
            GrbPromocao.TabIndex = 10;
            GrbPromocao.TabStop = false;
            GrbPromocao.Text = "Promoção";
            // 
            // RdbNao
            // 
            RdbNao.AutoSize = true;
            RdbNao.Location = new Point(200, 34);
            RdbNao.Name = "RdbNao";
            RdbNao.Size = new Size(66, 28);
            RdbNao.TabIndex = 1;
            RdbNao.TabStop = true;
            RdbNao.Text = "Não";
            RdbNao.UseVisualStyleBackColor = true;
            // 
            // RdbSim
            // 
            RdbSim.AutoSize = true;
            RdbSim.Location = new Point(31, 34);
            RdbSim.Name = "RdbSim";
            RdbSim.Size = new Size(63, 28);
            RdbSim.TabIndex = 0;
            RdbSim.TabStop = true;
            RdbSim.Text = "Sim";
            RdbSim.UseVisualStyleBackColor = true;
            // 
            // ChkPacote
            // 
            ChkPacote.AutoSize = true;
            ChkPacote.Location = new Point(200, 32);
            ChkPacote.Name = "ChkPacote";
            ChkPacote.Size = new Size(96, 28);
            ChkPacote.TabIndex = 1;
            ChkPacote.Text = "Pacote";
            ChkPacote.UseVisualStyleBackColor = true;
            // 
            // ChkUnitario
            // 
            ChkUnitario.AutoSize = true;
            ChkUnitario.Location = new Point(31, 32);
            ChkUnitario.Name = "ChkUnitario";
            ChkUnitario.Size = new Size(101, 28);
            ChkUnitario.TabIndex = 0;
            ChkUnitario.Text = "Unitário";
            ChkUnitario.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ChkUnitario);
            groupBox1.Controls.Add(ChkPacote);
            groupBox1.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(466, 98);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(355, 82);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Status";
            // 
            // TxtIdProduto
            // 
            TxtIdProduto.Location = new Point(238, 310);
            TxtIdProduto.Margin = new Padding(3, 2, 3, 2);
            TxtIdProduto.Name = "TxtIdProduto";
            TxtIdProduto.Size = new Size(180, 23);
            TxtIdProduto.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 316);
            label5.Name = "label5";
            label5.Size = new Size(207, 15);
            label5.TabIndex = 13;
            label5.Text = "ID do produto que você deseja apagar";
            // 
            // TxtPreco
            // 
            TxtPreco.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtPreco.Location = new Point(179, 241);
            TxtPreco.Name = "TxtPreco";
            TxtPreco.Size = new Size(238, 32);
            TxtPreco.TabIndex = 14;
            // 
            // FrmFilho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 566);
            Controls.Add(TxtPreco);
            Controls.Add(label5);
            Controls.Add(TxtIdProduto);
            Controls.Add(groupBox1);
            Controls.Add(GrbPromocao);
            Controls.Add(CmbCategoria);
            Controls.Add(NudQuantidade);
            Controls.Add(TxtNome);
            Controls.Add(DgvProdutos);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(toolStrip1);
            Name = "FrmFilho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastrar Produto";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvProdutos).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudQuantidade).EndInit();
            GrbPromocao.ResumeLayout(false);
            GrbPromocao.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton BtnSalvar;
        private ToolStripButton BtnListar;
        private ToolStripButton BtnExcluir;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView DgvProdutos;
        private TextBox TxtNome;
        private NumericUpDown NudQuantidade;
        private ComboBox CmbCategoria;
        private GroupBox GrbPromocao;
        private CheckBox ChkPacote;
        private CheckBox ChkUnitario;
        private GroupBox groupBox1;
        private RadioButton RdbSim;
        private RadioButton RdbNao;
        private DataGridViewTextBoxColumn ColumnID;
        private DataGridViewTextBoxColumn NomeColumn;
        private DataGridViewTextBoxColumn ColumnCategoria;
        private DataGridViewTextBoxColumn ColumnQuantidade;
        private DataGridViewTextBoxColumn ColumnPreço;
        private DataGridViewTextBoxColumn ColumnStatus;
        private DataGridViewTextBoxColumn ColumnPromocao;
        private TextBox TxtIdProduto;
        private Label label5;
        private TextBox TxtPreco;
    }
}