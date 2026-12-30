#region using
using Crystallography.OpenGL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;
using V3 = OpenTK.Mathematics.Vector3d;
#endregion

namespace ReciPro;

//260803Cl 追加: 3Dプリント用モデルエクスポート (Phase 0: バイナリSTL単色出力 / Phase 1: 3MF色分け出力)。
//設計の全体像は .project-guidance/ReciPro/ReciPro_3Dプリント出力設計.md を参照。

public static class ModelExporter
{
    /// <summary>閉じた立体としてエクスポート対象にする種別 (線・文字・開いた面は 3D プリントできないため除外)</summary>
    public static bool IsSolid(MeshSnapshot s)
        => s.Kind is SnapshotKind.Sphere or SnapshotKind.Ellipsoid or SnapshotKind.Cylinder
                  or SnapshotKind.Cone or SnapshotKind.Pipe or SnapshotKind.Polyhedron or SnapshotKind.Torus;

    /// <summary>表示中 (Rendered) の閉じた立体のスナップショットを収集する</summary>
    public static List<MeshSnapshot> Collect(IEnumerable<GLObject> objects)
        => objects.Where(o => o.Rendered).Select(MeshSnapshot.From)
                  .Where(s => IsSolid(s) && s.Triangles.Length > 0).ToList();

    /// <summary>表示中 (Rendered) の線オブジェクト (単位胞枠など) のスナップショットを収集する (260803Cl 追加)</summary>
    public static List<MeshSnapshot> CollectLines(IEnumerable<GLObject> objects)
        => objects.Where(o => o.Rendered).Select(MeshSnapshot.From)
                  .Where(s => s.Kind == SnapshotKind.Lines && s.Segments.Length > 0).ToList();

    /// <summary>
    /// 線分スナップショット (単位胞枠など) を円柱ソリッドへ変換する (260803Cl 追加, Phase 1)。
    /// 各線分を半径 radiusNm (nm) の円柱にし、cornerSpheres が true なら端点 (重複除去済) に
    /// 同半径の球を置いて角の継ぎ目を丸く埋める (端が別の円柱の軸上に載るバーでは不要)。
    /// </summary>
    //260805Cl 変更: cornerSpheres 引数を追加 (メッシュ格子バー用)。旧シグネチャ:
    //public static List<MeshSnapshot> CylinderizeLines(IEnumerable<MeshSnapshot> lines, double radiusNm)
    public static List<MeshSnapshot> CylinderizeLines(IEnumerable<MeshSnapshot> lines, double radiusNm, bool cornerSpheres = true)
    {
        var result = new List<MeshSnapshot>();
        var cornerKeys = new HashSet<(long X, long Y, long Z)>();
        var corners = new List<(V3 Pos, int Argb)>();
        foreach (var s in lines)
        {
            var mat = new Material(s.Argb);
            foreach (var (start, end) in s.Segments)
            {
                result.Add(MeshSnapshot.From(new Cylinder(start, end - start, radiusNm, mat, DrawingMode.Surfaces)));
                if (cornerSpheres)
                    foreach (var p in (V3[])[start, end])
                        if (cornerKeys.Add(((long)Math.Round(p.X * 1E4), (long)Math.Round(p.Y * 1E4), (long)Math.Round(p.Z * 1E4))))
                            corners.Add((p, s.Argb));
            }
        }
        foreach (var (pos, argb) in corners)
            result.Add(MeshSnapshot.From(new Sphere(pos, radiusNm, new Material(argb), DrawingMode.Surfaces)));
        return result;
    }

