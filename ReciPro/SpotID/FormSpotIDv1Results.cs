using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Windows.Forms;

namespace ReciPro
{
    public partial class FormSpotIDv1Results : FormBase
    {
        //public FormSpotIDv1 formTEMID = new(); // 261105Cl 変更前
        // 261105Cl 変更 (監査 I5): 初期化子で使わない FormSpotIDv1 (コントロール一式) を毎回作っていた。結果の窓は FormSpotIDv1Results(FormSpotIDv1) で作るので、
        //  呼び出し元の FormSpotIDv1 が入る (引数なしのコンストラクタ (デザイナー・GuiCapture 用) では null のまま。SetDataSet は null を許す)
        public FormSpotIDv1 formTEMID;
        public List<ZoneAxes> zoneAxes;
        public List<ZoneAxis> zoneAxis;

        public FormSpotIDv1Results() { InitializeComponent(); HelpPage = "10-spot-id"; } //260529Cl HelpPage 追加

        public FormSpotIDv1Results(FormSpotIDv1 formTEMID)
        {
            InitializeComponent();
            HelpPage = "10-spot-id"; //260529Cl 追加
            this.formTEMID = formTEMID;
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dataGridView1, true, null);

        }

        // 261230Cl 追加: 候補の件数の表示 (1 枚の結果と 2〜3 枚の結果で共用)
        private static string CandidateCountFormat => Localization.Loc(en: "{0} candidates are found.", ja: "候補 {0} 件", de: "{0} Kandidaten gefunden",
            fr: "{0} candidats trouvés", es: "{0} candidatos encontrados", pt: "{0} candidatos encontrados", it: "{0} candidati trovati",
            ru: "Найдено кандидатов: {0}", zhHans: "找到 {0} 个候选", zhHant: "找到 {0} 個候選", ko: "후보 {0}개");

        public void SetDataSet(PhotoInformation photo, List<ZoneAxis> zoneaxis)
        {
            dataGridView2.Visible = false;
            //label1.Text = zoneaxis.Count.ToString() + " candidates are found."; // 261230Cl 変更前
            label1.Text = string.Format(CandidateCountFormat, zoneaxis.Count); // 261230Cl 変更: 11 言語化
            this.zoneAxis = zoneaxis;

            //260425Cl Miller-Bravais 判定はループ外で一度だけ取得
            //var useMB = formTEMID?.formMain?.MillerBravaisActive ?? false; // 270102Cl 変更前: 今の主画面の結晶で決めた形を、別の結晶の候補にも使っていた
            var useMB = formTEMID?.formMain?.UseMillerBravais ?? false; // 270102Cl 変更: 4 指数にするかは候補の結晶ごとに決める (Spot ID v2 と同じ)
            for (int i = 0; i < zoneaxis.Count; i++)
                if (zoneaxis[i].plane1.IsRootIndex)
                    //dataSet.Tables[0].Rows.Add(GetTableRows(i, photo, zoneaxis[i], useMB));            // 260425Cl Miller-Bravais 4 指数対応 // 270102Cl 変更前
                    dataSet.Tables[0].Rows.Add(GetTableRows(i, photo, zoneaxis[i], useMB && zoneaxis[i].Phase.MillerBravaisCapable)); // 270102Cl 変更
            // 261105Cl 変更 (監査 I5): 列を番号でなく列そのもので指定する。先頭に Phase 列が入ってから番号が 1 つずれ、
            //  3 辺モードで d3 が隠れて θ が出たまま、2 辺と角度のモードで d2 が隠れて g3 の d (d3) が出ていた。
            //  本来の意図: 3 辺モードは g3・d3 を出して θ を隠す、2 辺と角度のモードは g3・d3 を隠して θ を出す
            //if (photo.IsTriangleMode) // 261105Cl 変更前
            //{
            //    dataGridView1.Columns[5].Visible = true;
            //    dataGridView1.Columns[6].Visible = true;
            //    dataGridView1.Columns[7].Visible = false;
            //}
            //else
            //{
            //    dataGridView1.Columns[5].Visible = false;
            //    dataGridView1.Columns[6].Visible = false;
            //    dataGridView1.Columns[7].Visible = true;
            //}
            g3DataGridViewTextBoxColumn.Visible = d3DataGridViewTextBoxColumn.Visible = photo.IsTriangleMode; // 261105Cl
            θDataGridViewTextBoxColumn.Visible = !photo.IsTriangleMode; // 261105Cl
        }

