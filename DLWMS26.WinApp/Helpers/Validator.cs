namespace DLWMS26.WinApp.Helpers
{
    public class Validator
    {
        public static bool ObaveznoPolje(Control control, ErrorProvider err, string kljucPoruke = Kljucevi.RequiredField)
        {
            bool error = false;

            if (control is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
                error = true;
            else if(control is ComboBox comboBox && comboBox.SelectedIndex == -1)
                error = true;
            else if (control is PictureBox pictureBox && pictureBox.Image == null)
                error = true;           

            if (error)
            {
                err.SetError(control, Resursi.GetString(kljucPoruke));
                return false;
            }
            err.Clear();
            return true;
        }
    }
}
