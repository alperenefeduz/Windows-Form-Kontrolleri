using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsKontrolleri
{
    public partial class HerhangibirOdev : Form
    {
        public HerhangibirOdev()
        {
            Calistir();
        }
        public void Calistir()
        {
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Text = "Çok Kullanılan Kontroller";

            #region TextBox

            Label lbl_tbBaslik = new Label();
            lbl_tbBaslik.Text = "BAŞLANGIÇ ÖDEV WİN FORM";
            lbl_tbBaslik.AutoSize = true;
            lbl_tbBaslik.Location = new Point(223, 9);
            lbl_tbBaslik.Font = new Font("Calibri", 15F, FontStyle.Bold);
            this.Controls.Add(lbl_tbBaslik);

            #region Default Text Box
            Label lbl_defaultTb = new Label();
            lbl_defaultTb.Text = "Default TextBox :";
            lbl_defaultTb.AutoSize = true;
            lbl_defaultTb.Location = new Point(12, 50);
            this.Controls.Add(lbl_defaultTb);

            TextBox tb_default = new TextBox();
            tb_default.Location = new Point(105, 47);
            this.Controls.Add(tb_default);
            #endregion
            #region Karakter Sınırlı Text Box
            Label lbl_karakterSinirli = new Label();
            lbl_karakterSinirli.Text = "Karakter Sınırlı Text Box :";
            lbl_karakterSinirli.AutoSize = true;
            lbl_karakterSinirli.Location = new Point(12, 78);
            this.Controls.Add(lbl_karakterSinirli);

            TextBox tb_karakterSinirli = new TextBox();
            tb_karakterSinirli.Location = new Point(140, 75);
            tb_karakterSinirli.MaxLength = 5;
            this.Controls.Add(tb_karakterSinirli);

            Label lbl_maxLength = new Label();
            lbl_maxLength.Text = "Max Length";
            lbl_maxLength.AutoSize = true;
            lbl_maxLength.Location = new Point(250, 78);
            this.Controls.Add(lbl_maxLength);
            #endregion
            #region Sadece Okunabilir Text Box
            Label lbl_okunabilir = new Label();
            lbl_okunabilir.Text = "Sadece Okunabilir Text Box :";
            lbl_okunabilir.AutoSize = true;
            lbl_okunabilir.Location = new Point(12, 106);
            this.Controls.Add(lbl_okunabilir);

            TextBox tb_okunabilir = new TextBox();
            tb_okunabilir.Location = new Point(160, 103);
            tb_okunabilir.ReadOnly = true;
            tb_okunabilir.Text = "Herhangi Bir Şey";
            this.Controls.Add(tb_okunabilir);

            Label lbl_readOnly = new Label();
            lbl_readOnly.Text = "Read Only";
            lbl_readOnly.AutoSize = true;
            lbl_readOnly.Location = new Point(265, 106);
            this.Controls.Add(lbl_readOnly);
            #endregion
            #region Erişime Kapalı Text Box
            Label lbl_erisimeKapali = new Label();
            lbl_erisimeKapali.Text = "Erişime Kapalı Text Box: ";
            lbl_erisimeKapali.AutoSize = true;
            lbl_erisimeKapali.Location = new Point(12, 134);
            this.Controls.Add(lbl_erisimeKapali);

            TextBox tb_erisimeKapali = new TextBox();
            tb_erisimeKapali.Text = "Herhangi Bir Şey";
            tb_erisimeKapali.Location = new Point(140, 131);
            tb_erisimeKapali.Enabled = false;
            this.Controls.Add(tb_erisimeKapali);

            Label lbl_enabled = new Label();
            lbl_enabled.Text = "Enabled";
            lbl_enabled.AutoSize = true;
            lbl_enabled.Location = new Point(250, 134);
            this.Controls.Add(lbl_enabled);
            #endregion
            #region Şifre Karakteri Ayarlı
            Label lbl_sifreKarakteriAyarli = new Label();
            lbl_sifreKarakteriAyarli.Text = "Şifre Karakteri Ayarlı Text Box: ";
            lbl_sifreKarakteriAyarli.AutoSize = true;
            lbl_sifreKarakteriAyarli.Location = new Point(12, 162);
            this.Controls.Add(lbl_sifreKarakteriAyarli);

            TextBox tb_sifreKarakteriAyarli = new TextBox();
            tb_sifreKarakteriAyarli.Location = new Point(165, 159);
            tb_sifreKarakteriAyarli.PasswordChar = '?';
            this.Controls.Add(tb_sifreKarakteriAyarli);

            Label lbl_passwordChar = new Label();
            lbl_passwordChar.Text = "Password Char";
            lbl_passwordChar.AutoSize = true;
            lbl_passwordChar.Location = new Point(270, 162);
            this.Controls.Add(lbl_passwordChar);
            #endregion
            #region Şifreli Text Box
            Label lbl_sifreli = new Label();
            lbl_sifreli.Text = "Şifreli Text Box: ";
            lbl_sifreli.AutoSize = true;
            lbl_sifreli.Location = new Point(12, 190);
            this.Controls.Add(lbl_sifreli);

            TextBox tb_sifreli = new TextBox();
            tb_sifreli.Location = new Point(95, 187);
            tb_sifreli.UseSystemPasswordChar = true;
            this.Controls.Add(tb_sifreli);

            Label lbl_userSystemPasswordChar = new Label();
            lbl_userSystemPasswordChar.Text = "User System Password Char";
            lbl_userSystemPasswordChar.AutoSize = true;
            lbl_userSystemPasswordChar.Location = new Point(200, 193);
            this.Controls.Add(lbl_userSystemPasswordChar);
            #endregion
            #region MultiLine Text Box
            Label lbl_multiLine = new Label();
            lbl_multiLine.Text = "MultiLine Text Box: ";
            lbl_multiLine.AutoSize = true;
            lbl_multiLine.Location = new Point(12, 218);
            this.Controls.Add(lbl_multiLine);

            TextBox tb_multiLine = new TextBox();
            tb_multiLine.Location = new Point(115, 215);
            tb_multiLine.Multiline = true;
            tb_multiLine.Size = new Size(200, 54);
            this.Controls.Add(tb_multiLine);

            Label lbl_multiline = new Label();
            lbl_multiline.Text = "MultiLine";
            lbl_multiline.AutoSize = true;
            lbl_multiline.Location = new Point(320, 235);
            this.Controls.Add(lbl_multiline);
            #endregion
            #region Satır Atlamayan Text Box
            Label lbl_satirAtlamayan = new Label();
            lbl_satirAtlamayan.Text = "Satır Atlamayan Text Box: ";
            lbl_satirAtlamayan.AutoSize = true;
            lbl_satirAtlamayan.Location = new Point(12, 278);
            this.Controls.Add(lbl_satirAtlamayan);

            TextBox tb_wordWrap = new TextBox();
            tb_wordWrap.Location = new Point(145, 275);
            tb_wordWrap.Multiline = true;
            tb_wordWrap.WordWrap = false;
            tb_wordWrap.Size = new Size(200, 54);
            this.Controls.Add(tb_wordWrap);

            Label lbl_wordWrap = new Label();
            lbl_wordWrap.Text = "Word Wrap";
            lbl_wordWrap.AutoSize = true;
            lbl_wordWrap.Location = new Point(350, 292);
            this.Controls.Add(lbl_wordWrap);
            #endregion
            #region Case Ayarlı Text Box
            Label lbl_caseAyarli = new Label();
            lbl_caseAyarli.Text = "Case Ayarlı Text Box :";
            lbl_caseAyarli.AutoSize = true;
            lbl_caseAyarli.Location = new Point(12, 349);
            this.Controls.Add(lbl_caseAyarli);

            TextBox tb_characterCasing = new TextBox();
            tb_characterCasing.Location = new Point(130, 346);
            tb_characterCasing.CharacterCasing = CharacterCasing.Upper;
            this.Controls.Add(tb_characterCasing);

            Label lbl_characterCasing = new Label();
            lbl_characterCasing.Text = "Character Casing";
            lbl_characterCasing.AutoSize = true;
            lbl_characterCasing.Location = new Point(240, 349);
            this.Controls.Add(lbl_characterCasing);
            #endregion
            #region Sağa Hizalı Text Box
            Label lbl_sagaHizali = new Label();
            lbl_sagaHizali.Text = "Sağa Hizalı Text Box :";
            lbl_sagaHizali.AutoSize = true;
            lbl_sagaHizali.Location = new Point(12, 387);
            this.Controls.Add(lbl_sagaHizali);

            TextBox tb_textAlign = new TextBox();
            tb_textAlign.Location = new Point(130, 384);
            tb_textAlign.TextAlign = HorizontalAlignment.Right;
            this.Controls.Add(tb_textAlign);

            Label lbl_textAlign = new Label();
            lbl_textAlign.Text = "Text Align";
            lbl_textAlign.AutoSize = true;
            lbl_textAlign.Location = new Point(240, 387);
            this.Controls.Add(lbl_textAlign);
            #endregion
            #region Right To Left Text Box
            Label lbl_sagdanSola = new Label();
            lbl_sagdanSola.Text = "Rigth To Left Text Box :";
            lbl_sagdanSola.AutoSize = true;
            lbl_sagdanSola.Location = new Point(12, 415);
            this.Controls.Add(lbl_sagdanSola);

            TextBox tb_rigthToLeft = new TextBox();
            tb_rigthToLeft.Location = new Point(130, 412);
            tb_rigthToLeft.RightToLeft = RightToLeft.Yes;
            this.Controls.Add(tb_rigthToLeft);

            Label lbl_rigthToLeft = new Label();
            lbl_rigthToLeft.Text = "Rigth To Left";
            lbl_rigthToLeft.AutoSize = true;
            lbl_rigthToLeft.Location = new Point(240, 418);
            this.Controls.Add(lbl_rigthToLeft);
            #endregion
            #region ScrollBar'lı Text Box
            Label lbl_scrollBar = new Label();
            lbl_scrollBar.Text = "ScrollBar Text Box: ";
            lbl_scrollBar.AutoSize = true;
            lbl_scrollBar.Location = new Point(12, 459);
            this.Controls.Add(lbl_scrollBar);

            TextBox tb_scrollBar = new TextBox();
            tb_scrollBar.Location = new Point(120, 456);
            tb_scrollBar.Multiline = true;
            tb_scrollBar.WordWrap = false;
            tb_scrollBar.ScrollBars = ScrollBars.Both;
            tb_scrollBar.Size = new Size(200, 54);
            this.Controls.Add(tb_scrollBar);

            Label lbl_ScrollBar = new Label();
            lbl_ScrollBar.Text = "Scroll Bar";
            lbl_ScrollBar.AutoSize = true;
            lbl_ScrollBar.Location = new Point(350, 460);
            this.Controls.Add(lbl_ScrollBar);

            Label lbl_multiline1 = new Label();
            lbl_multiline1.Text = "MultiLine";
            lbl_multiline1.AutoSize = true;
            lbl_multiline1.Location = new Point(400, 460);
            this.Controls.Add(lbl_multiline1);

            Label lbl_aciklama = new Label();
            lbl_aciklama.Text = "Aşağıdaki Çıkması İçin Word Wrap'i Kapatman gerekecek";
            lbl_aciklama.AutoSize = true;
            lbl_aciklama.Location = new Point(350, 484);
            this.Controls.Add(lbl_aciklama);
            #endregion
            #endregion

            #region Masked TextBox
            Label lbl_mtbBaslik = new Label();
            lbl_mtbBaslik.Text = "Masked Text Box";
            lbl_mtbBaslik.AutoSize = true;
            lbl_mtbBaslik.Location = new Point(580, 9);
            lbl_mtbBaslik.Font = new Font("Calibri", 15F, FontStyle.Bold);
            this.Controls.Add(lbl_mtbBaslik);

            #region Telefon Numarası
            Label lbl_telefonNumarasi = new Label();
            lbl_telefonNumarasi.Text = "Telefon Numarası: ";
            lbl_telefonNumarasi.AutoSize = true;
            lbl_telefonNumarasi.Location = new Point(430, 53);
            this.Controls.Add(lbl_telefonNumarasi);

            MaskedTextBox mtb_phone = new MaskedTextBox();
            mtb_phone.Location = new Point(530, 50);
            mtb_phone.Mask = "(999)-999-9999";
            this.Controls.Add(mtb_phone);

            Label lbl_telefonAciklama = new Label();
            lbl_telefonAciklama.Text = "Üzerine Tıklayıp Ok Simgesine Basıp Telefon Seçmeliyiz";
            lbl_telefonAciklama.AutoSize = true;
            lbl_telefonAciklama.Location = new Point(650, 50);
            this.Controls.Add(lbl_telefonAciklama);
            #endregion
            #region IBAN
            Label lbl_Iban = new Label();
            lbl_Iban.Text = "IBAN: ";
            lbl_Iban.AutoSize = true;
            lbl_Iban.Location = new Point(430, 75);
            this.Controls.Add(lbl_Iban);

            MaskedTextBox mtb_Iban = new MaskedTextBox();
            mtb_Iban.Location = new Point(530, 75);
            mtb_Iban.Mask = "TR99 9999 9999 9999 9999 9999";
            this.Controls.Add(mtb_Iban);

            Label lbl_IbanAciklama = new Label();
            lbl_IbanAciklama.Text = "Üzerine Tıklayıp Ok Simgesine Basıp  Manuel seçneliyiz";
            lbl_IbanAciklama.AutoSize = true;
            lbl_IbanAciklama.Location = new Point(650, 75);
            this.Controls.Add(lbl_IbanAciklama);
            #endregion
            #endregion

            #region Numeric Up Down
            Label lbl_numericUpDownBaslik = new Label();
            lbl_numericUpDownBaslik.Text = "Numeric Up Down";
            lbl_numericUpDownBaslik.AutoSize = true;
            lbl_numericUpDownBaslik.Location = new Point(580, 120);
            lbl_numericUpDownBaslik.Font = new Font("Calibri", 15F, FontStyle.Bold);
            this.Controls.Add(lbl_numericUpDownBaslik);

            #region Katılımcı Sayısı 0'dan Başlayan
            Label lbl_katilimciSayisi = new Label();
            lbl_katilimciSayisi.Text = "Katılımcı Sayısı ";
            lbl_katilimciSayisi.AutoSize = true;
            lbl_katilimciSayisi.Location = new Point(430, 160);
            this.Controls.Add(lbl_katilimciSayisi);

            NumericUpDown nud_katilimciSayisi = new NumericUpDown();
            nud_katilimciSayisi.Location = new Point(520, 158);
            this.Controls.Add(nud_katilimciSayisi);
            #endregion
            #region katılımcı Sayısı Herhangi Bir Sayıdan Başlayan
            Label lbl_KatilimciSayisi = new Label();
            lbl_KatilimciSayisi.Text = "Katılımcı Sayısı ";
            lbl_KatilimciSayisi.AutoSize = true;
            lbl_KatilimciSayisi.Location = new Point(430, 190);
            this.Controls.Add(lbl_KatilimciSayisi);

            NumericUpDown nud_KatilimciSayisi = new NumericUpDown();
            nud_KatilimciSayisi.Location = new Point(520, 190);
            nud_KatilimciSayisi.Value = 50;
            this.Controls.Add(nud_KatilimciSayisi);

            Label lbl_value = new Label();
            lbl_value.Text = "Value";
            lbl_value.AutoSize = true;
            lbl_value.Location = new Point(650, 194);
            this.Controls.Add(lbl_value);
            #endregion
            #endregion
        }
    }
}