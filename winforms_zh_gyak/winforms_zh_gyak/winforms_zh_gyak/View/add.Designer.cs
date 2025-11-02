namespace winforms_zh_gyak.View
{
    partial class Add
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
            ok_btn = new Button();
            cancel_btn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            tb_nev = new TextBox();
            cb_nem = new ComboBox();
            nUD_eletkor = new NumericUpDown();
            nUD_tomeg = new NumericUpDown();
            cb_faj = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nUD_eletkor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nUD_tomeg).BeginInit();
            SuspendLayout();
            // 
            // ok_btn
            // 
            ok_btn.Location = new Point(246, 230);
            ok_btn.Name = "ok_btn";
            ok_btn.Size = new Size(75, 23);
            ok_btn.TabIndex = 0;
            ok_btn.Text = "OK";
            ok_btn.UseVisualStyleBackColor = true;
            ok_btn.Click += ok_btn_Click;
            // 
            // cancel_btn
            // 
            cancel_btn.DialogResult = DialogResult.Cancel;
            cancel_btn.Location = new Point(120, 230);
            cancel_btn.Name = "cancel_btn";
            cancel_btn.Size = new Size(75, 23);
            cancel_btn.TabIndex = 1;
            cancel_btn.Text = "Mégse";
            cancel_btn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(120, 18);
            label1.Name = "label1";
            label1.Size = new Size(25, 15);
            label1.TabIndex = 2;
            label1.Text = "Faj:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(115, 56);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 3;
            label2.Text = "Életkor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(115, 92);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 4;
            label3.Text = "Tömeg:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(120, 129);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 5;
            label4.Text = "Nem:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(120, 170);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 6;
            label5.Text = "Név:";
            // 
            // tb_nev
            // 
            tb_nev.Location = new Point(185, 167);
            tb_nev.Name = "tb_nev";
            tb_nev.Size = new Size(100, 23);
            tb_nev.TabIndex = 11;
            // 
            // cb_nem
            // 
            cb_nem.FormattingEnabled = true;
            cb_nem.Location = new Point(185, 126);
            cb_nem.Name = "cb_nem";
            cb_nem.Size = new Size(100, 23);
            cb_nem.TabIndex = 12;
            // 
            // nUD_eletkor
            // 
            nUD_eletkor.Location = new Point(185, 54);
            nUD_eletkor.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            nUD_eletkor.Name = "nUD_eletkor";
            nUD_eletkor.Size = new Size(120, 23);
            nUD_eletkor.TabIndex = 13;
            // 
            // nUD_tomeg
            // 
            nUD_tomeg.DecimalPlaces = 1;
            nUD_tomeg.Location = new Point(185, 90);
            nUD_tomeg.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nUD_tomeg.Name = "nUD_tomeg";
            nUD_tomeg.Size = new Size(120, 23);
            nUD_tomeg.TabIndex = 14;
            nUD_tomeg.ThousandsSeparator = true;
            nUD_tomeg.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cb_faj
            // 
            cb_faj.FormattingEnabled = true;
            cb_faj.Location = new Point(185, 18);
            cb_faj.Name = "cb_faj";
            cb_faj.Size = new Size(121, 23);
            cb_faj.TabIndex = 15;
            // 
            // Add
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 301);
            Controls.Add(cb_faj);
            Controls.Add(nUD_tomeg);
            Controls.Add(nUD_eletkor);
            Controls.Add(cb_nem);
            Controls.Add(tb_nev);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cancel_btn);
            Controls.Add(ok_btn);
            Name = "Add";
            Text = "add";
            ((System.ComponentModel.ISupportInitialize)nUD_eletkor).EndInit();
            ((System.ComponentModel.ISupportInitialize)nUD_tomeg).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ok_btn;
        private Button cancel_btn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox tb_nev;
        private ComboBox cb_nem;
        private NumericUpDown nUD_eletkor;
        private NumericUpDown nUD_tomeg;
        private ComboBox cb_faj;
    }
}