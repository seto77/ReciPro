using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReciPro;

public partial class FormSpotIDv1 : FormBase
{
    public FormMain formMain;
    private PhotoInformation photo1, photo2, photo3;
    public FormSpotIDv1Results formTEMIDResults;

    public FormSpotIDv1()
    {
        InitializeComponent();
        HelpPage = "10-spot-id"; //260529Cl 追加
        photo1 = new PhotoInformation(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, true, 0, 0);
        photo2 = new PhotoInformation(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, true, 0, 0);
        photo3 = new PhotoInformation(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, true, 0, 0);

        numericBoxP1Theta.ReadOnly = numericBoxP2Theta.ReadOnly = numericBoxP3Theta.ReadOnly = true;
    }

    private void FormTEMID_FormClosing(object sender, FormClosingEventArgs e)
    {
        e.Cancel = true;
        formMain.toolStripButtonSpotIDv1.Checked = false;
        this.Visible = false;
    }

    private void checkBoxPhoto2_CheckedChanged(object sender, EventArgs e)
    {
        panelPhoto2.Visible = groupBoxPhoto2.Enabled = checkBoxPhoto3.Enabled = checkBoxPhoto2.Checked;
        textBoxAngleBetween31.Visible = panel4.Visible = panelPhoto3.Visible = groupBoxPhoto3.Enabled = checkBoxPhoto3.Checked && checkBoxPhoto2.Checked;
        checkBoxEquivalentPhoto1L2Photo2L2.Enabled = checkBoxEquivalentPhoto1L1Photo2L1.Enabled = checkBoxPhoto2.Checked;
        checkBoxEquivalentPhoto2L2Photo3L2.Enabled = checkBoxEquivalentPhoto2L1Photo3L1.Enabled = checkBoxPhoto3.Checked && checkBoxPhoto2.Checked;
        textBox_TextChanged(new object(), new EventArgs());
    }

