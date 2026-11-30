# クラフトバンド Webツール群 外部連携 API 共通仕様書 (API Specification)

本ドキュメントは、WordPress上で動作するクラフトバンド関連Webツール群において、**「外部システム・AIエージェント・統合ランチャーからURLパラメータを通じてツールを制御し、計算・シミュレーション結果をプログラムで抽出するための共通インターフェース規格」** を定義したものです。

---

## 1. 基本設計方針

### 1.1 WordPress予約変数との衝突回避（Reserved Query Variables 対策）
WordPressコアは、日付やアーカイブ検索等のために内部で予約クエリ変数（`w` = Week, `d` = Day, `h` = Hour, `s` = Search 等）を保持しています。これらと同一のパラメータ名を使用すると、WordPressがリクエストを乗っ取り「404 Not Found」エラーが発生します。
そのため、本システムで外部公開・連携するすべてのURLクエリパラメータには、**必ず `cb_` プレフィックス（CraftBand）を強制付与**します。

### 1.2 単位非依存性（Unit-Agnostic）の設計原則
クラフトバンドの計算アルゴリズムは、目標サイズとバンド幅・コマ寸法の**相対的な比率関係**に基づいてコマ数やひも本数を算出します。
そのため、基本ロジック自体はミリメートル（mm）、センチメートル（cm）、インチ（inch）などの実単位に依存せず動作します。
※ ただし、WebツールのUIおよび Single-Shot JSON 出力においては、日本国内の標準慣行に合わせて **「目標寸法・バンド幅・コマ寸法はミリメートル (mm)」**、**「画面上の仕上がりサイズ表示はセンチメートル (cm)」** に統一しています。

### 1.3 セキュリティ・耐久設計（不正値の安全フォールバック）
- パラメータに文字列や NaN、負数などの不正な値が渡された場合、スクリプトがクラッシュして画面が真っ白になることを防ぐため、バリデーションと安全フォールバック（規定初期値への差し戻し、最小コマ数1への制限など）を各ツールに実装しています。
- モデル識別子（`cb_model`）が自身のツール種別と一致しない場合は、パラメータの適用およびJSON書き出しを安全にスキップします。

---

## 2. 共通インターフェース仕様

### 2.1 共通URLクエリパラメータ体系

| パラメータ名 | 型 | 説明 | 指定時の動作とフォールバック |
| :--- | :--- | :--- | :--- |
| `cb_model` | 文字列 | 対象モデル識別子 | `square`, `square45`, `knot`, `knot45`。不一致時はパラメータ処理をスキップ。 |
| `cb_mode` | 文字列 | 適合計算モード | `near` (最寄り・デフォルト), `in` (内接/指定寸法以下), `out` (外接/指定寸法以上) |
| `cb_w` | 数値 (mm) | 横幅ターゲット寸法 | 目標とする横幅。コマ数・本数の算出に利用。 |
| `cb_d` | 数値 (mm) | 奥行ターゲット寸法 | 目標とする奥行。コマ数・本数の算出に利用。 |
| `cb_h` | 数値 (mm) | 高さターゲット寸法 | 目標とする高さ。コマ数・段数の算出に利用。 |
| `cb_add` | 数値 (コマ/要尺) | 縁の折り返し加算 | 縁を始末するための余白長さ（片側または両端）。 |
| `cb_rim` | 整数 | 縁重ね本数 / 折返コマ数 | 四角かごでは「縁に重ねる本数」、四つ畳みでは「折り返しのコマ数」。 |
| `cb_lap` | 数値 (コマ/要尺) | 側面の編みひも加算 | 側面をぐるぐる巻き上げる編みひもの重なり代（縦横立ち上げモデルのみ）。 |

---

### 2.2 3次元ターゲット寸法のアスペクト比自動補完ロジック

外部システムやAIからターゲット寸法を渡す際、3次元寸法（幅 $W$、奥行 $D$、高さ $H$）の一部のみが指定されている場合、手芸バッグとしての標準的で美しいプロポーションに基づいて未指定の寸法を自動補完します。

