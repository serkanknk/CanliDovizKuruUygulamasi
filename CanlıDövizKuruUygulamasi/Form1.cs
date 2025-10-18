using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace CanlıDövizKuruUygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
       
        private void Form1_Load(object sender, EventArgs e)
        {
         


            string bugun = "http://www.tcmb.gov.tr/kurlar/today.xml";
            var xmldoc = new XmlDocument();
            try
            {
                
                xmldoc.Load(bugun);
                DateTime tarih = Convert.ToDateTime(xmldoc.SelectSingleNode("//Tarih_Date").Attributes["Tarih"].Value);
                var dolarAlis = xmldoc.SelectSingleNode("//Currency[@Kod='USD']/BanknoteBuying").InnerXml;
                dolarAlisLbl.Text = dolarAlis.ToString();

                var dolarSatis = xmldoc.SelectSingleNode("//Currency[@Kod='USD']/BanknoteSelling").InnerXml;
                dolarSatisTbl.Text = dolarSatis.ToString();

                var euroAlis = xmldoc.SelectSingleNode("//Currency[@Kod='EUR']/BanknoteBuying").InnerXml;
                euroAlısLbl.Text = euroAlis.ToString();

                var euroSatis = xmldoc.SelectSingleNode("//Currency[@Kod='EUR']/BanknoteSelling").InnerXml;
                euroSatisLbl.Text = euroSatis.ToString();

                var sterlinAlis = xmldoc.SelectSingleNode("//Currency[@Kod='GBP']/BanknoteBuying").InnerXml;
                sterlinAlisLbl.Text = sterlinAlis.ToString();

                var sterlinSatis = xmldoc.SelectSingleNode("//Currency[@Kod='GBP']/BanknoteSelling").InnerXml;
                sterlinSatisLbl.Text = sterlinSatis.ToString();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: ", ex.Message);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Dolar Alış")
            {
                kurTxt.Text = dolarAlisLbl.Text;
            }
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Dolar Satış")
            {
                kurTxt.Text = dolarSatisTbl.Text;
            }
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Euro Alış")
            {
                kurTxt.Text = euroAlısLbl.Text;
            }
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Euro Satış")
            {
                kurTxt.Text = euroSatisLbl.Text;
            }
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Sterlin Alış")
            {
                kurTxt.Text = sterlinAlisLbl.Text;
            }
            if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Sterlin Satış")
            {
                kurTxt.Text = sterlinSatisLbl.Text;
            }

            miktarTxt.Text = "";
            tutarTxt.Text = "";
            kalanTxt.Text = "";
        }

        double kur, miktar, tutar;

        private void button4_Click(object sender, EventArgs e)
        {
            kur =Convert.ToDouble(kurTxt.Text);
            int miktar = Convert.ToInt32(miktarTxt.Text);
            int tutar = Convert.ToInt32(miktar/kur);
            tutarTxt.Text = tutar.ToString();
            double kalan;
            kalan =miktar % kur;
            kalanTxt.Text = kalan.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            kurTxt.Text = kurTxt.Text.Replace(".",",");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            kur = Convert.ToDouble(kurTxt.Text);
            miktar =Convert.ToDouble(miktarTxt.Text);

            tutar =kur*miktar;
            tutarTxt.Text=tutar.ToString();
        }
    }
}