    //  private bool IsTextChangedEventSkiped = false;
    private void textBox_TextChanged(object sender, EventArgs e)
    {
        //if (IsTextChangedEventSkiped) return;
        //IsTextChangedEventSkiped = true;

        double waveLength = UniversalConstants.Convert.EnergyToElectronWaveLength(numericBoxAccVol.Value);                                             // 260522Cl 整理: インライン式 → 既存ヘルパに置換 (重複排除)
        double cameraLength = (double)numericBoxCamaraLength.Value;

        inputBoxP1L1.CameraLength = inputBoxP1L2.CameraLength = inputBoxP1L3.CameraLength =
        inputBoxP2L1.CameraLength = inputBoxP2L2.CameraLength = inputBoxP2L3.CameraLength =
        inputBoxP3L1.CameraLength = inputBoxP3L2.CameraLength = inputBoxP3L3.CameraLength = cameraLength;

        inputBoxP1L1.WaveLength = inputBoxP1L2.WaveLength = inputBoxP1L3.WaveLength =
        inputBoxP2L1.WaveLength = inputBoxP2L2.WaveLength = inputBoxP2L3.WaveLength =
        inputBoxP3L1.WaveLength = inputBoxP3L2.WaveLength = inputBoxP3L3.WaveLength = waveLength;

        checkBoxEquivalentPhoto1L1Photo2L1_CheckedChanged(new object(), new EventArgs());

        photo1 = new PhotoInformation(inputBoxP1L1.Length, inputBoxP1L2.Length, inputBoxP1L3.Length, numericBoxP1Theta.RadianValue,
            (double)numericBoxPhoto1L1Err.Value / 100, (double)numericBoxPhoto1L2Err.Value / 100, (double)numericBoxPhoto1L3Err.Value / 100, (double)numericBoxPhoto1ThetaErr.Value / 180 * Math.PI,
            numericBoxP1Tilt1.RadianValue, numericBoxP1Tilt2.RadianValue, (double)numericBoxPhoto1Tilt1Err.Value / 180 * Math.PI, (double)numericBoxPhoto1Tilt2Err.Value / 180 * Math.PI,
            radioButtonPhoto1Mode1.Checked, waveLength, cameraLength);

        if (photo1.IsTriangleMode)
            numericBoxP1Theta.RadianValue = photo1.Paintable ? photo1.Theta : 0;
        else
            inputBoxP1L3.Length = photo1.Paintable ? photo1.L3 : 0;

        photo2 = new PhotoInformation(inputBoxP2L1.Length, inputBoxP2L2.Length, inputBoxP2L3.Length, numericBoxP2Theta.RadianValue,
            (double)numericBoxPhoto2L1Err.Value / 100, (double)numericBoxPhoto2L2Err.Value / 100, (double)numericBoxPhoto2L3Err.Value / 100, (double)numericBoxPhoto2ThetaErr.Value / 180 * Math.PI,
            numericBoxP2Tilt1.RadianValue, numericBoxP2Tilt2.RadianValue, (double)(numericBoxPhoto2Tilt1Err.Value) / 180 * Math.PI, (double)(numericBoxPhoto2Tilt2Err.Value) / 180 * Math.PI,
            radioButtonPhoto2Mode1.Checked, waveLength, cameraLength);

        if (photo2.IsTriangleMode)
            numericBoxP2Theta.RadianValue = photo2.Paintable ? photo2.Theta : 0;
        else
            inputBoxP2L3.Length = photo2.Paintable ? photo2.L3 : 0;

        //261105Cl 修正: 写真3の L3 に写真2の値 (inputBoxP2L3) を渡していた。三辺モードで写真3の θ が誤る。
        //旧: photo3 = new PhotoInformation(inputBoxP3L1.Length, inputBoxP3L2.Length, inputBoxP2L3.Length, numericBoxP3Theta.RadianValue,
        photo3 = new PhotoInformation(inputBoxP3L1.Length, inputBoxP3L2.Length, inputBoxP3L3.Length, numericBoxP3Theta.RadianValue,
            (double)numericBoxPhoto3L1Err.Value / 100, (double)numericBoxPhoto3L2Err.Value / 100, (double)numericBoxPhoto3L3Err.Value / 100, (double)numericBoxPhoto3ThetaErr.Value / 180 * Math.PI,
            numericBoxP3Tilt1.RadianValue, numericBoxP3Tilt2.RadianValue, (double)(numericBoxPhoto3Tilt1Err.Value) / 180 * Math.PI, (double)(numericBoxPhoto3Tilt2Err.Value) / 180 * Math.PI,
            radioButtonPhoto3Mode1.Checked, waveLength, cameraLength);

        if (photo3.IsTriangleMode)
            numericBoxP3Theta.RadianValue = photo3.Paintable ? photo3.Theta : 0;
        else
            inputBoxP3L3.Length = photo3.Paintable ? photo3.L3 : 0;

        buttonSearchPhoto1.Enabled = photo1.Paintable;
        buttonSearchPhoto2.Enabled = photo2.Paintable;
        buttonSearchPhoto3.Enabled = photo3.Paintable;

        //二つ以上がPanitableなときAllボタンをEnableにする
        // 261230Cl 変更前
        //buttonSearchAll.Enabled = (photo1.Paintable && photo2.Paintable && checkBoxPhoto2.Checked)
        //    || (photo1.Paintable && photo2.Paintable && checkBoxPhoto2.Checked && checkBoxPhoto3.Checked && photo3.Paintable);
        buttonSearchAll.Enabled = photo1.Paintable && photo2.Paintable && checkBoxPhoto2.Checked; // 261230Cl 変更: 3 枚の条件は 2 枚の条件に含まれる

        // 261105Cl 変更: 英語の直書きで resx の訳 (ja ほか) を毎回上書きしていたので、11 言語の Localization.Loc にする (英語の文言は従来どおり)
        //if (photo1.Paintable && photo2.Paintable && checkBoxPhoto3.Checked && photo3.Paintable)
        //    buttonSearchAll.Text = "Search zone axes from three patterns";
        //else
        //    buttonSearchAll.Text = "Search zone axes from two patterns";
        if (photo1.Paintable && photo2.Paintable && checkBoxPhoto3.Checked && photo3.Paintable)
            buttonSearchAll.Text = Localization.Loc(en: "Search zone axes from three patterns", ja: "三枚の写真から晶帯軸を検索", // 261105Cl
                de: "Zonenachsen aus drei Mustern suchen", fr: "Trouver les axes de zone à partir de trois clichés", es: "Buscar ejes de zona a partir de tres patrones",
                pt: "Encontrar eixos de zona de três padrões", it: "Trova assi di zona da tre pattern", ru: "Найти оси зон по трём картинам", // 261106Cl pt を resx と同じ sentence case に (旧 "Encontrar Eixos de Zona de Três Padrões")
                zhHans: "从三张图样查找晶带轴", zhHant: "由三張圖樣尋找晶帶軸", ko: "세 패턴에서 정대축 찾기");
        else
            buttonSearchAll.Text = Localization.Loc(en: "Search zone axes from two patterns", ja: "二枚の写真から晶帯軸を検索", // 261105Cl
                de: "Zonenachsen aus zwei Mustern suchen", fr: "Trouver les axes de zone à partir de deux clichés", es: "Buscar ejes de zona a partir de dos patrones",
                pt: "Encontrar eixos de zona de dois padrões", it: "Trova assi di zona da due pattern", ru: "Найти оси зон по двум картинам", // 261106Cl pt を resx と同じ sentence case に (旧 "Encontrar Eixos de Zona de Dois Padrões")
                zhHans: "从两张图样查找晶带轴", zhHant: "由兩張圖樣尋找晶帶軸", ko: "두 패턴에서 정대축 찾기");

        //最大の長さを調べて、その値で40を割ったときの値がmagになる (261230Cl 訂正)
        double maxlength = double.NegativeInfinity;

        if (photo1.Paintable) maxlength = Math.Max(photo1.L1, photo1.L2);
        if (photo2.Paintable) maxlength = Math.Max(maxlength, Math.Max(photo2.L1, photo2.L2));
        if (photo3.Paintable) maxlength = Math.Max(maxlength, Math.Max(photo3.L1, photo3.L2));
        double mag;
        if (maxlength > 0) mag = 40 / maxlength;
        else mag = 50;

        pictureBoxPhoto1.Image = DrawPic(photo1, pictureBoxPhoto1.Size, mag);

        double rot = 0;//回転を決める
        if (checkBoxEquivalentPhoto1L2Photo2L2.Checked)
            //rot = Math.Atan2(photo2.P2.Y, photo2.P2.X) - Math.Atan2(photo1.P2.Y, photo1.P2.X); // 261231Cl 変更前
            rot = Math.Atan2(photo1.P2.Y, photo1.P2.X) - Math.Atan2(photo2.P2.Y, photo2.P2.X); // 261231Cl 変更: 写真 2 の L2 を写真 1 の L2 に合わせる向き (写真 3 の式と同じ)
        photo2.Rot(rot);

        pictureBoxPhoto2.Image = DrawPic(photo2, pictureBoxPhoto2.Size, mag);

        if (checkBoxEquivalentPhoto2L1Photo3L1.Checked) rot = Math.Atan2(photo2.P1.Y, photo2.P1.X) - Math.Atan2(photo3.P1.Y, photo3.P1.X);
        else if (checkBoxEquivalentPhoto2L2Photo3L2.Checked) rot = Math.Atan2(photo2.P2.Y, photo2.P2.X) - Math.Atan2(photo3.P2.Y, photo3.P2.X);
        else rot = 0;
        photo3.Rot(rot);
        pictureBoxPhoto3.Image = DrawPic(photo3, pictureBoxPhoto3.Size, mag);

        //IsTextChangedEventSkiped = false;
    }

