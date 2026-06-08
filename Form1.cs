namespace ASCII_ART
{
    using System;
    using System.Drawing;
    using System.IO;
    using System.Text;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        private Bitmap? _currentImage;
        private string _currentAsciiArt = string.Empty;
        private string _currentImagePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            btnUlozit.Enabled = false;
            btnKopirovat.Enabled = false;
            btnReset.Enabled = false;
            btnOtevritTxt.Enabled = false;

            PopulateCharsetOptions();

            AllowDrop = true;
        }

        private void PopulateCharsetOptions()
        {
            cmbCharset.Items.Add("Standard");
            cmbCharset.Items.Add("Detailní");
            cmbCharset.Items.Add("Minimální");
            cmbCharset.SelectedIndex = 0;
        }

        private void BtnNacistObrazek_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Obrázkové soubory|*.bmp;*.jpg;*.jpeg;*.png;*.gif;*.tiff";
                ofd.Title = "Vyberte obrázek pro konverzi";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadImageFile(ofd.FileName);
                }
            }
        }

        private void LoadImageFile(string filePath)
        {
            try
            {
                _currentImage?.Dispose();
                _currentImage = new Bitmap(filePath);
                _currentImagePath = filePath;

                DisplayLoadedImage();
                ResetConversionState();
                ShowLoadSuccessMessage();
            }
            catch (Exception ex)
            {
                ShowError($"Chyba při načítání obrázku: {ex.Message}");
                UpdateStatus("✗ Obrázek se nepodařilo načíst");
            }
        }

        private void DisplayLoadedImage()
        {
            picNahled.Image = _currentImage;
            picNahled.Visible = true;
        }

        private void ResetConversionState()
        {
            btnReset.Enabled = true;
            btnOtevritTxt.Enabled = false;
            _currentAsciiArt = string.Empty;
        }

        private void ShowLoadSuccessMessage()
        {
            string fileName = Path.GetFileName(_currentImagePath);
            int width = _currentImage?.Width ?? 0;
            int height = _currentImage?.Height ?? 0;
            UpdateStatus($"✓ Načteno: {fileName} ({width}×{height}px)");
        }

        private void BtnKonvertovat_Click(object sender, EventArgs e)
        {
            if (_currentImage == null)
            {
                ShowWarning("Nejdříve načtěte obrázek.");
                return;
            }

            int width = (int)nudSirka.Value;
            int depth = trkHloubka.Value;

            if (!ValidateConversionParameters(width, depth))
                return;

            PerformConversion(width, depth);
        }

        private void PerformConversion(int width, int depth)
        {
            try
            {
                btnKonvertovat.Enabled = false;
                UpdateStatus("Konverze probíhá");
                Application.DoEvents();

                DateTime startTime = DateTime.Now;
                _currentAsciiArt = ConvertImageToAscii(_currentImage, width, depth, chkInvertovat.Checked);
                TimeSpan elapsed = DateTime.Now - startTime;

                EnableOutputButtons();
                DisplayConversionSuccess(elapsed);
            }
            catch (Exception ex)
            {
                ShowError($"Konverze selhala: {ex.Message}");
                UpdateStatus("✗ Konverze se nezdařila");
            }
            finally
            {
                btnKonvertovat.Enabled = true;
            }
        }

        private void EnableOutputButtons()
        {
            btnUlozit.Enabled = true;
            btnKopirovat.Enabled = true;
            btnOtevritTxt.Enabled = true;
        }

        private void DisplayConversionSuccess(TimeSpan elapsed)
        {
            int charCount = _currentAsciiArt.Length;
            UpdateStatus($"✓ Hotovo! ({charCount} znaků, {elapsed.TotalMilliseconds:F0}ms)");
        }

        private bool ValidateConversionParameters(int width, int depth)
        {
            if (width < 50)
            {
                ShowWarning("Šířka musí být minimálně 50 znaků.");
                return false;
            }

            bool isLowWidth = width < 80;

            if (isLowWidth && depth < 8)
            {
                ShowWarning("Při šířce pod 60 musí být hloubka minimálně 8.");
                return false;
            }

            return true;
        }

        private void BtnUlozit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentAsciiArt))
            {
                ShowInfo("Není co ukládat. Nejdříve proveďte konverzi.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Textové soubory|*.txt";
                sfd.DefaultExt = "txt";
                sfd.FileName = Path.GetFileNameWithoutExtension(_currentImagePath) + "_ascii.txt";
                sfd.Title = "Uložit ASCII art";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    SaveAsciiArtToFile(sfd.FileName);
                }
            }
        }

        private void SaveAsciiArtToFile(string filePath)
        {
            try
            {
                string content = BuildAsciiArtContent();
                File.WriteAllText(filePath, content, Encoding.UTF8);
                UpdateStatus($"✓ Uloženo: {Path.GetFileName(filePath)}");
                ShowInfo("Soubor byl úspěšně uložen.");
            }
            catch (Exception ex)
            {
                ShowError($"Chyba při ukládání: {ex.Message}");
            }
        }

        private string BuildAsciiArtContent()
        {
            StringBuilder content = new StringBuilder();

            AddHeader(content);
            AddMetadata(content);
            AddAsciiArt(content);

            return content.ToString();
        }

        private void AddHeader(StringBuilder content)
        {
            content.AppendLine("╔════════════════════════════════════════╗");
            content.AppendLine("║        ASCII Art Export                ║");
            content.AppendLine("╚════════════════════════════════════════╝");
            content.AppendLine();
        }

        private void AddMetadata(StringBuilder content)
        {
            content.AppendLine($"Zdroj: {Path.GetFileName(_currentImagePath)}");
            content.AppendLine($"Vytvořeno: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine($"Šířka: {nudSirka.Value} znaků");
            content.AppendLine($"Hloubka: {trkHloubka.Value}");
            content.AppendLine($"Inverze: {(chkInvertovat.Checked ? "Ano" : "Ne")}");
            content.AppendLine($"Znaky: {cmbCharset.SelectedItem}");
            content.AppendLine($"Velikost: {_currentAsciiArt.Length} znaků");
            content.AppendLine();
            content.AppendLine(new string('═', 40));
            content.AppendLine();
        }

        private void AddAsciiArt(StringBuilder content)
        {
            content.Append(_currentAsciiArt);
        }

        private void BtnKopirovat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentAsciiArt))
            {
                ShowInfo("Není co kopírovat.");
                return;
            }

            try
            {
                Clipboard.SetText(_currentAsciiArt);
                UpdateStatus("✓ ASCII art zkopírováno do schránky");
            }
            catch (Exception ex)
            {
                ShowError($"Chyba při kopírování: {ex.Message}");
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ClearImage();
            ClearAsciiArt();
            DisableAllButtons();
            HidePreview();
            UpdateStatus("⟳ Resetováno - Připraveno na nový obrázek");
        }

        private void ClearImage()
        {
            _currentImage?.Dispose();
            _currentImage = null;
            _currentImagePath = string.Empty;
        }

        private void ClearAsciiArt()
        {
            _currentAsciiArt = string.Empty;
        }

        private void DisableAllButtons()
        {
            btnUlozit.Enabled = false;
            btnKopirovat.Enabled = false;
            btnReset.Enabled = false;
            btnOtevritTxt.Enabled = false;
        }

        private void HidePreview()
        {
            picNahled.Image = null;
            picNahled.Visible = false;
        }

        private void BtnOtevritTxt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentAsciiArt))
            {
                ShowWarning("Nejdříve proveďte konverzi obrázku.");
                return;
            }

            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "ascii_art_temp.txt");
                SaveAsciiArtToFile(tempPath);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ShowError($"Chyba při otevírání souboru: {ex.Message}");
            }
        }

        private void TrkHloubka_Scroll(object sender, EventArgs e)
        {
            lblHloubkaHodnota.Text = trkHloubka.Value.ToString();
        }

        private void NudSirka_ValueChanged(object sender, EventArgs e)
        {
            if (_currentImage != null)
            {
                UpdateStatus($"Šířka: {nudSirka.Value} znaků");
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control)
                return;

            e.Handled = true;

            switch (e.KeyCode)
            {
                case Keys.O:
                    BtnNacistObrazek_Click(this, EventArgs.Empty);
                    break;
                case Keys.E:
                    BtnKonvertovat_Click(this, EventArgs.Empty);
                    break;
                case Keys.S:
                    BtnUlozit_Click(this, EventArgs.Empty);
                    break;
                case Keys.C:
                    BtnKopirovat_Click(this, EventArgs.Empty);
                    break;
                default:
                    e.Handled = false;
                    break;
            }
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                object? data = e.Data?.GetData(DataFormats.FileDrop);

                if (data == null)
                    return;

                string[]? files = data as string[];

                if (files == null || files.Length == 0)
                    return;

                string filePath = files[0];
                string ext = Path.GetExtension(filePath).ToLower();

                if (IsImageFile(ext))
                {
                    LoadImageFile(filePath);
                }
                else
                {
                    ShowWarning("Prosím vyberte obrázek (PNG, JPG, BMP, GIF, TIFF).");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Chyba při přetažení souboru: {ex.Message}");
            }
        }

        private bool IsImageFile(string extension)
        {
            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                return true;

            if (extension == ".bmp" || extension == ".gif" || extension == ".tiff")
                return true;

            return false;
        }

        private string ConvertImageToAscii(Bitmap? image, int width, int depth, bool invert)
        {
            if (image == null)
                return string.Empty;

            string charset = GetCharsetForDepth(depth);
            int height = CalculateNewHeight(image, width);

            using (Bitmap resized = new Bitmap(image, new Size(width, height)))
            {
                return ProcessPixelsToAscii(resized, charset, invert);
            }
        }

        private int CalculateNewHeight(Bitmap image, int width)
        {
            double ratio = (double)image.Height / image.Width;
            double newHeight = ratio * width * 0.35;
            return Math.Max(1, (int)newHeight);
        }

        private string ProcessPixelsToAscii(Bitmap resized, string charset, bool invert)
        {
            StringBuilder result = new StringBuilder();

            for (int y = 0; y < resized.Height; y++)
            {
                for (int x = 0; x < resized.Width; x++)
                {
                    Color pixel = resized.GetPixel(x, y);
                    char asciiChar = ConvertPixelToChar(pixel, charset, invert);
                    result.Append(asciiChar);
                }
                result.AppendLine();
            }

            return result.ToString();
        }

        private char ConvertPixelToChar(Color pixel, string charset, bool invert)
        {
            int brightness = GetPixelBrightness(pixel);

            if (invert)
                brightness = 255 - brightness;

            int charIndex = (brightness * (charset.Length - 1)) / 255;
            return charset[charIndex];
        }

        private int GetPixelBrightness(Color color)
        {
            return (int)(color.R * 0.299 + color.G * 0.587 + color.B * 0.114);
        }

        private string GetCharsetForDepth(int depth)
        {
            string selectedCharset = cmbCharset.SelectedItem?.ToString() ?? "Standard";
            string charset;

            if (selectedCharset == "Detailní")
            {
                charset = " .'`^\",:;Il!i~+_-?][}{1)(|\\/*tfjrxnuvczXYUJCLQ0OZmwqpdbkhao*#MW&8%B@$";
            }
            else if (selectedCharset == "Minimální")
            {
                charset = " .:-=+*#%@";
            }
            else
            {
                charset = " .'`^\",:;Il!i~+_-?][}{1)(|\\/*tfjrxnuvczXYUJCLQ0OZmwqpdbkhao*#MW&8%B@$";
            }

            if (depth >= charset.Length)
                return charset;

            return charset.Substring(0, depth);
        }

        private void UpdateStatus(string message)
        {
            lblStav.Text = message;
            Application.DoEvents();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "✗ Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "⚠ Upozornění", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(message, "ℹ Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

