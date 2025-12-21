using DevExpress.XtraSplashScreen;
using System;
using System.Drawing;
using System.Windows.Forms;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class SplashScreen1 : SplashScreen
    {
        public SplashScreen1()
        {
            InitializeComponent();
            this.labelCopyright.Text = "Copyright © 2025";
            this.labelStatus.Text = "Başlatılıyor...";
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }
    }
}