    /// <summary>
    /// 多面体の面内に「透かし格子」のバー線分を生成する (260805Cl 追加)。
    /// 各面 (凸多角形) の面内で直交 2 方向に pitchNm 間隔の直線を引き、多角形でクリップした線分を返す。
    /// 画面表示の半透明多面体の物理版: 稜線枠 (CylinderizeLines) と併用し、面は透けるが形は分かる。
    /// バーの端点は面の境界 (稜線円柱の軸上) に載るため、端点球は不要。
    /// </summary>
    /// <param name="polyhedra">Kind が Polyhedron のスナップショット群</param>
    /// <param name="pitchNm">格子ピッチ (nm)</param>
    /// <returns>Segments に格子線分を持つダミースナップショット群 (CylinderizeLines(…, cornerSpheres: false) に渡す)</returns>
    public static List<MeshSnapshot> GenerateFaceGrids(IEnumerable<MeshSnapshot> polyhedra, double pitchNm)
    {
        var result = new List<MeshSnapshot>();
        foreach (var s in polyhedra)
        {
            var segs = new List<(V3 Start, V3 End)>();
            foreach (var loop in s.FaceLoops)
            {
                //面内基底: u = 最初の非退化辺の方向, n = 面法線 (Newell 法), v = n × u
                var normal = new V3();
                for (int i = 0; i < loop.Length; i++)
                {
                    var (p, q) = (loop[i], loop[(i + 1) % loop.Length]);
                    normal += new V3((p.Y - q.Y) * (p.Z + q.Z), (p.Z - q.Z) * (p.X + q.X), (p.X - q.X) * (p.Y + q.Y));
                }
                var uRaw = loop[1] - loop[0];
                if (normal.LengthSquared < 1E-20 || uRaw.LengthSquared < 1E-20)
                    continue;
                var u = V3.Normalize(uRaw);
                var v = V3.Normalize(V3.Cross(normal, u));
                var origin = loop[0];

                //頂点を面内 2D 座標へ。巻き方向に依らないよう、符号付き面積で「内側」の符号を決めておく
                var pts2 = loop.Select(p => (U: V3.Dot(p - origin, u), V: V3.Dot(p - origin, v))).ToArray();
                double area2 = 0;
                for (int i = 0; i < pts2.Length; i++)
                {
                    var (a, b) = (pts2[i], pts2[(i + 1) % pts2.Length]);
                    area2 += a.U * b.V - b.U * a.V;
                }
                var sgn = area2 >= 0 ? 1.0 : -1.0;

                //直交 2 方向の走査線 (境界上の線は稜線と重複するので半ピッチ内側から)
                foreach (var dir in new[] { 0, 1 })//0: v=c 上を t が U 方向に走る / 1: u=c 上を t が V 方向に走る
                {
                    double cMin = dir == 0 ? pts2.Min(p => p.V) : pts2.Min(p => p.U),
                           cMax = dir == 0 ? pts2.Max(p => p.V) : pts2.Max(p => p.U);
                    for (var c = cMin + pitchNm / 2; c < cMax; c += pitchNm)
                    {
                        //走査線 L(t) を凸多角形の各辺の半平面でクリップ。g(t) = cross(b-a, L(t)-a) = g0 + slope*t
                        double t0 = double.MinValue, t1 = double.MaxValue;
                        var inside = true;
                        for (int i = 0; i < pts2.Length && inside; i++)
                        {
                            var (a, b) = (pts2[i], pts2[(i + 1) % pts2.Length]);
                            double ex = b.U - a.U, ey = b.V - a.V;
                            //dir==0: L(t)=(t,c) → g = ex*(c-a.V) - ey*(t-a.U) → g0 = ex*(c-a.V)+ey*a.U, slope = -ey
                            //dir==1: L(t)=(c,t) → g = ex*(t-a.V) - ey*(c-a.U) → g0 = -ey*(c-a.U)-ex*a.V, slope = ex
                            double g0 = dir == 0 ? ex * (c - a.V) + ey * a.U : -ey * (c - a.U) - ex * a.V;
                            var slope = dir == 0 ? -ey : ex;
                            g0 *= sgn;
                            slope *= sgn;
                            if (Math.Abs(slope) < 1E-12)
                            { if (g0 < 0) inside = false; }
                            else if (slope > 0)
                                t0 = Math.Max(t0, -g0 / slope);
                            else
                                t1 = Math.Min(t1, -g0 / slope);
                        }
                        if (!inside || t1 - t0 < pitchNm * 0.2)//短すぎる切れ端は捨てる
                            continue;
                        segs.Add(dir == 0 ? (origin + u * t0 + v * c, origin + u * t1 + v * c)
                                          : (origin + u * c + v * t0, origin + u * c + v * t1));
                    }
                }
            }
            if (segs.Count > 0)
                result.Add(new MeshSnapshot { Kind = SnapshotKind.Lines, Argb = s.Argb, Rendered = true, Triangles = [], Segments = [.. segs] });
        }
        return result;
    }

    /// <summary>全三角形のバウンディングボックス (ワールド座標 = nm)。rotation を渡すと、その向きに回した後の範囲 (261219Cl 追加)</summary>
    //public static (V3 Min, V3 Max) GetBounds(IEnumerable<MeshSnapshot> snaps) // 261219Cl 変更前のシグネチャ
    public static (V3 Min, V3 Max) GetBounds(IEnumerable<MeshSnapshot> snaps, Matrix3D rotation = null)
    {
        V3 min = new(double.MaxValue), max = new(double.MinValue);
        foreach (var s in snaps)
            foreach (var p0 in s.Triangles)
            {
                var p = Rotate(rotation, p0); // 261219Cl 追加
                min = V3.ComponentMin(min, p);
                max = V3.ComponentMax(max, p);
            }
        return (min, max);
    }

    /// <summary>261219Cl 追加: r·p (r の行 E1j・E2j・E3j と p の内積)。r が null なら p のまま。表示の向き (画面 = 回転行列·結晶の座標) に回すときに使う</summary>
    public static V3 Rotate(Matrix3D r, V3 p) => r == null ? p : new V3(
        r.E11 * p.X + r.E12 * p.Y + r.E13 * p.Z,
        r.E21 * p.X + r.E22 * p.Y + r.E23 * p.Z,
        r.E31 * p.X + r.E32 * p.Y + r.E33 * p.Z);

    /// <summary>
    /// 261105Cl 追加: 倍率 scale (mm/nm) で出力したときの外形寸法 (mm)。boxes は要素ごとの範囲 (nm) と、その要素が範囲の外へ張り出す量 PadMm
    /// (片側 mm: 線を円柱化した単位胞の枠・多面体の稜線の半径。角・頂点に同じ半径の球を置くので、どの向きにもちょうどこの量)。要素の無い範囲 (Min > Max) は飛ばす。
    /// </summary>
    public static V3 OutputSizeMm(IEnumerable<(V3 Min, V3 Max, double PadMm)> boxes, double scale)
    {
        V3 min = new(double.MaxValue), max = new(double.MinValue);
        foreach (var (bMin, bMax, pad) in boxes)
        {
            if (bMin.X > bMax.X)
                continue;
            min = V3.ComponentMin(min, bMin * scale - new V3(pad));
            max = V3.ComponentMax(max, bMax * scale + new V3(pad));
        }
        return min.X > max.X ? new V3(0) : max - min;
    }