    private static Bitmap DrawPic(PhotoInformation photo, Size size, double mag)
    {
        var bmp = new Bitmap(size.Width, size.Height);
        //var g = Graphics.FromImage(bmp); // (260611Ch) 旧: Graphics が未解放
        using var g = Graphics.FromImage(bmp); // (260611Ch) Bitmap は戻り値なので Graphics だけ解放
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        if (photo.Paintable)
            g.Clear(Color.White);
        else
            g.Clear(Color.LightGray);
        PointF p1, p2;
        if (photo.Paintable)//ベクトルの位置を決める
        {
            p1 = new PointF((float)(mag * photo.P1.X), (float)(mag * photo.P1.Y));
            p2 = new PointF((float)(mag * photo.P2.X), (float)(mag * photo.P2.Y));
        }
        else
        {
            p1 = new PointF(50, 0);
            p2 = new PointF(10, -70);
        }
        var offset = new PointF(-(p1.X + p2.X) / 3f + bmp.Width / 2f, -(p1.Y + p2.Y) / 3f + bmp.Height / 2f);

        //補助線を書く
        //var penArc = new Pen(Brushes.Gray, 1 / 10f); // (260611Ch) 旧: Pen が未解放
        using var penArc = new Pen(Brushes.Gray, 1 / 10f); // (260611Ch)
        using var penLine = new Pen(Brushes.Gray, 1 / 10f); // (260611Ch)

        string str;
        //p1
        double angle = Math.Atan2(p1.Y, p1.X);
        float length = (float)Math.Sqrt(p1.X * p1.X + p1.Y * p1.Y);
        g.Transform = new System.Drawing.Drawing2D.Matrix((float)Math.Cos(angle), (float)Math.Sin(angle), -(float)Math.Sin(angle), (float)Math.Cos(angle), offset.X, offset.Y);
        g.DrawArc(penArc, new RectangleF(0, -length / 4, length, length / 2), 0, 180);
        g.DrawLine(penLine, 0, 0, length, 0);

        //p2
        angle = Math.Atan2(p2.Y, p2.X);
        length = (float)Math.Sqrt(p2.X * p2.X + p2.Y * p2.Y);
        g.Transform = new System.Drawing.Drawing2D.Matrix((float)Math.Cos(angle), (float)Math.Sin(angle), -(float)Math.Sin(angle), (float)Math.Cos(angle), offset.X, offset.Y);
        g.DrawArc(penArc, new RectangleF(0, -length / 4, length, length / 2), 180, 180);
        g.DrawLine(penLine, 0, 0, length, 0);

        //p3
        if (photo.IsTriangleMode)
        {
            var p3 = new PointF(p2.X - p1.X, p2.Y - p1.Y);
            angle = Math.Atan2(p3.Y, p3.X);
            length = (float)Math.Sqrt(p3.X * p3.X + p3.Y * p3.Y);
            g.Transform = new System.Drawing.Drawing2D.Matrix((float)Math.Cos(angle), (float)Math.Sin(angle), -(float)Math.Sin(angle), (float)Math.Cos(angle),
                p1.X + offset.X, p1.Y + offset.Y);
            g.DrawArc(penArc, new RectangleF(0, -length / 4, length, length / 2), 0, 180);
            g.DrawLine(penLine, 0, 0, length, 0);
        }
        else //theta
        {
            g.Transform = new System.Drawing.Drawing2D.Matrix(1, 0, 0, 1, offset.X, offset.Y);
            float r = (float)(Math.Min(Math.Sqrt(p1.X * p1.X + p1.Y * p1.Y), Math.Sqrt(p2.X * p2.X + p2.Y * p2.Y)) / 2);
            g.DrawArc(penArc, new RectangleF(-r / 2, -r / 2, r, r), (float)(Math.Atan2(p1.Y, p1.X) / Math.PI * 180), (float)((Math.Atan2(p2.Y, p2.X) - Math.Atan2(p1.Y, p1.X)) / Math.PI * 180));
        }

        //次に点を描く
        g.Transform = new System.Drawing.Drawing2D.Matrix(1, 0, 0, 1, offset.X, offset.Y);
        float ptSize = 8;
        for (int n = 1; n < double.PositiveInfinity; n++)
        {
            bool flag = true;
            for (int i = -n; i <= n; i++)
                for (int j = Math.Abs(i) - n; j <= -Math.Abs(i) + n; j += -Math.Abs(i) + n != 0 ? 2 * (-Math.Abs(i) + n) : 1)
                {
                    var p = new PointF(p1.X * i + p2.X * j, p1.Y * i + p2.Y * j);
                    if (g.IsVisible(p))
                    {
                        //g.FillEllipse(new SolidBrush(Color.Black), p.X - ptSize / 2, p.Y - ptSize / 2, ptSize, ptSize); // (260611Ch) 旧: SolidBrush が未解放
                        g.FillEllipse(Brushes.Black, p.X - ptSize / 2, p.Y - ptSize / 2, ptSize, ptSize); // (260611Ch)
                        flag = false;
                    }
                }
            if (flag)
            {
                //g.FillEllipse(new SolidBrush(Color.Red), -ptSize / 2, -ptSize / 2, ptSize, ptSize); // (260611Ch) 旧: SolidBrush が未解放
                g.FillEllipse(Brushes.Red, -ptSize / 2, -ptSize / 2, ptSize, ptSize); // (260611Ch)
                break;
            }
        }

        //最後に字を書く
        //var strFont = new Font(WineCompat.Resolve("Tahoma"), 7.5f, FontStyle.Regular); //260610Cl Wine時フォント切替 // (260611Ch) 旧: 未解放
        using var strFont = new Font(WineCompat.Resolve("Tahoma"), 7.5f, FontStyle.Regular); //260610Cl Wine時フォント切替 // (260611Ch)
        using var brush = new SolidBrush(Color.SlateBlue); // (260611Ch)
        g.Transform = new System.Drawing.Drawing2D.Matrix(1, 0, 0, 1, 0, 0);
        if (!photo.Paintable)
        {
            if (photo.IsTriangleMode)
                g.DrawString("Input values of l1, l2, & l3", strFont, brush, 0, 0);
            else
                g.DrawString("Input values of l1, l2, & θ", strFont, brush, 0, 0);
        }
        g.Transform = new System.Drawing.Drawing2D.Matrix(1, 0, 0, 1, offset.X, offset.Y);

        //p1
        str = photo.Paintable ? "L1 = " + photo.L1.ToString() + "mm" : "L1";
        g.DrawString(str, strFont, brush, p1.X / 2f - p1.Y / 4f, p1.Y / 2f + p1.X / 4f);
        //p2
        str = photo.Paintable ? "L2 = " + photo.L2.ToString() + "mm" : "L2";
        if (photo.Paintable)
            g.DrawString(str, strFont, brush, p2.X / 2f + p2.Y / 4f - 50, p2.Y / 2f - p2.X / 4f);
        else
            g.DrawString(str, strFont, brush, p2.X / 2f + p2.Y / 4f - 15, p2.Y / 2f - p2.X / 4f);
        //p3
        if (photo.IsTriangleMode)
        {
            str = photo.Paintable ? "L3 = " + photo.L3.ToString() + "mm" : "L3";
            g.DrawString(str, strFont, brush, (p2.X + p1.X) / 2f - (p2.Y - p1.Y) / 4f + 5, (p1.Y + p2.Y) / 2f + (p2.X - p1.X) / 4f);
        }
        else //theta
        {
            float r = (float)(Math.Min(Math.Sqrt(p1.X * p1.X + p1.Y * p1.Y), Math.Sqrt(p2.X * p2.X + p2.Y * p2.Y)) / 2);
            angle = (Math.Atan2(p2.Y, p2.X) + Math.Atan2(p1.Y, p1.X)) / 2;
            str = photo.Paintable ? "θ = " + (photo.Theta / Math.PI * 180).ToString("f2") + "°" : "θ";
            g.DrawString(str, strFont, brush, (float)(r * Math.Cos(angle) / 2) + 5, (float)(r * Math.Sin(angle) / 2) - 10);
        }
        return bmp;
    }