#### 補完基準比率
1. **幅と高さ ($W : H$) = $\sqrt{2} : 1$** （約 $1.414 : 1$ / A4用紙規格比率に準拠）
2. **幅と奥行 ($W : D$) = $3 : 1$** （標準的なトートバッグ・収納バスケットの底面比率）

#### 補完計算の数式
- **$W$ のみ指定された場合**:
  $$D = \frac{W}{3}, \quad H = \frac{W}{\sqrt{2}}$$
- **$H$ のみ指定された場合**:
  $$W = H \times \sqrt{2}, \quad D = \frac{W}{3} = \frac{H \times \sqrt{2}}{3}$$
- **$D$ のみ指定された場合**:
  $$W = D \times 3, \quad H = \frac{W}{\sqrt{2}} = \frac{D \times 3}{\sqrt{2}}$$
- **2箇所が指定された場合**:
  指定された2つの寸法をそのまま使用し、未指定の1箇所のみを上記比率に基づいて算出します。
  - $W, D$ 指定 $\to$ $H = W / \sqrt{2}$
  - $W, H$ 指定 $\to$ $D = W / 3$
  - $D, H$ 指定 $\to$ $W = D \times 3$

---

### 2.3 Single-Shot JSON DOM書き出し仕様

外部のプログラム（Playwright、Puppeteer、Pythonスクリプト等）やAIエージェントが、計算結果やシミュレーション結果を瞬時に抽出できるよう、初回ロード時の計算完了タイミングで一度だけ `<body>` の末尾に不可視の `<script id="craftband-simulation-data">` タグを出力します。

#### 取得用 JavaScript コード
```javascript
const result = JSON.parse(document.getElementById('craftband-simulation-data').textContent);
console.log(result);
```

#### 共通JSONデータ構造
```json
{
  "model": "square",
  "koma": {
    "w": 17,
    "d": 5,
    "h": 12,
    "fold": 2
  },
  "size": {
    "w": 263.5,
    "d": 77.5,
    "h": 186.0
  },
  "total_length": 14860.0,
  "cut_list": [
    { "len": 605.0, "num": 5, "name": "横ひも" },
    { "len": 791.0, "num": 17, "name": "縦ひも" },
    { "len": 751.0, "num": 14, "name": "編みひも" }
  ]
}
```
- **`model`**: モデル識別文字列。
- **`koma`**: 適合された各軸のコマ数（または本数・段数）。
- **`size`**: 出来上がりの外寸（単位: mm）。
- **`total_length`**: 必要となる全バンド・ひもの合計消費長（単位: mm）。
- **`cut_list`**: ひもの切り出しリスト（`len`: 1本あたりの長さ mm、`num`: 必要本数、`name`: ひもの役割名称）。

---

## 3. 第1部：サイズ計算系ツール仕様 (Size Calculation Family)

### 3.1 ツール一覧と特性比較マトリクス

| ツール識別子 | ツール名称 | 編み方・立ち上げ構造 | 1コマの基準単位 | 適合単位の制限 | 主なパラメータ |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `square` | [square-calc](./square-calc/square-calc.md) | 四角かご（縦横立ち上げ） | バンド幅＋すき間 ($1.0\times$) | 底面は**奇数本**制限 | `cb_band`, `cb_gap`, `cb_rim`, `cb_lap` |
| `square45` | [square45-calc](./square45-calc/square45-calc.md) | 北欧編み（斜め45度立ち上げ） | 対角線長 ($\sqrt{2}\times$) | 底面整数、高さ**0.5刻み** | `cb_band`, `cb_gap`, `cb_add` |
| `knot` | [knot-calc](./knot-calc/knot-calc.md) | 四つ畳み編み（縦横立ち上げ） | コマ寸法 ($1.0\times$) / コマ要尺 | 整数コマ | `cb_knot_size`, `cb_knot_len`, `cb_rim`, `cb_lap` |
| `knot45` | [knot45-calc](./knot45-calc/knot45-calc.md) | 四つ畳み編み（斜め45度立ち上げ） | 対角線長 ($\sqrt{2}\times$) / コマ要尺 | 底面整数、高さ**0.5刻み** | `cb_knot_size`, `cb_knot_len`, `cb_same_len`, `cb_rim` |