    /// <summary>
    /// 261105Cl 追加: 出力の最大寸法がちょうど targetMm になる倍率 (mm/nm)。張り出し (mm) は倍率に依らないので、
    /// 単純に targetMm / (範囲の最大寸法 nm) とすると、張り出しの分 (枠の直径など) だけ targetMm を超える。
    /// 寸法は倍率について単調増加なので二分法で解く。張り出しだけで targetMm を超えるときは従来の倍率を返す。範囲が空なら 0。
    /// </summary>
    public static double FitScale(IReadOnlyCollection<(V3 Min, V3 Max, double PadMm)> boxes, double targetMm)
    {
        static double maxOf(V3 v) => Math.Max(v.X, Math.Max(v.Y, v.Z));
        var extentNm = maxOf(OutputSizeMm(boxes.Select(b => (b.Min, b.Max, 0.0)), 1));
        if (extentNm <= 0)
            return 0;
        double lo = 0, hi = targetMm / extentNm;//hi では張り出しの分だけ targetMm 以上
        if (maxOf(OutputSizeMm(boxes, lo)) >= targetMm)
            return hi;
        for (int i = 0; i < 60; i++)
        {
            var mid = (lo + hi) / 2;
            if (maxOf(OutputSizeMm(boxes, mid)) > targetMm) hi = mid;
            else lo = mid;
        }
        return (lo + hi) / 2;
    }

    /// <summary>XY 中心が原点、Z 最小値が 0 (ビルドプレート面) に来る平行移動量</summary>
    private static V3 GetShift(List<MeshSnapshot> snaps)
    {
        var (min, max) = GetBounds(snaps);
        return new V3((min.X + max.X) / 2, (min.Y + max.Y) / 2, min.Z);
    }

    /// <summary>
    /// 1 スナップショット分の三角形を mm 座標に変換し、外向きに揃えて返す。
    /// 面の向きは、凸形状 (球・楕円球・円柱・円錐・多面体) では「物体中心から外向き」に揃える (凸体では厳密に正しい判定)。
    /// Torus は非凸なので生成時の巻き順を信頼する。法線は巻き順から再計算し、縮退三角形 (面積ゼロ) は除く。
    /// </summary>
    private static IEnumerable<(V3 A, V3 B, V3 C, V3 N)> OrientedTriangles(MeshSnapshot s, V3 shift, double scale)
    {
        var convex = s.Kind != SnapshotKind.Torus;
        var center = (s.Center - shift) * scale;
        for (int i = 0; i < s.Triangles.Length; i += 3)
        {
            V3 a = (s.Triangles[i] - shift) * scale,
               b = (s.Triangles[i + 1] - shift) * scale,
               c = (s.Triangles[i + 2] - shift) * scale;
            var n = V3.Cross(b - a, c - a);
            var len = n.Length;
            if (len < 1E-12)
                continue;//縮退三角形は出力しない
            n /= len;
            if (convex && V3.Dot(n, (a + b + c) / 3 - center) < 0)
            {
                (b, c) = (c, b);
                n = -n;
            }
            yield return (a, b, c, n);
        }
    }

    /// <summary>
    /// バイナリ STL (単色) を書き出す。座標は nm × scale で mm に変換し、XY 中心が原点、Z 最小値が 0 に来るよう平行移動する。
    /// </summary>
    /// <param name="path">出力ファイルパス</param>
    /// <param name="snaps">Collect() で収集したスナップショット</param>
    /// <param name="scale">スケール (mm/nm)</param>
    /// <returns>書き出した三角形数</returns>
    public static int ExportStl(string path, List<MeshSnapshot> snaps, double scale)
    {
        var shift = GetShift(snaps);
        var tris = new List<(V3 A, V3 B, V3 C, V3 N)>(snaps.Sum(s => s.Triangles.Length / 3));
        foreach (var s in snaps)
            tris.AddRange(OrientedTriangles(s, shift, scale));

        using var bw = new BinaryWriter(File.Create(path));
        var header = new byte[80];
        Encoding.ASCII.GetBytes("ReciPro binary STL (unit: mm)").CopyTo(header, 0);
        bw.Write(header);
        bw.Write((uint)tris.Count);
        foreach (var (a, b, c, n) in tris)
        {
            write(n); write(a); write(b); write(c);
            bw.Write((ushort)0);//attribute byte count
        }
        return tris.Count;

        void write(in V3 v) { bw.Write((float)v.X); bw.Write((float)v.Y); bw.Write((float)v.Z); }
    }

    //260803Cl 追加 (Phase 1): 3MF 色分け出力。
    //構成は Codex 相談 (設計書 §5) の結論に従う:
    // - 最小構成 = [Content_Types].xml + _rels/.rels + 3D/3dmodel.model, unit="millimeter"
    // - 色は basematerials + object の pid/pindex (m:colorgroup 拡張は不要)
    // - 色 (≒元素) ごとに 1 メッシュパーツにまとめ、親 components オブジェクト配下に置く
    //   (別々の build item にするとスライサで別部品としてバラけるため)
    // - パーツ内は頂点を共有 (weld)。異パーツ間は跨がない。数値は InvariantCulture、色は不透明 #RRGGBB