    private void checkBoxEquivalentPhoto1L1Photo2L1_CheckedChanged(object sender, EventArgs e)
    {
        inputBoxP2L1.Enabled = !checkBoxEquivalentPhoto1L1Photo2L1.Checked;
        inputBoxP2L2.Enabled = !checkBoxEquivalentPhoto1L2Photo2L2.Checked;
        inputBoxP3L1.Enabled = !checkBoxEquivalentPhoto2L1Photo3L1.Checked;
        inputBoxP3L2.Enabled = !checkBoxEquivalentPhoto2L2Photo3L2.Checked;
        if (checkBoxEquivalentPhoto1L1Photo2L1.Checked) inputBoxP2L1.Length = inputBoxP1L1.Length;
        if (checkBoxEquivalentPhoto1L2Photo2L2.Checked) inputBoxP2L2.Length = inputBoxP1L2.Length;
        if (checkBoxEquivalentPhoto2L1Photo3L1.Checked) inputBoxP3L1.Length = inputBoxP2L1.Length;
        if (checkBoxEquivalentPhoto2L2Photo3L2.Checked) inputBoxP3L2.Length = inputBoxP2L2.Length;
    }

    private void radioButtonPhoto1Mode1_CheckedChanged(object sender, EventArgs e)
    {
        inputBoxP1L3.Enabled = numericBoxPhoto1L3Err.Enabled = numericBoxP1Theta.ReadOnly = !radioButtonPhoto1Mode2.Checked;

        numericBoxPhoto1ThetaErr.Enabled = radioButtonPhoto1Mode2.Checked;

        inputBoxP2L3.Enabled = numericBoxPhoto2L3Err.Enabled = numericBoxP2Theta.ReadOnly = !radioButtonPhoto2Mode2.Checked;
        numericBoxPhoto2ThetaErr.Enabled = radioButtonPhoto2Mode2.Checked;

        inputBoxP3L3.Enabled = numericBoxPhoto3L3Err.Enabled = numericBoxP3Theta.ReadOnly = !radioButtonPhoto3Mode2.Checked;
        numericBoxPhoto3ThetaErr.Enabled = radioButtonPhoto3Mode2.Checked;
        textBox_TextChanged(new object(), new EventArgs());
    }

