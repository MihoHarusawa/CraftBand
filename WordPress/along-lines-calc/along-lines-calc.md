# along-lines-calc 仕様書

本ドキュメントは、WordPressのカスタムHTMLブロックとしてリリース・稼働中の `along-lines-calc`（縦横ベース模様シミュレーター）について、基礎理論・画面仕様・コード体系・等価グループおよび転置（90度回転）ロジック・CraftBandSquare設定出力・外部連携API仕様・登録模様マスタ、および今後の保守時の注意点をまとめたものです。  
全体共通のAPI規約については [`api_specification.md`](../api_specification.md)、WordPress実装規約については [`wordpress_js_guidelines.md`](../wordpress_js_guidelines.md)、レベル2に相当する姉妹ツールについては [`cross-base-calc.md`](../cross-base-calc/cross-base-calc.md) を参照してください。

---

## 1. 概要・背景・ファイル構成

### 1.1 ツール概要と理論的背景
クラフトバンド／PPバンドの**平編みベース（レベル0）**の上に、水平方向および垂直方向の差しひも（**レベル1・縦横ステッチ**）を重ねて生まれる「縦横ベース模様」を2色（A色・B色）でシミュレーションするツールです。

- **基礎理論・コード体系解説記事**: [レベル1-縦横ステッチのバリエーション](https://labo.com/CraftBand/ppband/level1-vh-variations/)
- **姉妹ツール（レベル2・斜め差しひも追加）**: [`cross-base-calc`](../cross-base-calc/cross-base-calc.md)（[レベル2-クロスベース模様のカテゴリー](https://labo.com/CraftBand/ppband/cross-based-category/)）
- **公開URL**: `https://labo.com/CraftBand/sharing/along-lines-calc/`
- **ライセンス・クレジット**: CC BY 4.0（`Original Logic: https://labo.com/CraftBand/sharing/along-lines-calc/`）

### 1.2 ファイル構成と運用ルール
- `along-lines-calc.html`: ローカル検証用のスタンドアロンHTML。末尾に `[AI / Developer API Reference]` を含み、このAPI説明ブロックは WordPress 公開ページ上の説明テキストとしても掲載する。
- `along-lines-calc-snippet.html`: WordPress「カスタムHTML」ブロック貼付用スニペット。`along-lines-calc.html` と同一機能を持ち、WordPressガイドラインに沿った記述（CDN読み込み・カプセル化CSS・CDATA＋IIFE・演算子破壊対策）を適用する。
- `along-lines-calc.md`: 本仕様書（旧 `name-code.txt` の登録模様マスタを第6章へ統合・移行）。
- **連携先パーツ**:
  - [`../nowp-pages/color-viewer.html`](../nowp-pages/color-viewer.md)（本番: `/CraftBand/nowp-pages/color-viewer.html`、ローカル検証時: `../nowp-pages/color-viewer.html` に自動切替）
  - [`../nowp-pages/select-colors.html`](../nowp-pages/select-colors.md)（本番: `/CraftBand/nowp-pages/select-colors.html`、ローカル検証時: `../nowp-pages/select-colors.html` に自動切替）
- **使用外部ライブラリ（CDN）**:
  - `html2canvas` `1.4.1`（`https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js`）
  - `jsPDF` `2.5.1`（`https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js`）

---

## 2. 模様コード体系とレイヤー構造

平編みで編むベース（縦ひもと横ひもが交互に表裏となる格子）に対して水平・垂直方向の後差し（とも編み）を重ねるため、**各マスで「表に出てきているベースひもの色」と「その上に重なる差しひもの色」**がそのまま模様を構成します。

- **使用色**: A色・B色の2色
- **模様全体の基本単位**: **2×2 マス**
  - レベル0（ベース）もレベル1（水平・垂直差しひも）も **2×2 単位** の周期で完結します（斜め差しひもを含むレベル2 `cross-base-calc` の 4×4 単位よりコンパクトな基本単位）。
- **コード表記**: **`①②③④ - abcd`**（`BASE-OVERLAY`、A/B 計8文字）
  - 前半4文字（`①②③④`）がレベル0ベース、後半4文字（`abcd`）がレベル1差しひも（`ab`=水平、`cd`=垂直）。

### 2.1 レベル0：平編みベース（`①②③④`・2×2 単位）
左下を原点 `(x, y) = (0, 0)` としたとき、2×2 単位の各マスで表に出るひもは以下の通りです。

```text
  y=1 (②行):  [ ② (水平表) ] [ ④ (垂直表) ]
  y=0 (①行):  [ ③ (垂直表) ] [ ① (水平表) ]
                 x=0 (③列)     x=1 (④列)
```

| 記号 | 配列位置 | 方向 | 対象行・列 | CraftBandSquare 対応タブ |
| :---: | :---: | :--- | :--- | :--- |
| `①` | `base[0]` | 水平（横） | `y % 2 === 0`（下から1, 3, 5...本目） | `[側面と縁]` |
| `②` | `base[1]` | 水平（横） | `y % 2 === 1`（下から2, 4, 6...本目） | `[側面と縁]` |
| `③` | `base[2]` | 垂直（縦） | `x % 2 === 0`（左から1, 3, 5...本目） | `[縦ひも]から[横ひも]に続くタブ` |
| `④` | `base[3]` | 垂直（縦） | `x % 2 === 1`（左から2, 4, 6...本目） | `[縦ひも]から[横ひも]に続くタブ` |

- **`(x + y) % 2 !== 0` のマス（水平表）**: `①` または `②` が表に出ており、水平方向の差しひも（`a`, `b`）がこのマスの中央に重なります。
- **`(x + y) % 2 === 0` のマス（垂直表）**: `③` または `④` が表に出ており、垂直方向の差しひも（`c`, `d`）がこのマスの中央に重なります。

#### ベースカテゴリーの分類（8タイプ / 6カテゴリー）
姉妹ツール `cross-base-calc` と共通の8タイプ（シフト同値のギンガムをペアにして6カテゴリー）に分類され、`#baseNameLabel` に自動表示されます。

| カテゴリー | 代表コード | 色反転コード | 画面表示名 | 備考 |
| :---: | :---: | :---: | :--- | :--- |
| 1 | `AAAA` | `BBBB` | 単色ベース | |
| 2 | `BBAA` | `AABB` | 格子ベース | |
| 3 | `ABAB` | `BABA` | 横ストライプベース | 90度転置で縦ストライプベースへ移行 |
| 4 | `BAAB` | `ABBA` | 縦ストライプベース | 90度転置で横ストライプベースへ移行 |
| 5 | `BAAA` / `ABAA` | `ABBB` / `BABB` | ギンガムX1ベース / ギンガムX2ベース | `BAAA` と `ABAA` はシフト関係（同一模様） |
| 6 | `AABA` / `AAAB` | `BBAB` / `BBBA` | ギンガムX3ベース / ギンガムX4ベース | `AABA` と `AAAB` はシフト関係（同一模様） |

### 2.2 レベル1：水平・垂直方向差しひも（`a, b, c, d`・2×2 単位）
水平方向（`ab`）と垂直方向（`cd`）は、それぞれ表に出るベースマスのパリティ `(x + y) % 2` が互いに排他のため、同一マス上で交差せず独立に配置されます（いずれも「とも編み」）。

| 記号 | 内部配列 | 方向 | 対象マス・行/列 | CraftBandSquare 角度 / 差し位置 |
| :---: | :---: | :--- | :--- | :--- |
| `a` | `l1[0]` | 水平（横） | `(x + y) % 2 !== 0` かつ `y % 2 === 0`（`①` 行） | `0度(水平・横)` / `とも編み` |
| `b` | `l1[1]` | 水平（横） | `(x + y) % 2 !== 0` かつ `y % 2 === 1`（`②` 行） | `0度(水平・横)` / `とも編み` |
| `c` | `l2[0]` | 垂直（縦） | `(x + y) % 2 === 0` かつ `x % 2 === 0`（`③` 列） | `90度(垂直・縦)` / `とも編み` |
| `d` | `l2[1]` | 垂直（縦） | `(x + y) % 2 === 0` かつ `x % 2 === 1`（`④` 列） | `90度(垂直・縦)` / `とも編み` |

※ ソースコード上、水平差しひもを `state.code.l1`（`widths.l1`）、垂直差しひもを `state.code.l2`（`widths.l2`）として保持していますが、理論上はいずれもレベル1（縦横ステッチ）に属します。

- **幅トグル（水平 `ab` 一括／垂直 `cd` 一括）**:
  - **`1/2` (`0.5`) → `1/3` (`0.333`) → `1/4` (`0.25`) → `0 (非表示)` (`0`) → `1/2`**（初期値：水平 `1/2`・垂直 `1/2`）。

---

## 3. 同一模様（等価コード）グループと転置ロジック

本ツールでは、2×2 周期格子の幾何学的な**平行移動（シフト）・90度回転（転置）・色反転**に対応する置換（`permute(codeObj, p, invert)`）をコード構造へ直接適用して、同一模様となる等価コード群を導出します。

### 3.1 コード置換の4基本パターン
2×2 格子上で平編みの表裏構造を保ったまま移る変換は、ベース `①②③④` と差しひも `abcd` に対して**同一のインデックス置換 `p`** を適用する次の4パターンに集約されます：

| # | 置換 `p` | ベース (`①②③④`) | レベル1 (`abcd`) | 幾何学的な意味 |
| :---: | :---: | :---: | :---: | :--- |
| 1 | `[0, 1, 2, 3]` | `①②③④` | `abcd` | 恒等（元のコード） |
| 2 | `[1, 0, 3, 2]` | `②①④③` | `badc` | 斜め1マス移動 `(1, 1)`（行・列の偶奇を同時反転、表裏パリティ保存） |
| 3 | `[3, 2, 0, 1]` | `④③①②` | `dcab` | **90度回転（転置）**：`(x', y') = (y, 1 - x) mod 2`（`転置(90度回転)` ボタンの変換） |
| 4 | `[2, 3, 1, 0]` | `③④②①` | `cdba` | 90度回転＋斜め1マス移動（反時計回り90度回転：`(x', y') = (1 - y, x) mod 2`） |

### 3.2 等価グループの表示と重複排除（最大8通り）
上記4パターンそれぞれに色反転なし／あり（`A ↔ B` 一括反転）を組み合わせた **最大8通り** を、以下の4グループに分けて辞書順ソート・重複排除して `#equivPanel` に表示します：

1. **`同一模様(シフト)`**: 置換 #1, #2（色反転なし）
2. **`同一模様(色反転)`**: 置換 #1, #2（色反転あり）から「シフト」と重複するものを除外
3. **`同一模様(転置)`**: 置換 #3, #4（色反転なし）から「シフト」「色反転」と重複するものを除外
4. **`同一模様(転置・色反転)`**: 置換 #3, #4（色反転あり）から上記3グループと重複するものを除外

- 画面表示（`#equivCodes`）では、現在コードと一致する部分（完全一致、または `BASE` 一致）を太字（`<b>`）で強調します。
- 登録模様名（`PATTERNS_DB`）の判定では、これら全4グループのいずれかに登録コードが含まれていれば一致とみなします。

### 3.3 `転置(90度回転)` ボタン（`#btnTranspose`）の挙動
- コードに置換 #3（`[3, 2, 0, 1]`：`base = [④, ③, ①, ②]`, `l1 = [d, c]`, `l2 = [a, b]`）を適用し、同時に水平幅と垂直幅（`widths.l1 ↔ widths.l2`）も入れ替えます。
- 配色（`colorA`, `colorB`）および色名（`colorAName`, `colorBName`）には影響しません。

---

## 4. 画面・機能仕様

### 4.1 初期状態
URLパラメータ指定がない場合の初期値：
- **色A**: `#87CEEB` / **色B**: `#ffffff`
- **コード**: `ABAB-AAAA`（`base: ['A','B','A','B']`, `l1: ['A','A']`, `l2: ['A','A']` → **窓(まど)模様 / Windowpane Pattern**）
- **ひも幅**: 水平 `1/2`、垂直 `1/2`

### 4.2 色選択モード切替・パレット・コード・プレビュー操作
姉妹ツール `cross-base-calc` と同一のUI・動作仕様を備えています。

- **色選択モード切替ラジオ（PDF枠外・右上）**:
  - PDF出力対象領域（`#along-lines-calc-app`）の外側右上に、控えめなスタイルで **`ピッカー`**（初期選択） / **`色見本帳`** / **`二色合わせ`** のラジオボタンを配置。
  - **`二色合わせ` の表示条件**: `localStorage`（`craftband_color_viewer_colors_v1`）に **10色以上** 保存されている場合のみ表示（10色未満では項目ごと非表示。選択中に10色未満となった場合は `ピッカー` へ自動切替）。
  - **色数チェックタイミング**: 起動時、および「色見本帳」を呼び出して戻った時（`COLOR_VIEWER_SELECT` / `COLOR_VIEWER_CANCEL` 受信時、またはフォーカス復帰時に1回）のみチェック。他ツールからの非同期更新は監視しない。本ツール独自の `localStorage` 保存は行わない。
- **色スウォッチ A / B の動作**:
  - **`ピッカー`**: `position: relative` コンテナ内でスウォッチ `div` と透明 `<input type="color">`（`opacity: 0`）を重ね合わせ、iOS Safari 等のスマホでも確実にネイティブカラーピッカーを開く（ガイドライン #10 準拠）。色変更時は色名をクリアして `#RRGGBB` 表示に戻す。インストラクション表示は **`←タップで色変更`**。
  - **`色見本帳`**: 透明 `<input type="color">` を非表示とし、スウォッチ A / B のタップで `color-viewer.html`（`cb_req_id`, `cb_slot=colorA` / `colorB`）を開く。4経路返却プロトコル（`COLOR_VIEWER_SELECT`）で色と色名を個別反映し、あわせて保存色数を再チェックする。インストラクション表示は **`←タップで色見本帳`**。
  - **`二色合わせ`**: スウォッチ A / B いずれのタップでも `select-colors.html`（`cb_req_id`, `cb_slot=AB`）を開く。4経路返却プロトコル（`COLOR_VIEWER_SELECT_PAIR`）で A色・B色とそれぞれの色名を一括反映する。インストラクション表示は **`←タップで二色合わせ`**。
- **スウォッチ下の色名／HEX表示（`#valueA` / `#valueB`）**:
  - 色名が設定されていれば色名、未設定なら `#RRGGBB`（大文字）を表示。
  - レイアウト崩れ防止のため幅 `56px` 固定で1行 `...` 省略（`text-overflow: ellipsis`）し、`title` 属性にフル名称を設定。
- **`色交換`（`#btnSwapColors`）**: `colorA` / `colorB` の色値と色名をペアで入れ替える（コードは不変）。
- **`AB交換`（`#btnSwapABCode`）**: コード全文字の `A` と `B` を反転する（色・色名は不変）。
- **トグルボタン群**: `①②③④` / 水平方向 `a b` / 垂直方向 `c d`。
- **`レベル0のみ`（`#hoverL0Only`）**: マウスホバー中（`mouseenter`〜`mouseleave`）のみ `state.isPreviewL0 = true` としてベース（レベル0）のみを描画。
- **`転置(90度回転)`（`#btnTranspose`）**: 模様コードと水平／垂直ひも幅を90度転置。
- **模様名ドロップダウン（`#patternNameSelect`）**: 全4種（`{和名}模様 / {英名} Pattern`）＋選択不可の `<名前募集中> / Unnamed`。選択すると該当模様のコード（`codes[0]`）を適用し、幅を初期値（水平 `1/2`・垂直 `1/2`）にリセット。

### 4.3 Canvas 描画・フッター
- **サイズ**: `480 × 370px`（描画領域 `12列 × 8行` × `40px` ＝ `480 × 320px` をクリップ ＋ 下部フッター余白 `50px`）
- **描画順序**: 各マス `(x, y)` ごとにレベル0ベース（枠線 `rgba(0,0,0,0.1)`）を描画し、非プレビュー時かつ幅が正の場合に水平表マスへ水平差しひも `l1`、垂直表マスへ垂直差しひも `l2` を重ねて描画。
- **フッター（右下寄せ、`#999`, `10px sans-serif`）**: `YYYY/MM/DD HH:MM` および `https://labo.com/CraftBand/sharing/along-lines-calc/`

### 4.4 CraftBandSquare への設定出力（`#btnCraftBandOut` / `#craftBandSquarePanel`）
クリックで開閉トグル（色・コード・幅・転置変更時は自動で非表示）。
1. **`[側面と縁]のタブ (①②)`**: `AA`（全てA色）、`BB`（全てB色）、`AB`（下から上に A,B,A,B...）、`BA`（下から上に B,A,B,A...）
2. **`[縦ひも]から[横ひも]に続くタブ (③④)`**: `AA` / `BB` / `AB`（左から右に A,B,A,B...） / `BA`（左から右に B,A,B,A...）
3. **`[差しひも]のタブ`**: 10列（`番号`, `配置面`, `角度`, `中心点`, `何本幅`, `色`, `開始位置`, `何本ごと`, `差し位置`, `メモ`）のテーブル。
   - 配置面=`側面`、中心点=`ひも中央`、角度=`0度(水平・横)`（`ab`）および `90度(垂直・縦)`（`cd`）、差し位置=`とも編み`。
   - 幅が `0 (非表示)` の方向はレコードを省略。同色（`AA` / `BB`）時は `開始1・間隔1`（メモ `ab` / `cd`）に統合し、異色（`AB` / `BA`）時は `開始1・間隔2` と `開始2・間隔2` の2レコードに分割して出力。

### 4.5 PDF ダウンロード & タブ複製
- **`PDFでダウンロード`（`#btnPdfDownload`）**: `html2canvas`（`scale: 2`, `backgroundColor: '#ffffff'`）で `#along-lines-calc-app` 全体をJPEG化（品質 `0.95`）し、`jsPDF`（A4縦・余白10mm・超過時は比率維持縮小・水平中央配置）で **`along-lines-pattern.pdf`** として保存。
- **`タブを複製`（`#btnDuplicateTab`）**: 現在の `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）を付与したURLを新規タブ（`_blank`）で開く（ひも幅は引き継ぎ対象外）。

---

## 5. 外部連携 API 仕様（URLクエリパラメータ）

※ `along-lines-calc.html` 末尾の `[AI / Developer API Reference]` と同一仕様（WordPress記事の説明にも掲載）。

| パラメータ名 | 型 | 説明 | 初期値・フォールバック |
| :--- | :--- | :--- | :--- |
| `cb_code` | 文字列 | 模様コード `BASE-OVERLAY`（大文字・小文字不問）。`BASE` は `A`/`B` 4文字（`①②③④`）、`OVERLAY` は `A`/`B` 4文字（`abcd`）。不正形式は無視。 | `ABAB-AAAA` |
| `cb_colorA` | HEX文字列 | 色Aのカラーコード（`#` 有無問わず 3〜8桁16進数）。不正値は無視。 | `#87CEEB` |
| `cb_colorB` | HEX文字列 | 色Bのカラーコード（`#` 有無問わず 3〜8桁16進数）。不正値は無視。 | `#ffffff` |
| `cb_colorA_name` | 文字列 | 色Aの表示名（任意）。指定時はスウォッチ下にHEXではなく色名を表示。省略時は `#RRGGBB` 表示。 | 省略（`#RRGGBB`） |
| `cb_colorB_name` | 文字列 | 色Bの表示名（任意）。指定時はスウォッチ下にHEXではなく色名を表示。省略時は `#RRGGBB` 表示。 | 省略（`#RRGGBB`） |

#### 呼び出し例
```text
https://labo.com/CraftBand/sharing/along-lines-calc/?cb_code=BBAA-AABB&cb_colorA=d3142d&cb_colorA_name=あかべに&cb_colorB=f5f5dc&cb_colorB_name=ベージュ
```

※ 現行版では `cb_model` チェック、本ツール独自の `localStorage` 永続化、Single-Shot JSON 書き出しは未実装です（色見本帳／二色合わせパーツ連携の `craftband_color_viewer_*` のみ参照・利用）。

---

## 6. 登録模様マスタ（旧 `name-code.txt` 移行データ）

コード内定数 `PATTERNS_DB` に組み込まれる名前・英名・コードのマスター一覧です（旧 `name-code.txt` の全エントリ・並び順を保持しています）。

| Index | ベース種別 | 和名 (`jp`) | 英名 (`en`) | 登録コード (`codes`) | 備考 |
| :---: | :--- | :--- | :--- | :--- | :--- |
| 0 | 単色 (`AAAA`) | 井桁(いげた) | Grid | `AAAA-BBBB` | |
| 1 | 格子 (`BBAA`) | 梁(はり) | Beams | `BBAA-AABB` | |
| 2 | 横ストライプ (`ABAB`) | 窓(まど) | Windowpane | `ABAB-AAAA` | ※初期表示 |
| 3 | ギンガムX3 (`BBAB`) | 連窓(れんまど) | Linked Window | `BBAB-AAAA` | |
| `unnamed` | 未登録 | `<名前募集中>` | Unnamed | （該当なし時のフォールバック表示・ドロップダウン選択不可） | |

---

## 7. WordPress 実装設計・保守メモ

[`wordpress_js_guidelines.md`](../wordpress_js_guidelines.md) に準拠し、以下の構成で `along-lines-calc.html` と `along-lines-calc-snippet.html` を管理しています。

1. **HTML版とスニペット版の完全同期**:
   - `<div id="along-lines-calc-wrapper" class="along-lines-calc-wrapper"> ... </div>` の内部（カプセル化 `<style>`・HTMLマークアップ・`<script>`）は両ファイルで **100% 同一** です。
   - 差分は外側のみ：HTML版は `<!DOCTYPE html>` 外枠と末尾の `[AI / Developer API Reference]`、スニペット版は `<!-- wp:html -->` 〜 `<!-- /wp:html -->` と先頭の CDN `<script src=...>` 2行。
2. **WordPress 安全性対策（ガイドライン #1〜#15 準拠）**:
   - **単一コンテナ構造（#13）**: 外部CDN読込のみコンテナ外先頭に配置し、`<style>`・マークアップ・`<script>` を `#along-lines-calc-wrapper` 内に統合。
   - **DOM重複対策（#1）**: `document.currentScript.closest('#' + containerId)` を起点としたスコープ検索に加え、モード切替ラジオの `name` 属性にインスタンス固有のランダムサフィックスを付与。
   - **危険演算子・生HTMLタグのゼロ化（#6, #14）**: `<script>` 内から `&&`, `||`, `<`, `>`（比較演算子およびHTML文字列リテラル）を完全に排除し、等価コード一覧（`#equivCodes`）や CraftBandSquare 設定テーブル（`#craftBandSquarePanel`）も DOM API（`document.createElement`）で構築。
   - **特殊記号のエスケープ（#9）**: `←`・`→` は HTML実体参照（`&#x2190;`）および JS Unicode エスケープ（`\u2190`, `\u2192`）を使用。
   - **AI INSTRUCTION（#7）**: 両ファイルとも `<script>` 内に配置。
3. **仕様上の補足**:
   - **タブ複製時の引き継ぎ範囲**: `btnDuplicateTab` は `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）を引き継ぎ、ひも幅（`widths`）は引き継ぎません（`new URL(window.location.href)` によりローカル `file://` 実行でも動作し、スニペット内に生の `&` も含まれません）。

---

## 8. リリース前 検証結果報告

`along-lines-calc.html` および `along-lines-calc-snippet.html` の双方に対し、静的ガイドライン監査および Playwright（Chromium）による自動E2Eテストを実行し、全項目 **PASS**（JSエラー0件）を確認済みです。

| # | 検証項目 | 結果 |
| :---: | :--- | :---: |
| 0 | **WordPress 静的監査**：`html`/`snippet` 間ウィジェットブロック完全一致、`<!-- wp:html -->` 単一コンテナ、`<script>` 内 `&&`/`||`/`<`/`>` ゼロ、特殊記号エスケープ、`[AI INSTRUCTION]` 位置、`API Reference` 整合 | **PASS** |
| 1 | **初期状態（保存0色）**：モード切替バーが `#along-lines-calc-app` 外側右上、`二色合わせ` 非表示、案内 `←タップで色変更`、ピッカー初期値（`#87ceeb` / `#ffffff`）・既定コード（`ABAB-AAAA`＝窓模様）同期 | **PASS** |
| 2 | **保存色数閾値**：9色→非表示、色見本帳で10色保存後に戻ると自動表示 | **PASS** |
| 3 | **`色見本帳` モード実ポップアップ往復**：`color-viewer.html?cb_req_id=...&cb_slot=colorA` 起動、選択色・長文色名反映・幅56px内省略維持 | **PASS** |
| 4 | **`二色合わせ` モード**：スウォッチBタップで `select-colors.html?cb_req_id=...&cb_slot=AB` 呼出、`COLOR_VIEWER_SELECT_PAIR` でA/B一括反映 | **PASS** |
| 5 | **`色交換` & `ピッカー` リセット**：`色交換` で色・色名ペア交換、`ピッカー` 変更時に `#RRGGBB` へ自動リセット | **PASS** |
| 6 | **既存機能回帰**：`転置(90度回転)`（コード・幅転置＆色名維持）、`AB交換`、4グループ等価コード太字表示、幅 `0 (非表示)` 省略を含む CraftBandSquare DOMテーブル出力（`→` 含む）、模様ドロップダウン選択とパネル自動非表示 | **PASS** |
| 7 | **URL API & `タブを複製`**：`cb_colorA_name` / `cb_colorB_name` 指定・省略の反映および複製URL引継ぎ | **PASS** |
| 8 | **WordPress 重複DOM分離（スニペット版）**：非表示ゴーストDOM併存環境で独立したラジオ `name` サフィックス付与・イベント非干渉 | **PASS** |
