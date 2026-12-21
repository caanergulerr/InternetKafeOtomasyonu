using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class OturumBaslatForm : DevExpress.XtraEditors.XtraForm
    {
        public bool IsLimited { get; private set; }
        public int DurationMinutes { get; private set; }

        public OturumBaslatForm()
        {
            InitializeComponent();
            radioGroupSecenek.SelectedIndex = 0; // Default to "Süresiz" so there is always a selection
        }

        public void SetMaxDuration(int maxMinutes)
        {
            // Limit options if a reservation is coming up
            if (maxMinutes > 0)
            {
                // Disable Unlimited option (assuming index 0 is Unlimited)
                var items = radioGroupSecenek.Properties.Items;
                if (items.Count > 0)
                {
                    items[0].Enabled = false; // Disable "Süresiz"
                }

                // Force "Timed" selection
                radioGroupSecenek.SelectedIndex = 1;

                // Cap the duration
                numSure.Properties.MaxValue = maxMinutes;
                if (numSure.Value > maxMinutes) numSure.Value = maxMinutes;
                
                // Show warning (Dynamically add label or just set title)
                this.Text = $"Oturum Aç (Maksimum {maxMinutes} dk)";
                MessageBox.Show($"Bu masada {maxMinutes} dakika sonra rezervasyon var. Süresiz oturum açılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void radioGroupSecenek_SelectedIndexChanged(object sender, EventArgs e)
        {
            // First item (index 0) is Unlimited (false), Second (index 1) is Timed (true)
            // But checking property value is safer if we assigned values in designerItem
            // Casting the value from the selected item
            bool isLimited = (bool)radioGroupSecenek.Properties.Items[radioGroupSecenek.SelectedIndex].Value;
            numSure.Enabled = isLimited;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            IsLimited = (bool)radioGroupSecenek.Properties.Items[radioGroupSecenek.SelectedIndex].Value;
            DurationMinutes = Convert.ToInt32(numSure.Value);
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