    /// <summary>
    /// 3MF (色分け) を書き出す。スナップショットを RGB (アルファ無視: 原子と半透明ボンドを同じ材料に載せるため) ごとに
    /// 1 メッシュパーツへまとめ、単一の components 親オブジェクトとして build に載せる。座標系は ExportStl と同じ。
    /// </summary>
    /// <param name="path">出力ファイルパス</param>
    /// <param name="snaps">Collect() で収集したスナップショット</param>
    /// <param name="scale">スケール (mm/nm)</param>
    /// <param name="title">モデル名 (親オブジェクト名とメタデータに使用)</param>
    /// <param name="colorNames">RGB (0xRRGGBB) → 材料名 (元素名など)。無指定またはヒットしない色は #RRGGBB 表記</param>
    /// <returns>書き出した三角形数</returns>
    public static int Export3mf(string path, List<MeshSnapshot> snaps, double scale, string title, Dictionary<int, string> colorNames = null)
    {
        var shift = GetShift(snaps);
        var ci = CultureInfo.InvariantCulture;

        //RGB ごとにグループ化し、パーツ内で頂点を weld したインデックスドメッシュを作る
        var parts = new List<(int Rgb, List<V3> Vertices, List<(int V1, int V2, int V3)> Triangles)>();
        foreach (var group in snaps.GroupBy(s => s.Argb & 0xFFFFFF))
        {
            var vertices = new List<V3>();
            var indexOf = new Dictionary<(long X, long Y, long Z), int>();
            var triangles = new List<(int, int, int)>();
            int weld(in V3 v)
            {
                var key = ((long)Math.Round(v.X * 1E4), (long)Math.Round(v.Y * 1E4), (long)Math.Round(v.Z * 1E4));//0.1µm で量子化
                if (!indexOf.TryGetValue(key, out var i))
                {
                    i = vertices.Count;
                    vertices.Add(v);
                    indexOf.Add(key, i);
                }
                return i;
            }
            foreach (var s in group)
                foreach (var (a, b, c, _) in OrientedTriangles(s, shift, scale))
                {
                    int i1 = weld(a), i2 = weld(b), i3 = weld(c);
                    if (i1 != i2 && i2 != i3 && i3 != i1)//weld で潰れた縮退三角形は捨てる
                        triangles.Add((i1, i2, i3));
                }
            if (triangles.Count > 0)
                parts.Add((group.Key, vertices, triangles));
        }

        using var zip = new ZipArchive(File.Create(path), ZipArchiveMode.Create);
        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = false, CloseOutput = true };

        using (var xw = XmlWriter.Create(zip.CreateEntry("[Content_Types].xml", CompressionLevel.Optimal).Open(), settings))
        {
            xw.WriteStartElement("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
            xw.WriteStartElement("Default"); xw.WriteAttributeString("Extension", "rels"); xw.WriteAttributeString("ContentType", "application/vnd.openxmlformats-package.relationships+xml"); xw.WriteEndElement();
            xw.WriteStartElement("Default"); xw.WriteAttributeString("Extension", "model"); xw.WriteAttributeString("ContentType", "application/vnd.ms-package.3dmanufacturing-3dmodel+xml"); xw.WriteEndElement();
            xw.WriteEndElement();
        }
        using (var xw = XmlWriter.Create(zip.CreateEntry("_rels/.rels", CompressionLevel.Optimal).Open(), settings))
        {
            xw.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
            xw.WriteStartElement("Relationship");
            xw.WriteAttributeString("Target", "/3D/3dmodel.model");
            xw.WriteAttributeString("Id", "rel-1");
            xw.WriteAttributeString("Type", "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel");
            xw.WriteEndElement();
            xw.WriteEndElement();
        }
        using (var xw = XmlWriter.Create(zip.CreateEntry("3D/3dmodel.model", CompressionLevel.Optimal).Open(), settings))
        {
            const string ns = "http://schemas.microsoft.com/3dmanufacturing/core/2015/02";
            xw.WriteStartElement("model", ns);
            xw.WriteAttributeString("unit", "millimeter");
            xw.WriteAttributeString("xml", "lang", null, "und");
            xw.WriteStartElement("metadata", ns); xw.WriteAttributeString("name", "Title"); xw.WriteString(title); xw.WriteEndElement();
            xw.WriteStartElement("metadata", ns); xw.WriteAttributeString("name", "Application"); xw.WriteString("ReciPro"); xw.WriteEndElement();

            xw.WriteStartElement("resources", ns);

            //basematerials (id=1): パーツと同順
            xw.WriteStartElement("basematerials", ns);
            xw.WriteAttributeString("id", "1");
            foreach (var (rgb, _, _) in parts)
            {
                var hex = $"#{rgb:X6}";
                xw.WriteStartElement("base", ns);
                xw.WriteAttributeString("name", colorNames != null && colorNames.TryGetValue(rgb, out var nm) ? nm : hex);
                xw.WriteAttributeString("displaycolor", hex);
                xw.WriteEndElement();
            }
            xw.WriteEndElement();

            //各色パーツ (id = 2..) と親 components オブジェクト (id = parts.Count + 2)
            for (int p = 0; p < parts.Count; p++)
            {
                var (rgb, vertices, triangles) = parts[p];
                xw.WriteStartElement("object", ns);
                xw.WriteAttributeString("id", (p + 2).ToString(ci));
                xw.WriteAttributeString("type", "model");
                xw.WriteAttributeString("pid", "1");
                xw.WriteAttributeString("pindex", p.ToString(ci));
                xw.WriteAttributeString("name", colorNames != null && colorNames.TryGetValue(rgb, out var nm) ? nm : $"#{rgb:X6}");
                xw.WriteStartElement("mesh", ns);
                xw.WriteStartElement("vertices", ns);
                foreach (var v in vertices)
                {
                    xw.WriteStartElement("vertex", ns);
                    xw.WriteAttributeString("x", v.X.ToString("0.####", ci));
                    xw.WriteAttributeString("y", v.Y.ToString("0.####", ci));
                    xw.WriteAttributeString("z", v.Z.ToString("0.####", ci));
                    xw.WriteEndElement();
                }
                xw.WriteEndElement();
                xw.WriteStartElement("triangles", ns);
                foreach (var (v1, v2, v3) in triangles)
                {
                    xw.WriteStartElement("triangle", ns);
                    xw.WriteAttributeString("v1", v1.ToString(ci));
                    xw.WriteAttributeString("v2", v2.ToString(ci));
                    xw.WriteAttributeString("v3", v3.ToString(ci));
                    xw.WriteEndElement();
                }
                xw.WriteEndElement();
                xw.WriteEndElement();
                xw.WriteEndElement();
            }

            xw.WriteStartElement("object", ns);
            xw.WriteAttributeString("id", (parts.Count + 2).ToString(ci));
            xw.WriteAttributeString("type", "model");
            xw.WriteAttributeString("name", title);
            xw.WriteStartElement("components", ns);
            for (int p = 0; p < parts.Count; p++)
            {
                xw.WriteStartElement("component", ns);
                xw.WriteAttributeString("objectid", (p + 2).ToString(ci));
                xw.WriteEndElement();
            }
            xw.WriteEndElement();
            xw.WriteEndElement();

            xw.WriteEndElement();//resources

            xw.WriteStartElement("build", ns);
            xw.WriteStartElement("item", ns);
            xw.WriteAttributeString("objectid", (parts.Count + 2).ToString(ci));
            xw.WriteEndElement();
            xw.WriteEndElement();

            xw.WriteEndElement();//model
        }
        return parts.Sum(p => p.Triangles.Count);
    }