---

### 3.2 パラメータ対応マトリクス表

| パラメータ名 | square-calc | square45-calc | knot-calc | knot45-calc | size-call (ランチャー) |
| :--- | :---: | :---: | :---: | :---: | :---: |
| `cb_model` | `square` | `square45` | `knot` | `knot45` | 4種すべて受領・中継 |
| `cb_mode` | ○ | ○ | ○ | ○ | ○ (中継) |
| `cb_w`, `cb_d`, `cb_h` | ○ | ○ | ○ | ○ | ○ (cm $\leftrightarrow$ mm 換算中継) |
| `cb_band`, `cb_gap` | ○ | ○ | × (非推奨) | × (非推奨) | ○ (square系へ中継) |
| `cb_knot_size` | × | × | ○ | ○ | ○ (knot系へ中継) |
| `cb_knot_len` | × | × | ○ | ○ | ○ (knot系へ中継) |
| `cb_add` | ○ (折り返しコマ) | ○ (折り返しコマ) | ○ (縁の加算要尺) | ○ (縁の加算要尺) | ○ (中継) |
| `cb_rim` | ○ (縁重ね本数) | × | ○ (折返コマ数) | ○ (折返コマ数) | ○ (中継) |
| `cb_lap` | ○ (側面編み加算) | × | ○ (側面編み加算) | × | ○ (縦横のみ中継) |
| `cb_same_len` | × | × | × | ○ (ひも長モード) | × (knot45規定値利用) |

> [!IMPORTANT]
> **四つ畳み系（knot系）とバンド幅の関係**
> 四つ畳み編みは、バンドのすき間が存在せず、コマの結び方（ゲージ）によって寸法と要尺が決まります。
> そのため、`knot-calc` および `knot45-calc` では **`cb_band` や `cb_gap` を直接の計算パラメータとして使用せず、`cb_knot_size`（コマ寸法）と `cb_knot_len`（コマ要尺）を引数として渡す設計** としています。
> ランチャー（`size-call`）から knot 系を起動する際も、`cb_band` と `cb_gap` は URL 引数から除外されます。

---

### 3.3 各ツールの固有API仕様

#### 1. square-calc (四角かご・縦横立ち上げ)
- **URL**: `https://labo.com/CraftBand/sharing/square-calc/`
- **底面本数の奇数制限**:
  クラフトバンドの四角かご（縦横編み）では、編みひもが交互に規則正しく回るよう、底面の縦ひも本数・横ひも本数が**必ず奇数**である必要があります。
  APIでターゲット寸法を与えられた際、最も寸法が近くなる奇数本数（`mode=in` では切り下げ奇数、`mode=out` では切り上げ奇数）に自動適合します。

#### 2. square45-calc (北欧編み・斜め立ち上げ)
- **URL**: `https://labo.com/CraftBand/sharing/square45-calc/`
- **対角線進みと0.5刻み制限**:
  ひもが底面および側面を45度の角度で通過するため、1コマ進むごとの実寸法は $\text{diagMm} = (\text{band} + \text{gap}) \times \sqrt{2}$ となります。
  また、側面の立ち上げ形状の幾何学的制約により、底面コマ数は整数刻み、**高さコマ数は 0.5 刻み（1.0, 1.5, 2.0...）** に適合されます。