        public void SetDataSet(double[] obsAngle, List<ZoneAxes> zoneaxes)
        {
            dataGridView1.Visible = false;
            //label1.Text = zoneaxes.Count.ToString() + " candidates are found."; // 261230Cl 変更前
            label1.Text = string.Format(CandidateCountFormat, zoneaxes.Count); // 261230Cl 変更: 11 言語化
            this.zoneAxes = zoneaxes;
            for (int i = 0; i < zoneaxes.Count; i++)
                dataSet.Tables[1].Rows.Add(GetTableRows(i, obsAngle, zoneaxes[i]));

            if (zoneaxes[0].IsTwoPhoho)
            {
                dataGridView2.Columns[3].Visible = false;
                dataGridView2.Columns[5].Visible = false;
                dataGridView2.Columns[6].Visible = false;
            }
        }

        // (260426Ch) メソッド名 typo を GetTableRows に修正
        public static object[] GetTableRows(int i, PhotoInformation photo, ZoneAxis zoneaxis, bool useMB = false) => new object[] {
                i,
                $"[{zoneaxis.u} {zoneaxis.v} {zoneaxis.w}]",

                //$"{zoneaxis.plane1.h} {zoneaxis.plane1.k} {zoneaxis.plane1.l}",
                FormMain.PlaneString(zoneaxis.plane1.h, zoneaxis.plane1.k, zoneaxis.plane1.l, useMB),                                                        // 260425Cl Miller-Bravais 4 指数対応
                $"{zoneaxis.plane1.d:f3}nm ({(zoneaxis.plane1.d-photo.d1)/photo.d1 * 100:f3}%)",

                //$"{zoneaxis.plane2.h} {zoneaxis.plane2.k} {zoneaxis.plane2.l}",
                FormMain.PlaneString(zoneaxis.plane2.h, zoneaxis.plane2.k, zoneaxis.plane2.l, useMB),                                                        // 260425Cl Miller-Bravais 4 指数対応
                $"{zoneaxis.plane2.d:f3}nm ({(zoneaxis.plane2.d-photo.d2)/photo.d2 * 100:f3}%)",

                //$"{zoneaxis.plane3.h} {zoneaxis.plane3.k} {zoneaxis.plane3.l}",
                FormMain.PlaneString(zoneaxis.plane3.h, zoneaxis.plane3.k, zoneaxis.plane3.l, useMB),                                                        // 260425Cl Miller-Bravais 4 指数対応
                $"{zoneaxis.plane3.d:f3}nm ({(zoneaxis.plane3.d-photo.d3)/photo.d3 * 100:f3}%)",

                $"{zoneaxis.Theta/Math.PI*180:f3}° ({(zoneaxis.Theta-photo.Theta)/Math.PI*180:f3}°)",

                zoneaxis.Phase
            };

        public static object[] GetTableRows(int i, double[] obsAngle, ZoneAxes zoneaxes) => new object[] {
                i,
                $"[{zoneaxes.Za1.u} {zoneaxes.Za1.v} {zoneaxes.Za1.w}]",
                $"[{zoneaxes.Za2.u} {zoneaxes.Za2.v} {zoneaxes.Za2.w}]",
                $"[{zoneaxes.Za3.u} {zoneaxes.Za3.v} {zoneaxes.Za3.w}]",
                $"{zoneaxes.AngleBet12/Math.PI*180:f3}° ({(zoneaxes.AngleBet12-obsAngle[0])/Math.PI*180:f3}°)",
                $"{zoneaxes.AngleBet23/Math.PI*180:f3}° ({(zoneaxes.AngleBet23-obsAngle[1])/Math.PI*180:f3}°)",
                $"{zoneaxes.AngleBet31/Math.PI*180:f3}° ({(zoneaxes.AngleBet31-obsAngle[2])/Math.PI*180:f3}°)",