    #region glTF (GLB) 出力 (261219Cl 追加)

    //261219Cl 追加: glTF 2.0 のバイナリ (.glb) 出力。PowerPoint・Word の 3D モデル、Web (three.js・model-viewer)、Blender、AR で開ける。
    // - 拡張 (extensions) は使わない (PowerPoint や Android の Scene Viewer で読めるように)。三角形だけ・頂点の色は使わず材質で色を付ける
    // - 原子 (球) は同じ形を 1 つのメッシュにし、節点 (node) の平行移動と拡大で並べる (ファイルが小さくなる)。ほかは色 (透明度を含む) ごとに 1 つのメッシュ
    // - 表示の向きのまま書く (画面の右 = +X、上 = +Y、手前 = +Z。glTF の既定の見る向きと同じなので、開いたときに画面と同じ向きで見える)

    /// <summary>
    /// 261219Cl 追加: 表示の色と透明度のまま、glTF 2.0 のバイナリ (.glb) を書き出す。座標は rotation (結晶の回転。null なら回さない) で表示の向きに回し、
    /// 範囲の中心を原点にして、scale (mm/nm) で寸法を決めて m の単位で書く。戻り値は書いた三角形の数 (並べた原子の分も数える)。
    /// </summary>
    /// <param name="colorNames">RGB (0xRRGGBB) → 材質の名前 (元素名など)。無いときは #RRGGBB</param>
    public static int ExportGlb(string path, List<MeshSnapshot> snaps, double scale, string title, Dictionary<int, string> colorNames = null, Matrix3D rotation = null)
    {
        var mPerNm = scale / 1000;
        //V3 rot(V3 p) => Rotate(rotation, p); // 261230Cl 変更前: 呼び出し側 (2 か所) に展開した
        var (min, max) = GetBounds(snaps, rotation);
        if (min.X > max.X)
            throw new InvalidOperationException("ExportGlb: nothing to export.");
        var center = (min + max) / 2;
        //V3 world(V3 p) => (rot(p) - center) * mPerNm; // 261230Cl 変更前
        V3 world(V3 p) => (Rotate(rotation, p) - center) * mPerNm; // 261230Cl 変更
        var extent = (max - min) * mPerNm;
        var weldEps = Math.Max(Math.Max(extent.X, Math.Max(extent.Y, extent.Z)), 1E-12) * 1E-7;//頂点を同じとみなす距離 (模型の大きさの 1e-7)

        var materials = new List<int>();//ARGB
        int materialOf(int argb)
        {
            var i = materials.IndexOf(argb);
            if (i < 0) { i = materials.Count; materials.Add(argb); }
            return i;
        }
        string materialName(int argb)
            => (colorNames != null && colorNames.TryGetValue(argb & 0xFFFFFF, out var nm) ? nm : $"#{argb & 0xFFFFFF:X6}") + ((argb >>> 24) < 255 ? $" (alpha {(argb >>> 24) / 255.0:0.##})" : "");

        var meshes = new List<GlbMesh>();
        var nodes = new List<(string Name, int Mesh, V3 Translation, double Scale)>();

        //原子 (球): 単位球に戻した形が同じもの (頂点の差が 1e-4 未満) を 1 つのメッシュにまとめる。
        //  頂点は float の誤差を含むので、丸めたハッシュでは別の形と見なされることが多い (丸めの境目をまたぐ) ため、許容差つきで比べる
        var instanceMesh = new Dictionary<(int Argb, int Tris), List<(V3[] Unit, int Mesh)>>();
        var rest = new List<MeshSnapshot>();
        foreach (var s in snaps)
        {
            if (s.Kind != SnapshotKind.Sphere || s.SphereRadius <= 0 || s.Triangles.Length == 0)
            { rest.Add(s); continue; }
            var unit = new V3[s.Triangles.Length];
            var onSphere = true;
            for (int i = 0; i < unit.Length && onSphere; i++)
            {
                //unit[i] = rot((s.Triangles[i] - s.SphereCenter) / s.SphereRadius); // 261230Cl 変更前
                unit[i] = Rotate(rotation, (s.Triangles[i] - s.SphereCenter) / s.SphereRadius); // 261230Cl 変更
                onSphere = Math.Abs(unit[i].Length - 1) < 1E-3;
            }
            if (!onSphere)//中心と半径から単位球に戻らない (想定外) ものは、ほかの立体と同じくまとめて書く
            { rest.Add(s); continue; }
            if (!instanceMesh.TryGetValue((s.Argb, unit.Length / 3), out var candidates))
                instanceMesh.Add((s.Argb, unit.Length / 3), candidates = []);
            var mi = -1;
            foreach (var (u0, m) in candidates)
            {
                var same = true;
                for (int i = 0; i < u0.Length && same; i++)
                    same = Math.Abs(u0[i].X - unit[i].X) < 1E-4 && Math.Abs(u0[i].Y - unit[i].Y) < 1E-4 && Math.Abs(u0[i].Z - unit[i].Z) < 1E-4;
                if (same) { mi = m; break; }
            }
            if (mi < 0)
            {
                var mesh = new GlbMesh(materialName(s.Argb), materialOf(s.Argb), 1E-9);
                for (int i = 0; i < unit.Length; i += 3)
                {
                    V3 a = unit[i], b = unit[i + 1], c = unit[i + 2];
                    var n = V3.Cross(b - a, c - a);
                    if (n.LengthSquared < 1E-24) continue;
                    if (V3.Dot(n, a + b + c) < 0) (b, c) = (c, b);//外向きに揃える
                    mesh.Add(a, V3.Normalize(a)); mesh.Add(b, V3.Normalize(b)); mesh.Add(c, V3.Normalize(c));
                }
                mi = meshes.Count;
                meshes.Add(mesh);
                candidates.Add((unit, mi));
            }
            nodes.Add((meshes[mi].Name, mi, world(s.SphereCenter), s.SphereRadius * mPerNm));
        }

        //ほかの立体: 色 (透明度を含む) ごとに 1 つのメッシュ。多面体は平らに、ほかは折れ目 (45°) を越えない範囲で法線をなめらかにする
        var mergedMesh = new Dictionary<int, int>();
        foreach (var s in rest)
        {
            if (s.Triangles.Length == 0) continue;
            if (!mergedMesh.TryGetValue(s.Argb, out var mi))
            {
                mi = meshes.Count;
                meshes.Add(new GlbMesh(materialName(s.Argb), materialOf(s.Argb), weldEps));
                mergedMesh.Add(s.Argb, mi);
                nodes.Add((meshes[mi].Name, mi, V3.Zero, 1));
            }
            var convex = s.Kind != SnapshotKind.Torus;
            var c0 = world(s.Center);
            var tris = new List<(V3 A, V3 B, V3 C, V3 N, double Area)>(s.Triangles.Length / 3);
            for (int i = 0; i < s.Triangles.Length; i += 3)
            {
                V3 a = world(s.Triangles[i]), b = world(s.Triangles[i + 1]), c = world(s.Triangles[i + 2]);
                var n = V3.Cross(b - a, c - a);
                var len = n.Length;
                if (len < weldEps * weldEps) continue;
                n /= len;
                if (convex && V3.Dot(n, (a + b + c) / 3 - c0) < 0) { (b, c) = (c, b); n = -n; }
                tris.Add((a, b, c, n, len / 2));
            }
            if (s.Kind == SnapshotKind.Polyhedron)
                foreach (var (a, b, c, n, _) in tris) { meshes[mi].Add(a, n); meshes[mi].Add(b, n); meshes[mi].Add(c, n); }
            else
                AddSmooth(meshes[mi], tris, Math.Cos(45 * Math.PI / 180), weldEps);
        }

        WriteGlb(path, title, meshes, nodes, materials, materialName, mPerNm);
        return nodes.Sum(n => meshes[n.Mesh].Indices.Count / 3);
    }