    private void FormTEMID_Load(object sender, EventArgs e)
    {
        textBox_TextChanged(new object(), new EventArgs());
        numericBoxAccVol_ValueChanged(new object(), new EventArgs());
    }

    // 261230Cl 追加: 探索の結果の知らせ (1 枚の探索と 2〜3 枚の探索で共用)
    private static string TooManyCandidatesMessage => Localization.Loc(en: "Number of candidates is over 1000. Set more limited conditions.",
        ja: "候補が 1000 件を超えました。条件を絞ってください。", de: "Mehr als 1000 Kandidaten gefunden. Legen Sie engere Bedingungen fest.",
        fr: "Plus de 1000 candidats trouvés. Définissez des conditions plus restrictives.", es: "Se encontraron más de 1000 candidatos. Establezca condiciones más restrictivas.",
        pt: "Mais de 1000 candidatos encontrados. Defina condições mais restritivas.", it: "Trovati più di 1000 candidati. Impostare condizioni più restrittive.",
        ru: "Найдено более 1000 кандидатов. Задайте более строгие условия.", zhHans: "候选超过 1000 个。请设置更严格的条件。",
        zhHant: "候選超過 1000 個。請設定更嚴格的條件。", ko: "후보가 1000개를 넘었습니다. 조건을 더 엄격하게 설정하세요.");
    private static string NoCandidateMessage => Localization.Loc(en: "No candidate is found", ja: "候補が見つかりませんでした。", // 261230Cl 追加
        de: "Keine Kandidaten gefunden.", fr: "Aucun candidat trouvé.", es: "No se encontraron candidatos.", pt: "Nenhum candidato encontrado.",
        it: "Nessun candidato trovato.", ru: "Кандидаты не найдены.", zhHans: "未找到候选。", zhHant: "找不到候選。", ko: "후보를 찾을 수 없습니다.");

