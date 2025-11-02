using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using winforms_zh_gyak.Controller;
using winforms_zh_gyak.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace winforms_zh_gyak.View
{
    public partial class Add : Form
    {
        private EgyedController controller;
        private Allat? allat = null;

        public Add(EgyedController controller, Allat? allat = null)
        {
            InitializeComponent();
            this.controller = controller;
            this.allat = allat;

            cb_faj.Items.AddRange(new object[] 
            {
                "gímszarvas",
                "muflon",
                "őz",
                "dámszarvas",
                "vaddisznó",
                "aranysakál",
                "róka",
                "rétisas"
            });
            cb_faj.SelectedIndex = 0;

            cb_nem.Items.AddRange(new object[] 
            {
                "nőstény",
                "hím"
            });
            cb_nem.SelectedIndex = 0;


            if (allat != null) 
            {
                cb_faj.Text = allat.Faj;
                nUD_eletkor.Value = allat.Eletkor;
                nUD_tomeg.Value = (decimal)allat.Tomeg;
                cb_nem.Text= allat.Nem;
                tb_nev.Text= allat.Nev;
            }
        }

        private void ok_btn_Click(object sender, EventArgs e)
        {
            string faj = cb_faj.Text;
            int eletkor = (int)nUD_eletkor.Value;
            double tomeg = (double)nUD_tomeg.Value;
            string nem = cb_nem.Text;
            string nev = tb_nev.Text;

            if (nev == string.Empty) // || heroname == string.Empty (ha másik mezo is nincs alapbol kitoltve)
            {
                MessageBox.Show("Kötelező megadni az állat nevét!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool modification = allat != null;
            if (allat == null)
                allat = new Allat();

            allat.Faj = faj;
            allat.Eletkor = eletkor;
            allat.Tomeg = tomeg;
            allat.Nem = nem;
            allat.Nev = nev;

            bool success=false;
            if (modification)
                success = controller.ModifyAllat(allat);
            else
                success = controller.AddAllat(allat);

            if (!success)
            {
                MessageBox.Show("Probléma merült fel a műveletnél!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Abort;
            }

            DialogResult = DialogResult.OK;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
