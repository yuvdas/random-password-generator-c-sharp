using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RandomPasswordGenerator
{
    public partial class Form1 : Form
    {
        string[] characters = { "!", "\"", "#", "$", "%", "&", "\\", "'", "(", ")", "*", "+", ",", "-", ".", "/", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", ":", ";", "<", "=", ">", "?", "@", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "V", "W", "X", "Y", "Z", "[", "]", "^", "_", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", "{", "|", "}", "~" };//all ascii characters with assigned indexes
        List<string> password = new List<string>();
        int index;
        string finalPassword, add;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            password.Clear();//clears password for next one
            finalPassword = "";//clears finalPassword
            Random random = new Random();//random number generator
            int length = int.Parse(textBox1.Text);
            for (int i = 0; i < length; i++)//repeats as many times as inputted password length
            {
                index = random.Next(0, 91);//random index in characters
                add = characters[index];//value to append to password from characters
                password.Add(add);//appends valye to password
            }
            for (int letter = 0; letter < password.Count; letter++)
            {
                finalPassword = finalPassword + password[letter];//adds password letter from list to string
            }
            textBox2.Text = finalPassword;//outputs result
        }
    }
}