#### 3. knot-calc (四つ畳み編み・縦横立ち上げ)
- **URL**: `https://labo.com/CraftBand/sharing/knot-calc/`
- **コマ寸法・要尺の自動補完**:
  `cb_knot_size` のみ渡された場合、標準比率（$6.43 / 2.236 \approx 2.87567$）により要尺を自動算出します。逆に `cb_knot_len` のみ渡された場合は寸法を自動逆算します。
- **ブラウザ永続化（localStorage）**:
  ユーザー固有のゲージ値を `cb_knot_calc_size` および `cb_knot_calc_len` として保存します。API引数が渡されない場合は、このブラウザ保存値が優先して復元されます（初期値は 20.0mm / 60.0mm）。

#### 4. knot45-calc (四つ畳み編み・斜め立ち上げ)
- **URL**: `https://labo.com/CraftBand/sharing/knot45-calc/`
- **3方向 $\sqrt{2}$ 倍の幾何学特性**:
  斜め四つ畳み編みでは、幅・奥行・高さの3軸すべてがコマの対角線方向を向くため、仕上がりサイズは3方向ともに $\text{コマ寸法} \times \sqrt{2}$ で計算されます。
- **ひも長モード (`cb_same_len`)**:
  - `0`: 最適長（各位置で切り分ける無駄のないカット長）
  - `1`: 四方同一長（長方形底のとき $diff - 1$ を加味した同寸カット）
  - `2`: 対角線同一長（底編み正方形の対角線に揃えた同寸カット）
- **ブラウザ永続化（localStorage）**:
  `knot-calc` と同じキー（`cb_knot_calc_size`, `cb_knot_calc_len`）を使用し、サイト全体で共通のゲージ設定が共有されます。

#### 5. size-call (かごサイズ概算ランチャー)
- **URL**: `https://labo.com/CraftBand/sharing/size-call/`
- **役割**:
  ユーザーが目標サイズ、バンド幅、または四つ畳みゲージを入力し、ワンクリックで最適な電卓（4種）へ引数を引き継いで別タブ起動するランチャーツールです。
  API引数を受け取って初期状態をセットアップすることも可能です。

---

## 4. 第2部：色と模様のシミュレーション系ツール仕様 (Color & Pattern Simulation Family)

本セクションでは、色と模様のシミュレーション系ツール群および共通色選択パーツ群（WordPress外静的ページ `nowp-pages`）における外部連携API仕様を定義します。共通の `cb_` プレフィックスおよび配色スロット命名（`cb_colorA`, `cb_colorB`, ...）を統一しています。

※ 第1部（サイズ計算系）と異なり、本ファミリーはビジュアル描画・配色操作・外部パーツとの双方向連携を主目的としており、Single-Shot JSON の DOM 書き出しは行っていません。

---

### 4.1 ツール一覧と特性比較マトリクス

| ツール名 | 種別・配置 | 構造・シミュレーション対象 | 色数・パレット | 永続化・外部連携 | 主なパラメータ |
| :--- | :--- | :--- | :--- | :--- | :--- |
| [square-color](./square-color/square-color.md) | WPカスタムHTML | 任意サイズの縦横編み（`UpDown` 上下図 × 配色） | 7色（`A`〜`G`） | `localStorage`（パレット保存）<br>`color-viewer` 連携済み | `cb_model`, `cb_v`, `cb_h`, `cb_updown`, `cb_updown_name`, `cb_colorA`〜`G`, `cb_colorA_name`〜`G_name` |
| [along-lines-calc](./along-lines-calc/along-lines-calc.md) | WPカスタムHTML | 2×2 平編みベース＋水平・垂直差しひも（レベル1、90°転置対応） | 2色（`A`, `B`） | `color-viewer` / `select-colors` 連携済み<br>タブ複製（URL引数引継） | `cb_code`, `cb_colorA`, `cb_colorB`, `cb_colorA_name`, `cb_colorB_name` |
| [cross-base-calc](./cross-base-calc/cross-base-calc.md) | WPカスタムHTML | 2×2 平編みベース＋水平（レベル1）＋45°/135°斜め（レベル2、4×4単位） | 2色（`A`, `B`） | `color-viewer` / `select-colors` 連携済み<br>タブ複製（URL引数引継） | `cb_code`, `cb_colorA`, `cb_colorB`, `cb_colorA_name`, `cb_colorB_name` |
| [color-viewer](./nowp-pages/color-viewer.md) | WP外静的ページ (`nowp-pages`) | 色見本帳ビュアー（`.XML`/`.CBMESH` 読込・保存）兼 1色選択パーツ | 可変（バンド一覧） | `localStorage`（色一覧共有）<br>4経路返却プロトコル | `cb_req_id`, `cb_slot`, `cb_file_url` |
| [select-colors](./nowp-pages/select-colors.md) | WP外静的ページ (`nowp-pages`) | RGB 3D空間での二色ペア選択＋斜め格子プレビューパーツ | 2色ペア（`A`, `B`） | `localStorage`（`color-viewer` 参照）<br>4経路返却プロトコル | `cb_req_id`, `cb_slot` |

