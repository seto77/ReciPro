#!/usr/bin/env python3
# 261231Cl 追加: マクロ API (ReciPro/Macro/Macro.cs) とマニュアル (20-macro/1-built-in-functions.md) の照合 (検出だけ)。
#   (A) 実装にあり、マニュアルに名前が無い
#   (B) マニュアルにあり、実装に無い (綴りの誤り・改名の取り残し)
#   (C) メソッドの引数の個数の食い違い (C# / [Help] / マニュアル)
#   (D) ほかの言語の表が、英語版と違う関数を載せている (表のファイルが無い言語も)
#   (E) 関数が、書いてあるクラスに無い (クラスの名前の誤りも)
# [Help] を解釈できないときも違反とする。
# 説明の文に出る API でない語は KNOWN_OK に入れる。新しく出たら、中身を確かめてから足す。
#
# usage: python .github/scripts/check_macro_docs.py   (リポの根で)
# exit:  0 = 違反なし / 1 = 違反あり
import collections
import glob
import io
import os
import re
import sys

sys.stdout.reconfigure(encoding="utf-8")

ROOT = os.getcwd()
MACRO_CS = os.path.join(ROOT, "ReciPro", "Macro", "Macro.cs")
REF_MD = os.path.join(ROOT, "docs", "src", "en", "20-macro", "1-built-in-functions.md")
for p in (MACRO_CS, REF_MD):
    if not os.path.exists(p):
        sys.exit(f"not found: {p} (ReciPro リポルートで実行すること)")

src = io.open(MACRO_CS, encoding="utf-8-sig", errors="replace").read()
lines = src.splitlines()

# ---- クラス宣言と基底クラス ----
base_of = {}
for m in re.finditer(r"^\s*public\s+(?:abstract\s+)?class\s+(\w+)[^\n:]*:\s*([\w<>,\. ]+)", src, re.M):
    base_of[m.group(1)] = m.group(2).split("(")[0].strip().split(",")[0].strip()

# ---- [Help] の付いた public メンバーを収集 ----
own = {}  # cls -> [(name, kind, helpArgs, csArgs)]
cur_cls, i, warns = None, 0, []
while i < len(lines):
    line = lines[i]
    cm = re.match(r"\s*public\s+(?:abstract\s+)?class\s+(\w+)", line)
    if cm:
        cur_cls = cm.group(1)
        own.setdefault(cur_cls, [])
        i += 1
        continue
    # コメントアウトした旧 [Help] (日付コメントの規約で残る) は読まない。読むと次の本物の [Help] を飛ばして誤検出になる
    if "[Help(" in line and cur_cls and not line.lstrip().startswith("//"):
        attr, j = line, i
        while not re.search(r'"\s*\)\]', attr) and j + 1 < len(lines):
            j += 1
            attr += " " + lines[j].strip()
        attr = re.sub(r'"\s*\+\s*\$?"', '', attr)  # 行をまたいで + でつないだ文字列を 1 つにする (HolderTilts が黙って抜けていた)
        hm = re.search(r'\[Help\(\$?"(.*?)"\s*(?:,\s*\$?"(.*?)"\s*)?\)\]', attr, re.S)
        if not hm:
            warns.append(f"[Help] を解釈できない (行 {i + 1})")  # 黙って飛ばさない
            i += 1
            continue
        if "#" in hm.group(1).replace("###", ""):  # ### はクラスの名前に置き換わる
            warns.append(f"[Help] の説明に # がある (行 {i + 1})。マクロの画面は # で名前と説明を分けるので、そこで切れる")  # 270102Cl 追加
        help_args = hm.group(2) or ""
        j += 1
        while j < len(lines) and (lines[j].strip() == "" or lines[j].strip().startswith("//")):
            j += 1
        decl = lines[j] if j < len(lines) else ""
        dm = re.match(r"\s*public\s+(?:static\s+)?[\w\[\]<>,\.\? ]+?\s(\w+)\s*(\(|=>|\{|;|$)", decl.rstrip())
        if dm:
            name, kind = dm.group(1), ("method" if dm.group(2) == "(" else "property")
            cs_args = ""
            if kind == "method":
                # 宣言が複数行に折り返される場合 (Export3DModel) は閉じ括弧まで連結してから引数を取る
                full, k = decl, j
                while full.count("(") > full.count(")") and k + 1 < len(lines):
                    k += 1
                    full += " " + lines[k].strip()
                pm = re.search(re.escape(name) + r"\s*\((.*?)\)", full, re.S)
                cs_args = pm.group(1).strip() if pm else ""
            own[cur_cls].append((name, kind, help_args, cs_args))
        else:
            warns.append(f"宣言を解釈できない [Help] (行 {i + 1}): {decl.strip()[:80]}")
        i = j + 1
        continue
    i += 1


