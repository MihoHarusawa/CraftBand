# cross-base-calc 仕様書

本ドキュメントは、WordPressのカスタムHTMLブロックとしてリリース・稼働中の `cross-base-calc`（クロスベース模様シミュレーター）について、基礎理論・画面仕様・コード体系・等価グループ導出ロジック・CraftBandSquare設定出力・外部連携API仕様・登録模様マスタ、および今後の保守時の注意点をまとめたものです。  
全体共通のAPI規約については [`api_specification.md`](../api_specification.md)、WordPress実装規約については [`wordpress_js_guidelines.md`](../wordpress_js_guidelines.md) を参照してください。

---

## 1. 概要・背景・ファイル構成

### 1.1 ツール概要と理論的背景
クラフトバンド／PPバンドの**平編みベース（レベル0）**の上に、水平方向の差しひも（**レベル1**）と45度・135度方向の斜め差しひも（**レベル2**）を重ねて生まれる「クロスベース模様」を2色（A色・B色）でシミュレーションするツールです。

- **基礎理論・分類解説記事**: [レベル2-クロスベース模様のカテゴリー](https://labo.com/CraftBand/ppband/cross-based-category/)
  - 関連カテゴリー記事:
    - [レベル0・レベル1の構造](https://labo.com/CraftBand/ppband/level1-vh-variations/)
    - [単色 (`AAAA`)](https://labo.com/CraftBand/ppband/lv2-mono-variation/) / [格子 (`BBAA`)](https://labo.com/CraftBand/ppband/lv2-check-variation/) / [横ストライプ (`ABAB`)](https://labo.com/CraftBand/ppband/lv2-h-stripe-variation/) / [縦ストライプ (`BAAB`)](https://labo.com/CraftBand/ppband/lv2-v-stripe-variation/) / [ギンガムX1・X2 (`BAAA`/`ABAA`)](https://labo.com/CraftBand/ppband/lv2-ginghamx1x2-variation/) / [ギンガムX3・X4 (`AABA`/`AAAB`)](https://labo.com/CraftBand/ppband/lv2-ginghamx3x4-variation/)
    - [非対称ステッチのバリエーション（45度・135度異色）](https://labo.com/CraftBand/ppband/cross-base-asymmetry/)
- **公開URL**: `https://labo.com/CraftBand/sharing/cross-base-calc/`
- **ライセンス・クレジット**: CC BY 4.0（`Original Logic: https://labo.com/CraftBand/sharing/cross-base-calc/`）

### 1.2 ファイル構成と運用ルール
- `cross-base-calc.html`: ローカル検証用のスタンドアロンHTML。末尾に `[AI / Developer API Reference]` を含み、このAPI説明ブロックは WordPress 公開ページ上の説明テキストとしても掲載する。
- `cross-base-calc-snippet.html`: WordPress「カスタムHTML」ブロック貼付用スニペット。`cross-base-calc.html` と同一機能を持ち、WordPressガイドラインに沿った記述（CDN読み込み・カプセル化CSS・CDATA＋IIFE・演算子破壊対策）を適用する。
- `cross-base-calc.md`: 本仕様書（旧 `name-code.txt` の登録模様マスタを第6章へ統合・移行）。
- **連携先パーツ**:
  - [`../nowp-pages/color-viewer.html`](../nowp-pages/color-viewer.md)（本番: `/CraftBand/nowp-pages/color-viewer.html`、ローカル検証時: `../nowp-pages/color-viewer.html` に自動切替）
  - [`../nowp-pages/select-colors.html`](../nowp-pages/select-colors.md)（本番: `/CraftBand/nowp-pages/select-colors.html`、ローカル検証時: `../nowp-pages/select-colors.html` に自動切替）
- **使用外部ライブラリ（CDN）**:
  - `html2canvas` `1.4.1`（`https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js`）
  - `jsPDF` `2.5.1`（`https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js`）

---

## 2. 模様コード体系とレイヤー構造

平編みで編むベース（縦ひもと横ひもが交互に表裏となる格子）に対して後差しを重ねるため、**各マスで「表に出てきている色が何か」**がそのまま模様を構成します。

- **使用色**: A色・B色の2色
- **模様全体の基本単位**: **4×4 マス**
  - レベル0（ベース）とレベル1（水平差しひも）は **2×2 単位**の繰り返しですが、クロスするレベル2（斜め差しひも）は 2×2 内に各方向1点しか交点を持たないため、最小の組み合わせ単位として縦横2倍の **4×4** を基本単位とします。
- **コード表記**: **`①②③④ - ab - あい`**（45度と135度が異なる場合は **`①②③④ - ab - あいうえ`**）
  - 元表記は `①②③④ - ab␣␣ - あいうえ`（レベル1の垂直方向は転置扱いとし空白を詰めて2文字、レベル2は `あい === うえ` のとき後半を省略して2文字）。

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

- **`(x + y) % 2 === 0` のマス（垂直表）**: `③` または `④` が表に出ており、レベル1・レベル2の差しひもはここには表れない（ベースの色がそのまま見える）。
- **`(x + y) % 2 !== 0` のマス（水平表）**: `①` または `②` が表に出ており、レベル2（斜め）およびレベル1（水平）の差しひもはすべてこのマス上に重なる。

#### ベースカテゴリーの分類（8タイプ / 6カテゴリー）
A色・B色の反転や回転・対称性を考慮した8タイプ（シフト同値のギンガムをペアにして6カテゴリー）に分類されます（`#baseNameLabel` に自動表示）。

| カテゴリー | 代表コード | 色反転コード | 画面表示名 | 備考 |
| :---: | :---: | :---: | :--- | :--- |
| 1 | `AAAA` | `BBBB` | 単色ベース | |
| 2 | `BBAA` | `AABB` | 格子ベース | |
| 3 | `ABAB` | `BABA` | 横ストライプベース | レベル1と同方向 |
| 4 | `BAAB` | `ABBA` | 縦ストライプベース | レベル1と直交方向 |
| 5 | `BAAA` / `ABAA` | `ABBB` / `BABB` | ギンガムX1ベース / ギンガムX2ベース | `BAAA` と `ABAA` はシフト関係（同一模様） |
| 6 | `AABA` / `AAAB` | `BBAB` / `BBBA` | ギンガムX3ベース / ギンガムX4ベース | `AABA` と `AAAB` はシフト関係（同一模様） |

### 2.2 レベル1：水平方向差しひも（`a`, `b`・2×2 単位）
- 水平表マス `(x + y) % 2 !== 0` の中央に重ねる水平帯（とも編み）。レベル2（斜め）より**前面**に描画されます。
  - `a`（`l1[0]`）: `y % 2 === 0`（`①` 行）
  - `b`（`l1[1]`）: `y % 2 === 1`（`②` 行）
  - 垂直方向は転置扱いとして省略。
- 幅トグル（`a`, `b` 個別）: **`1/2` (`0.5`) → `1/3` (`0.333`) → `1/4` (`0.25`) → `0 (無)` (`0`) → `1/2`**（初期値：`[1/2, 1/2]`）。

### 2.3 レベル2：45度・135度方向差しひも（`あ`, `い`, `う`, `え`・4×4 単位）
- 水平表マス `(x + y) % 2 !== 0` を対角線状に通過する斜め差しひも（`lineCap = 'round'`）。レベル0（ベース）の前面、レベル1（水平）の**背面**に描画されます。
- 4×4 単位内での通過座標（水平表マスのみ）：

| 記号 | 配列位置 | 角度 | 通過条件（mod 4） | 4×4 単位内の通過マス | CraftBandSquare 開始位置 / 間隔 |
| :---: | :---: | :--- | :--- | :--- | :--- |
| `あ` | `l2[0]` | 45度（右斜め上） | `(x - y) ≡ 1` | `(1,0), (2,1), (3,2), (0,3)` | 開始 `2` / `4` 本ごと（`あい`同色同幅時は `2` / `2`） |
| `い` | `l2[1]` | 45度（右斜め上） | `(x - y) ≡ 3` | `(3,0), (0,1), (1,2), (2,3)` | 開始 `4` / `4` 本ごと |
| `う` | `l2[2]` | 135度（左斜め上） | `(x + y) ≡ 1` | `(1,0), (0,1), (3,2), (2,3)` | 開始 `2` / `4` 本ごと（`うえ`同色同幅時は `2` / `2`） |
| `え` | `l2[3]` | 135度（左斜め上） | `(x + y) ≡ 3` | `(3,0), (2,1), (1,2), (0,3)` | 開始 `4` / `4` 本ごと |

- **交点の対応**:
  - `①` 行（`y=0, 2`）では **`あ×う`**（`(1,0), (3,2)`）と **`い×え`**（`(3,0), (1,2)`）が交差します。
  - `②` 行（`y=1, 3`）では **`い×う`**（`(0,1), (2,3)`）と **`あ×え`**（`(2,1), (0,3)`）が交差します。
- **幅トグル**: `あ`/`う` ペア（`widths.l2[0]`）と `い`/`え` ペア（`widths.l2[1]`）で共有。**`1/4` (`0.25`) → `0 (無)` (`0`) → `1/2` (`0.5`) → `1/3` (`0.333`) → `1/4`**（初期値：`[1/4, 1/4]`）。
- **UIトグル規則**:
  - `あ` または `い` をクリックすると該当文字を A/B 反転し、同時に `うえ` を `あい` と同じ値（`l2[2]=l2[0], l2[3]=l2[1]`）にリセットします。
  - `うえ` をクリックすると、`うえ` を「`あい` と同一（対称）」⇄「`あい` のA/B反転（非対称ステッチ）」で切り替えます（例：`あい=AB` なら `AB` ⇄ `BA`、`あい=AA` なら `AA` ⇄ `BB`）。
- **コード短縮規則**: `あいうえ` の前半2文字と後半2文字が一致する場合は2文字に短縮（例：`ABAB` → `AB`、`AAAA` → `AA`）。異なる非対称ステッチは4文字のまま表記（例：`ABBA`, `BAAB`, `AABB`, `BBAA`）。

---

## 3. 同一模様（等価コード）グループの構造と判定ロジック

本ツールでは、見た目が同じ模様になる別コード群（`同一模様(シフト)` および `同一模様(色反転)`）を、画像比較ではなく**コード構造そのものの幾何学的な平行移動・色反転変換（`logicalTransform`）**によって算出しています。

### 3.1 コード構造に基づくシフト同値（最大4通り）
4×4 周期格子上で座標を `(dc, dr)` だけ平行移動（`(ox, oy) = (x - dc, y - dr) mod 4`）したとき、平編みの表裏パリティ（`(x + y) % 2`）を保存して有効なクロスベースコードになるのは **`(dc + dr) % 2 === 0`** の8通りに限られます（`(dc + dr)` が奇数の8通りは垂直表と水平表が入れ替わり、`l2` に `null` が発生するため無効として除外されます）。

有効な8通りの平行移動は、コード上の文字置換として次の **4パターン（クラインの四元群 $\mathbb{Z}_2 \times \mathbb{Z}_2$）** に集約されます：

| # | 平行移動 `(dc, dr)` | ベース (`①②③④`) | レベル1 (`ab`) | レベル2 (`あいうえ`) | 幾何学的な意味 |
| :---: | :--- | :---: | :---: | :---: | :--- |
| 1 | `(0,0)`, `(2,2)` | `①②③④` | `ab` | `あいうえ` | 恒等（元のコード） |
| 2 | `(2,0)`, `(0,2)` | `①②③④` | `ab` | `いあえう` | 2マス移動（2×2ベース不変、斜め2本組が両方入替） |
| 3 | `(1,1)`, `(3,3)` | `②①④③` | `ba` | `あいえう` | 右上1マス移動（行・列の偶奇が同時反転、45°不変・135°入替） |
| 4 | `(3,1)`, `(1,3)` | `②①④③` | `ba` | `いあうえ` | 左上1マス移動（行・列の偶奇が同時反転、45°入替・135°不変） |

- **ポイント**:
  - 平行移動によって **`①↔②`、`③↔④`、`a↔b` は必ず3組同時に連動して入れ替わります**。
  - これにより、ギンガムX1（`BAAA`）と X2（`ABAA`）、およびギンガムX3（`AABA`）と X4（`AAAB`）は、#3/#4 の斜め1マス移動で互いに移り合うシフト同値ペアとなります。

### 3.2 色反転同値（最大4通り）と等価グループの大きさ
- **`同一模様(色反転)`**: 上記のシフト変換4パターンすべてに対し、さらに全文字の `A ↔ B` を一括反転して得られます。
- したがって、任意の模様コードの等価グループは **シフト最大4通り ＋ 色反転最大4通り ＝ 最大8通り**（対称性により重複したものは `Set` で統合・辞書順ソート）で構成されます。
- 画面表示（`#equivPanel`）では、現在コードと一致する部分（完全一致、または `BASE` / `BASE-L1` 一致）を太字（`<b>`）で強調します。

### 3.3 模様名判定の補足（鏡像ペアとクロス模様の例外）
- **左右反転（鏡像）の扱い**: `logicalTransform` は平行移動と色反転のみを対象とし、**左右反転（45度 `あい` と 135度 `うえ` の軸入替）は自動生成しません**。
  - そのため、非対称ステッチのうちシフトや色反転で互いに移り合わない鏡像ペア（`独楽(コマ)`, `線虫`, `アヒル` の `...-BBAA` と `...-AABB`）は、登録模様マスタ（`PATTERNS_DB`）に **2コード併記**して同一模様として判定します。
  - 一方、`ダマスク`（`BAAA-BA-ABBA`）はシフト #2 により `BAAA-BA-BAAB` が自動生成されるため1コード登録のみで網羅されます。
- **クロス模様の例外判定（ワイルドカード）**:
  - `base` が `AAAA` または `BBBB`、かつ `l2` が `AA` または `BB` の場合（`AAAA-**-AA`, `AAAA-**-BB`, `BBBB-**-AA`, `BBBB-**-BB`）、`l1` の値によらず無条件で **`クロス模様 / Crisscross Pattern`**（index 0）と判定します。

---

## 4. 画面・機能仕様

### 4.1 初期状態
URLパラメータ指定がない場合の初期値：
- **色A**: `#87CEEB` / **色B**: `#FFC0CB`
- **コード**: `BBAA-BB-AB`（`base: ['B','B','A','A']`, `l1: ['B','B']`, `l2: ['A','B','A','B']` → **花模様 / Flower Pattern**）
- **ひも幅**: 水平 `a, b = 1/2`、斜め `あ(う), い(え) = 1/4`

### 4.2 色選択モード切替・パレット・コード・プレビュー操作
- **色選択モード切替ラジオ（PDF枠外・右上）**:
  - PDF出力対象領域（`#cross-base-calc-app`）の外側右上に、控えめなスタイルで **`ピッカー`**（初期選択） / **`色見本帳`** / **`二色合わせ`** のラジオボタンを配置。
  - **`二色合わせ` の表示条件**: `localStorage`（`craftband_color_viewer_colors_v1`）に **10色以上** 保存されている場合のみ表示（10色未満では項目ごと非表示。選択中に10色未満となった場合は `ピッカー` へ自動切替）。
  - **色数チェックタイミング**: 起動時、および「色見本帳」を呼び出して戻った時（選択・キャンセル受信時、またはフォーカス復帰時に1回）のみチェック。他ツールからの非同期更新は監視しない。本ツール独自の `localStorage` 保存は行わない。
- **色スウォッチ A / B の動作**:
  - **`ピッカー`**: `position: relative` コンテナ内でスウォッチ `div` と透明 `<input type="color">`（`opacity: 0`）を重ね合わせ、iOS Safari 等のスマホでも確実にネイティブカラーピッカーを開く（ガイドライン #10 準拠）。色変更時は色名をクリアして `#RRGGBB` 表示に戻す。インストラクション表示は **`←タップで色変更`**。
  - **`色見本帳`**: 透明 `<input type="color">` を非表示とし、スウォッチ A / B のタップで `color-viewer.html`（`cb_req_id`, `cb_slot=colorA` / `colorB`）を開く。4経路返却プロトコル（`COLOR_VIEWER_SELECT`）で色と色名を個別反映し、あわせて保存色数を再チェックする。インストラクション表示は **`←タップで色見本帳`**。
  - **`二色合わせ`**: スウォッチ A / B いずれのタップでも `select-colors.html`（`cb_req_id`, `cb_slot=AB`）を開く。4経路返却プロトコル（`COLOR_VIEWER_SELECT_PAIR`）で A色・B色とそれぞれの色名を一括反映する。インストラクション表示は **`←タップで二色合わせ`**。
- **スウォッチ下の色名／HEX表示（`#valueA` / `#valueB`）**:
  - 色名が設定されていれば色名、未設定なら `#RRGGBB`（大文字）を表示。
  - レイアウト崩れ防止のため幅 `56px` 固定で1行 `...` 省略（`text-overflow: ellipsis`）し、`title` 属性にフル名称を設定。
- **`色交換`（`#btnSwapColors`）**: `colorA` / `colorB` の色値と色名をペアで入れ替える（コードは不変）。
- **`AB交換`（`#btnSwapABCode`）**: コード全文字の `A` と `B` を反転する（色・色名は不変）。
- **トグルボタン群**: `①②③④` / `a b` / `あ い うえ`。`A`/`B` は単色、`AB`/`BA` は左右50%の `linear-gradient` で表示。
- **`レベル0のみ`（`#hoverL0Only`）**: マウスホバー中（`mouseenter`〜`mouseleave`）のみ `state.isPreviewL0 = true` としてベース（レベル0）のみを描画。
- **模様名ドロップダウン（`#patternNameSelect`）**: 全38種（`{和名}模様 / {英名} Pattern`）＋選択不可の `<名前募集中> / Unnamed`。選択すると該当模様の先頭コード（`codes[0]`）を適用し、幅を初期値（水平 `1/2`、斜め `1/4`）にリセット。

### 4.3 Canvas 描画・フッター
- **サイズ**: `480 × 370px`（描画領域 `12列 × 8行` × `40px` ＝ `480 × 320px` をクリップ ＋ 下部フッター余白 `50px`）
- **描画順序**: レベル0（ベース、枠線 `rgba(0,0,0,0.1)`）→ レベル2（斜め、`x = -1..12, y = -1..8` で描画してクリップ）→ レベル1（水平）
- **フッター（右下寄せ、`#999`, `10px sans-serif`）**: `YYYY/MM/DD HH:MM` および `https://labo.com/CraftBand/sharing/cross-base-calc/`

### 4.4 CraftBandSquare への設定出力（`#btnCraftBandOut` / `#craftBandSquarePanel`）
クリックで開閉トグル（色・コード・幅変更時は自動で非表示）。
1. **`[側面と縁]のタブ (①②)`**: `AA`（全てA色）、`BB`（全てB色）、`AB`（下から上に A,B,A,B...）、`BA`（下から上に B,A,B,A...）
2. **`[縦ひも]から[横ひも]に続くタブ (③④)`**: `AA` / `BB` / `AB`（左から右に A,B,A,B...） / `BA`（左から右に B,A,B,A...）
3. **`[差しひも]のタブ`**: 10列（`番号`, `配置面`, `角度`, `中心点`, `何本幅`, `色`, `開始位置`, `何本ごと`, `差し位置`, `メモ`）のテーブル。
   - 配置面=`側面`、中心点=`ひも中央`、斜め差し位置=`おもて`、水平差し位置=`とも編み`。
   - 幅が `0 (無)` のレコードは省略。同色・同幅の組は自動で1レコードに統合（例：斜め `AAAA`/`BBBB` 同幅時は `開始2・間隔2`、水平 `AA`/`BB` 同幅時は `開始1・間隔1`）。

### 4.5 PDF ダウンロード & タブ複製
- **`PDFでダウンロード`（`#btnPdfDownload`）**: `html2canvas`（`scale: 2`, `backgroundColor: '#ffffff'`）で `#cross-base-calc-app` 全体をJPEG化（品質 `0.95`）し、`jsPDF`（A4縦・余白10mm・超過時は比率維持縮小・水平中央配置）で **`cross-base-pattern.pdf`** として保存。
- **`タブを複製`（`#btnDuplicateTab`）**: 現在の `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）を付与したURLを新規タブ（`_blank`）で開く（ひも幅は引き継ぎ対象外）。

---

## 5. 外部連携 API 仕様（URLクエリパラメータ）

※ `cross-base-calc.html` 末尾の `[AI / Developer API Reference]` と同一仕様（WordPress記事の説明にも掲載）。

| パラメータ名 | 型 | 説明 | 初期値・フォールバック |
| :--- | :--- | :--- | :--- |
| `cb_code` | 文字列 | 模様コード `BASE-L1-L2`（大文字・小文字不問）。`BASE` は `A`/`B` 4文字、`L1` は 2文字、`L2` は 2文字（4文字に自動展開）または 4文字。不正形式は無視。 | `BBAA-BB-AB` |
| `cb_colorA` | HEX文字列 | 色Aのカラーコード（`#` 有無問わず 3〜8桁16進数）。不正値は無視。 | `#87CEEB` |
| `cb_colorB` | HEX文字列 | 色Bのカラーコード（`#` 有無問わず 3〜8桁16進数）。不正値は無視。 | `#FFC0CB` |
| `cb_colorA_name` | 文字列 | 色Aの表示名（任意）。指定時はスウォッチ下にHEXではなく色名を表示。省略時は `#RRGGBB` 表示。 | 省略（`#RRGGBB`） |
| `cb_colorB_name` | 文字列 | 色Bの表示名（任意）。指定時はスウォッチ下にHEXではなく色名を表示。省略時は `#RRGGBB` 表示。 | 省略（`#RRGGBB`） |

#### 呼び出し例
```text
https://labo.com/CraftBand/sharing/cross-base-calc/?cb_code=BAAA-BA-BBAA&cb_colorA=d3142d&cb_colorA_name=あかべに&cb_colorB=f5f5dc&cb_colorB_name=ベージュ
```

※ 現行版では `cb_model` チェック、本ツール独自の `localStorage` 永続化、Single-Shot JSON 書き出しは未実装です（色見本帳／二色合わせパーツ連携の `craftband_color_viewer_*` のみ参照・利用）。

---

## 6. 登録模様マスタ（旧 `name-code.txt` 移行データ）

コード内定数 `PATTERNS_DB` に組み込まれる名前・英名・コードのマスター一覧です（旧 `name-code.txt` の全エントリ・並び順・グループ構成をそのまま保持しています）。

| Index | カテゴリー | 和名 (`jp`) | 英名 (`en`) | 登録コード (`codes`) / マスタ表記 |
| :---: | :--- | :--- | :--- | :--- |
| 0 | クロス基本 | クロス | Crisscross | `AAAA-BB-BB`（※判定時は `AAAA-**-AA`, `AAAA-**-BB`, `BBBB-**-AA`, `BBBB-**-BB` をすべて一致扱い） |
| 1 | 非対称ステッチ | 独楽(コマ) | Spinning Top | `BAAA-BA-BBAA`, `BAAA-BA-AABB` |
| 2 | 非対称ステッチ | 線虫 | C.elegans | `BBAA-AA-BBAA`, `BBAA-AA-AABB` |
| 3 | 非対称ステッチ | アヒル | Duck | `BAAB-AA-BBAA`, `BAAB-AA-AABB` |
| 4 | 単色 (`AAAA`) | クロスチェック | Crisscross Check | `AAAA-AA-AB` |
| 5 | 単色 (`AAAA`) | 鍔(つば) | Tsuba | `AAAA-BB-AB` |
| 6 | 単色 (`AAAA`) | 柄(つか) | Tsuka | `AAAA-AB-AB` |
| 7 | 単色 (`AAAA`) | 手裏剣 | Shuriken | `AAAA-BA-AB` |
| 8 | 格子 (`BBAA`) | 花 | Flower | `BBAA-BB-AB`（※初期表示） |
| 9 | 格子 (`BBAA`) | 四つ葉 | Clover | `BBAA-BB-AA` |
| 10 | 格子 (`BBAA`) | 水玉 | Polka Dot | `BBAA-BB-BB` |
| 11 | 格子 (`BBAA`) | 星 | Star | `BBAA-AA-AA` |
| 12 | 格子 (`BBAA`) | 連花 | Linked Flowers | `BBAA-AB-AB` |
| 13 | 格子 (`BBAA`) | 糸巻 | Spool | `BBAA-BA-AB` |
| 14 | 横ストライプ (`ABAB`) | キャンディー | Candy | `ABAB-AB-BB` |
| 15 | 横ストライプ (`ABAB`) | インベーダー | Invader | `ABAB-BB-AB` |
| 16 | 横ストライプ (`ABAB`) | E.T. | ET | `ABAB-BA-AB` |
| 17 | 横ストライプ (`ABAB`) | スズラン | Lily-of-the-Valley | `ABAB-AA-AB` |
| 18 | 横ストライプ (`ABAB`) | 連提灯 | Lantern Row | `ABAB-AA-BB` |
| 19 | 縦ストライプ (`BAAB`) | リボン | Ribbon | `BAAB-BB-AB` |
| 20 | 縦ストライプ (`BAAB`) | 水晶 | Crystal | `BAAB-BB-BB` |
| 21 | 縦ストライプ (`BAAB`) | ろうそく | Candle | `BAAB-AA-AB` |
| 22 | 縦ストライプ (`BAAB`) | 鉄アレイ | Dumbbell | `BAAB-AB-AB` |
| 23 | 縦ストライプ (`BAAB`) | 猫目 | Cat's Eye | `BAAB-BB-AA` |
| 24 | ギンガムX1/X2（非対称） | ダマスク | Damask | `BAAA-BA-ABBA` |
| 25 | ギンガムX1/X2 (`BAAA`/`ABAA`) | 丸花 | Rosette | `BAAA-BA-AB` |
| 26 | ギンガムX1/X2 (`BAAA`/`ABAA`) | 大花 | Big Flower | `BAAA-BB-AB` |
| 27 | ギンガムX1/X2 (`BAAA`/`ABAA`) | 松皮菱 | Overlapping Diamond | `ABAA-BB-AB` |
| 28 | ギンガムX1/X2 (`BAAA`/`ABAA`) | X | X | `ABAA-AA-AB` |
| 29 | ギンガムX1/X2 (`BAAA`/`ABAA`) | バックル | Buckle | `ABAA-BA-AB` |
| 30 | ギンガムX1/X2 (`BAAA`/`ABAA`) | 鎖 | Chain | `ABAA-BA-BB` |
| 31 | ギンガムX3/X4 (`AABA`/`AAAB`) | 丸窓 | Round Window | `AABA-AA-AA` |
| 32 | ギンガムX3/X4 (`AABA`/`AAAB`) | ランタン | Lantern | `AABA-AA-BB` |
| 33 | ギンガムX3/X4 (`AABA`/`AAAB`) | 牛 | Buffalo | `AABA-BB-AB` |
| 34 | ギンガムX3/X4 (`AABA`/`AAAB`) | 蝶 | Butterfly | `AABA-AA-AB` |
| 35 | ギンガムX3/X4 (`AABA`/`AAAB`) | 駐車場 | Parking Lot | `AAAB-BA-AB` |
| 36 | ギンガムX3/X4 (`AABA`/`AAAB`) | Tシャツ | T-shirt | `AAAB-AA-AB` |
| 37 | ギンガムX3/X4 (`AABA`/`AAAB`) | バンドエイド | Band-Aid | `AAAB-BB-AB` |
| `unnamed` | 未登録 | `<名前募集中>` | Unnamed | （該当なし時のフォールバック表示・ドロップダウン選択不可） |

---

## 7. WordPress 実装設計・保守メモ

[`wordpress_js_guidelines.md`](../wordpress_js_guidelines.md) に準拠し、以下の構成で `cross-base-calc.html` と `cross-base-calc-snippet.html` を管理しています。

1. **HTML版とスニペット版の完全同期**:
   - `<div id="cross-base-calc-wrapper"> ... </div>` の内部（カプセル化 `<style>`・HTMLマークアップ・`<script>`）は両ファイルで **100% 同一** です。
   - 差分は外側のみ：HTML版は `<!DOCTYPE html>` 外枠と末尾の `[AI / Developer API Reference]`、スニペット版は `<!-- wp:html -->` 〜 `<!-- /wp:html -->` と先頭の CDN `<script src=...>` 2行。
2. **WordPress 安全性対策（ガイドライン #1〜#15 準拠）**:
   - **単一コンテナ構造（#13）**: 外部CDN読込のみコンテナ外先頭に配置し、`<style>`・マークアップ・`<script>` を `#cross-base-calc-wrapper` 内に統合。
   - **DOM重複対策（#1）**: `document.currentScript.closest('#' + containerId)` を起点としたスコープ検索に加え、モード切替ラジオの `name` 属性にインスタンス固有のランダムサフィックスを付与。
   - **危険演算子・生HTMLタグのゼロ化（#6, #14）**: `<script>` 内から `&&`, `||`, `<`, `>`（比較演算子およびHTML文字列リテラル）を完全に排除し、等価コード一覧や CraftBandSquare 設定テーブルも DOM API（`document.createElement`）で構築。
   - **特殊記号のエスケープ（#9）**: `←`・`→` は HTML実体参照（`&#x2190;`）および JS Unicode エスケープ（`\u2190`, `\u2192`）を使用。
   - **AI INSTRUCTION（#7）**: 両ファイルとも `<script>` 内に配置。
3. **仕様上の補足**:
   - **タブ複製時の引き継ぎ範囲**: `btnDuplicateTab` は `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）を引き継ぎ、ひも幅（`widths`）は引き継ぎません（`new URL(window.location.href)` によりローカル `file://` 実行でも動作）。

---

## 8. リリース前 検証結果報告

`cross-base-calc.html` および `cross-base-calc-snippet.html` の双方に対し、静的ガイドライン監査および Playwright（Chromium）による自動E2Eテストを実行し、全項目 **PASS**（JSエラー0件）を確認済みです。

| # | 検証項目 | 結果 |
| :---: | :--- | :---: |
| 0 | **WordPress 静的監査**：`html`/`snippet` 間ウィジェットブロック完全一致、`<!-- wp:html -->` 単一コンテナ、`<script>` 内 `&&`/`||`/`<`/`>` ゼロ、特殊記号エスケープ、`[AI INSTRUCTION]` 位置 | **PASS** |
| 1 | **初期状態（保存0色）**：モード切替バーが `#cross-base-calc-app` 外側右上、`二色合わせ` 非表示、案内 `←タップで色変更`、ピッカー初期値同期 | **PASS** |
| 2 | **保存色数閾値**：9色→非表示、色見本帳で10色保存後に戻ると自動表示 | **PASS** |
| 3 | **`色見本帳` モード実ポップアップ往復**：`color-viewer.html?cb_req_id=...&cb_slot=colorA` 起動、選択色・長文色名反映・幅56px内省略維持 | **PASS** |
| 4 | **`二色合わせ` モード**：スウォッチBタップで `select-colors.html?cb_req_id=...&cb_slot=AB` 呼出、`COLOR_VIEWER_SELECT_PAIR` でA/B一括反映 | **PASS** |
| 5 | **`色交換` & `ピッカー` リセット**：`色交換` で色・色名ペア交換、`ピッカー` 変更時に `#RRGGBB` へ自動リセット | **PASS** |
| 6 | **URL API & `タブを複製`**：`cb_colorA_name` / `cb_colorB_name` 指定・省略の反映および複製URL引継ぎ | **PASS** |
| 7 | **既存機能回帰**：等価コード太字表示、CraftBandSquare DOMテーブル出力（`→` 含む）、模様ドロップダウン選択とパネル自動非表示 | **PASS** |