---

### 4.2 パラメータ対応マトリクス表

| パラメータ名 | square-color | along-lines-calc | cross-base-calc | color-viewer | select-colors |
| :--- | :---: | :---: | :---: | :---: | :---: |
| `cb_model` | `square-color`（省略可・不一致時スキップ） | × | × | × | × |
| `cb_code` | × | ○（`BASE-OVERLAY`） | ○（`BASE-L1-L2`） | × | × |
| `cb_v`, `cb_h` | ○（垂直・編み本数） | × | × | × | × |
| `cb_updown`, `cb_updown_name` | ○（上下図・名称） | × | × | × | × |
| `cb_colorA`, `cb_colorB` | ○（パレットA, B） | ○（色A, B） | ○（色A, B） | × | × |
| `cb_colorC` 〜 `cb_colorG` | ○（パレットC〜G） | × | × | × | × |
| `cb_colorA_name` 〜 `cb_colorG_name` | ○（色A〜G表示名） | ○（`cb_colorA_name`, `cb_colorB_name`） | ○（`cb_colorA_name`, `cb_colorB_name`） | × | × |
| `cb_req_id` | 呼出時に発行 | 呼出時に発行 | 呼出時に発行 | ○（受信・返却） | ○（受信・返却） |
| `cb_slot` | 呼出時に指定（`colorA`〜`G`） | 呼出時に指定（`colorA`/`colorB`/`AB`） | 呼出時に指定（`colorA`/`colorB`/`AB`） | ○（受信・返却） | ○（受信・返却） |
| `cb_file_url` | × | × | × | ○（自動読込URL） | × |

---

### 4.3 配色パラメータおよび色選択パーツ連携の共通規約

#### 1. HEXカラーパラメータの書式とフォールバック
- `cb_colorA`, `cb_colorB`, ... には先頭 `#` の有無を問わず16進カラーコードを指定できます（URL上で `#` は `%23` へのエンコードが必要なため、**`#` を省略した `87CEEB` 形式**での受け渡しを推奨します）。
- 不正な文字列が渡された場合は安全に無視され、各ツールの既定色（または `localStorage` 保存色）へフォールバックします。

#### 2. 色選択パーツ（`color-viewer` / `select-colors`）との共通連携プロトコル
WordPress上のツールから色選択パーツを別タブ／別ウィンドウ（または `iframe`）で呼び出す場合、以下の共通規約に従います：
- **呼出し時パラメータ**: `cb_req_id`（リクエスト照合・重複排除用の一意ID）および `cb_slot`（対象スロット名：`colorA`〜`colorG`、`AB` 等）のいずれか1つ以上を付与することで、パーツ側が自動的に「色選択モード」で起動します。
- **返却経路（同一オリジン 4経路同時送信）**: ブラウザ差異による通知欠落を防ぐため、確定／キャンセル時に以下の4経路すべてへ同一ペイロードを送信し、`window.close()` を試行します：
  1. `window.opener.postMessage(message, window.location.origin)`
  2. `window.parent.postMessage(message, window.location.origin)`
  3. `BroadcastChannel("craftband_color_viewer_channel_v1")`
  4. `localStorage` キー `craftband_color_viewer_bridge_event_v1`（`storage` イベント経由・受信後に削除）