def resolve(cls):
    """継承込みメンバー (派生が同名を持てば派生優先)"""
    chain, c = [], cls
    while c in own:
        chain.append(c)
        c = base_of.get(c)
    seen, out = set(), []
    for c in chain:
        for mem in own[c]:
            if mem[0] not in seen:
                seen.add(mem[0])
                out.append(mem)
    return out


# ---- マクロ上の公開名 (Macro クラスのフィールド宣言 = 正) ----
alias = {m.group(2): m.group(1) for m in re.finditer(r"^\s*public\s+(\w+[Cc]lass\w*)\s+(\w+)\s*;", src, re.M)}
api = {ns: {mem[0]: mem[1:] for mem in resolve(cls)} for ns, cls in alias.items()}
api["(global)"] = {mem[0]: mem[1:] for mem in own.get("Macro", [])}

print(f"公開名: {sorted(api)}")
print(f"[Help] 定義 {sum(len(v) for v in own.values())} 件 / 継承展開後の到達可能メンバー {sum(len(v) for v in api.values())} 件")
for w in warns:
    print(f"  [解釈できない] {w}")

# ---- doc 側トークン ----
def doc_tokens(path):
    """(section, token, line_index) を返す。line_index は圧縮表記の展開 (下記) に使う。"""
    out, section = [], ""
    for li, ln in enumerate(io.open(path, encoding="utf-8")):
        if ln.startswith("## "):
            section = ln[3:].strip()
        for tok in re.findall(r"`([^`]+)`", ln):
            out.append((section, tok, li))
    return out


def norm(tok):
    t = re.sub(r"\(.*\)$", "", tok.strip().rstrip(","))
    return t.rpartition(".")[2]  # ドット無しなら rpartition が t 自身を返す


toks = doc_tokens(REF_MD)
doc_names = {norm(t) for _, t, _ in toks if re.fullmatch(r"[A-Za-z_]\w*", norm(t))}

# 圧縮表記 `$.SerialImageThicknessStart` / `Step` / `Num` が実際に指す名前 (KNOWN_OK の "Step"/"Num" と対)。
# 汎用の「末尾単語置換」ヒューリスティックは、偶然の長短トークン組み合わせから
# 幽霊の「記載済み」名を量産して検査 (A) を黙って弱めるため、明示列挙に置き換えた。
# 新しい圧縮表記を doc に書いたら、ここへ展開名を足す (docstring の KNOWN_OK 方針と同じ運用)。
doc_names |= {"SerialImageThicknessStep", "SerialImageThicknessNum", "SerialImageDefocusStep", "SerialImageDefocusNum"}
impl_names = {n for mems in api.values() for n in mems} | set(api)

KNOWN_OK = {"#", "$", "ReciPro", "True", "False", "None", "Step", "Num", "filename", "textData", "csv", "math", "print",
            "a", "_", "setting", "fixedScaleInMMperNm", "stl"}  # Crystal/StructureViewer 節の散文が参照する引数名

# 説明の散文が参照する引数名は、実在するメソッドの引数なら可。戻り値の欄の名前と定数は明示で許す
KNOWN_OK |= {a.split("=")[0].split()[-1] for mems in api.values() for _, _, cs in mems.values() for a in cs.split(",") if a.split("=")[0].split()}
KNOWN_OK |= {"score", "reachable", "true", "Infinity", "ThicknessIndex", "d", "png", "tif", "_2", "_3"}
KNOWN_OK |= {a.split()[-1] for m in re.finditer(r"^\s*public sealed record \w+\((.*?)\)", src, re.M) for a in m.group(1).split(",")}  # 270101Cl 追加: 関数が返す record の欄 (EBSD.FitOrientation)
atom_site = os.path.join(ROOT, "Crystallography", "Atom", "AtomSite.cs")
KNOWN_OK |= set(re.findall(r"^\s*public \S+ (\w+) \{ get; \}", io.open(atom_site, encoding="utf-8-sig").read(), re.M))  # 270102Cl 追加: Crystal.GetAtoms の値の欄
REMOVED = {"HolzLayers", "ElasticLimit"}  # ApiVersion の欄が「版 4 で消した名前」として挙げる
KNOWN_OK |= REMOVED
KNOWN_OK |= {"electron_trajectory", "stereonet", "pdf", "svg", "emf", "glb"}  # 説明の文が挙げる MCP のツール名と拡張子 (API の名前ではない)

