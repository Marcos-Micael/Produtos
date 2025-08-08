namespace ProjetoProdutos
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
            menuStrip1 = new MenuStrip();
            TsMenu = new ToolStripMenuItem();
            cadastarProdutoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { TsMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // TsMenu
            // 
            TsMenu.DropDownItems.AddRange(new ToolStripItem[] { cadastarProdutoToolStripMenuItem });
            TsMenu.Name = "TsMenu";
            TsMenu.Size = new Size(67, 20);
            TsMenu.Text = "Produtos";
            // 
            // cadastarProdutoToolStripMenuItem
            // 
            cadastarProdutoToolStripMenuItem.Name = "cadastarProdutoToolStripMenuItem";
            cadastarProdutoToolStripMenuItem.Size = new Size(180, 22);
            cadastarProdutoToolStripMenuItem.Text = "Cadastar Produto";
            cadastarProdutoToolStripMenuItem.Click += cadastarProdutoToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Formulario Pai";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem TsMenu;
        private ToolStripMenuItem cadastarProdutoToolStripMenuItem;
    }
}