    private void buttonSearch_Click(object sender, EventArgs e)
    {
        if (formMain.Crystal == null || formMain.Crystal.A * formMain.Crystal.B * formMain.Crystal.C == 0) return;
        textBox_TextChanged(new object(), new EventArgs()); // 261231Cl 追加: 加速電圧・許容誤差だけを変えた後も、今の値で探す (buttonSearchAll_Click と同じ)
        var za = new List<ZoneAxis>();

        PhotoInformation photo;

        if (((Button)sender).Name == "buttonSearchPhoto1" && photo1.Paintable) photo = photo1;
        else if (((Button)sender).Name == "buttonSearchPhoto2" && photo2.Paintable) photo = photo2;
        else if (((Button)sender).Name == "buttonSearchPhoto3" && photo3.Paintable) photo = photo3;
        else return;

        for (int i = 0; i < formMain.Crystals.Length; i++)
            za.AddRange(FindZoneAxis.GetZoneAxis(formMain.Crystals[i], photo, true));

        if (za.Count > 1000)
            //MessageBox.Show("Number of candidates are over 1000. Set more limeted conditions."); // 261230Cl 変更前
            MessageBox.Show(TooManyCandidatesMessage); // 261230Cl 変更: 綴りの直しと 11 言語化
        else if (za.Count > 0)
        {
            formTEMIDResults?.Close();
            formTEMIDResults = new FormSpotIDv1Results(this);
            formTEMIDResults.Show();
            formTEMIDResults.SetDataSet(photo, za);
        }
        else
        {
            //MessageBox.Show("No candidate is found"); // 261230Cl 変更前
            MessageBox.Show(NoCandidateMessage); // 261230Cl 変更: 11 言語化
        }
    }

