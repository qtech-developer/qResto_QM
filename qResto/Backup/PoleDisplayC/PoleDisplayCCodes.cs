using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
namespace PoleDisplayC
{
    public class PoleDisplayCCodes
    {
        public void PoleDisplayCMessage(string message1, string message2, string port)
        {
            

            Microsoft.VisualBasic.Devices.Computer comp = new Microsoft.VisualBasic.Devices.Computer();
            
            using (SerialPort com_port = comp.Ports.OpenSerialPort(port))
            {
                com_port.BaudRate = 9600;
                com_port.DataBits = 8;
                com_port.Parity = Parity.None;
                com_port.StopBits = StopBits.One;

                //clear screen
                com_port.Write("\x0C");

                if (message2 == string.Empty)
                    com_port.Write(message1);
                else
                {

                    if (message1.Length >= 20)
                        com_port.Write(message1.Substring(0, 19));
                    else
                        com_port.Write(message1);

                    //move cursor down
                    com_port.Write("\x0A");

                    //move cursor to the left most.
                    com_port.Write("\x0D");

                    com_port.Write(message2);

                }
            }
        }
    }
}
