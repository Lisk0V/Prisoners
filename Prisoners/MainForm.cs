using Newtonsoft.Json;
using Prisoners.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Prisoners
{
    public partial class MainForm : Form
    {
        private TextBox textBox1;
        private Button buttonJson;
        private Button buttonXml;

        public MainForm()
        {
            this.Text = "Тюрьма";
            this.Size = new System.Drawing.Size(600, 400);

            textBox1 = new TextBox();
            textBox1.Multiline = true;
            textBox1.Dock = DockStyle.Fill;
            textBox1.ScrollBars = ScrollBars.Vertical;

            buttonJson = new Button();
            buttonJson.Text = "Загрузить JSON";
            buttonJson.Location = new System.Drawing.Point(10, 10);
            buttonJson.Size = new System.Drawing.Size(180, 30);
            buttonJson.Click += new EventHandler(ButtonJson_Click);

            buttonXml = new Button();
            buttonXml.Text = "Загрузить XML";
            buttonXml.Location = new System.Drawing.Point(200, 10);
            buttonXml.Size = new System.Drawing.Size(180, 30);
            buttonXml.Click += new EventHandler(ButtonXml_Click);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 60;
            panel.Controls.Add(buttonJson);
            panel.Controls.Add(buttonXml);

            this.Controls.Add(textBox1);
            this.Controls.Add(panel);
        }

        private void ButtonJson_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите JSON файл";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string jsonText = File.ReadAllText(dialog.FileName);
                Prison prison = JsonConvert.DeserializeObject<Prison>(jsonText);
                ShowPrisonInfo(prison);
            }
        }

        private void ButtonXml_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите XML файл";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Prison));
                FileStream stream = new FileStream(dialog.FileName, FileMode.Open);
                Prison prison = (Prison)serializer.Deserialize(stream);
                stream.Close();
                ShowPrisonInfo(prison);
            }
        }

        private void ShowPrisonInfo(Prison prison)
        {
            textBox1.Clear();
            textBox1.AppendText("ТЮРЬМА: " + prison.Name + Environment.NewLine);
            textBox1.AppendText("АДРЕС: " + prison.Address + Environment.NewLine);
            textBox1.AppendText(Environment.NewLine);
            textBox1.AppendText("ЗАКЛЮЧЕННЫЕ:" + Environment.NewLine);

            for (int i = 0; i < prison.Prisoners.Count; i++)
            {
                Prisoner p = prison.Prisoners[i];
                textBox1.AppendText("ID: " + p.Id + Environment.NewLine);
                textBox1.AppendText("ФИО: " + p.FullName + Environment.NewLine);
                textBox1.AppendText("Преступление: " + p.Crime + Environment.NewLine);
                textBox1.AppendText("Камера: " + p.CellNumber + Environment.NewLine);
                textBox1.AppendText("------------------------" + Environment.NewLine);
            }
        }
        
        private void MainForm_Load(object sender, EventArgs e)
        {

        }

       
    }
}
