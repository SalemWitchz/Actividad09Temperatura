using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Actividad09Temperatura
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);
        public SerialPort ArduinoPort { get; }
        public Form1()
        {
            InitializeComponent();
            this.btnDesconectar.Enabled = false;
            this.btnDesconectar.BackColor = System.Drawing.Color.Gray;
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM11"; //depende del equipo
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btnConectar.Click += btnConectar_Click;
        }
        
        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
            //throw new NotImpementException();
        }
        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirTxt), dato);
                }
                catch
                {
                    System.Console.WriteLine("Error");
                }
            }
            else
            {
                lbTemperatura.Text = dato;
            }
        }
        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = false;
            btnDesconectar.Enabled = false;
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }
                if (int.TryParse(tbLimiteTemp.Text, out int temperaturaLimit))
                {
                    string LimiteString = temperaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numericos en el limite de temperatura", "Error del valor",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lbConexxion.Text = "Conexion OK";
                lbConexxion.ForeColor = System.Drawing.Color.Linen;
            }
            catch {
                MessageBox.Show("Configura el puerto de comunicacion correcto o Desconecte", "Error de Puerto de Comunicacion",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lbConexxion.Text = "Desconectado";
            lbConexxion.ForeColor = System.Drawing.Color.Red;
            lbTemperatura.Text = "00.00";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
