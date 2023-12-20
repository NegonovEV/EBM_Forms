using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Modbus.Device;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace EBM_Forms
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            getavaialbleports();
            button1.Enabled = false;
            button2.Enabled = false;
            button4.Enabled = false;
        }
        public void Scans()
        {
            byte slaveId = Convert.ToByte(numericUpDown1.Value);
            ushort registerValue = 0;
            ModbusSerialMaster master = ModbusSerialMaster.CreateRtu(serial);
                for (byte n = 1; n < slaveId + 1;)
                {
                if (button4.Text == "Скан") { break; }
                    progressBar1.Invoke((Action)delegate { progressBar1.PerformStep(); });
                    try
                    {
                        ushort[] readHoldingRegistersRTU = master.ReadHoldingRegisters(n, registerValue, 2);
                        if (readHoldingRegistersRTU[0] != 0)
                        {
                            listBox1.Invoke((Action)delegate { listBox1.Items.Add($"Адрес {n}"); });
                            n++;
                        }
                    }
                    catch (Exception)
                    {
                        n++;
                    }
                }
                progressBar1.Invoke((Action)delegate { progressBar1.Value = 0; });
                serial.Close();
                button3.Invoke((Action)delegate { button3.Text = "Открыть COM"; });
                button4.Invoke((Action)delegate { button4.Enabled = false; });
                button4.Invoke((Action)delegate { button4.Text = "Скан"; });
        }
        

        void getavaialbleports()
        {
            String[] ports = SerialPort.GetPortNames();
            comboBox12.Items.AddRange(ports);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {
            
        }

        private void label12_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox14_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label13_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox13_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox13.Text == "None")
            {
                serial.Parity = Parity.None;
            }
            if (comboBox13.Text == "Even")
            {
                serial.Parity = Parity.Even;
            }
            if (comboBox13.Text == "Odd")
            {
                serial.Parity = Parity.Odd;
            }
            if (comboBox13.Text == "Mark")
            {
                serial.Parity = Parity.Mark;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        public void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox1.Text == "TCP" || comboBox1.Text == "RTU")
            {
                button1.Enabled = true;
                button2.Enabled = true;
            }
            else
            {
                button1.Enabled = false;
                button2.Enabled = false;
            }
                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    comboBox12.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    comboBox12.Enabled = true;
                }

                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    label11.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    label11.Enabled = true;
                }

                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    label12.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    label12.Enabled = true;
                }

                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    comboBox14.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    comboBox14.Enabled = true;
                }

                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    label13.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    label13.Enabled = true;
                }

                if (comboBox1.Text == "TCP" || comboBox1.Text == "")
                {
                    comboBox13.Enabled = false;
                }
                else if (comboBox1.Text == "RTU")
                {
                    comboBox13.Enabled = true;
                }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        public void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "TCP")
            {
                try
                {
                    string ipAddressString = textBox2.Text;
                    int port = int.Parse(textBox3.Text);
                    byte slaveId = Convert.ToByte(numericUpDown1.Value);
                    using (var client = new TcpClient(ipAddressString, port))
                    {
                        var modbusIpMaster = ModbusIpMaster.CreateIp(client);
                        ushort registerAddress = ushort.Parse(textBox1.Text);
                        ushort[] readHoldingRegisters = modbusIpMaster.ReadHoldingRegisters(slaveId, registerAddress, 1);
                        textBox4.Text = Convert.ToString(readHoldingRegisters[0] + "\n" + " Чтение успешно \n") ;
                    }
                }
                catch(Exception ex) 
                {
                    textBox4.Text = Convert.ToString(ex.Message);       
                }
            } 
            else if (comboBox1.Text == "RTU")
            {
                try
                {
                    ModbusSerialMaster master = ModbusSerialMaster.CreateRtu(serial);
                    byte slaveId = Convert.ToByte(numericUpDown1.Value);
                    ushort registerAddressRTU = ushort.Parse(textBox1.Text);
                    ushort registerAddress = ushort.Parse(textBox1.Text);
                    ushort[] readHoldingRegistersRTU = master.ReadHoldingRegisters(slaveId, registerAddress, 1);
                    textBox4.Text = Convert.ToString(readHoldingRegistersRTU[0] + "\n" + " Чтение успешно \n");
                }
                catch (Exception ex)
                {
                    textBox4.Text = Convert.ToString(ex.Message);
                }
            }
        }

        public void button2_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.Text == "TCP")
            {
                try
                {
                    string ipAddressString = textBox2.Text;
                    int port = int.Parse(textBox3.Text);
                    byte slaveId = Convert.ToByte(numericUpDown1.Value);
                    ushort registerValue = ushort.Parse(textBox5.Text);
                    using (var client = new TcpClient(ipAddressString, port))
                    {
                        var modbusIpMaster = ModbusIpMaster.CreateIp(client);
                        ushort registerAddress = ushort.Parse(textBox1.Text);
                        modbusIpMaster.WriteSingleRegister(slaveId, registerAddress, registerValue);
                        ushort[] readHoldingRegisters = modbusIpMaster.ReadHoldingRegisters(slaveId, registerAddress, 1);
                        textBox4.Text = Convert.ToString(readHoldingRegisters[0] + "\n" + " Запись прошла успешно \n");
                    }
                }
                catch (Exception ex)
                {
                    textBox4.Text = Convert.ToString(ex.Message);
                }
            }
            else if (comboBox1.Text == "RTU")
            {
                try
                {
                    ModbusSerialMaster master = ModbusSerialMaster.CreateRtu(serial);
                    byte slaveId = Convert.ToByte(numericUpDown1.Value);
                    ushort registerAddressRTU = ushort.Parse(textBox1.Text);
                    ushort registerAddress = ushort.Parse(textBox1.Text);
                    ushort registerValue = ushort.Parse(textBox5.Text);
                    master.WriteSingleRegister(slaveId, registerAddress, registerValue);
                    ushort[] readHoldingRegistersRTU = master.ReadHoldingRegisters(slaveId, registerAddress, 1);
                    textBox4.Text = Convert.ToString(readHoldingRegistersRTU[0] + "\n" + " Запись прошла успешно \n");
                }
                catch (Exception ex)
                {
                    textBox4.Text = Convert.ToString(ex.Message);
                }
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        public void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (button3.Text == "Открыть COM")
                {
                    if (comboBox12.Text == "" || comboBox13.Text == "" || comboBox14.Text == "")
                    {
                        textBox4.Text = "Пожалуйста выберите параметры порта";
                    }
                    else
                    {
                        serial.PortName = comboBox12.Text;
                        serial.BaudRate = Convert.ToInt32(comboBox14.Text);
                        serial.Handshake = Handshake.None;
                        serial.DataBits = 8;
                        serial.StopBits = StopBits.One;
                        serial.ReadTimeout = 1000;
                        serial.WriteTimeout = 1000;
                        serial.Open();
                        if (serial.IsOpen)
                        {
                            textBox4.Text = $"Порт {comboBox12.Text} открыт.";
                            button3.Text = "Закрыть COM";
                            button4.Enabled = true;
                        }
                    }
                }
                else
                {
                    button3.Text = "Открыть COM";
                    serial.Close();
                    textBox4.Text = $"Порт {comboBox12.Text} закрыт.";
                    button4.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button1.BackColor = Color.White;
                }
            }

            catch (UnauthorizedAccessException)
            {
                textBox4.Text = "Несанкационированный доступ";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (button4.Text == "Скан")
            {
                button4.Text = "Стоп";
                if (comboBox1.Text == "RTU")
                {
                    listBox1.Items.Clear();
                    Thread myThread = new Thread(Scans);
                    myThread.Start();
                }
            }
            else if (button4.Text == "Стоп")
            {
                button4.Text = "Скан";
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