    /// <summary>261219Cl 追加: GLB の 1 つのメッシュ (1 つの材質の三角形)。位置と法線の組が同じ頂点は共有する</summary>
    private sealed class GlbMesh(string name, int material, double eps)
    {
        public readonly string Name = name;
        public readonly int Material = material;
        public readonly List<float> Positions = [], Normals = [];
        public readonly List<int> Indices = [];
        private readonly Dictionary<(long, long, long, int, int, int), int> index = [];
        public void Add(V3 p, V3 n)
        {
            var key = ((long)Math.Round(p.X / eps), (long)Math.Round(p.Y / eps), (long)Math.Round(p.Z / eps),
                (int)Math.Round(n.X * 1E4), (int)Math.Round(n.Y * 1E4), (int)Math.Round(n.Z * 1E4));
            if (!index.TryGetValue(key, out var i))
            {
                i = Positions.Count / 3;
                index.Add(key, i);
                Positions.AddRange([(float)p.X, (float)p.Y, (float)p.Z]);
                Normals.AddRange([(float)n.X, (float)n.Y, (float)n.Z]);
            }
            Indices.Add(i);
        }
    }

    /// <summary>261219Cl 追加: 頂点の法線を、その頂点を共有する三角形のうち面の向きの差が折れ目 (cosCrease) より小さいものの面積の重みつき平均にして加える</summary>
    private static void AddSmooth(GlbMesh mesh, List<(V3 A, V3 B, V3 C, V3 N, double Area)> tris, double cosCrease, double eps)
    {
        var ids = new Dictionary<(long, long, long), int>();
        var incident = new List<List<int>>();
        var corner = new int[tris.Count * 3];
        for (int t = 0; t < tris.Count; t++)
            foreach (var (k, p) in new[] { (0, tris[t].A), (1, tris[t].B), (2, tris[t].C) })
            {
                var key = ((long)Math.Round(p.X / eps), (long)Math.Round(p.Y / eps), (long)Math.Round(p.Z / eps));
                if (!ids.TryGetValue(key, out var id)) { id = incident.Count; ids.Add(key, id); incident.Add([]); }
                incident[id].Add(t);
                corner[t * 3 + k] = id;
            }
        for (int t = 0; t < tris.Count; t++)
        {
            var (a, b, c, nt, _) = tris[t];
            foreach (var (k, p) in new[] { (0, a), (1, b), (2, c) })
            {
                var sum = new V3();
                foreach (var u in incident[corner[t * 3 + k]])
                    if (V3.Dot(tris[u].N, nt) >= cosCrease)
                        sum += tris[u].N * tris[u].Area;
                mesh.Add(p, sum.LengthSquared > 0 ? V3.Normalize(sum) : nt);
            }
        }
    }