missing = sorted(f"{ns}.{n}" for ns, mems in api.items() for n in mems if n not in doc_names)
extra = sorted({f"[{s}] `{t}`" for s, t, _ in toks
                if re.fullmatch(r"[A-Za-z_]\w*", norm(t)) and norm(t) not in impl_names and norm(t) not in KNOWN_OK})

def report(title, items):
    print(f"\n--- {title}: {len(items)} 件 ---")
    for x in sorted(items):
        print(f"   {x}")


report("(A) 実装にあり doc に名前が無い", missing)
report("(B) doc にあり実装に無い", extra)


def check(path):
    """(前置き (DifSim. など) のクラスか、表の 1 列目で前置きが無ければ節のクラスに、その名前が無いもの, 引数の個数がそのクラスのものと違うもの)。
    # は HRTEM・STEM・Potential のどれか、$ は HRTEM・STEM のどれか。"""
    wrong, argbad, section = set(), set(), []
    for ln in io.open(path, encoding="utf-8"):
        if ln.startswith("## "):
            section = [ns for ns in alias if re.search(rf"(?<![A-Za-z]){ns}(?![A-Za-z])", ln)]
        cell = re.match(r"\|\s*`.*?\s*\|", ln)
        for t in re.finditer(r"`([^`]+)`", ln):
            tok = t.group(1)
            m = re.match(r"(?:(\w+|[#$])\.)?(\w+)(?:\((.*)\))?$", re.sub(r"^ReciPro\.(?=\w+\.)", "", tok.strip()))
            if not m or m.group(2) in (KNOWN_OK if m.group(1) is None else REMOVED):
                continue
            prefix, name, args = m.groups()
            if prefix is None:
                where = section if cell and t.end() <= cell.end() else []
            else:
                where = {"#": ["HRTEM", "STEM", "Potential"], "$": ["HRTEM", "STEM"], "ReciPro": ["(global)"]}.get(prefix, [prefix])
                if name in alias and prefix == "ReciPro":
                    continue
            if where and not any(name in api.get(ns, {}) for ns in where):
                wrong.add(f"`{tok}` ({' / '.join(where)} に無い)")
                continue
            if args is None:
                continue
            counts = lambda x: len(x.split(",")) if x.strip() else 0
            # 文の中では Fn() と引数を省いて書く慣例なので、マニュアルの 0 個は許す
            found = [api[ns][name][1:] for ns in where or api if name in api[ns]]
            if found and not any(counts(h) == counts(c) and counts(args) in (0, counts(c)) for h, c in found):
                argbad.add(f"{tok}:  " + " / ".join(f"C#=({c}) [Help]=({h})" for h, c in found))
    return wrong, argbad


def table(path):
    """表の 1 列目の (名前, 引数の個数)。前置き (DifSim. など) と引数の名前は言語で違ってよい。"""
    out = collections.Counter()
    for ln in io.open(path, encoding="utf-8"):
        m = re.match(r"\|\s*(`.*?)\s*\|", ln)
        for tok in re.findall(r"`([^`]+)`", m.group(1)) if m else []:
            args = re.search(r"\((.*)\)$", tok)
            out[norm(tok), len(args.group(1).split(",")) if args and args.group(1).strip() else 0] += 1
    return out


en, langdiff, wrongcls, argbad = table(REF_MD), [], [], []
for home in sorted(glob.glob(os.path.join(ROOT, "docs", "src", "*", "index.md"))): # 言語の一覧は、表紙のある場所から取る
    lang, p = os.path.basename(os.path.dirname(home)), os.path.join(os.path.dirname(home), "20-macro", "1-built-in-functions.md")
    if not os.path.exists(p):
        langdiff.append(f"{lang}: 表のファイルが無い")
        continue
    t = table(p)
    langdiff += [f"{lang}: 無い {n} (引数 {c})" for n, c in en - t] + [f"{lang}: 余分 {n} (引数 {c})" for n, c in t - en]
    wrong, bad = check(p)
    wrongcls += [f"{lang}: {x}" for x in wrong]
    argbad += [f"{lang}: {x}" for x in bad]
report("(C) 引数の個数の食い違い", argbad)
report("(D) 英語版と違う表", langdiff)
report("(E) 書いてあるクラスに無い", wrongcls)

sys.exit(1 if (warns or missing or extra or argbad or langdiff or wrongcls) else 0)