    private void numericBoxAccVol_ValueChanged(object sender, EventArgs e)
    {
        //m0 = 9.1093897*10^-31   //e0 = 1.60217733*10^-19  //h = 6.6260755*10^-34
        //c = 2.99792458*10^+8     //U =voltage
        //WaveLength = h / Math.Sqrt ( 2 * m0 * e0 * U * ( 1 + e0 * U / 2 / m0 / c^2 ) )
        double WaveLength = UniversalConstants.Convert.EnergyToElectronWaveLength(numericBoxAccVol.Value);                                             // 260522Cl 整理: インライン式 → 既存ヘルパに置換 (重複排除)
        textBoxWaveLength.Text = WaveLength.ToString();
        textBox_TextChanged(sender, e); // 270102Cl 追加: 入力欄の d・g と図も新しい波長にする
    }

    #region L3のInputBoxか角度をクリックされたときの動作
    private void inputBoxP1L3_Click(object sender, EventArgs e) => radioButtonPhoto1Mode1.Checked = true;
    private void numericBoxP1Theta_Click2(object sender, EventArgs e) => radioButtonPhoto1Mode2.Checked = true;
    private void inputBoxP2L3_Click2(object sender, EventArgs e) => radioButtonPhoto2Mode1.Checked = true;
    private void numericBoxP2Theta_Click2(object sender, EventArgs e) => radioButtonPhoto2Mode2.Checked = true;
    private void inputBoxP3L1_Click2(object sender, EventArgs e) => radioButtonPhoto3Mode1.Checked = true;
    private void numericBoxP3Theta_Click2(object sender, EventArgs e) => radioButtonPhoto3Mode2.Checked = true;
    #endregion


