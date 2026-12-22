using AkilliOgrenciYonetimSistemi.Business;
using AkilliOgrenciYonetimSistemi.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliOgrenciYonetimSistemi.UI
{
    public partial class Form1 : XtraForm
    {
        private readonly OgrenciManager _ogrenciManager = new();
        private readonly DersManager _dersManager = new();
        private readonly OgrenciDersManager _notManager = new();

        private Panel _pnlSidebar = null!;
        private Panel _pnlHeader = null!;
        private Panel _pnlContent = null!;
        private Label _lblBaslik = null!;

        private readonly Color _renkLacivert = Color.FromArgb(30, 41, 59);
        private readonly Color _renkLacivertAcik = Color.FromArgb(51, 65, 85);
        private readonly Color _renkMavi = Color.FromArgb(37, 99, 235);
        private readonly Color _renkYesil = Color.FromArgb(16, 185, 129);
        private readonly Color _renkTuruncu = Color.FromArgb(245, 158, 11);
        private readonly Color _renkArkaPlan = Color.FromArgb(244, 246, 249);
        private readonly Color _renkMetin = Color.FromArgb(15, 23, 42);

        public Form1()
        {
            InitializeComponent();
            ArayuzKur();
            DashboardYukle();
        }

        private void ArayuzKur()
        {
            this.Text = "KampüsAI - Akıllı Öğrenci Yönetimi";
            this.Size = new Size(1280, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _renkArkaPlan;
            this.MinimumSize = new Size(1024, 640);

            _pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = _renkLacivert, Padding = new Padding(12) };

            var lblLogo = new Label
            {
                Text = "KAMPÜSAI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnDashboard = MenuButonuOlustur("🏠   Ana Sayfa", (s, e) => DashboardYukle());
            var btnOgrenciler = MenuButonuOlustur("👨‍🎓   Öğrenci Yönetimi", (s, e) => OgrencilerYukle());
            var btnDersler = MenuButonuOlustur("📚   Ders Yönetimi", (s, e) => DerslerYukle());
            var btnNotlar = MenuButonuOlustur("📝   Not && Ders Atama", (s, e) => NotlarYukle());

            var lblAlt = new Label
            {
                Text = "Admin Panel • 2026",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5f),
                Dock = DockStyle.Bottom,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _pnlSidebar.Controls.Add(btnNotlar);
            _pnlSidebar.Controls.Add(btnDersler);
            _pnlSidebar.Controls.Add(btnOgrenciler);
            _pnlSidebar.Controls.Add(btnDashboard);
            _pnlSidebar.Controls.Add(lblLogo);
            _pnlSidebar.Controls.Add(lblAlt);

            _pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White, Padding = new Padding(24, 0, 24, 0) };
            _lblBaslik = new Label
            {
                Text = "Ana Sayfa / Dashboard",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = _renkMetin,
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 400,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblTarih = new Label
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd"),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Right,
                Width = 250,
                TextAlign = ContentAlignment.MiddleRight
            };
            _pnlHeader.Controls.Add(_lblBaslik);
            _pnlHeader.Controls.Add(lblTarih);

            _pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = _renkArkaPlan, Padding = new Padding(24) };

            this.Controls.Add(_pnlContent);
            this.Controls.Add(_pnlHeader);
            this.Controls.Add(_pnlSidebar);
        }

        private Button MenuButonuOlustur(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = _renkLacivert,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = _renkLacivertAcik;
            btn.Click += onClick;
            return btn;
        }

        // ------------------ 1. DASHBOARD ------------------
        private void DashboardYukle()
        {
            _lblBaslik.Text = "Ana Sayfa / Dashboard";
            _pnlContent.Controls.Clear();

            var ogrenciler = _ogrenciManager.TumOgrencileriGetir();
            var dersler = _dersManager.TumDersleriGetir();
            var kayitlar = _notManager.TumKayitlariGetir();

            double ort = kayitlar.Any(k => k.Ortalama.HasValue)
                ? kayitlar.Where(k => k.Ortalama.HasValue).Average(k => k.Ortalama!.Value)
                : 0;
            int gecenSayisi = kayitlar.Count(k => k.Ortalama.HasValue && k.Ortalama.Value >= 60);
            int notluSayisi = kayitlar.Count(k => k.Ortalama.HasValue);
            double basariOrani = notluSayisi > 0 ? (gecenSayisi * 100.0 / notluSayisi) : 0;

            var tlpKartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 130, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
                tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            tlpKartlar.Controls.Add(KpiKarti("Toplam Öğrenci", ogrenciler.Count.ToString(), "Aktif kayıtlı öğrenci", Color.FromArgb(37, 99, 235)), 0, 0);
            tlpKartlar.Controls.Add(KpiKarti("Toplam Ders", dersler.Count.ToString(), "Müfredattaki dersler", Color.FromArgb(124, 58, 237)), 1, 0);
            tlpKartlar.Controls.Add(KpiKarti("Genel Not Ortalaması", ort.ToString("0.0"), "Tüm dersler ortalaması", Color.FromArgb(16, 185, 129)), 2, 0);
            tlpKartlar.Controls.Add(KpiKarti("Başarı Oranı", $"%{basariOrani:0.0}", "60 ve üzeri geçenler", Color.FromArgb(245, 158, 11)), 3, 0);

            var grid = GridOlustur();
            DurumRenklendir((GridView)grid.MainView);
            grid.DataSource = kayitlar.Select(k => new
            {
                Ogrenci = $"{k.Ogrenci.Ad} {k.Ogrenci.Soyad}",
                Ders = k.Ders.DersAdi,
                k.Vize,
                k.Final,
                Ortalama = k.Ortalama?.ToString("0.0") ?? "-",
                Durum = k.Ortalama.HasValue ? (k.Ortalama >= 60 ? "Geçti" : "Kaldı") : "Girilmedi"
            }).ToList();

            var pnlTablo = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            var lblTablo = new Label { Text = "Son Not ve Ders Kayıtları", Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = _renkMetin, Dock = DockStyle.Top, Height = 36 };
            pnlTablo.Controls.Add(grid);
            pnlTablo.Controls.Add(lblTablo);

            var bosluk = new Panel { Dock = DockStyle.Top, Height = 18 };
            _pnlContent.Controls.Add(pnlTablo);
            _pnlContent.Controls.Add(bosluk);
            _pnlContent.Controls.Add(tlpKartlar);
        }

        private Panel KpiKarti(string baslik, string deger, string altYazi, Color vurguRengi)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 14, 0), Padding = new Padding(16) };
            var ustSerit = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = vurguRengi };
            var lblBaslik = new Label { Text = baslik, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(100, 116, 139), Dock = DockStyle.Top, Height = 26, Padding = new Padding(0, 8, 0, 0) };
            var lblDeger = new Label { Text = deger, Font = new Font("Segoe UI", 22f, FontStyle.Bold), ForeColor = _renkMetin, Dock = DockStyle.Top, Height = 44 };
            var lblAlt = new Label { Text = altYazi, Font = new Font("Segoe UI", 8.5f), ForeColor = vurguRengi, Dock = DockStyle.Bottom, Height = 22 };
            pnl.Controls.Add(lblAlt);
            pnl.Controls.Add(lblDeger);
            pnl.Controls.Add(lblBaslik);
            pnl.Controls.Add(ustSerit);
            return pnl;
        }

        // ------------------ 2. ÖĞRENCİ YÖNETİMİ ------------------
        private void OgrencilerYukle()
        {
            _lblBaslik.Text = "Öğrenci Yönetimi";
            _pnlContent.Controls.Clear();

            var grid = GridOlustur();
            var view = (GridView)grid.MainView;

            void ListeyiYenile()
            {
                grid.DataSource = _ogrenciManager.TumOgrencileriGetir();
                view.PopulateColumns();
                foreach (DevExpress.XtraGrid.Columns.GridColumn col in view.Columns)
                    if (col.FieldName.Contains("Dersleri")) col.Visible = false;
            }

            void SeciliyiDuzenle()
            {
                if (view.GetFocusedRow() is Ogrenci secili && OgrenciDialogGoster(secili, out var guncel))
                {
                    _ogrenciManager.OgrenciGuncelle(guncel);
                    ListeyiYenile();
                }
            }

            view.DoubleClick += (s, e) => SeciliyiDuzenle();

            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = _renkArkaPlan };
            var btnEkle = AksiyonButonu("+ Yeni Öğrenci", _renkMavi, 135);
            btnEkle.Click += (s, e) => { if (OgrenciDialogGoster(null, out var yeni)) { _ogrenciManager.OgrenciEkle(yeni); ListeyiYenile(); } };
            var btnDuzenle = AksiyonButonu("Düzenle", _renkTuruncu, 100);
            btnDuzenle.Click += (s, e) => SeciliyiDuzenle();
            var btnSil = AksiyonButonu("Seçiliyi Sil", Color.FromArgb(220, 38, 38), 110);
            btnSil.Click += (s, e) =>
            {
                if (view.GetFocusedRow() is Ogrenci secili && XtraMessageBox.Show($"{secili.Ad} {secili.Soyad} silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _ogrenciManager.OgrenciSil(secili.Id);
                    ListeyiYenile();
                }
            };
            var btnYenile = AksiyonButonu("Yenile", Color.FromArgb(71, 85, 105), 85);
            btnYenile.Click += (s, e) => ListeyiYenile();
            var btnExcel = AksiyonButonu("Excel", _renkYesil, 80);
            btnExcel.Click += (s, e) => DisaAktar(grid, "Ogrenciler", true);
            var btnPdf = AksiyonButonu("PDF", Color.FromArgb(124, 58, 237), 75);
            btnPdf.Click += (s, e) => DisaAktar(grid, "Ogrenciler", false);

            pnlUst.Controls.Add(btnPdf);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnEkle);

            var pnlKart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            pnlKart.Controls.Add(grid);
            _pnlContent.Controls.Add(pnlKart);
            _pnlContent.Controls.Add(pnlUst);
            ListeyiYenile();
        }

        private bool OgrenciDialogGoster(Ogrenci? mevcut, out Ogrenci ogrenci)
        {
            ogrenci = mevcut ?? new Ogrenci();
            using var frm = new XtraForm
            {
                Text = mevcut == null ? "Yeni Öğrenci Ekle" : "Öğrenci Bilgilerini Düzenle",
                Size = new Size(370, 330),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblNo = new Label { Text = "Öğrenci No:", Left = 20, Top = 20, Width = 100 };
            var txtNo = new TextEdit { Left = 130, Top = 18, Width = 200, Text = ogrenci.OgrenciNo };
            var lblAd = new Label { Text = "Ad:", Left = 20, Top = 60, Width = 100 };
            var txtAd = new TextEdit { Left = 130, Top = 58, Width = 200, Text = ogrenci.Ad };
            var lblSoyad = new Label { Text = "Soyad:", Left = 20, Top = 100, Width = 100 };
            var txtSoyad = new TextEdit { Left = 130, Top = 98, Width = 200, Text = ogrenci.Soyad };
            var lblBolum = new Label { Text = "Bölüm:", Left = 20, Top = 140, Width = 100 };
            var txtBolum = new TextEdit { Left = 130, Top = 138, Width = 200, Text = ogrenci.Bolum };
            var lblEmail = new Label { Text = "Email:", Left = 20, Top = 180, Width = 100 };
            var txtEmail = new TextEdit { Left = 130, Top = 178, Width = 200, Text = ogrenci.Email };

            var btnKaydet = new SimpleButton { Text = "Kaydet", Left = 140, Top = 230, Width = 90, DialogResult = DialogResult.OK };
            var btnIptal = new SimpleButton { Text = "İptal", Left = 240, Top = 230, Width = 90, DialogResult = DialogResult.Cancel };
            frm.Controls.AddRange([lblNo, txtNo, lblAd, txtAd, lblSoyad, txtSoyad, lblBolum, txtBolum, lblEmail, txtEmail, btnKaydet, btnIptal]);
            frm.AcceptButton = btnKaydet;
            frm.CancelButton = btnIptal;

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    XtraMessageBox.Show("Ad ve Soyad alanları zorunludur.", "Uyarı");
                    return false;
                }
                ogrenci.OgrenciNo = txtNo.Text.Trim();
                ogrenci.Ad = txtAd.Text.Trim();
                ogrenci.Soyad = txtSoyad.Text.Trim();
                ogrenci.Bolum = txtBolum.Text.Trim();
                ogrenci.Email = txtEmail.Text.Trim();
                return true;
            }
            return false;
        }

        // ------------------ 3. DERS YÖNETİMİ ------------------
        private void DerslerYukle()
        {
            _lblBaslik.Text = "Ders Yönetimi";
            _pnlContent.Controls.Clear();

            var grid = GridOlustur();
            var view = (GridView)grid.MainView;

            void ListeyiYenile()
            {
                grid.DataSource = _dersManager.TumDersleriGetir();
                view.PopulateColumns();
                foreach (DevExpress.XtraGrid.Columns.GridColumn col in view.Columns)
                    if (col.FieldName.Contains("Dersleri")) col.Visible = false;
            }

            void SeciliyiDuzenle()
            {
                if (view.GetFocusedRow() is Ders secili && DersDialogGoster(secili, out var guncel))
                {
                    _dersManager.DersGuncelle(guncel);
                    ListeyiYenile();
                }
            }

            view.DoubleClick += (s, e) => SeciliyiDuzenle();

            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = _renkArkaPlan };
            var btnEkle = AksiyonButonu("+ Yeni Ders", _renkMavi, 130);
            btnEkle.Click += (s, e) => { if (DersDialogGoster(null, out var yeni)) { _dersManager.DersEkle(yeni); ListeyiYenile(); } };
            var btnDuzenle = AksiyonButonu("Düzenle", _renkTuruncu, 100);
            btnDuzenle.Click += (s, e) => SeciliyiDuzenle();
            var btnSil = AksiyonButonu("Seçiliyi Sil", Color.FromArgb(220, 38, 38), 110);
            btnSil.Click += (s, e) =>
            {
                if (view.GetFocusedRow() is Ders secili && XtraMessageBox.Show($"{secili.DersAdi} silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _dersManager.DersSil(secili.Id);
                    ListeyiYenile();
                }
            };
            var btnYenile = AksiyonButonu("Yenile", Color.FromArgb(71, 85, 105), 85);
            btnYenile.Click += (s, e) => ListeyiYenile();
            var btnExcel = AksiyonButonu("Excel", _renkYesil, 80);
            btnExcel.Click += (s, e) => DisaAktar(grid, "Dersler", true);
            var btnPdf = AksiyonButonu("PDF", Color.FromArgb(124, 58, 237), 75);
            btnPdf.Click += (s, e) => DisaAktar(grid, "Dersler", false);

            pnlUst.Controls.Add(btnPdf);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnEkle);

            var pnlKart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            pnlKart.Controls.Add(grid);
            _pnlContent.Controls.Add(pnlKart);
            _pnlContent.Controls.Add(pnlUst);
            ListeyiYenile();
        }

        private bool DersDialogGoster(Ders? mevcut, out Ders ders)
        {
            ders = mevcut ?? new Ders { Kredi = 3 };
            using var frm = new XtraForm
            {
                Text = mevcut == null ? "Yeni Ders Ekle" : "Ders Bilgilerini Düzenle",
                Size = new Size(380, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblKod = new Label { Text = "Ders Kodu:", Left = 20, Top = 22, Width = 110 };
            var txtKod = new TextEdit { Left = 140, Top = 20, Width = 200, Text = ders.DersKodu };
            var lblAd = new Label { Text = "Ders Adı:", Left = 20, Top = 62, Width = 110 };
            var txtAd = new TextEdit { Left = 140, Top = 60, Width = 200, Text = ders.DersAdi };
            var lblKredi = new Label { Text = "Kredi:", Left = 20, Top = 102, Width = 110 };
            var spnKredi = new SpinEdit { Left = 140, Top = 100, Width = 200, Value = ders.Kredi > 0 ? ders.Kredi : 3 };
            spnKredi.Properties.IsFloatValue = false;
            spnKredi.Properties.MinValue = 1;
            spnKredi.Properties.MaxValue = 10;
            var lblHoca = new Label { Text = "Öğr. Görevlisi:", Left = 20, Top = 142, Width = 110 };
            var txtHoca = new TextEdit { Left = 140, Top = 140, Width = 200, Text = ders.OgretimGorevlisi };

            var btnKaydet = new SimpleButton { Text = "Kaydet", Left = 150, Top = 195, Width = 90, DialogResult = DialogResult.OK };
            var btnIptal = new SimpleButton { Text = "İptal", Left = 250, Top = 195, Width = 90, DialogResult = DialogResult.Cancel };
            frm.Controls.AddRange([lblKod, txtKod, lblAd, txtAd, lblKredi, spnKredi, lblHoca, txtHoca, btnKaydet, btnIptal]);
            frm.AcceptButton = btnKaydet;
            frm.CancelButton = btnIptal;

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    XtraMessageBox.Show("Ders adı zorunludur.", "Uyarı");
                    return false;
                }
                ders.DersKodu = txtKod.Text.Trim();
                ders.DersAdi = txtAd.Text.Trim();
                ders.Kredi = Convert.ToInt32(spnKredi.Value);
                ders.OgretimGorevlisi = txtHoca.Text.Trim();
                return true;
            }
            return false;
        }

        // ------------------ 4. NOT & DERS ATAMA ------------------
        private void NotlarYukle()
        {
            _lblBaslik.Text = "Not && Ders Atama";
            _pnlContent.Controls.Clear();

            var grid = GridOlustur();
            var view = (GridView)grid.MainView;
            DurumRenklendir(view);
            List<OgrenciDers> mevcutKayitlar = [];

            void ListeyiYenile()
            {
                mevcutKayitlar = _notManager.TumKayitlariGetir();
                grid.DataSource = mevcutKayitlar.Select(k => new
                {
                    k.Id,
                    Ogrenci = $"{k.Ogrenci.Ad} {k.Ogrenci.Soyad}",
                    Ders = k.Ders.DersAdi,
                    k.Vize,
                    k.Final,
                    Ortalama = k.Ortalama?.ToString("0.0") ?? "-",
                    Durum = k.Ortalama.HasValue ? (k.Ortalama >= 60 ? "Geçti" : "Kaldı") : "Girilmedi"
                }).ToList();
            }

            OgrenciDers? SeciliKaydiGetir()
            {
                var idObj = view.GetFocusedRowCellValue("Id");
                if (idObj == null) return null;
                int id = Convert.ToInt32(idObj);
                return mevcutKayitlar.FirstOrDefault(x => x.Id == id);
            }

            void SeciliyiDuzenle()
            {
                var secili = SeciliKaydiGetir();
                if (secili != null && NotDialogGoster(secili, out var guncel))
                {
                    _notManager.KayitGuncelle(guncel);
                    ListeyiYenile();
                }
            }

            view.DoubleClick += (s, e) => SeciliyiDuzenle();

            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = _renkArkaPlan };
            var btnEkle = AksiyonButonu("+ Not / Ders Ata", _renkMavi, 145);
            btnEkle.Click += (s, e) => { if (NotDialogGoster(null, out var yeni)) { _notManager.KayitEkle(yeni); ListeyiYenile(); } };
            var btnDuzenle = AksiyonButonu("Düzenle", _renkTuruncu, 100);
            btnDuzenle.Click += (s, e) => SeciliyiDuzenle();
            var btnSil = AksiyonButonu("Seçiliyi Sil", Color.FromArgb(220, 38, 38), 110);
            btnSil.Click += (s, e) =>
            {
                var secili = SeciliKaydiGetir();
                if (secili != null && XtraMessageBox.Show("Seçili not/ders kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _notManager.KayitSil(secili.Id);
                    ListeyiYenile();
                }
            };
            var btnYenile = AksiyonButonu("Yenile", Color.FromArgb(71, 85, 105), 85);
            btnYenile.Click += (s, e) => ListeyiYenile();
            var btnExcel = AksiyonButonu("Excel", _renkYesil, 80);
            btnExcel.Click += (s, e) => DisaAktar(grid, "Notlar", true);
            var btnPdf = AksiyonButonu("PDF", Color.FromArgb(124, 58, 237), 75);
            btnPdf.Click += (s, e) => DisaAktar(grid, "Notlar", false); var btnAi=AksiyonButonu("AI Analiz",Color.FromArgb(14,165,233),95);btnAi.Click+=(s,e)=>{var sc=SeciliKaydiGetir();if(sc!=null){double v=sc.Vize??0;double gf=(60-(v*0.4))/0.6;string r=gf<=40?"Dusuk Risk":gf<=65?"Orta Risk":gf<=100?"Yuksek Risk":"Kritik Risk";XtraMessageBox.Show($"Ogrenci: {sc.Ogrenci.Ad} {sc.Ogrenci.Soyad}\nDers: {sc.Ders.DersAdi}\nVize: {v:0.0}\nGereken Min. Final: {Math.Max(0,Math.Min(100,gf)):0.0}\nRisk: {r}","AI Analiz",MessageBoxButtons.OK,MessageBoxIcon.Information);}else{XtraMessageBox.Show("Listeden bir kayit secin.","Bilgi");}}; pnlUst.Controls.Add(btnAi);

            pnlUst.Controls.Add(btnPdf);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnEkle);

            var pnlKart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            pnlKart.Controls.Add(grid);
            _pnlContent.Controls.Add(pnlKart);
            _pnlContent.Controls.Add(pnlUst);
            ListeyiYenile();
        }

        private bool NotDialogGoster(OgrenciDers? mevcut, out OgrenciDers kayit)
        {
            kayit = mevcut ?? new OgrenciDers();
            var ogrenciler = _ogrenciManager.TumOgrencileriGetir();
            var dersler = _dersManager.TumDersleriGetir();

            if (ogrenciler.Count == 0 || dersler.Count == 0)
            {
                XtraMessageBox.Show("Önce en az bir öğrenci ve bir ders eklemelisiniz.", "Uyarı");
                return false;
            }

            using var frm = new XtraForm
            {
                Text = mevcut == null ? "Not Girişi ve Ders Atama" : "Not Düzenle",
                Size = new Size(380, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblOgr = new Label { Text = "Öğrenci:", Left = 20, Top = 24, Width = 100 };
            var cmbOgr = new System.Windows.Forms.ComboBox { Left = 130, Top = 20, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOgr.DataSource = ogrenciler.Select(o => new { o.Id, AdSoyad = $"{o.Ad} {o.Soyad}" }).ToList();
            cmbOgr.DisplayMember = "AdSoyad";
            cmbOgr.ValueMember = "Id";
            if (mevcut != null) cmbOgr.SelectedValue = mevcut.OgrenciId;

            var lblDers = new Label { Text = "Ders:", Left = 20, Top = 64, Width = 100 };
            var cmbDers = new System.Windows.Forms.ComboBox { Left = 130, Top = 60, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDers.DataSource = dersler;
            cmbDers.DisplayMember = "DersAdi";
            cmbDers.ValueMember = "Id";
            if (mevcut != null) cmbDers.SelectedValue = mevcut.DersId;

            var lblVize = new Label { Text = "Vize (0-100):", Left = 20, Top = 104, Width = 100 };
            var spnVize = new SpinEdit { Left = 130, Top = 100, Width = 210, Value = Convert.ToDecimal(kayit.Vize ?? 0) };
            spnVize.Properties.MinValue = 0;
            spnVize.Properties.MaxValue = 100;

            var lblFinal = new Label { Text = "Final (0-100):", Left = 20, Top = 144, Width = 100 };
            var spnFinal = new SpinEdit { Left = 130, Top = 140, Width = 210, Value = Convert.ToDecimal(kayit.Final ?? 0) };
            spnFinal.Properties.MinValue = 0;
            spnFinal.Properties.MaxValue = 100;

            var btnKaydet = new SimpleButton { Text = "Kaydet", Left = 150, Top = 195, Width = 90, DialogResult = DialogResult.OK };
            var btnIptal = new SimpleButton { Text = "İptal", Left = 250, Top = 195, Width = 90, DialogResult = DialogResult.Cancel };
            frm.Controls.AddRange([lblOgr, cmbOgr, lblDers, cmbDers, lblVize, spnVize, lblFinal, spnFinal, btnKaydet, btnIptal]);
            frm.AcceptButton = btnKaydet;
            frm.CancelButton = btnIptal;

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                kayit.OgrenciId = Convert.ToInt32(cmbOgr.SelectedValue);
                kayit.DersId = Convert.ToInt32(cmbDers.SelectedValue);
                kayit.Vize = Convert.ToDouble(spnVize.Value);
                kayit.Final = Convert.ToDouble(spnFinal.Value);
                return true;
            }
            return false;
        }

        private void DisaAktar(GridControl grid, string dosyaAdi, bool excel)
        {
            using var sfd = new SaveFileDialog
            {
                FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd}.{(excel ? "xlsx" : "pdf")}",
                Filter = excel ? "Excel Dosyası (*.xlsx)|*.xlsx" : "PDF Dosyası (*.pdf)|*.pdf"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (excel) grid.ExportToXlsx(sfd.FileName);
                else grid.ExportToPdf(sfd.FileName);
                XtraMessageBox.Show("Dışa aktarma tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DurumRenklendir(GridView view)
        {
            view.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Durum")
                {
                    var val = e.CellValue?.ToString();
                    if (val == "Geçti")
                    {
                        e.Appearance.ForeColor = Color.FromArgb(21, 128, 61);
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                    else if (val == "Kaldı")
                    {
                        e.Appearance.ForeColor = Color.FromArgb(185, 28, 28);
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                }
            };
        }

        private GridControl GridOlustur()
        {
            var grid = new GridControl { Dock = DockStyle.Fill };
            var view = new GridView(grid)
            {
                OptionsView = { ShowGroupPanel = false, EnableAppearanceEvenRow = true },
                OptionsBehavior = { Editable = false },
                RowHeight = 32
            };
            view.OptionsFind.AlwaysVisible = true;
            grid.MainView = view;
            return grid;
        }

        private SimpleButton AksiyonButonu(string text, Color arkaPlan, int genislik)
        {
            var btn = new SimpleButton { Text = text, Width = genislik, Height = 36, Dock = DockStyle.Left, Margin = new Padding(0, 0, 8, 0) };
            btn.Appearance.BackColor = arkaPlan;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            return btn;
        }
    }
}



