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
using System.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection;

namespace EBM_Forms
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            getavaialbleports();
            button1.Enabled = false;
            button2.Enabled = false;
        }

        Form2 F2;

        void getavaialbleports()
        {
            String[] ports = SerialPort.GetPortNames();
            comboBox12.Items.AddRange(ports);
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox6.Text = diai(comboBox3.Text, 0x003f);
        }

        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox3.Text = diai(comboBox9.Text, 0x003c);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox14_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                serial.Write(CreateAlu06(Convert.ToByte(numericUpDown1.Value), 0x06, 0x0036, 0xAA55), 0, 8);
                UInt16 btn1 = ReadReponse(serial);
                if (btn1 == 43605)
                {
                    textBox2.Text = "Запись прошла успешно";
                    button1.BackColor = Color.Green;
                }
                else
                {
                    button1.BackColor = Color.Red;
                }
            }
            catch (Exception ex) 
            {
                textBox2.Text = Convert.ToString(ex.Message);
            }
        }
        

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (button3.Text == "Открыть порт")
                {
                    if (comboBox12.Text == "" || comboBox13.Text == "" || comboBox14.Text == "")
                    {
                        textBox2.Text = "Пожалуйста выберите параметры порта";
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
                            textBox2.Text = $"Порт {comboBox12.Text} открыт.";
                            button3.Text = "Закрыть порт";
                        }
                        button1.Enabled = true;
                        button2.Enabled = true;
                    }
                }
                else
                {
                    button3.Text = "Открыть порт";
                    serial.Close();
                    textBox2.Text = $"Порт {comboBox12.Text} закрыт.";
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button1.BackColor = Color.White;
                }
            }

            catch (UnauthorizedAccessException)
            {
                textBox2.Text = "Несанкационированный доступ";
            }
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


        //Ниже функции для обработки протокола Modbus будь он проклят 10 раз!!! 
        void adr(SerialPort serial, decimal nadr, decimal madr)
        {
            try
            {
                serial.Write(CreateAlu06(Convert.ToByte(madr), 0x06, 0x0027, Convert.ToByte(nadr)), 0, 8);
                numericUpDown1.Value = ReadReponse(serial);
            }
            catch
            {
                textBox2.Text = "Порт закрыт или отсутствует связь с устройством";
            }
        }
        string diai(string typediai, Byte regn)
        {
            string boxdiai = "";
            try
            {
                if (typediai == "Вход напряжения")
                {
                    serial.Write(CreateAlu06(Convert.ToByte(numericUpDown1.Value), 0x06, regn, 0x0003), 0, 8);
                    boxdiai = Convert.ToString(ReadReponse(serial));
                }
                else if (typediai == "Дискретный вход")
                {
                    serial.Write(CreateAlu06(Convert.ToByte(numericUpDown1.Value), 0x06, regn, 0x0005), 0, 8);
                    boxdiai = Convert.ToString(ReadReponse(serial));
                }
                else if (typediai == "Сопротивление 65кОм")
                {
                    serial.Write(CreateAlu06(Convert.ToByte(numericUpDown1.Value), 0x06, regn, 0x000E), 0, 8);
                    boxdiai = Convert.ToString(ReadReponse(serial));
                }
                else if (typediai == "Датчик PT1000")
                {
                    serial.Write(CreateAlu06(Convert.ToByte(numericUpDown1.Value), 0x06, regn, 0x0001), 0, 8);
                    boxdiai = Convert.ToString(ReadReponse(serial));
                }
                else if (typediai != "Вход напряжения")
                {
                    textBox2.Text = "Введите верный тип входа ";
                }
                else if (typediai != "Дискретный вход")
                {
                    textBox2.Text = "Введите верный тип входа ";
                }
                else if (typediai != "Сопротивление 65кОм")
                {
                    textBox2.Text = "Введите верный тип входа ";
                }
                else if (typediai != "Датчик PT1000")
                {
                    textBox2.Text = "Введите верный тип входа ";
                }
            }
            catch
            {
                textBox2.Text = "Проверьте конфигурацию порта, порт закрыт или нет ответа устройства";
            }
            return boxdiai;
        }
        void info(SerialPort serial, decimal madr)
        {
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x003c, 0x0001), 0, 8);
            textBox3.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x003d, 0x0001), 0, 8);
            textBox4.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x003e, 0x0001), 0, 8);
            textBox5.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x003f, 0x0001), 0, 8);
            textBox6.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x002c, 0x0001), 0, 8);
            textBox7.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x002d, 0x0001), 0, 8);
            textBox8.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x002e, 0x0001), 0, 8);
            textBox9.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x002f, 0x0001), 0, 8);
            textBox10.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x0040, 0x0001), 0, 8);
            textBox11.Text = Convert.ToString(ReadReponse3(serial));
            serial.Write(CreateAlu03(Convert.ToByte(madr), 0x03, 0x0041, 0x0001), 0, 8);
            textBox12.Text = Convert.ToString(ReadReponse3(serial));

        }
        public static byte[] CreateAlu06(byte address, byte function, ushort regAddress, ushort regValue)
        {
            return CreateSingleValueWriteAlu(address, 0x06, regAddress, regValue);
        }
        public static byte[] CreateAlu03(byte address, byte function, ushort regAddress, ushort regValue)
        {
            return CreateSingleValueWriteAlu(address, 0x03, regAddress, regValue);
        }

        private static byte[] CreateSingleValueWriteAlu(byte address, byte function, ushort regAddress, ushort regValue)
        {
            var result = new byte[8];

            result[0] = address;
            result[1] = function;
            result[2] = (byte)(regAddress >> 8);
            result[3] = (byte)regAddress;
            result[4] = (byte)(regValue >> 8);
            result[5] = (byte)regValue;

            var crc = GetCRC(result, 6);

            result[6] = (byte)crc;
            result[7] = (byte)(crc >> 8);

            return result;
        }

        private static ushort GetCRC(byte[] data, int dataCount)
        {
            ushort crc = 0xFFFF;
            for (int pos = 0; pos < dataCount; pos++)
            {
                crc ^= (UInt16)data[pos];
                for (int i = 8; i != 0; i--)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }

         UInt16 ReadReponse(SerialPort serial)
        {
                var byteBuffer = GetData(serial);
                CheckResponse(byteBuffer);

                var secondRegValue = CreateRegValue(byteBuffer[4], byteBuffer[5]);
                return secondRegValue;
        }

         UInt16 ReadReponse3(SerialPort serial)
        {
                var byteBuffer = GetData3(serial);
                CheckResponse(byteBuffer);

                var secondRegValue = CreateRegValue(byteBuffer[3], byteBuffer[4]);
                return secondRegValue;
        }

        static byte[] GetData(SerialPort serial)
        {
                int offset = 0;
                var byteBuffer = new byte[8];
                while (offset < 8)
                {
                    offset += serial.Read(byteBuffer, offset, byteBuffer.Length - offset);
                }



                return byteBuffer;
        }

        static byte[] GetData3(SerialPort serial)
        {
                int offset = 0;
                var byteBuffer = new byte[7];
                while (offset < 7)
                {
                    offset += serial.Read(byteBuffer, offset, byteBuffer.Length - offset);
                }

                return byteBuffer;
        }

        static void CheckResponse(byte[] respones)
        {
            // здесь проверяем контрольную сумму, номер железки и номер функции
        }

        static UInt16 CreateRegValue(byte hiByte, byte lowByte)
        {
            return (UInt16)(hiByte << 8 | lowByte);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                info(serial, numericUpDown1.Value);
            }
            catch (Exception ex)
            { 
                textBox2.Text = Convert.ToString(ex.Message); 
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox8.Text = diai(comboBox2.Text, 0x002d);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox4.Text = diai(comboBox5.Text, 0x003d);
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox5.Text = diai(comboBox6.Text, 0x003e);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox7.Text = diai(comboBox1.Text, 0x002c);
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox9.Text = diai(comboBox4.Text, 0x002e);
        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox10.Text = diai(comboBox7.Text, 0x002f);
        }

        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox11.Text = diai(comboBox8.Text, 0x0040);
        }

        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox12.Text = diai(comboBox10.Text, 0x0041);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            adr(serial, numericUpDown2.Value, numericUpDown1.Value);
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void терминалToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F2 = new Form2();
            F2.ShowDialog();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