    private void textBoxTilt_TextChanged(object sender, EventArgs e)
    {
        textBox_TextChanged(new object(), new EventArgs());
        try
        {
            textBoxAngleBetween12.Text = (FindZoneAxis.GetAngleBetweenHolders(photo1.Tilt1, photo1.Tilt2, photo2.Tilt1, photo2.Tilt2) / Math.PI * 180).ToString("f3");
            textBoxAngleBetween23.Text = (FindZoneAxis.GetAngleBetweenHolders(photo2.Tilt1, photo2.Tilt2, photo3.Tilt1, photo3.Tilt2) / Math.PI * 180).ToString("f3");
            textBoxAngleBetween31.Text = (FindZoneAxis.GetAngleBetweenHolders(photo3.Tilt1, photo3.Tilt2, photo1.Tilt1, photo1.Tilt2) / Math.PI * 180).ToString("f3");
        }
        catch { }
    }

    private void buttonSearchAll_Click(object sender, EventArgs e)
    {
        textBox_TextChanged(new object(), new EventArgs());
        //photo3が選択されているかどうかで分岐

        var candidate = new List<ZoneAxes>();
        //if (!checkBoxPhoto3.Checked) // 261105Cl 変更前
        // 261105Cl 変更 (監査 I19): 写真 3 にチェックがあっても値が揃っていない (photo3.Paintable が false) ときは 2 枚で探す。
        //  ボタンの表記 (textBox_TextChanged) は「揃っているときだけ three patterns」なのに、旧はチェックだけで 3 枚の探索に入り、表記と動作が違った
        if (!(checkBoxPhoto3.Checked && photo3.Paintable)) // 261105Cl
        {//1,2だけ選択されている場合
            for (int i = 0; i < formMain.Crystals.Length; i++)
                candidate.AddRange(FindZoneAxis.ZoneAxisFromTwoZoneAxis(formMain.Crystals[i], photo1, photo2, true));
        }
        else
        {//1,2,3が選択されている場合
            for (int i = 0; i < formMain.Crystals.Length; i++)
                candidate.AddRange(FindZoneAxis.ZoneAxisFromThreeZoneAxis(formMain.Crystals[i], photo1, photo2, photo3, true));
        }

        if (candidate.Count > 1000)
            //MessageBox.Show("Number of candidates are over 1000. Set more limeted conditions."); // 261230Cl 変更前
            MessageBox.Show(TooManyCandidatesMessage); // 261230Cl 変更: 綴りの直しと 11 言語化
        else if (candidate.Count > 0)
        {
            double[] obsAngle = new double[]{
                    FindZoneAxis.GetAngleBetweenHolders(photo1.Tilt1, photo1.Tilt2, photo2.Tilt1, photo2.Tilt2),
                    FindZoneAxis.GetAngleBetweenHolders(photo2.Tilt1, photo2.Tilt2, photo3.Tilt1, photo3.Tilt2),
                    FindZoneAxis.GetAngleBetweenHolders(photo3.Tilt1, photo3.Tilt2, photo1.Tilt1, photo1.Tilt2)};

            formTEMIDResults?.Close();
            formTEMIDResults = new FormSpotIDv1Results(this);
            formTEMIDResults.Show();
            formTEMIDResults.SetDataSet(obsAngle, candidate);
        }
        else
        {
            //MessageBox.Show("No candidate is found"); // 261230Cl 変更前
            MessageBox.Show(NoCandidateMessage); // 261230Cl 変更: 11 言語化
        }
    }
}