                zoneaxes.Za1.Phase
            };

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int i = (int)((DataRowView)bindingSource1.Current).Row[0];
                bool found = false; // 270102Cl 追加
                //for (int j = 0; j < formTEMID.formMain.listBox.Items.Count; j++) // 270102Cl 変更前
                for (int j = 0; j < formTEMID.formMain.listBox.Items.Count && formTEMID.formMain.listBox.Enabled; j++) // 270102Cl 変更: 主画面が結晶の選択を止めている間 (EBSD のマスターパターンの構築中など) は、ここからも替えない
                {
                    //if ((Crystal)formTEMID.formMain.listBox.Items[j] == zoneAxis[i].Phase) // 270102Cl 変更前: 中身が同じ別の行を選んでいた
                    if (ReferenceEquals(formTEMID.formMain.listBox.Items[j], zoneAxis[i].Phase)) // 270102Cl 変更
                    {
                        formTEMID.formMain.listBox.SelectionMode = SelectionMode.One;
                        formTEMID.formMain.listBox.SelectedIndex = j;
                        formTEMID.formMain.listBox.SelectionMode = SelectionMode.MultiExtended;
                        found = true; // 270102Cl 追加
                        break;
                    }
                }
                if (formTEMID.formMain.Crystal != zoneAxis[i].Phase || !found && !ReferenceEquals(formTEMID.formMain.Crystal, zoneAxis[i].Phase)) return; // 270102Cl 追加: 検索の後に一覧から消した・編集した結晶の候補で、別の結晶を回さない (!= は温度因子を比べない)
                formTEMID.formMain.SetRotation(Euler.SerchEulerAngleFromZoneAxes(zoneAxis[i], formTEMID.formMain.Crystal));
            }
        }

        //260801Cl 修正: 結果行のダブルクリックが必ず NullReferenceException で落ちていた。
        //このグリッド (dataGridView2) は 2〜3 枚モードの結果で、データは SetDataSet(double[], List<ZoneAxes>) が
        //zoneAxes だけに入れる。zoneAxis (1 枚モード用の別リスト) は null のままなので、参照した時点で必ず落ちる。
        //相 (Phase) は ZoneAxes の各晶帯軸が持っているので zoneAxes[i].Za1.Phase を見る。
        //旧: if ((Crystal)formTEMID.formMain.listBox.Items[j] == zoneAxis[i].Phase)   ← 2 箇所とも zoneAxis は null
        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // 261230Cl 追加: 見出しのダブルクリックでは結晶を回さない (dataGridView1 と同じ)

            int i = (int)((DataRowView)bindingSource2.Current).Row[0];
            bool found = false; // 270102Cl 追加

            //260801Cl 変更: 二重になっていた相の選択ループを 1 つにまとめた (旧は if/else の両方に同じループを持っていた)
            //for (int j = 0; j < formTEMID.formMain.listBox.Items.Count; j++) // 270102Cl 変更前
            for (int j = 0; j < formTEMID.formMain.listBox.Items.Count && formTEMID.formMain.listBox.Enabled; j++) // 270102Cl 変更 (上と同じ)
            {
                //if ((Crystal)formTEMID.formMain.listBox.Items[j] == zoneAxes[i].Za1.Phase) // 270102Cl 変更前
                if (ReferenceEquals(formTEMID.formMain.listBox.Items[j], zoneAxes[i].Za1.Phase)) // 270102Cl 変更
                {
                    formTEMID.formMain.listBox.SelectionMode = SelectionMode.One;
                    formTEMID.formMain.listBox.SelectedIndex = j;
                    formTEMID.formMain.listBox.SelectionMode = SelectionMode.MultiExtended;
                    found = true; // 270102Cl 追加
                    break;
                }
            }

            if (formTEMID.formMain.Crystal != zoneAxes[i].Za1.Phase || !found && !ReferenceEquals(formTEMID.formMain.Crystal, zoneAxes[i].Za1.Phase)) return; // 270102Cl 追加: 同上
            if (zoneAxes[i].IsTwoPhoho)
                formTEMID.formMain.SetRotation(Euler.SerchEulerAngleFromZoneAxes(zoneAxes[i].Za1, zoneAxes[i].Za2, formTEMID.formMain.Crystal));
            else
                formTEMID.formMain.SetRotation(Euler.SerchEulerAngleFromZoneAxes(zoneAxes[i].Za1, zoneAxes[i].Za2, zoneAxes[i].Za3, formTEMID.formMain.Crystal));
        }
    }
}