- **返却メッセージ種別（`type`）**:
  - `COLOR_VIEWER_SELECT`（`color-viewer` からの1色選択：`color`, `name`, `productInfo`, `cb_req_id`, `cb_slot`, `sentAt`）
  - `COLOR_VIEWER_SELECT_PAIR`（`select-colors` からの二色ペア確定：`colorA`/`nameA`/`productInfoA`, `colorB`/`nameB`/`productInfoB`, `cb_req_id`, `cb_slot`, `sentAt`）
  - `COLOR_VIEWER_CANCEL`（キャンセル通知：`cb_req_id`, `cb_slot`, `sentAt`）

---

### 4.4 各ツールの固有API仕様

#### 1. square-color（縦横編み配色・模様シミュレーター）
- **URL**: `https://labo.com/CraftBand/sharing/square-color/`
- **詳細仕様**: [square-color.md](./square-color/square-color.md)
- **パラメータ仕様**:
  - `cb_model`: `square-color`（省略可。他モデルの値が明示指定された場合は全APIパラメータをスキップ）。
  - `cb_v`, `cb_h`: 垂直ひも本数（初期値 `19`）・編みひも本数（初期値 `12`）。1以上の整数、不正値は無視。
  - `cb_updown`: `0`（編みひも表）・`1`（垂直ひも表）・`;`（行区切り、左下原点周期タイリング）による上下図文字列。非対象文字除去・空行除外・最短行揃えで正規化され、ドロップダウンに自動追加・選択される。
  - `cb_updown_name`: 上下図の表示名。`cb_updown` 併用時は追加項目名・フッター名となり、省略時は正規化文字列（24文字超は末尾 `...` 省略）を使用。`cb_updown` 省略時のみ既存プリセット名と一致すれば選択。
  - `cb_colorA` 〜 `cb_colorG` / `cb_colorA_name` 〜 `cb_colorG_name`: 7枠パレットのHEX色（`#RRGGBB` / `RRGGBB` / `#RGB`）および表示名。起動時はスロット `A` が垂直ひも、`B` が編みひも、`C` が現在色の初期値となる。
- **永続化と優先順位**: `localStorage` キー `cb_square_color_palette_v1` にパレットA〜Gを保存。初期ロード優先順位は **API（URL引数） > `localStorage` > 初期値**。

#### 2. along-lines-calc（縦横ベース模様シミュレーター）
- **URL**: `https://labo.com/CraftBand/sharing/along-lines-calc/`
- **詳細仕様**: [along-lines-calc.md](./along-lines-calc/along-lines-calc.md)
- **パラメータ仕様**:
  - `cb_code`: 2×2 単位の平編みベース＋水平・垂直差しひも（レベル1）を表す **`BASE-OVERLAY`** 形式（`A`/`B` 計8文字、大文字小文字不問、デフォルト `ABAB-AAAA`＝窓模様）。
    - 前半4文字（`BASE`）: レベル0ベース `①②③④`（`①②`=水平、`③④`=垂直）。
    - 後半4文字（`OVERLAY`）: レベル1差しひも `abcd`（`ab`=水平、`cd`=垂直）。
  - `cb_colorA`: 色AのHEXコード（`#` 有無問わず3〜8桁16進数、デフォルト `#87CEEB`）。
  - `cb_colorB`: 色BのHEXコード（`#` 有無問わず3〜8桁16進数、デフォルト `#ffffff`）。
  - `cb_colorA_name`, `cb_colorB_name`: 色A・色Bの表示名（任意。省略時は `#RRGGBB` 表示）。