    /// <summary>261219Cl 追加: GLB (glTF 2.0 のバイナリ) を書く。JSON の部と、位置・法線・頂点番号を詰めた BIN の部からなる</summary>
    private static void WriteGlb(string path, string title, List<GlbMesh> meshes, List<(string Name, int Mesh, V3 Translation, double Scale)> nodes,
        List<int> materials, Func<int, string> materialName, double mPerNm)
    {
        using var bin = new MemoryStream();
        var bw = new BinaryWriter(bin);
        var views = new List<(int Offset, int Length, int Target)>();
        var accessors = new List<(int View, int ComponentType, int Count, string Type, float[] Min, float[] Max)>();
        int addView(Action write, int target)
        {
            while (bin.Length % 4 != 0) bw.Write((byte)0);
            var offset = (int)bin.Length;
            write();
            views.Add((offset, (int)bin.Length - offset, target));
            return views.Count - 1;
        }
        var primitives = new List<(int Position, int Normal, int Indices, int Material)>();
        foreach (var m in meshes)
        {
            var count = m.Positions.Count / 3;
            float[] pMin = [float.MaxValue, float.MaxValue, float.MaxValue], pMax = [float.MinValue, float.MinValue, float.MinValue];
            for (int i = 0; i < m.Positions.Count; i++)
            {
                pMin[i % 3] = Math.Min(pMin[i % 3], m.Positions[i]);
                pMax[i % 3] = Math.Max(pMax[i % 3], m.Positions[i]);
            }
            var pv = addView(() => { foreach (var f in m.Positions) bw.Write(f); }, 34962);//ARRAY_BUFFER
            accessors.Add((pv, 5126, count, "VEC3", pMin, pMax));//FLOAT
            var nv = addView(() => { foreach (var f in m.Normals) bw.Write(f); }, 34962);
            accessors.Add((nv, 5126, count, "VEC3", null, null));
            var shortIndex = count <= ushort.MaxValue;
            var iv = addView(() => { foreach (var i in m.Indices) if (shortIndex) bw.Write((ushort)i); else bw.Write((uint)i); }, 34963);//ELEMENT_ARRAY_BUFFER
            accessors.Add((iv, shortIndex ? 5123 : 5125, m.Indices.Count, "SCALAR", null, null));//UNSIGNED_SHORT / UNSIGNED_INT
            primitives.Add((accessors.Count - 3, accessors.Count - 2, accessors.Count - 1, m.Material));
        }
        while (bin.Length % 4 != 0) bw.Write((byte)0);
        bw.Flush();

        using var json = new MemoryStream();
        using (var w = new System.Text.Json.Utf8JsonWriter(json))
        {
            w.WriteStartObject();
            w.WriteStartObject("asset");
            w.WriteString("version", "2.0");
            w.WriteString("generator", $"ReciPro {Version.VersionAndDate}");
            w.WriteEndObject();
            w.WriteNumber("scene", 0);
            w.WriteStartArray("scenes");
            w.WriteStartObject();
            w.WriteString("name", title);
            w.WriteStartArray("nodes"); w.WriteNumberValue(0); w.WriteEndArray();
            w.WriteStartObject("extras");
            w.WriteNumber("metersPerNanometer", mPerNm);//模型の縮尺 (1 nm を何 m で書いたか)
            w.WriteString("orientation", "as displayed in the ReciPro structure viewer (+X right, +Y up, +Z toward the viewer)");
            w.WriteEndObject();
            w.WriteEndObject();
            w.WriteEndArray();

            w.WriteStartArray("nodes");
            w.WriteStartObject();//根: 子に全部の節点
            w.WriteString("name", title);
            w.WriteStartArray("children");
            for (int i = 0; i < nodes.Count; i++) w.WriteNumberValue(i + 1);
            w.WriteEndArray();
            w.WriteEndObject();
            foreach (var (name, mesh, t, s) in nodes)
            {
                w.WriteStartObject();
                w.WriteString("name", name);
                w.WriteNumber("mesh", mesh);
                if (t != V3.Zero) { w.WriteStartArray("translation"); w.WriteNumberValue((float)t.X); w.WriteNumberValue((float)t.Y); w.WriteNumberValue((float)t.Z); w.WriteEndArray(); }
                if (s != 1) { w.WriteStartArray("scale"); w.WriteNumberValue((float)s); w.WriteNumberValue((float)s); w.WriteNumberValue((float)s); w.WriteEndArray(); }
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("meshes");
            for (int i = 0; i < meshes.Count; i++)
            {
                w.WriteStartObject();
                w.WriteString("name", meshes[i].Name);
                w.WriteStartArray("primitives");
                w.WriteStartObject();
                w.WriteStartObject("attributes");
                w.WriteNumber("POSITION", primitives[i].Position);
                w.WriteNumber("NORMAL", primitives[i].Normal);
                w.WriteEndObject();
                w.WriteNumber("indices", primitives[i].Indices);
                w.WriteNumber("material", primitives[i].Material);
                w.WriteEndObject();
                w.WriteEndArray();
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("materials");
            foreach (var argb in materials)
            {
                //glTF の baseColorFactor は線形の値なので、表示の色 (sRGB) を線形に直す
                static double linear(int c) { var v = c / 255.0; return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4); }
                var alpha = (argb >>> 24) / 255.0;
                w.WriteStartObject();
                w.WriteString("name", materialName(argb));
                w.WriteStartObject("pbrMetallicRoughness");
                w.WriteStartArray("baseColorFactor");
                w.WriteNumberValue(Math.Round(linear(argb >> 16 & 0xFF), 5)); w.WriteNumberValue(Math.Round(linear(argb >> 8 & 0xFF), 5)); w.WriteNumberValue(Math.Round(linear(argb & 0xFF), 5)); w.WriteNumberValue(Math.Round(alpha, 5));
                w.WriteEndArray();
                w.WriteNumber("metallicFactor", 0);
                w.WriteNumber("roughnessFactor", 0.5);
                w.WriteEndObject();
                if (alpha < 1)
                {
                    w.WriteString("alphaMode", "BLEND");
                    w.WriteBoolean("doubleSided", true);//半透明の面は裏 (奥の面) も見えるように (画面の表示と同じ)
                }
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("accessors");
            foreach (var (view, componentType, count, type, aMin, aMax) in accessors)
            {
                w.WriteStartObject();
                w.WriteNumber("bufferView", view);
                w.WriteNumber("componentType", componentType);
                w.WriteNumber("count", count);
                w.WriteString("type", type);
                if (aMin != null)
                {
                    w.WriteStartArray("min"); foreach (var f in aMin) w.WriteNumberValue(f); w.WriteEndArray();
                    w.WriteStartArray("max"); foreach (var f in aMax) w.WriteNumberValue(f); w.WriteEndArray();
                }
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("bufferViews");
            foreach (var (offset, length, target) in views)
            {
                w.WriteStartObject();
                w.WriteNumber("buffer", 0);
                w.WriteNumber("byteOffset", offset);
                w.WriteNumber("byteLength", length);
                w.WriteNumber("target", target);
                w.WriteEndObject();
            }
            w.WriteEndArray();

            w.WriteStartArray("buffers");
            w.WriteStartObject(); w.WriteNumber("byteLength", bin.Length); w.WriteEndObject();
            w.WriteEndArray();
            w.WriteEndObject();
        }
        while (json.Length % 4 != 0) json.WriteByte(0x20);//JSON の部は空白で 4 バイト境界に揃える

        // using var fs = File.Create(path);
        if (!Crystallography.XYFile.SaveReplacing(path, fs => // 261220Ch: 書き切ってから入れ替える
        {
            var fw = new BinaryWriter(fs);
            fw.Write(0x46546C67u);//"glTF"
            fw.Write(2u);
            fw.Write((uint)(12 + 8 + json.Length + 8 + bin.Length));
            fw.Write((uint)json.Length); fw.Write(0x4E4F534Au);//"JSON"
            json.WriteTo(fs);
            fw.Write((uint)bin.Length); fw.Write(0x004E4942u);//"BIN\0"
            bin.WriteTo(fs);
            fw.Flush();
        })) throw new IOException($"Could not save {path}.");
    }

    #endregion
}
