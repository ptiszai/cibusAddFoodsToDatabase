using cibusAddFoodsToDatabase.core;
using cibusAddFoodsToDatabase.core.db_mysql.models;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cibusAddFoodsToDatabase
{
    public partial class cLogin : Form
    {
        #region public properties
        #endregion

        #region public variables
        #endregion

        #region private variables
        private cUser user;
        //  private ResourceManager rm, rm_g;
        // private bool dbAccess;

        #endregion

        #region public eventHandlers
        public login login;
        //public Action<bool> ReceivedUser;
        //public Action<string[]> ReceiveddbAccess;
        #endregion

        #region public functions
        //--------------------------------------
        public cLogin(ref cUser user_a)
        {
            user = user_a;
            login = new login();            
            InitializeComponent();
            LPassword_textBox.PasswordChar = '*';

            //Thread.CurrentThread.CurrentCulture = culture_a;
            //Thread.CurrentThread.CurrentUICulture = culture_a;
            //  rm = new ResourceManager("WinGLScanEdit.LoginForm", System.Reflection.Assembly.GetExecutingAssembly());
            //  pw_groupBox.Text = rm.GetString("pw_groupBox.Text");
            //   Llogin_btn.Text = rm.GetString("Llogin_btn.Text");
            //  LPWD_visible_checkBox.Text = rm.GetString("LPWD_visible_checkBox.Text");
            //  LExit_btn.Text = rm.GetString("LExit_btn.Text");

            //  rm_g = new ResourceManager("WinGLScanEdit.Properties.Resources", System.Reflection.Assembly.GetExecutingAssembly());

            StartPosition = FormStartPosition.CenterParent;
        }
        #endregion

        #region private functions       
        #endregion

        #region private event handler functions 
        //--------------------------------------
        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (LPWD_visible_checkBox.Checked)
            {
                LPassword_textBox.PasswordChar = '\0';
            }
            else
            {
                LPassword_textBox.PasswordChar = '*';
            }
        }

        private void LPWD_visible_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (LPWD_visible_checkBox.Checked)
            {
                LPassword_textBox.PasswordChar = '\0';
            }
            else
            {
                LPassword_textBox.PasswordChar = '*';
            }
        }

        //--------------------------------------
        private void Llogin_btn_Click(object sender, EventArgs e)
        {
            user.uname = "";
            user.ulevel = 0;
            if (string.IsNullOrEmpty(LUsername_textBox.Text))
            {
                Close();
            }
            if (string.IsNullOrEmpty(LPassword_textBox.Text))
            {
                Close();
            }
            else
            {
                if (LUsername_textBox.Text.Length < 3)
                {
                    MessageBox.Show("Felhasználói név 2 karakternél nagyobbnak kell legyen!");
                    return;
                }
                if (LPassword_textBox.Text.Length < 7)
                {
                    MessageBox.Show("Jelszó minimum 8 karakter hosszú!");
                    return;
                }
                cUser  _user = login.CurrentUser(LUsername_textBox.Text);
                if (_user != null)
                {
                    if (HelperFunctions.VerifyMd5Hash(LPassword_textBox.Text, _user.upwd!))
                    {
                        MessageBox.Show("Jelszó jó!");
                    }
                    else
                    {
                        MessageBox.Show("Hibás a jelszó!\nPróbáld újra.");
                        return;
                    }
                    user.uid = _user.uid;
                    user.ufullname = _user.ufullname!;
                    user.uname = _user.uname!;
                    user.ulevel = _user.ulevel!;                   
                }
                else 
                {
                    MessageBox.Show("Felhasználói név hibás!\nPróbáld újra.");
                    return;
                }
                Close();
                return;
                

            }
            /* if (dbAccess)
             {
                 if (string.IsNullOrEmpty(LUsername_textBox.Text))
                 {
                     MessageBox.Show("User name is empty.");
                     return;
                 }
             }
             if (LPassword_textBox.Text.Length < 6)
             {
                 MessageBox.Show("Password is short, minimum length is 6 characters.");
                 return;
             }

            if (!dbAccess)
             {
                 string _passwordFromIni = "";
                 try
                 {
                     //  _passwordFromIni = INiFile.GetIniFileString(Directory.GetCurrentDirectory() + "\\WinGLScanEdit.ini", "General", "password", "");
                     //  if (_passwordFromIni == "")
                     //  {
                     //      throw new Exception("password key is empty in 'WinGLScanEdit.ini' !");
                     //  }
                 }
                 catch (Exception ex)
                 {
                     //   Console.WriteLine("An error occurred: '{0}'", e);
                     MessageBox.Show(ex.ToString());
                     return;
                 }
                 using (MD5 md5Hash = MD5.Create())
                 {
                     //string _pwdMD5 = HelperFunctions.GetMd5Hash(md5Hash, "bakonyi"); //86d6435fe56d46425e2a6158d85a2560 

                     bool _result = false;
                     if (HelperFunctions.VerifyMd5Hash(md5Hash, LPassword_textBox.Text, _passwordFromIni))
                     {
                         _result = true;
                     }
                     if (ReceivedUser != null)
                     {
                         ReceivedUser(_result);
                         if (_result)
                             Close();
                     }
                 }
             }
             else
             {
                 if (ReceiveddbAccess != null)
                 {
                     string[] user = new string[2];
                     user[0] = LUsername_textBox.Text;
                     user[1] = LPassword_textBox.Text;
                     ReceiveddbAccess(user);
                 }
                 Close();
             }*/
        }
        #endregion

        private void LExit_btn_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