- **備考**: 色選択モード切替（`ピッカー` / `色見本帳` / `二色合わせ`※保存10色以上時のみ表示）により `color-viewer` / `select-colors` と連携します。「タブを複製」ボタンは現在の `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）をURL引数として新タブを開きます（ひも幅は初期値 `1/2` にリセット）。

#### 3. cross-base-calc（クロスベース模様シミュレーター）
- **URL**: `https://labo.com/CraftBand/sharing/cross-base-calc/`
- **詳細仕様**: [cross-base-calc.md](./cross-base-calc/cross-base-calc.md)
- **パラメータ仕様**:
  - `cb_code`: 2×2 平編みベース＋水平差しひも（レベル1）＋45°/135°斜め差しひも（レベル2、4×4 単位）を表す **`BASE-L1-L2`** 形式（大文字小文字不問、デフォルト `BBAA-BB-AB`＝花模様）。
    - 第1部（`BASE`・4文字）: レベル0ベース `①②③④`（`①②`=水平、`③④`=垂直）。
    - 第2部（`L1`・2文字）: レベル1水平差しひも `ab`。
    - 第3部（`L2`・2文字または4文字）: レベル2斜め差しひも `あいうえ`（`あい`=45度、`うえ`=135度）。2文字指定時（例: `AB`）は自動で4文字（`ABAB`）に展開。
  - `cb_colorA`: 色AのHEXコード（`#` 有無問わず3〜8桁16進数、デフォルト `#87CEEB`）。
  - `cb_colorB`: 色BのHEXコード（`#` 有無問わず3〜8桁16進数、デフォルト `#FFC0CB`）。
  - `cb_colorA_name`, `cb_colorB_name`: 色A・色Bの表示名（任意。省略時は `#RRGGBB` 表示）。
- **備考**: 色選択モード切替（`ピッカー` / `色見本帳` / `二色合わせ`※保存10色以上時のみ表示）により `color-viewer` / `select-colors` と連携します。「タブを複製」ボタンは現在の `cb_code`, `cb_colorA`, `cb_colorB`（および色名設定時は `cb_colorA_name`, `cb_colorB_name`）をURL引数として新タブを開きます（ひも幅は初期値 `l1=1/2`, `l2=1/4` にリセット）。

#### 4. color-viewer（色見本帳ビュアー／共通色選択パーツ）
- **URL**: `https://labo.com/CraftBand/nowp-pages/color-viewer.html`
- **詳細仕様**: [color-viewer.md](./nowp-pages/color-viewer.md)
- **パラメータ仕様**:
  - `cb_req_id` / `cb_slot`: 呼出しリクエストID・対象スロット名。いずれか指定で「色選択モード」起動、両方未指定で「単体表示モード」起動。
  - `cb_file_url`: 初期表示時に自動読込する `.XML` / `.CBMESH` ファイルのURL（`http:` / `https:` のみ許可、同一オリジンまたはCORS許可先）。
- **ブラウザ永続化**: `craftband_color_viewer_colors_v1` ほか5キーで色一覧・バンド種類名・製品情報・ソート順を同一オリジン配下で共有。

#### 5. select-colors（3D色合わせ／二色ペア選択パーツ）
- **URL**: `https://labo.com/CraftBand/nowp-pages/select-colors.html`
- **詳細仕様**: [select-colors.md](./nowp-pages/select-colors.md)
- **パラメータ仕様**:
  - `cb_req_id` / `cb_slot`: 呼出しリクエストID・対象スロット名（例: `AB`）。いずれか指定で「色選択モード」（確定ボタンで `COLOR_VIEWER_SELECT_PAIR` を4経路返却）、両方未指定で「単体表示モード」起動。
- **データ依存**: 同一オリジン上の `color-viewer` が保存した `localStorage`（`craftband_color_viewer_colors_v1`, `craftband_color_viewer_band_name_v1`）を読み取って3D RGB空間に描画（`storage` イベントでリアルタイム同期）。
