namespace winforms_zh_gyak
{
    partial class list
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
            szegediMagashegyiVadrezervátumToolStripMenuItem = new ToolStripMenuItem();
            hozzáadádToolStripMenuItem = new ToolStripMenuItem();
            listázásToolStripMenuItem = new ToolStripMenuItem();
            dgw_allatok = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_allatok).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { szegediMagashegyiVadrezervátumToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // szegediMagashegyiVadrezervátumToolStripMenuItem
            // 
            szegediMagashegyiVadrezervátumToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hozzáadádToolStripMenuItem, listázásToolStripMenuItem });
            szegediMagashegyiVadrezervátumToolStripMenuItem.Name = "szegediMagashegyiVadrezervátumToolStripMenuItem";
            szegediMagashegyiVadrezervátumToolStripMenuItem.Size = new Size(207, 20);
            szegediMagashegyiVadrezervátumToolStripMenuItem.Text = "Szegedi Magashegyi Vadrezervátum";
            // 
            // hozzáadádToolStripMenuItem
            // 
            hozzáadádToolStripMenuItem.Name = "hozzáadádToolStripMenuItem";
            hozzáadádToolStripMenuItem.Size = new Size(132, 22);
            hozzáadádToolStripMenuItem.Text = "Hozzáadád";
            hozzáadádToolStripMenuItem.Click += Add;
            // 
            // listázásToolStripMenuItem
            // 
            listázásToolStripMenuItem.Name = "listázásToolStripMenuItem";
            listázásToolStripMenuItem.Size = new Size(132, 22);
            listázásToolStripMenuItem.Text = "Listázás";
            listázásToolStripMenuItem.Click += listazas_click;
            // 
            // dgw_allatok
            // 
            dgw_allatok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_allatok.Location = new Point(12, 27);
            dgw_allatok.Name = "dgw_allatok";
            dgw_allatok.Size = new Size(776, 411);
            dgw_allatok.TabIndex = 1;
            dgw_allatok.CellMouseClick += update;
            // 
            // list
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgw_allatok);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "list";
            Text = "Szegedi Magashegyi Vadrezervátum App";
            Load += list_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_allatok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem szegediMagashegyiVadrezervátumToolStripMenuItem;
        private ToolStripMenuItem hozzáadádToolStripMenuItem;
        private ToolStripMenuItem listázásToolStripMenuItem;
        private DataGridView dgw_allatok;
    }
}
