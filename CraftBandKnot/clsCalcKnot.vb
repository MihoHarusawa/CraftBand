

Imports System.Reflection
Imports CraftBand
Imports CraftBand.clsDataTables
Imports CraftBand.clsImageItem
Imports CraftBand.clsMasterTables
Imports CraftBand.Tables.dstDataTables
Imports CraftBand.Tables.dstOutput
Imports CraftBandKnot.frmSameSelect

Class clsCalcKnot
    Private _disposedValue As Boolean

    Friend Shared ROOT2 As Double = Math.Sqrt(2)

    'ステップ画像生成時には同じゲージを使用する
    Shared _clsBandTypeGauge As clsBandTypeGauge = Nothing
    Private Property p_dマイひも長係数 As Double '設定値


    '処理のカテゴリー
    Public Enum CalcCategory
        None

        NewData 'データ変更
        BsMaster  '基本値/マスター/バンド選択
        Target    '目標寸法(基本のひも幅以外)
        BandWidth   '基本のひも幅
        Knot 'コマ数・コマ間のすき間
        Edge  '縁の始末・側面 
        Options  '追加品
        Expand '縦横展開

        SideFolding '立ち上げ方法(縦横/斜め)


        Expand_Yoko '横ひも展開のセル編集
        Expand_Tate '縦ひも展開のセル編集


        '相互参照値のFix
        FixLength   '長さ確定
        BandColor   '色と幅の変更画面
    End Enum

    Public Property p_b有効 As Boolean
    Public Property p_sメッセージ As String 'p_b有効でない場合のみ参照

    '目標
    Private Property _b内側区分 As Boolean
    Private Property _d横_目標 As Double
    Private Property _d縦_目標 As Double
    Private Property _d高さ_目標 As Double
    Private Property _I基本のひも幅 As Integer
    Private Property _d基本のひも幅 As Double
    '基本単位
    Private Property _dコマの寸法 As Double
    Private Property _dコマの要尺 As Double
    Private Property _dコマベース寸法 As Double
    Private Property _dコマベース要尺 As Double
    Private Property _dコマの寸法_対角 As Double
    Private Property _dコマベース寸法_対角 As Double

    'コマ数
    Private Property _i横のコマ数 As Integer
    Private Property _i縦のコマ数 As Integer
    Private Property _i高さのコマ数 As Integer '縦横の時
    Private Property _d高さのコマ数 As Double '斜めの時

    Private Property _i折り返しコマ数 As Integer
    Private Property _dコマ間のすき間 As Double 'nudゼロ以上
    '展開時参照
    Private Property _dひも長加算_縦横端 As Double 'プラスマイナス可
    Private Property _dひも長加算_側面 As Double 'プラスマイナス可

    'キャッシュ
    Private Property _b縦横側面を展開する As Boolean
    Private Property _b斜め立ち上げ As Boolean

    Private Property _bコマ上縦ひも左側 As Boolean



    '縁部分のみの集計値
    Private Property _d縁の高さ As Double '縁の合計値,ゼロ以上
    Private Property _d縁の垂直ひも長 As Double '縁の合計値,ゼロ以上
    Private Property _d縁の厚さ As Double '縁の厚さの最大値,ゼロ以上


    '横・縦・側面の展開
    Enum emExp
        _Yoko = 0
        _Tate = 1
        _Side = 2
    End Enum
    Const cExpYTSCount As Integer = 3 '縦横側面


    Dim _tbl縦横展開(cExpYTSCount - 1) As tbl縦横展開DataTable 'New時に作成、以降は存在が前提

    '初期化
    Public Sub Clear()
        p_b有効 = False
        p_sメッセージ = Nothing

        _b内側区分 = False
        _d横_目標 = -1
        _d縦_目標 = -1
        _d高さ_目標 = -1
        _I基本のひも幅 = -1
        _d基本のひも幅 = 0

        _dコマの寸法 = -1
        _dコマの要尺 = -1
        _dコマベース寸法 = -1
        _dコマベース要尺 = -1

        _dコマの寸法_対角 = -1
        _dコマベース寸法_対角 = -1

        _i横のコマ数 = -1
        _i縦のコマ数 = -1
        _i高さのコマ数 = -1
        _d高さのコマ数 = -1
        _i折り返しコマ数 = -1
        _dコマ間のすき間 = 0
        _dひも長加算_縦横端 = 0
        _dひも長加算_側面 = 0

        _b縦横側面を展開する = False
        _b斜め立ち上げ = False
        _bコマ上縦ひも左側 = False

        _d縁の高さ = 0
        _d縁の垂直ひも長 = 0
        _d縁の厚さ = 0

        p_dマイひも長係数 = My.Settings.MySafetyFactor

        For i As Integer = 0 To cExpYTSCount - 1
            _tbl縦横展開(i).Clear()
        Next
    End Sub

    Function SetBandName(ByVal bandtypename As String) As Boolean
        '同時設定値
        p_dマイひも長係数 = My.Settings.MySafetyFactor

        If _clsBandTypeGauge IsNot Nothing Then
            _clsBandTypeGauge = Nothing
        End If
        _clsBandTypeGauge = New clsBandTypeGauge(g_clsMasterTables, bandtypename)
        If Not _clsBandTypeGauge.IsValidValues(p_sメッセージ) Then
            p_b有効 = False
            Return False
        End If
        Return True
    End Function

#Region "プロパティ値"
    '* 外部参照

    ReadOnly Property p_d縁の高さ As Double
        Get
            Return _d縁の高さ
        End Get
    End Property

    ReadOnly Property p_dコマの寸法 As Double
        Get
            Return _dコマの寸法
        End Get
    End Property

    ReadOnly Property p_b斜め立ち上げ As Boolean
        Get
            Return _b斜め立ち上げ
        End Get
    End Property

    '* 縦横/斜めで切替

    ReadOnly Property p_i横ひもの本数 As Integer
        Get
            If _b斜め立ち上げ Then
                Return p_iひもの本数
            Else
                Return _i縦のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_i縦ひもの本数 As Integer
        Get
            If _b斜め立ち上げ Then
                Return p_iひもの本数
            Else
                Return _i横のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_i編みひもの本数 As Integer
        Get
            If _b斜め立ち上げ Then
                Return 0
            Else
                Return _i高さのコマ数 + _i折り返しコマ数
            End If
        End Get
    End Property


    Public ReadOnly Property p_i垂直ひも数 As Integer
        Get
            Return 2 * (p_i横ひもの本数 + p_i縦ひもの本数)
        End Get
    End Property

    ReadOnly Property p_dコマベース_計算 As Double
        Get
            If _b斜め立ち上げ Then
                Return _dコマベース寸法_対角
            Else
                Return _dコマベース寸法
            End If
        End Get
    End Property

    ReadOnly Property p_dコマベース_横 As Double
        Get
            If _b斜め立ち上げ Then
                Return _dコマベース寸法_対角 * _i横のコマ数
            Else
                Return _dコマベース寸法 * _i横のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_dコマベース_縦 As Double
        Get
            If _b斜め立ち上げ Then
                Return _dコマベース寸法_対角 * _i縦のコマ数
            Else
                Return _dコマベース寸法 * _i縦のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_dコマベース_高さ As Double
        Get
            If _b斜め立ち上げ Then
                Return _dコマベース寸法_対角 * _d高さのコマ数 '0.5あり
            Else
                Return _dコマベース寸法 * _i高さのコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_dコマベース_周 As Double
        Get
            Return 2 * (p_dコマベース_横 + p_dコマベース_縦)
        End Get
    End Property

    ReadOnly Property p_i位置番号(ByVal iひも番号 As Integer, ByVal iひも本数 As Integer) As Integer
        Get
            If _b斜め立ち上げ Then
                'iひも本数=p_i横ひもの本数=p_i縦ひもの本数=p_iひもの本数
                If iひも番号 < 1 Then
                    Return -9999    'ないはず
                ElseIf iひも本数 < iひも番号 Then
                    Return 9999 'ないはず
                ElseIf iひも番号 <= p_i縦横コマ数の小さい方 Then
                    Return iひも番号 - p_i縦横コマ数の小さい方 - 1
                ElseIf iひも番号 <= (p_i縦横コマ数の小さい方 + p_i縦横コマ数の差) Then
                    Return 0
                Else
                    Return iひも番号 - (p_i縦横コマ数の小さい方 + p_i縦横コマ数の差)
                End If

            Else
                Dim pos As Integer = -(iひも本数 \ 2) + iひも番号 - 1
                If 0 <= pos AndAlso iひも本数 Mod 2 = 0 Then
                    pos += 1
                End If
                Return pos
            End If
        End Get
    End Property

    'iひも本数: 縦横時は逆(コマ数)・斜め時はいずれも同じ(同数)
    ReadOnly Property p_i底のコマ数(ByVal iひも番号 As Integer, ByVal iひも本数 As Integer) As Integer
        Get
            If _b斜め立ち上げ Then
                If iひも番号 < 1 OrElse iひも本数 < iひも番号 Then
                    Return 0    'ないはず
                End If

                '両端は1/2ずつで合わせて1とします
                If iひも番号 <= p_i縦横コマ数の小さい方 Then
                    Return iひも番号 * 2 - 1
                ElseIf iひも番号 <= (p_i縦横コマ数の小さい方 + p_i縦横コマ数の差) Then
                    Return p_i縦横コマ数の小さい方 * 2
                Else
                    Return (iひも本数 - iひも番号) * 2 + 1
                End If
            Else
                'コマ数
                Return iひも本数
            End If
        End Get
    End Property

    '両側面のコマ数の計(片側は0.5もありますが、両側合わせると整数)
    ReadOnly Property p_i側面のコマ数計() As Integer
        Get
            If _b斜め立ち上げ Then
                If p_i側面の切捨コマ数 = 0 Then
                    Return 1
                Else
                    Return (_d高さのコマ数 + _i折り返しコマ数) * 4 - 1
                End If
            Else
                Return 2 * p_i編みひもの本数
            End If
        End Get
    End Property


    '* 斜めでのみ使用
    ReadOnly Property p_i側面の切捨コマ数 As Integer
        Get
            Return CInt(Math.Floor(_d高さのコマ数)) + _i折り返しコマ数
        End Get
    End Property

    ReadOnly Property p_b側面半コマ As Boolean
        Get
            Dim frac As Double = (_d高さのコマ数 + _i折り返しコマ数) - p_i側面の切捨コマ数
            Return 0.3 < frac AndAlso frac < 0.7
        End Get
    End Property

    '配置の形状
    ReadOnly Property p_b横のコマ数が縦以上 As Boolean   'Trueの時右上がり, 縦横同じもtrue
        Get
            Return _i縦のコマ数 <= _i横のコマ数
        End Get
    End Property

    ReadOnly Property p_i縦横コマ数の差 As Integer  '縦横同じならゼロ
        Get
            If _i縦のコマ数 < _i横のコマ数 Then
                Return _i横のコマ数 - _i縦のコマ数
            Else
                Return _i縦のコマ数 - _i横のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_i縦横コマ数の小さい方 As Integer '縦横同じならそのコマ数
        Get
            If _i縦のコマ数 < _i横のコマ数 Then
                Return _i縦のコマ数
            Else
                Return _i横のコマ数
            End If
        End Get
    End Property

    ReadOnly Property p_i縦横コマ数の大きい方 As Integer '縦横同じならそのコマ数
        Get
            If _i横のコマ数 < _i縦のコマ数 Then
                Return _i縦のコマ数
            Else
                Return _i横のコマ数
            End If
        End Get
    End Property


    'ひも数として縦横同じに扱う
    ReadOnly Property p_iひもの本数 As Integer
        Get
            Return _i横のコマ数 + _i縦のコマ数
        End Get
    End Property



#Region "結果表示・参照のみ(長さ計算やイメージ生成には使わない)"

    ReadOnly Property p_sコマの寸法 As String
        Get
            If 0 < _dコマの寸法 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマの寸法)
            End If
            Return ""
        End Get
    End Property
    ReadOnly Property p_sコマの寸法_対角 As String
        Get
            If 0 < _dコマの寸法 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマの寸法_対角)
            End If
            Return ""
        End Get
    End Property

    ReadOnly Property p_sコマの要尺 As String
        Get
            If 0 < _dコマの寸法 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマの要尺)
            End If
            Return ""
        End Get
    End Property

    ReadOnly Property p_sコマベース寸法 As String
        Get
            If 0 < _dコマベース寸法 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマベース寸法)
            End If
            Return ""
        End Get
    End Property
    ReadOnly Property p_sコマベース寸法_対角 As String
        Get
            If 0 < _dコマベース寸法 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマベース寸法_対角)
            End If
            Return ""
        End Get
    End Property

    ReadOnly Property p_sコマベース要尺 As String
        Get
            If 0 < _dコマベース要尺 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(_dコマベース要尺)
            End If
            Return ""
        End Get
    End Property

    ReadOnly Property p_d四つ畳み編みの厚さ As Double
        Get
            Return g_clsSelectBasics.p_row選択中バンドの種類.Value("f_d底の厚さ")
        End Get
    End Property

    ReadOnly Property p_d折り返しの厚さ As Double
        Get
            Return 2 * p_d四つ畳み編みの厚さ
        End Get
    End Property

    ReadOnly Property p_d厚さ As Double
        Get
            Dim d As Double = 0
            If 0 < _i折り返しコマ数 Then
                d = p_d折り返しの厚さ
            Else
                d = p_d四つ畳み編みの厚さ
            End If
            If d < _d縁の厚さ Then
                Return _d縁の厚さ
            Else
                Return d
            End If
        End Get
    End Property

    ReadOnly Property p_d縁厚さプラス_横 As Double
        Get
            If p_dコマベース_横 < 0 Then
                Return 0
            End If
            Return p_dコマベース_横 + p_d厚さ '外側には1/2,その2倍
        End Get
    End Property

    ReadOnly Property p_d縁厚さプラス_縦 As Double
        Get
            If p_dコマベース_縦 < 0 Then
                Return 0
            End If
            Return p_dコマベース_縦 + p_d厚さ '外側には1/2,その2倍
        End Get
    End Property

    ReadOnly Property p_d縁厚さプラス_高さ As Double
        Get
            If p_dコマベース_高さ < 0 Then
                Return 0
            End If
            Return p_dコマベース_高さ + _d縁の高さ + p_d四つ畳み編みの厚さ
        End Get
    End Property

    ReadOnly Property p_d縁厚さプラス_周 As Double
        Get
            If p_d縁厚さプラス_横 < 0 OrElse p_d縁厚さプラス_縦 < 0 Then
                Return 0
            End If
            Return 2 * (p_d縁厚さプラス_横 + p_d縁厚さプラス_縦)
        End Get
    End Property

    '表示文字列
    Public ReadOnly Property p_sコマベース_横 As String
        Get
            If 0 <= p_dコマベース_横 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_dコマベース_横)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_sコマベース_縦 As String
        Get
            If 0 <= p_dコマベース_縦 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_dコマベース_縦)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_sコマベース_高さ As String
        Get
            If 0 <= p_dコマベース_高さ Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_dコマベース_高さ)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_sコマベース_周 As String
        Get
            If 0 < p_dコマベース_周 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_dコマベース_周)
            End If
            Return ""
        End Get
    End Property

    Public ReadOnly Property p_s縁厚さプラス_横 As String
        Get
            If 0 < p_d縁厚さプラス_横 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_d縁厚さプラス_横)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_s縁厚さプラス_縦 As String
        Get
            If 0 < p_d縁厚さプラス_縦 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_d縁厚さプラス_縦)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_s縁厚さプラス_高さ As String
        Get
            If 0 <= p_d縁厚さプラス_高さ Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_d縁厚さプラス_高さ)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_s縁厚さプラス_周 As String
        Get
            If 0 < p_d縁厚さプラス_周 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_d縁厚さプラス_周)
            End If
            Return ""
        End Get
    End Property


    '計算寸法と目標寸法の差(コマベースの差)
    Public ReadOnly Property p_s横寸法の差 As String
        Get
            If 0 < p_dコマベース_横 AndAlso 0 < _d横_目標 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.TextWithUnit(p_dコマベース_横 - _d横_目標, True)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_s縦寸法の差 As String
        Get
            If 0 < p_dコマベース_縦 AndAlso 0 < _d縦_目標 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.TextWithUnit(p_dコマベース_縦 - _d縦_目標, True)
            End If
            Return ""
        End Get
    End Property
    Public ReadOnly Property p_s高さ寸法の差 As String
        Get
            If 0 < p_dコマベース_高さ AndAlso 0 < _d高さ_目標 Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.TextWithUnit(p_dコマベース_高さ - _d高さ_目標, True)
            End If
            Return ""
        End Get
    End Property


    Public ReadOnly Property p_s厚さ As String
        Get
            If 0 < p_d厚さ Then
                Return g_clsSelectBasics.p_unit設定時の寸法単位.Text(p_d厚さ)
            End If
            Return ""
        End Get
    End Property

    '追加品の参照値 #63
    Function getAddPartsRefValues() As Double()
        Dim values(12) As Double
        values(0) = 1 'すべて有効

        '(コマ寸法ベース)横・縦・高さ・周
        values(1) = p_dコマベース_横 'p_sコマベース_横
        values(2) = p_dコマベース_縦 'p_sコマベース_縦
        values(3) = p_dコマベース_高さ 'p_sコマベース_高さ
        values(4) = p_dコマベース_周 'p_sコマベース_周
        '(縁・厚さプラス)横・縦・高さ・周
        values(5) = p_d縁厚さプラス_横 'p_s縁厚さプラス_横
        values(6) = p_d縁厚さプラス_縦 'p_s縁厚さプラス_縦
        values(7) = p_d縁厚さプラス_高さ 'p_s縁厚さプラス_高さ
        values(8) = p_d縁厚さプラス_周 'p_s縁厚さプラス_周
        '目標寸法/横・縦・高さ・基本のひも幅
        values(9) = _d横_目標 '目標寸法/横
        values(10) = _d縦_目標 '目標寸法/縦
        values(11) = _d高さ_目標 '目標寸法/高さ
        values(12) = g_clsSelectBasics.p_d指定本幅(_I基本のひも幅) '基本のひも幅

        Return values
    End Function
#End Region

    'データ内容
    Public Function dump() As String
        Dim sb As New System.Text.StringBuilder
        sb.AppendFormat("Properties Of {0} ({1})", Me.GetType.Name, IIf(p_b有効, "Valid", "InValid")).AppendLine()

        'プロパティ値
        Const flgs As BindingFlags = BindingFlags.Public Or BindingFlags.NonPublic Or BindingFlags.Instance Or BindingFlags.Static Or BindingFlags.GetField Or BindingFlags.GetProperty Or BindingFlags.DeclaredOnly
        Dim members As MemberInfo() = Me.GetType.GetMembers(flgs)
        For Each mem In members
            If mem.MemberType = MemberTypes.Property Then
                Try
                    sb.AppendFormat(" *{0} = '{1}'", mem.Name, (Me.GetType.InvokeMember(mem.Name, flgs, Nothing, Me, Nothing))).AppendLine()
                Catch ex As Exception
                    sb.AppendFormat(" *Exception!! {0} - {1}", mem.Name, ex.Message).AppendLine()
                End Try
            Else
                'Debug.Print(" {0} - {1}", mem.MemberType, mem.Name)
            End If
        Next

        Return sb.ToString
    End Function

    Public Overrides Function ToString() As String
        Dim sb As New System.Text.StringBuilder
        sb.AppendFormat("{0}({1}){2}", Me.GetType.Name, IIf(p_b有効, "Valid", "InValid"), p_sメッセージ).AppendLine()
        sb.AppendFormat("Target:({0},{1},{2}) Lane({3})", _d横_目標, _d縦_目標, _d高さ_目標, _I基本のひも幅).AppendLine()
        sb.AppendFormat("Unit: band({0}/{1}) square({2}/{3})", _dコマの寸法, _dコマの要尺, _dコマベース寸法, _dコマベース要尺).AppendLine()
        sb.AppendFormat("Piece: W({0},{1}) D({2},{3}) H({4},{5}) ", _i横のコマ数, p_dコマベース_横, _i縦のコマ数, p_dコマベース_縦, _i高さのコマ数, p_dコマベース_高さ).AppendLine()
        sb.AppendFormat("Edge:H({0}) VerticalLength({1}) Thickness({2})", _d縁の高さ, _d縁の垂直ひも長, _d縁の厚さ).AppendLine()
        Return sb.ToString
    End Function

#End Region


    '参照値
    Friend _Data As clsDataTables
    Friend _frmMain As frmMain



    Sub New(ByVal data As clsDataTables, ByVal frm As frmMain)
        _Data = data
        _frmMain = frm

        '最初に作っておく。以降は存在が前提
        For i As Integer = 0 To cExpYTSCount - 1
            _tbl縦横展開(i) = New tbl縦横展開DataTable
        Next

        Clear()
    End Sub

    Function CalcSize(ByVal category As CalcCategory, ByVal ctr As Object, ByVal key As Object) As Boolean
        g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "CalcSize {0} {1} {2}", category, ctr, key)

        Dim ret As Boolean = True
        Select Case category
            Case CalcCategory.NewData, CalcCategory.BsMaster
                'データ変更/基本値/マスター/バンド選択
                Clear()
                ret = ret And set_目標寸法(False)
                ret = ret And set_コマ数()
                ret = ret And set_寸法と要尺()
                ret = ret And calc_側面(category, Nothing, Nothing)
                If ret Then
                    p_sメッセージ = _frmMain.editAddParts.SetRefValueAndCheckError(_Data, getAddPartsRefValues)
                    If Not String.IsNullOrEmpty(p_sメッセージ) Then
                        ret = False
                    End If
                End If

            Case CalcCategory.Target    '目標寸法
                ret = set_目標寸法(False)
                ret = ret And set_寸法と要尺()

            Case CalcCategory.BandWidth    '基本のひも幅
                ret = set_目標寸法(False)
                ret = ret And set_コマ数()
                ret = ret And set_寸法と要尺()

            Case CalcCategory.Knot 'コマ数・コマ間のすき間
                ret = ret And set_コマ数()
                ret = ret And set_寸法と要尺()

            Case CalcCategory.Edge  '側面レコード
                Dim row As tbl側面Row = CType(ctr, tbl側面Row)
                ret = ret And calc_側面(category, row, key)

            Case CalcCategory.Expand '縦横展開
                ret = ret And set_コマ数()
                ret = ret And calc_側面(category, Nothing, Nothing)

            Case CalcCategory.Options  '追加品
                'エラーメッセージ通知
                p_sメッセージ = ctr
                If Not String.IsNullOrEmpty(p_sメッセージ) Then
                    ret = False
                End If
                '(追加品は計算寸法変更なし)

            Case CalcCategory.SideFolding    '立ち上げ方法(縦横/斜め)
                ret = ret And set_コマ数()
                ret = ret And calc_側面(category, Nothing, Nothing)
                If ret Then
                    p_sメッセージ = _frmMain.editAddParts.SetRefValueAndCheckError(_Data, getAddPartsRefValues)
                    If Not String.IsNullOrEmpty(p_sメッセージ) Then
                        ret = False
                    End If
                End If

            Case CalcCategory.Expand_Yoko  '横ひも展開のセル編集
                Dim row As tbl縦横展開Row = CType(ctr, tbl縦横展開Row)
                ret = ret And adjust_ひも(row, key)

            Case CalcCategory.Expand_Tate  '縦ひも展開のセル編集
                Dim row As tbl縦横展開Row = CType(ctr, tbl縦横展開Row)
                ret = ret And adjust_ひも(row, key)


            Case CalcCategory.FixLength '相互参照値のFix(1Pass値は得られている前提)
                If ret Then
                    p_sメッセージ = _frmMain.editAddParts.SetRefValueAndCheckError(_Data, getAddPartsRefValues)
                    If Not String.IsNullOrEmpty(p_sメッセージ) Then
                        ret = False
                    End If
                End If

            Case Else
                '未定義のカテゴリー'{0}'が参照されました。
                p_sメッセージ = String.Format(My.Resources.CalcNoDefCategory, category)
                ret = False

        End Select

        p_b有効 = ret
        Return ret
    End Function


#Region "設定値の取得"

    '目標寸法の取得
    Private Function set_目標寸法(ByVal needTarget As Boolean) As Boolean

        With _Data.p_row目標寸法
            _b内側区分 = .Value("f_b内側区分")

            _d横_目標 = .Value("f_d横寸法")
            _d縦_目標 = .Value("f_d縦寸法")
            _d高さ_目標 = .Value("f_d高さ寸法")

            _I基本のひも幅 = .Value("f_i基本のひも幅")
            _d基本のひも幅 = g_clsSelectBasics.p_d指定本幅(_I基本のひも幅)
        End With

        If Not isValidTarget(needTarget) Then
            Return False
        End If

        Return True
    End Function

    'コマ数の取得
    'IN: _I基本のひも幅(チェック時)
    Function set_コマ数() As Boolean

        With _Data.p_row底_縦横
            _i横のコマ数 = .Value("f_i横の四角数")
            _i縦のコマ数 = .Value("f_i縦の四角数")
            _i高さのコマ数 = .Value("f_i高さのコマ数")
            _i折り返しコマ数 = .Value("f_i折り返しコマ数")
            _dコマ間のすき間 = _Data.p_row底_縦横.Value("f_dひも間のすき間")
            _dひも長加算_縦横端 = .Value("f_dひも長加算")
            _dひも長加算_側面 = .Value("f_dひも長加算_側面")
            _b縦横側面を展開する = .Value("f_b展開区分")

            Select Case _Data.p_row底_縦横.Value("f_iコマ上側の縦ひも")
                Case enumコマ上側の縦ひも.i_どちらでも
                    _bコマ上縦ひも左側 = My.Settings.IsKnotLeft
                Case enumコマ上側の縦ひも.i_左側
                    _bコマ上縦ひも左側 = True
                Case enumコマ上側の縦ひも.i_右側
                    _bコマ上縦ひも左側 = False
            End Select

            If .Value("f_i織りタイプ") = enum立ち上げタイプ.i_斜め Then
                _b斜め立ち上げ = True
                _d高さのコマ数 = .Value("f_d高さの四角数")
            Else
                _b斜め立ち上げ = False
            End If

        End With

        Return IsValidInput()
    End Function

    Function set_寸法と要尺() As Boolean

        If _clsBandTypeGauge Is Nothing Then
            'バンドの種類が正しく設定されていません。
            p_sメッセージ = clsBandTypeGauge.p_sErrKnotBandType
            Return False
        End If
        If Not _clsBandTypeGauge.IsValidValues(p_sメッセージ) Then
            Return False
        End If

        _dコマの寸法 = _clsBandTypeGauge.Getコマ寸法値(_I基本のひも幅)
        _dコマの要尺 = _clsBandTypeGauge.Getコマ要尺値(_I基本のひも幅)
        _dコマベース寸法 = _dコマの寸法 + _dコマ間のすき間
        _dコマベース要尺 = _dコマの要尺 + _dコマ間のすき間
        _dコマの寸法_対角 = _dコマの寸法 * ROOT2
        _dコマベース寸法_対角 = _dコマベース寸法 * ROOT2

        Return True
    End Function

#End Region

#Region "概算"

    '真ん中の位置
    Public Shared Function KnotsCenter(ByVal pieces As Integer) As Integer
        If pieces Mod 2 = 0 Then
            '偶数
            Return (pieces \ 2)
        Else
            '奇数
            Return (pieces \ 2) + 1
        End If
    End Function

    '有効な目標寸法がある
    Public Function isValidTarget(ByVal needTarget As Boolean) As Boolean
        If needTarget Then
            If _d横_目標 <= 0 AndAlso _d縦_目標 <= 0 AndAlso _d高さ_目標 <= 0 Then
                '目標とする縦寸法・横寸法・高さ寸法を設定してください。
                p_sメッセージ = My.Resources.CalcNoTargetSet
                Return False
            End If
        End If
        '常に必要
        If _I基本のひも幅 <= 0 Then
            '基本のひも幅を設定してください。
            p_sメッセージ = My.Resources.CalcNoBaseBandSet
            Return False
        End If

        Return True
    End Function

    '有効な入力がある
    Public Function IsValidInput() As Boolean

        If _i横のコマ数 < 0 OrElse _i縦のコマ数 < 0 OrElse _i高さのコマ数 < 0 Then
            '横のコマ数・縦のコマ数・高さのコマ数をセットしてください。
            p_sメッセージ = My.Resources.CalcNoPieceCountSet
            Return False
        End If
        If _I基本のひも幅 <= 0 Then
            '基本のひも幅を設定してください。
            p_sメッセージ = My.Resources.CalcNoBaseBandSet
            Return False
        End If

        Dim nonzero_count As Integer = 0
        If 0 < _i横のコマ数 Then
            nonzero_count += 1
        End If
        If 0 < _i縦のコマ数 Then
            nonzero_count += 1
        End If
        If 0 < _i高さのコマ数 Then
            nonzero_count += 1
        End If
        If nonzero_count < 2 Then
            '横のコマ数・縦のコマ数・高さのコマ数をセットしてください。
            p_sメッセージ = My.Resources.CalcNoPieceCountSet
            Return False
        End If
        Return True
    End Function


    '目標寸法→底_縦横(チェックと確認)
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="message">確認メッセージ</param>
    ''' <returns></returns>
    Public Function CheckTarget(ByRef message As String) As Boolean
        If Not isCalcable() Then
            Return False
        End If

        If Not IsValidInput() Then
            message = Nothing
            Return True
        End If
        '有効な入力がある場合

        '概算不要か？
        If isNear(p_dコマベース_横, _d横_目標) _
            AndAlso isNear(p_dコマベース_縦, _d縦_目標) _
            AndAlso isNear(p_dコマベース_高さ, _d高さ_目標) Then
            'ほぼ目標のサイズになっています。やり直す場合はリセットしてください。
            p_sメッセージ = My.Resources.CalcNoMoreChange
            Return False
        End If

        '目標に基づき横・縦・高さのコマ数を再計算します。よろしいですか？
        message = My.Resources.CalcConfirmRecalc

        Return True
    End Function

    Public Function CalcTarget() As Boolean
        If Not isCalcable() Then
            Return False
        End If
        Return calc_Target()
    End Function

    Private Function isCalcable() As Boolean
        If Not set_目標寸法(True) Then
            Return False
        End If

        Return True
    End Function

    Private Function isNear(ByVal d1 As Double, ByVal d2 As Double) As Boolean
        If d1 < 0 OrElse d2 < 0 Then
            Return False
        End If
        Dim diff As Double = IIf(d1 < d2, d2 - d1, d1 - d2)
        Return diff < g_clsSelectBasics.p_lenバンド幅.Value
    End Function

    '目標寸法→横・縦・高さのコマ数
    Private Function calc_Target() As Boolean
        If _dコマベース寸法 <= 0 Then
            Return False
        End If

        Dim ret As Boolean = True
        '_Data.p_row底_縦横.Value("f_b展開区分") = False 現状、幅は変更不可のため
        ret = ret And calc_Target_横()
        ret = ret And calc_Target_縦()
        ret = ret And calc_Target_高さ()
        Return ret
    End Function

    '横寸法から横のコマ数
    Private Function calc_Target_横() As Boolean
        Dim i横の四角数 As Integer = Int(_d横_目標 / p_dコマベース_計算)
        If Not _b内側区分 Then
            Do While i横の四角数 * p_dコマベース_計算 < _d横_目標
                i横の四角数 += 1
            Loop
        End If
        If i横の四角数 = 0 Then
            i横の四角数 = 1
        End If

        _Data.p_row底_縦横.Value("f_i横の四角数") = i横の四角数
        _Data.p_row底_縦横.Value("f_i左から何番目") = KnotsCenter(i横の四角数)

        Return True
    End Function

    '縦寸法から縦のコマ数
    Private Function calc_Target_縦()
        Dim i縦の四角数 As Integer = Int(_d縦_目標 / p_dコマベース_計算)
        If Not _b内側区分 Then
            Do While i縦の四角数 * p_dコマベース_計算 < _d縦_目標
                i縦の四角数 += 1
            Loop
        End If
        If i縦の四角数 = 0 Then
            i縦の四角数 = 1
        End If

        _Data.p_row底_縦横.Value("f_i縦の四角数") = i縦の四角数
        _Data.p_row底_縦横.Value("f_i上から何番目") = KnotsCenter(i縦の四角数)

        Return True
    End Function

    '高さ寸法から高さのコマ数
    Private Function calc_Target_高さ()
        Dim i高さのコマ数 As Integer = Int(_d高さ_目標 / p_dコマベース_計算)
        Dim d高さのコマ数 As Double = i高さのコマ数 '#118
        If _b内側区分 Then
            If _b斜め立ち上げ AndAlso (d高さのコマ数 + 0.5) * p_dコマベース_計算 <= _d高さ_目標 Then
                d高さのコマ数 += 0.5
            End If
        Else
            Do While i高さのコマ数 * p_dコマベース_計算 < _d高さ_目標
                i高さのコマ数 += 1
                d高さのコマ数 = i高さのコマ数
            Loop
            If _b斜め立ち上げ AndAlso _d高さ_目標 <= (d高さのコマ数 - 0.5) * p_dコマベース_計算 Then
                d高さのコマ数 -= 0.5
            End If
        End If
        If i高さのコマ数 = 0 Then
            i高さのコマ数 = 1
        End If
        If d高さのコマ数 = 0 Then
            d高さのコマ数 = 0.5
        End If

        _Data.p_row底_縦横.Value("f_i高さのコマ数") = i高さのコマ数
        _Data.p_row底_縦横.Value("f_d高さの四角数") = d高さのコマ数
        _Data.p_row底_縦横.Value("f_i折り返しコマ数") = 0

        Return True
    End Function



#End Region

#Region "側面と縁"
    Friend Const cIdxHeight As Integer = 1
    Friend Const cIdxFolding As Integer = 2

    '高さのコマ数+折り返しのコマ数をレコード化　
    Function adjust_側面() As Boolean

        Dim table As tbl側面DataTable = _Data.p_tbl側面
        Dim row As tbl側面Row

        If 0 < _i高さのコマ数 AndAlso Not _b斜め立ち上げ Then
            For i As Integer = 1 To _i高さのコマ数
                row = clsDataTables.NumberSubRecord(table, cIdxHeight, i)
                If i = 1 OrElse _b縦横側面を展開する Then
                    If row Is Nothing Then
                        row = table.Newtbl側面Row
                        row.f_i番号 = cIdxHeight
                        row.f_iひも番号 = i
                        table.Rows.Add(row)
                    End If
                    row.f_s編みかた名 = text四つ畳み編み()
                    row.f_s編みひも名 = text高さのコマ()
                    If _b縦横側面を展開する Then
                        row.f_iひも本数 = 1
                    Else
                        row.f_iひも本数 = _i高さのコマ数
                    End If
                    row.f_i何本幅 = _I基本のひも幅
                    row.f_d高さ = _dコマベース寸法
                    row.f_d垂直ひも長 = _dコマベース要尺
                    row.f_d周長 = p_dコマベース_周
                    row.f_dひも長 = p_i垂直ひも数 * _dコマベース要尺 + _dひも長加算_側面
                    row.f_d厚さ = p_d四つ畳み編みの厚さ
                    row.f_b集計対象外区分 = False
                    '非表示
                    row.f_i周数 = 1
                    row.f_i段数 = p_i垂直ひも数 'コマ数
                Else
                    If row IsNot Nothing Then
                        table.Rows.Remove(row)
                    End If
                End If
            Next

            '以降はあれば削除
            Dim submax As Integer = clsDataTables.NumberSubMax(table, cIdxHeight)
            For i As Integer = _i高さのコマ数 + 1 To submax
                row = clsDataTables.NumberSubRecord(table, cIdxHeight, i)
                If row IsNot Nothing Then
                    table.Rows.Remove(row)
                End If
            Next

        Else
            RemoveNumberFromTable(table, cIdxHeight)
        End If

        If 0 < _i折り返しコマ数 AndAlso Not _b斜め立ち上げ Then
            For i As Integer = 1 To _i折り返しコマ数
                row = clsDataTables.NumberSubRecord(table, cIdxFolding, i)
                If i = 1 OrElse _b縦横側面を展開する Then
                    If row Is Nothing Then
                        row = table.Newtbl側面Row
                        row.f_i番号 = cIdxFolding
                        row.f_iひも番号 = i
                        table.Rows.Add(row)
                    End If
                    row.f_s編みかた名 = text四つ畳み編み()
                    row.f_s編みひも名 = text折り返しのコマ()
                    If _b縦横側面を展開する Then
                        row.f_iひも本数 = 1
                    Else
                        row.f_iひも本数 = _i折り返しコマ数
                    End If
                    row.f_i何本幅 = _I基本のひも幅
                    row.f_d高さ = 0
                    row.f_d垂直ひも長 = _dコマベース要尺
                    row.f_d周長 = p_dコマベース_周
                    row.f_dひも長 = p_i垂直ひも数 * _dコマベース要尺 + _dひも長加算_側面
                    row.f_d厚さ = p_d折り返しの厚さ
                    row.f_b集計対象外区分 = False
                    '非表示
                    row.f_i周数 = 1
                    row.f_i段数 = p_i垂直ひも数 'コマ数
                Else
                    If row IsNot Nothing Then
                        table.Rows.Remove(row)
                    End If
                End If
            Next

            '以降はあれば削除
            Dim submax As Integer = clsDataTables.NumberSubMax(table, cIdxFolding)
            For i As Integer = _i折り返しコマ数 + 1 To submax
                row = clsDataTables.NumberSubRecord(table, cIdxFolding, i)
                If row IsNot Nothing Then
                    table.Rows.Remove(row)
                End If
            Next

        Else
            RemoveNumberFromTable(table, cIdxFolding)
        End If

        '中でマイ係数対応
        Return set側面_連続ひも長()
    End Function

    Function Add側面HeightRow(Optional ByVal iひも番号 As Integer = 1) As tbl側面Row
        Try
            Dim row As tbl側面Row = _Data.p_tbl側面.Newtbl側面Row
            row.f_i番号 = cIdxHeight
            row.f_iひも番号 = iひも番号
            row.f_s編みかた名 = text四つ畳み編み()
            row.f_s編みひも名 = text高さのコマ()
            row.f_iひも本数 = 1
            row.f_i何本幅 = _I基本のひも幅
            row.f_d高さ = _dコマベース寸法
            row.f_d垂直ひも長 = _dコマベース要尺
            row.f_d周長 = p_dコマベース_周
            row.f_dひも長 = p_i垂直ひも数 * _dコマベース要尺 + _dひも長加算_側面
            row.f_d厚さ = p_d四つ畳み編みの厚さ
            _Data.p_tbl側面.Rows.Add(row)
            Return row

        Catch ex As Exception
            g_clsLog.LogException(ex, "clsCalcKnot.Add側面HeightRow")
            Return Nothing
        End Try
    End Function

    Function add_側面_縁(ByVal nameselect As String,
                     ByVal i何本幅 As Integer,
                     ByRef row As tbl側面Row) As Boolean

        Dim table As tbl側面DataTable = _Data.p_tbl側面

        If String.IsNullOrWhiteSpace(nameselect) Then
            '{0}を指定してください。
            p_sメッセージ = String.Format(My.Resources.CalcNoSelect, text編みかた名())
            Return False
        End If
        'tbl編みかたRow
        Dim grpMst As New clsGroupDataRow(g_clsMasterTables.GetPatternRecordGroup(nameselect))
        If Not grpMst.IsValid Then
            '{0}'{1}'は登録されていません。
            p_sメッセージ = String.Format(My.Resources.CalcNoMaster, text編みかた名(), nameselect)
            Return False
        End If

        Dim addNumber As Integer = clsDataTables.cHemNumber
        clsDataTables.RemoveNumberFromTable(table, addNumber)

        'tbl編みかたぶんのレコード
        Dim groupRow As New clsGroupDataRow("f_iひも番号")
        For Each idx As Int16 In grpMst.Keys
            row = table.Newtbl側面Row
            row.f_i番号 = addNumber
            row.f_iひも番号 = idx
            row.f_s編みかた名 = nameselect
            row.f_i周数 = 1

            groupRow.Add(row)
            table.Rows.Add(row)
        Next
        groupRow.SetNameIndexValue("f_s編みひも名", grpMst)
        groupRow.SetNameIndexValue("f_b周連続区分", grpMst)
        groupRow.SetNameIndexValue("f_dひも長加算", grpMst, "f_dひも長加算初期値")
        groupRow.SetNameIndexValue("f_sメモ", grpMst, "f_s備考")
        groupRow.SetNameIndexValue("f_b集計対象外区分", grpMst, "f_b集計対象外区分初期値")

        For Each drow As clsDataRow In groupRow
            Dim mst As New clsOptionDataRow(grpMst.IndexDataRow(drow)) '必ずある
            drow.Value("f_i何本幅") = mst.GetFirstLane(i何本幅)
        Next
        g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "Side Add: {0}", groupRow.ToString)
        Return True
    End Function

    '更新処理が必要なフィールド名
    Shared _fields側面() As String = {"f_i何本幅", "f_b集計対象外区分", "f_dひも長加算"}
    Shared Function IsDataPropertyName側面(ByVal name As String) As Boolean
        Return _fields側面.Contains(name)
    End Function

    'IN:    p_d四角ベース_周
    'OUT:   _d縁の高さ _d縁の垂直ひも長 _d縁の厚さ 
    Private Function calc_側面(ByVal category As CalcCategory, ByVal row As tbl側面Row, ByVal dataPropertyName As String) As Boolean
        Dim ret As Boolean = True
        If category <> CalcCategory.Edge Then
            'マスター変更もしくは派生更新
            ret = ret And adjust_側面()
            ret = ret And recalc_側面()

        Else
            If row IsNot Nothing Then
                '縁/編みひも
                If row.f_i番号 = clsDataTables.cHemNumber Then
                    '縁の追加もしくは更新
                    Dim cond As String = String.Format("f_i番号 = {0}", row.f_i番号)
                    Dim groupRow = New clsGroupDataRow(_Data.p_tbl側面.Select(cond), "f_iひも番号")
                    If dataPropertyName = "f_i周数" Then
                        Dim i周数 As Integer = row.f_i周数
                        groupRow.SetNameValue("f_i周数", i周数)
                    End If
                    ret = ret And set_groupRow側面(groupRow)
                    g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "Side Change: {0}", groupRow.ToString)
                Else
                    '編みひも
                    row.f_b集計対象外区分 = False '念のため
                End If
                set側面_連続ひも長(row)
            Else
                '削除・展開
                ret = ret And adjust_側面()
            End If

        End If
        Dim isHem As String = String.Format("f_i番号 = {0}", cHemNumber)
        '縁の高さの合計
        Dim obj As Object = _Data.p_tbl側面.Compute("SUM(f_d高さ)", isHem)
        If IsDBNull(obj) OrElse obj < 0 Then
            _d縁の高さ = 0
        Else
            _d縁の高さ = obj
        End If

        '縁の垂直ひもの合計
        Dim obj2 As Object = _Data.p_tbl側面.Compute("SUM(f_d垂直ひも長)", isHem)
        If IsDBNull(obj2) OrElse obj2 < 0 Then
            _d縁の垂直ひも長 = 0
        Else
            _d縁の垂直ひも長 = obj2
        End If

        '縁の厚さの最大値
        Dim obj4 As Object = _Data.p_tbl側面.Compute("MAX(f_d厚さ)", isHem)
        If IsDBNull(obj4) OrElse obj4 < 0 Then
            _d縁の厚さ = 0
        Else
            _d縁の厚さ = obj4
        End If

        Return ret
    End Function

    Private Function recalc_側面() As Boolean
        '縁
        Dim cond As String = String.Format("f_i番号 = {0}", clsDataTables.cHemNumber)
        Dim groupRow = New clsGroupDataRow(_Data.p_tbl側面.Select(cond, "f_iひも番号 ASC"), "f_iひも番号")
        Dim ret As Boolean = set_groupRow側面(groupRow)
        '編みひも
        ret = ret And set側面_連続ひも長()
        Return ret
    End Function

    'IN:    p_dコマベース_周    p_i垂直ひも数
    'OUT:   (縁の各計算値)
    '縁のマスタ参照を更新
    Private Function set_groupRow側面(ByVal groupRow As clsGroupDataRow) As Boolean
        If groupRow.Count = 0 Then
            Return True
        End If

        '周数は一致項目
        Dim i周数 As Integer = groupRow.GetNameValue("f_i周数")

        'マスタ参照なし
        For Each drow As clsDataRow In groupRow
            drow.Value("f_d周長") = p_dコマベース_周
        Next

        'tbl編みかたRow
        Dim grpMst As clsGroupDataRow = g_clsMasterTables.GetPatternRecordGroup(groupRow.GetNameValue("f_s編みかた名"))
        If Not grpMst.IsValid Then
            'なし
            groupRow.SetNameValue("f_i段数", DBNull.Value)
            groupRow.SetNameValue("f_d高さ", DBNull.Value)
            groupRow.SetNameValue("f_d高さ比率", DBNull.Value)
            groupRow.SetNameValue("f_i段数", DBNull.Value)
            groupRow.SetNameValue("f_d垂直ひも長", DBNull.Value)
            groupRow.SetNameValue("f_dひも長", DBNull.Value)
            groupRow.SetNameValue("f_iひも本数", DBNull.Value)
            groupRow.SetNameValue("f_d厚さ", DBNull.Value)
            groupRow.SetNameValue("f_bError", True)

            '{0}の番号{1}で設定にない編みかた名'{2}'(ひも番号{3})が参照されています。
            p_sメッセージ = String.Format(My.Resources.CalcNoMasterPattern, text縁の始末(), groupRow.GetNameValue("f_i番号"), groupRow.GetNameValue("f_s編みかた名"), groupRow.GetNameValue("f_iひも番号"))
            Return False

        Else
            Dim ret As Boolean = True
            Dim nひも1何本幅 As Integer = groupRow.GetIndexNameValue(1, "f_i何本幅")
            For Each drow As clsDataRow In groupRow
                Dim mst As clsPatternDataRow = Nothing
                If grpMst.IsExistIndexDataRow(drow) Then
                    mst = New clsPatternDataRow(grpMst.IndexDataRow(drow))
                End If
                If mst IsNot Nothing AndAlso mst.IsValid Then

                    drow.Value("f_d高さ") = i周数 * mst.GetHeight(drow.Value("f_i何本幅"))
                    drow.Value("f_d垂直ひも長") = i周数 * mst.GetBandLength(drow.Value("f_i何本幅"))
                    drow.Value("f_i段数") = i周数 * mst.Value("f_i周あたり段数")
                    drow.Value("f_d厚さ") = mst.Value("f_d厚さ")
                    If drow.Value("f_b周連続区分") Then
                        drow.Value("f_dひも長") = mst.GetContinuoutBandLength(nひも1何本幅, drow.Value("f_d周長"), p_i垂直ひも数, i周数)
                        drow.Value("f_iひも本数") = mst.Value("f_iひも数")
                    Else
                        drow.Value("f_dひも長") = mst.GetBandLength(nひも1何本幅, drow.Value("f_d周長"), p_i垂直ひも数)
                        drow.Value("f_iひも本数") = i周数 * mst.Value("f_iひも数")
                    End If

                Else
                    drow.Value("f_i段数") = DBNull.Value
                    drow.Value("f_d高さ") = DBNull.Value
                    drow.Value("f_d垂直ひも長") = DBNull.Value
                    drow.Value("f_dひも長") = DBNull.Value
                    drow.Value("f_iひも本数") = DBNull.Value
                    drow.Value("f_bError") = True
                    '{0}の番号{1}で設定にない編みかた名'{2}'(ひも番号{3})が参照されています。
                    p_sメッセージ = String.Format(My.Resources.CalcNoMasterPattern, text縁の始末(), drow.Value("f_i番号"), drow.Value("f_s編みかた名"), drow.Value("f_iひも番号"))
                    ret = False

                End If
                drow.Value("f_d高さ比率") = DBNull.Value
            Next
            Return ret
        End If

    End Function

    '追加ボタンによる側面の高さ追加
    'Trueを返すと、高さ/折り返しのコマ数を+1
    Function add_高さ(ByRef currow As tbl側面Row) As Boolean
        Dim table As tbl側面DataTable = _Data.p_tbl側面

        '各1レコードの時
        If Not _b縦横側面を展開する Then
            If currow.f_i番号 = cIdxFolding OrElse currow.f_i番号 = cIdxHeight Then
                currow.f_iひも本数 = currow.f_iひも本数 + 1
            Else
                '_i高さのコマ数をUP
                If _i高さのコマ数 = 0 Then
                    currow = Add側面HeightRow()
                Else
                    Dim row As tbl側面Row = clsDataTables.NumberSubRecord(table, cIdxHeight, 1)
                    If row Is Nothing Then
                        Return False '高さはあるので、レコードもあるはず
                    End If
                    row.f_iひも本数 = row.f_iひも本数 + 1
                    currow = row
                End If
            End If

            _Data.CheckPoint(table)
            Return True 'UPする
        End If

        '複数レコードに展開された状態の時
        If currow.f_i番号 = cIdxHeight OrElse currow.f_i番号 = cIdxFolding Then
            '既存レコードの途中が指定されている

            Dim bandnum As Integer = currow.f_iひも番号 '追加位置(高さ・折り返し)
            Dim cond As String = String.Format("(f_i番号 = {0}) AND (f_iひも番号 >= {1})", currow.f_i番号, bandnum)
            '追加位置のひも番号を空ける
            Dim rows() As tbl側面Row = table.Select(cond, "f_iひも番号 DESC")
            If rows IsNot Nothing AndAlso 0 < rows.Count Then
                For Each row As tbl側面Row In rows
                    row.f_iひも番号 = row.f_iひも番号 + 1
                Next
                _Data.CheckPoint(table)
            End If
            '
            Dim add As tbl側面Row = table.Newtbl側面Row
            add.ItemArray = currow.ItemArray
            add.f_iひも番号 = bandnum
            add.Setf_sメモNull()
            table.Rows.Add(add)
            currow = add
            Return True

        Else
            '縁が選択されているが、高さをUP
            currow = Add側面HeightRow(_i高さのコマ数 + 1)
            Return (currow IsNot Nothing)

        End If

        g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "add_高さ currow={0}", New clsDataRow(currow).ToString)
        Return True
    End Function

    '削除ボタンによる側面の高さ削除
    'Trueを返すと、四角数のタブの高さを-1
    Function del_高さ(ByRef currow As tbl側面Row) As Boolean
        Dim table As tbl側面DataTable = _Data.p_tbl側面

        '各1レコードの時
        If Not _b縦横側面を展開する Then
            'レコードは1点
            If 1 < currow.f_iひも本数 Then
                currow.f_iひも本数 = currow.f_iひも本数 - 1
            ElseIf 1 = currow.f_iひも本数 Then
                currow.Delete()
                currow = Nothing
            Else
                Return False
            End If

            _Data.CheckPoint(table)
            Return True '高さをDOWNする
        End If

        '複数レコードに展開された状態の時
        Dim bandnum As Integer = currow.f_iひも番号 '削除位置
        Dim cond As String = String.Format("(f_i番号 = {0}) AND (f_iひも番号 > {1})", currow.f_i番号, bandnum)
        currow.Delete()
        _Data.CheckPoint(table)

        '削除位置以降のひも番号を詰める
        Dim rows() As tbl側面Row = table.Select(cond, "f_iひも番号 ASC")
        If rows Is Nothing OrElse rows.Count = 0 Then
            Return True '#69 最後なので詰める必要なし
        End If

        currow = Nothing
        For Each row As tbl側面Row In rows
            If currow Is Nothing Then
                currow = row
            End If
            row.f_iひも番号 = bandnum
            bandnum += 1
        Next

        _Data.CheckPoint(table)
        Return True
    End Function


#End Region


#Region "縦横展開"

    '*set横展開DataTable,set縦展開DataTable が呼ばれるたびにセット
    'f_iVal1: 底のコマ数       ※斜めの場合、ひも番号で異なる
    'f_iVal2: 側面のコマ数計   ※両側の合計なので整数
    'f_iVal3:
    'f_iVal4:
    'f_sVal1:
    'f_sVal2:
    'f_d長さ: コマ数 * _dコマベース寸法
    'f_dひも長: コマ数 * _dコマベース要尺 + 2 * (_d縁の垂直ひも長 + _dひも長加算_縦横端)

    '*set縦横_出力ひも長 でセット、画面入力を反映
    'f_dVal1: f_dひも長加算  + _d縁の垂直ひも長 + _dひも長加算_縦横端
    'f_dVal2: f_dひも長加算2 + _d縁の垂直ひも長 + _dひも長加算_縦横端
    'f_dVal3: f_dVal1 * p_dマイひも長係数
    'f_dVal4: f_dVal2 * p_dマイひも長係数
    'f_d出力ひも長: (f_dひも長+f_dひも長加算+f_dひも長加算2) * p_dマイひも長係数


    '横ひもの展開テーブル作成 ※入力値ベース
    'isRefSaved: True=既存情報反映/False=新規作成
    'OUT:   _ImageList横ひも
    Function set横展開DataTable(ByVal isRefSaved As Boolean) As tbl縦横展開DataTable

        Dim tmptable As tbl縦横展開DataTable = _tbl縦横展開(emExp._Yoko)
        tmptable.Clear()

        Dim row As tbl縦横展開Row

        '横置き数分のレコード作成 (色,記号,メモは初期値)
        For idx As Integer = 1 To p_i横ひもの本数
            row = tmptable.Newtbl縦横展開Row

            row.f_iひも種 = enumひも種.i_横
            row.f_i位置番号 = p_i位置番号(idx, p_i横ひもの本数)
            row.f_sひも名 = text横ひも()
            row.f_iひも番号 = idx
            row.f_iVal1 = p_i底のコマ数(idx, p_i縦ひもの本数)
            row.f_iVal2 = p_i側面のコマ数計
            Dim iコマ数 As Integer = row.f_iVal1 + row.f_iVal2
            row.f_d長さ = iコマ数 * _dコマベース寸法
            row.f_dひも長 = iコマ数 * _dコマベース要尺 + 2 * (_d縁の垂直ひも長 + _dひも長加算_縦横端)
            row.f_i何本幅 = _I基本のひも幅
            row.f_dひも長加算 = 0
            row.f_dひも長加算2 = 0
            row.f_d出力ひも長 = row.f_dひも長 '加算ゼロ

            tmptable.Rows.Add(row)
        Next

        '指定があれば既存情報反映
        If isRefSaved Then
            _Data.ToTmpTable(enumひも種.i_横, tmptable) '出力ひも長も加算
        End If
        set縦横_出力ひも長(tmptable)

        'テーブルレコード再生成のため
        _KnotFolderSpace.InValidate()

        Return tmptable
    End Function

    '縦ひもの展開テーブル作成 ※入力値ベース
    'OUT:   _ImageList縦ひも
    Function set縦展開DataTable(ByVal isRefSaved As Boolean) As tbl縦横展開DataTable

        Dim tmptable As tbl縦横展開DataTable = _tbl縦横展開(emExp._Tate)
        tmptable.Clear()

        Dim row As tbl縦横展開Row

        '縦置き数分のレコード作成 (色,記号,メモは初期値)
        For idx As Integer = 1 To p_i縦ひもの本数
            row = tmptable.Newtbl縦横展開Row

            row.f_iひも種 = enumひも種.i_縦
            '先には降順でしたが、他と同様の昇順に変更。画面表示だけ
            row.f_i位置番号 = p_i位置番号(idx, p_i縦ひもの本数)
            row.f_sひも名 = text縦ひも()
            row.f_iひも番号 = idx
            row.f_iVal1 = p_i底のコマ数(idx, p_i横ひもの本数)
            row.f_iVal2 = p_i側面のコマ数計
            Dim iコマ数 As Integer = row.f_iVal1 + row.f_iVal2
            row.f_d長さ = iコマ数 * _dコマベース寸法
            row.f_dひも長 = iコマ数 * _dコマベース要尺 + 2 * (_d縁の垂直ひも長 + _dひも長加算_縦横端)
            row.f_i何本幅 = _I基本のひも幅
            row.f_dひも長加算 = 0
            row.f_dひも長加算2 = 0
            row.f_d出力ひも長 = row.f_dひも長 '加算ゼロ

            tmptable.Rows.Add(row)
        Next

        '指定があれば既存情報反映
        If isRefSaved Then
            _Data.ToTmpTable(enumひも種.i_縦, tmptable) '出力ひも長も加算
        End If
        set縦横_出力ひも長(tmptable)

        'テーブルレコード再生成のため
        _KnotFolderSpace.InValidate()

        Return tmptable
    End Function

    '縦横を展開したtbl縦横展開DataTableのレコードの初期化(なければ作成)
    Function prepare縦横展開DataTable() As Boolean
        Try
            Dim yokotable As tbl縦横展開DataTable = set横展開DataTable(True)
            _Data.FromTmpTable(enumひも種.i_横, yokotable)

            Dim tatetable As tbl縦横展開DataTable = set縦展開DataTable(True)
            _Data.FromTmpTable(enumひも種.i_縦, tatetable)

            Return True
        Catch ex As Exception
            g_clsLog.LogException(ex, "prepare縦横展開DataTable")
            Return False
        End Try
    End Function

    '追加ボタン(縦横側面を展開時のみ)
    Function add_縦横展開(ByVal table As tbl縦横展開DataTable, ByRef currow As tbl縦横展開Row) As Boolean
        If currow Is Nothing OrElse
            ((currow.f_iひも種 <> enumひも種.i_横) AndAlso (currow.f_iひも種 <> enumひも種.i_縦)) Then
            Return False
        End If

        currow = clsDataTables.Insert縦横展開Row(table, currow.f_iひも種, currow.f_iひも番号)
        If currow Is Nothing Then
            Return False
        End If

        _Data.FromTmpTable(currow.f_iひも種, table)
        Return True
    End Function

    '削除ボタン(縦横側面を展開時のみ)
    Function del_縦横展開(ByVal table As tbl縦横展開DataTable, ByRef currow As tbl縦横展開Row) As Boolean
        If currow Is Nothing OrElse
            ((currow.f_iひも種 <> enumひも種.i_横) AndAlso (currow.f_iひも種 <> enumひも種.i_縦)) Then
            Return False
        End If

        currow = clsDataTables.Remove縦横展開Row(table, currow.f_iひも種, currow.f_iひも番号)
        If currow Is Nothing Then
            Return False
        End If

        _Data.FromTmpTable(currow.f_iひも種, table)
        Return True
    End Function

    '指定レコードの出力ひも長を計算
    'IN:.f_d長さ  _dひも間のすき間,_d高さの四角数,_dひも長係数,_dひも長加算,_d縁の垂直ひも長
    'OUT:.f_dひも長,.f_d出力ひも長
    Function adjust_ひも(ByVal row As tbl縦横展開Row, ByVal dataPropertyName As String) As Boolean
        'セル編集操作時
        If String.IsNullOrEmpty(dataPropertyName) OrElse
            Not {"f_dひも長加算", "f_dひも長加算2"}.Contains(dataPropertyName) Then
            Return True
        End If

        '出力ひも長をセット
        set縦横_出力ひも長(row)
        Return True
    End Function


    '*同一長の底編み:縦横展開のひも長加算を計算
    '他の変更は全て反映済の状態で呼出される想定

    '処理可能かチェック、可能ならTrue、不可ならFalseを返す
    Function Check_同一長の底編み() As Boolean
        If p_iひもの本数 < 3 OrElse Not _b縦横側面を展開する OrElse Not _b斜め立ち上げ Then
            '処理に必要な情報がありません。
            p_sメッセージ = String.Format(My.Resources.CalcNoInformation)
            Return False
        End If
        Dim dHalf As Double = p_i縦横コマ数の大きい方 / 2
        If _d高さのコマ数 + _i折り返しコマ数 < dHalf Then
            '底編みを正方形にするには、{0}以上の高さが必要です。
            p_sメッセージ = String.Format(My.Resources.CalcShortSquareBase, dHalf)
            Return False
        End If

        Return True
    End Function

    'コマ単位の加算値(左・上)
    Private Function get_ひも長加算(ByVal selection As EnumSameSelect, ByVal iひも番号 As Integer) As Integer
        Select Case selection
            Case EnumSameSelect.Same_縦横
                If iひも番号 <= _i横のコマ数 Then
                    Return (_i横のコマ数 - iひも番号)
                Else
                    Return (iひも番号 - _i横のコマ数 - 1)
                End If

            Case EnumSameSelect.Same_対角線
                If p_b横のコマ数が縦以上 Then
                    '右上がり
                    If iひも番号 <= _i横のコマ数 Then
                        Return 0
                    Else
                        Return (iひも番号 - _i横のコマ数) * 2 - 1
                    End If

                Else
                    '左上がり
                    If iひも番号 <= _i横のコマ数 Then
                        Return (_i横のコマ数 - iひも番号) * 2 + 1
                    Else
                        Return 0
                    End If

                End If

            Case Else
                Return 0
        End Select
    End Function

    'コマ単位の加算値(右・下)
    Private Function get_ひも長加算2(ByVal selection As EnumSameSelect, ByVal iひも番号 As Integer) As Integer
        Select Case selection
            Case EnumSameSelect.Same_縦横
                If iひも番号 <= _i縦のコマ数 Then
                    Return (_i縦のコマ数 - iひも番号)
                Else
                    Return (iひも番号 - _i縦のコマ数 - 1)
                End If

            Case EnumSameSelect.Same_対角線
                If p_b横のコマ数が縦以上 Then
                    '右上がり
                    If iひも番号 <= _i縦のコマ数 Then
                        Return (_i縦のコマ数 - iひも番号) * 2 + 1
                    Else
                        Return 0
                    End If

                Else
                    '左上がり
                    If iひも番号 <= _i縦のコマ数 Then
                        Return 0
                    Else
                        Return (iひも番号 - _i縦のコマ数) * 2 - 1
                    End If

                End If

            Case Else
                Return 0
        End Select
    End Function

    'ひも長加算値をセットする
    Function Set_同一長の底編み(ByVal selection As EnumSameSelect) As Boolean
        '
        Dim yokotable As tbl縦横展開DataTable = set横展開DataTable(True)
        If yokotable IsNot Nothing AndAlso 0 < yokotable.Count Then
            For Each row As tbl縦横展開Row In yokotable
                row.f_dひも長加算 = get_ひも長加算(selection, row.f_iひも番号) * _dコマベース要尺
                row.f_dひも長加算2 = get_ひも長加算2(selection, row.f_iひも番号) * _dコマベース要尺
            Next
        End If
        _Data.FromTmpTable(enumひも種.i_横, yokotable)
        '
        Dim tatetable As tbl縦横展開DataTable = set縦展開DataTable(True)
        If tatetable IsNot Nothing AndAlso 0 < tatetable.Count Then
            For Each row As tbl縦横展開Row In tatetable
                row.f_dひも長加算 = get_ひも長加算(selection, row.f_iひも番号) * _dコマベース要尺
                row.f_dひも長加算2 = get_ひも長加算2(selection, row.f_iひも番号) * _dコマベース要尺
            Next
        End If
        _Data.FromTmpTable(enumひも種.i_縦, tatetable)

        Return {EnumSameSelect.Same_縦横, EnumSameSelect.Same_対角線}.Contains(selection)
    End Function



#End Region

#Region "開始位置"

    'コマが編まれた箇所は、要尺*マイひも長係数 を消費
    '編まれていない長さ(余裕含む)に対してマイひも長係数 を掛ける
    'マイひも長係数は、コマ寸法を変えずに要尺を可変するためのもの


    '底編み位置のひも長情報
    Private Class CBottomBaseBandInfo
        Private Shared ReadOnly _SideString() As String '定数文字列

        '親クラス
        Dim _parent As clsCalcKnot
        '数値にマイひも長係数を掛けるか
        Dim _isMyValue As Boolean = False


        '各方向の計算値(SideIndex順)
        Dim _knots() As Integer 'コマ数 ※開始位置から外へ
        Dim _addeach() As Double '個別の加算長

        Dim _addsum(cSideIndexEnumCount - 1) As Double '加算合計
        Dim _bandlen(cSideIndexEnumCount - 1) As Double 'ひもの長さ ※開始位置コマのすき間を含まない
        Dim _diff(cSideIndexEnumCount - 1) As Double '差,中央線で参照
        Dim _foldinglen(cSideIndexEnumCount - 1) As Double '折り位置からのひも長
        Dim _foldingdiff(cSideIndexEnumCount - 1) As Double '折り位置前後の差

        '底編み内の位置
        Friend i左から何番目 As Integer
        Friend i上から何番目 As Integer

        Friend row横展開 As tbl縦横展開Row '横バンド
        Friend row縦展開 As tbl縦横展開Row '縦バンド

        '指定位置のコマ
        Dim _currentPosition As SPosition
        Public ReadOnly Property CurrentKoma As CKnotFolder

        ReadOnly Property IsValid As Boolean = False

        Sub New(ByVal parent As clsCalcKnot, ByVal i左 As Integer, ByVal i上 As Integer)
            If i左 <= 0 OrElse i上 <= 0 Then
                Return
            End If

            _parent = parent
            i左から何番目 = i左
            i上から何番目 = i上

            '指定位置のコマ
            _currentPosition = _parent._KnotFolderSpace.BottomBasePosition(i左, i上)
            If Not _currentPosition.IsValid Then
                Return
            End If

            CurrentKoma = _parent._KnotFolderSpace.GetAt(_currentPosition)
            If CurrentKoma Is Nothing OrElse Not CurrentKoma.IsBottomBase OrElse CurrentKoma.BandSetCount() < 2 Then
                Return
            End If
            'CurrentKoma.Knot はコマが描画対象の時のみ生成

            row横展開 = CurrentKoma.m_row縦横展開(emExp._Yoko)
            row縦展開 = CurrentKoma.m_row縦横展開(emExp._Tate)

            '指定位置から外側のコマ数
            _knots = _parent._KnotFolderSpace.getKomaCountEach(_currentPosition)
            If _knots Is Nothing OrElse _knots.Length < cSideIndexEnumCount Then
                Return
            End If
            If knots(0) < 0 OrElse knots(1) < 0 OrElse knots(2) < 0 OrElse knots(3) < 0 OrElse
                (knots(0) = 0 AndAlso knots(1) = 0 AndAlso knots(2) = 0 AndAlso knots(3) = 0) Then
                Return
            End If

            '指定位置のひも長加算
            '_addeach = _parent._KnotFolderSpace.GetStartKomaAdditionalEach()
            _addeach = CurrentKoma.GetAdditionalEach
            If _addeach Is Nothing OrElse _addeach.Length < cSideIndexEnumCount Then
                Return
            End If

            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "BottomBasePoint From Left={0} FromUpper={1}", i左から何番目, i上から何番目)
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, " Koma Count U({0})D({1}) Bottom({2})SideSum({3})", _knots(SideIndexEnum._上側), _knots(SideIndexEnum._下側), row縦展開.f_iVal1, row縦展開.f_iVal2)
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, " Koma Count L({0})R({1}) Bottom({2})SideSum({3})", _knots(SideIndexEnum._左側), _knots(SideIndexEnum._右側), row横展開.f_iVal1, row横展開.f_iVal2)
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, " Additional U({0})D({1}) L({2})R({3})", _addeach(SideIndexEnum._上側), _addeach(SideIndexEnum._下側), _addeach(SideIndexEnum._左側), _addeach(SideIndexEnum._右側))

            _IsValid = True

            'clsCalcKnotの数値で計算
            With _parent

                For i As Integer = 0 To cSideIndexEnumCount - 1
                    _addsum(i) = ._d縁の垂直ひも長 + ._dひも長加算_縦横端 + _addeach(i)
                    _bandlen(i) = _knots(i) * ._dコマベース要尺 + _addsum(i)
                Next

                _diff(SideIndexEnum._上側) = _bandlen(SideIndexEnum._上側) - _bandlen(SideIndexEnum._下側)
                _diff(SideIndexEnum._下側) = -_diff(SideIndexEnum._上側)

                _diff(SideIndexEnum._左側) = _bandlen(SideIndexEnum._左側) - _bandlen(SideIndexEnum._右側)
                _diff(SideIndexEnum._右側) = -_diff(SideIndexEnum._左側)

                For i As Integer = 0 To cSideIndexEnumCount - 1
                    Dim foldingLen As Double = c_foldingRatio * ._dコマの要尺
                    '折り位置からのひも長
                    _foldinglen(i) = _bandlen(i) + foldingLen + (._dコマ間のすき間 / 2)
                    '折り位置前後の差
                    _foldingdiff(i) = _diff(i) - (._dコマの要尺 - 2 * foldingLen)
                Next
            End With

        End Sub

        Shared Sub New()
            '共通の準備を1度だけ行う
            ReDim _SideString(cSideIndexEnumCount - 1)
            _SideString(SideIndexEnum._上側) = My.Resources.CalcOutSideUpper '下
            _SideString(SideIndexEnum._下側) = My.Resources.CalcOutSideLower '上
            _SideString(SideIndexEnum._左側) = My.Resources.CalcOutSideLeft '右
            _SideString(SideIndexEnum._右側) = My.Resources.CalcOutSideRight '左
        End Sub

        'マイひも長係数を掛けた値を返すときTrue
        Sub setMyValue(ByVal ismyvalue As Boolean)
            _isMyValue = ismyvalue AndAlso
                    (0 < _parent.p_dマイひも長係数) AndAlso
                    (_parent.p_dマイひも長係数 <> 1)
        End Sub

        '方向の文字列
        Shared Function getSideString(ByVal i As Integer) As String
            Return _SideString(i)
        End Function

        '反対方向の文字列
        Function getPairSideString(ByVal i As Integer) As String
            If i = SideIndexEnum._上側 Then
                Return _SideString(SideIndexEnum._下側)
            End If
            If i = SideIndexEnum._左側 Then
                Return _SideString(SideIndexEnum._右側)
            End If
            If i = SideIndexEnum._下側 Then
                Return _SideString(SideIndexEnum._上側)
            End If
            If i = SideIndexEnum._右側 Then
                Return _SideString(SideIndexEnum._左側)
            End If
            Return Nothing
        End Function

        'コマの数
        Function knots(ByVal i As Integer) As Integer
            Return _knots(i)
        End Function

        'コマ数分の長さ
        Function getKnotLength(ByVal i As Integer) As Double
            If _isMyValue Then
                Return knots(i) * _parent._dコマベース要尺 * _parent.p_dマイひも長係数
            Else
                Return knots(i) * _parent._dコマベース要尺
            End If
        End Function

        '個別の加算長
        Function getAddEach(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _addeach(i) * _parent.p_dマイひも長係数
            Else
                Return _addeach(i)
            End If
        End Function

        '縁の始末分
        Function getAddHem() As Double
            If _isMyValue Then
                Return _parent._d縁の垂直ひも長 * _parent.p_dマイひも長係数
            Else
                Return _parent._d縁の垂直ひも長
            End If
        End Function

        'ひも長加算(縦横端)
        Function getAddVert() As Double
            If _isMyValue Then
                Return _parent._dひも長加算_縦横端 * _parent.p_dマイひも長係数
            Else
                Return _parent._dひも長加算_縦横端
            End If
        End Function

        '加算長合計
        Function getAddSum(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _addsum(i) * _parent.p_dマイひも長係数
            Else
                Return _addsum(i)
            End If
        End Function

        'コマからのひも長
        Function getBandLength(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _bandlen(i) * _parent.p_dマイひも長係数
            Else
                Return _bandlen(i)
            End If
        End Function

        '反対方向との差
        Function getDiff(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _diff(i) * _parent.p_dマイひも長係数
            Else
                Return _diff(i)
            End If
        End Function

        'コマからのひも長の差の文字列
        Function getDiffString(ByVal i As Integer, ByVal outp As clsOutput) As String
            'コマの{0}より
            Dim str As String = String.Format(My.Resources.CalcOutDiffFrom, getPairSideString(i))
            Dim diff As Double = getDiff(i)
            If mdlUnit.Abs(diff) < g_clsSelectBasics.p_d指定本幅(1) Then
                'コマの{0}と同じ長さ
                Return String.Format(My.Resources.CalcOutKnotSame, getPairSideString(i))

            ElseIf 0 < diff Then
                str += outp.outLengthTextWithUnit(diff)
                '長い
                str += My.Resources.CalcOutLong

            Else 'diff<0 Then
                str += outp.outLengthTextWithUnit(-diff)
                '短い
                str += My.Resources.CalcOutShort

            End If
            Return str

        End Function

        '折り位置からのひも長
        Function getFoldingLength(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _foldinglen(i) * _parent.p_dマイひも長係数
            Else
                Return _foldinglen(i)
            End If
        End Function

        '折り位置前後の差
        Function getDiffFolding(ByVal i As Integer) As Double
            If _isMyValue Then
                Return _foldingdiff(i) * _parent.p_dマイひも長係数
            Else
                Return _foldingdiff(i)
            End If
        End Function

        '折り位置前後の差の文字列
        Function getDiffFoldingString(ByVal i As Integer, ByVal outp As clsOutput) As String
            '手前({0})が奥より
            Dim str As String = String.Format(My.Resources.CalcOutFront, _SideString(i))
            Dim diff As Double = getDiffFolding(i)
            If mdlUnit.Abs(diff) < g_clsSelectBasics.p_d指定本幅(1) Then
                '手前({0})と奥は同じ、真ん中で折る
                Return String.Format(My.Resources.CalcOutFoldingSame, _SideString(i))

            ElseIf 0 < diff Then
                str += outp.outLengthTextWithUnit(diff)
                '長い
                str += My.Resources.CalcOutLong

            Else 'diff<0 Then
                str += outp.outLengthTextWithUnit(-diff)
                '短い
                str += My.Resources.CalcOutShort

            End If
            Return str
        End Function

    End Class

    '開始位置の情報のセット
    Private Function setStartInfo() As CBottomBaseBandInfo
        Dim _i左から何番目 As Integer = _Data.p_row底_縦横.Value("f_i左から何番目")
        Dim _i上から何番目 As Integer = _Data.p_row底_縦横.Value("f_i上から何番目")

        Dim startInfo As New CBottomBaseBandInfo(Me, _i左から何番目, _i上から何番目)
        If startInfo.IsValid Then
            Return startInfo
        Else
            startInfo = Nothing
            Return Nothing
        End If
    End Function
#End Region


#Region "リスト出力"
    '「連続ひも長」フィールドに入力値を加算し係数倍した値をセットする(縁は係数倍しない)
    Private Function set側面_連続ひも長() As Boolean
        For Each row As tbl側面Row In _Data.p_tbl側面.Rows
            set側面_連続ひも長(row)
        Next row

        _Data.p_tbl側面.AcceptChanges()
        Return True
    End Function
    Private Sub set側面_連続ひも長(row As tbl側面Row)
        row.f_d連続ひも長 = (row.f_dひも長 + row.f_dひも長加算)
        If row.f_i番号 <> cHemNumber Then
            row.f_d連続ひも長 = row.f_d連続ひも長 * p_dマイひも長係数
        End If
    End Sub


    '縦横展開DataTableの「出力ひも長」フィールドに入力値を加算し係数倍した値をセットする
    Private Function set縦横_出力ひも長(ByVal tmptable As tbl縦横展開DataTable) As Boolean
        For Each row As tbl縦横展開Row In tmptable
            set縦横_出力ひも長(row)
        Next row
        tmptable.AcceptChanges()
        Return True
    End Function

    Private Sub set縦横_出力ひも長(ByVal row As tbl縦横展開Row)
        'コマが編めなくなるので、マイナスにはさせない
        If row.f_dひも長加算 < 0 Then
            row.f_dひも長加算 = 0
        End If
        If row.f_dひも長加算2 < 0 Then
            row.f_dひも長加算2 = 0
        End If

        'f_dVal1: f_dひも長加算  + _d縁の垂直ひも長 + _dひも長加算_縦横端
        'f_dVal2: f_dひも長加算2 + _d縁の垂直ひも長 + _dひも長加算_縦横端
        'f_dVal3: f_dVal1 * p_dマイひも長係数
        'f_dVal4: f_dVal2 * p_dマイひも長係数
        row.f_dVal1 = row.f_dひも長加算 + _d縁の垂直ひも長 + _dひも長加算_縦横端
        row.f_dVal2 = row.f_dひも長加算2 + _d縁の垂直ひも長 + _dひも長加算_縦横端
        row.f_dVal3 = row.f_dVal1 * p_dマイひも長係数
        row.f_dVal4 = row.f_dVal2 * p_dマイひも長係数

        'f_d出力ひも長: (f_dひも長+f_dひも長加算+f_dひも長加算2) * p_dマイひも長係数
        row.f_d出力ひも長 = (row.f_dひも長 + row.f_dひも長加算 + row.f_dひも長加算2) * p_dマイひも長係数
    End Sub


    'リスト生成
    Public Function CalcOutput(ByVal output As clsOutput) As Boolean
        If output Is Nothing Then
            '処理に必要な情報がありません。
            p_sメッセージ = String.Format(My.Resources.CalcNoInformation)
            Return False
        End If
        If Not CalcSize(CalcCategory.FixLength, Nothing, Nothing) Then
            Return False
        End If

        '出力ひも長(念のため)
        adjust_側面()
        set側面_連続ひも長()

        output.Clear()
        Dim row As tblOutputRow
        Dim order As String

        output.OutBasics(_Data.p_row目標寸法) '空行で終わる

        '底
        row = output.NextNewRow
        If _b斜め立ち上げ Then
            row.f_sカテゴリー = String.Format("{0}({1})", My.Resources.OutputTextBottom, text斜め立ち上げ())
            row.f_sメモ = text対角サイズ() & output.outLengthTextWithUnit(_dコマの寸法_対角)
        Else
            row.f_sカテゴリー = My.Resources.OutputTextBottom
        End If
        row.f_s長さ = g_clsSelectBasics.p_unit出力時の寸法単位.Str
        row.f_sひも長 = g_clsSelectBasics.p_unit出力時の寸法単位.Str
        '
        If 0 < _dコマ間のすき間 Then
            row.f_s色 = textコマ間のすき間()
            row.f_sタイプ = output.outLengthTextWithUnit(_dコマ間のすき間)
        End If
        row.f_s編みかた名 = text寸法() & output.outLengthTextWithUnit(_dコマの寸法)
        row.f_s編みひも名 = text要尺() & output.outLengthTextWithUnit(_dコマの要尺)

        '長い順に記号を振る
        Dim yokoTable As tbl縦横展開DataTable = set横展開DataTable(_b縦横側面を展開する)
        set縦横_出力ひも長(yokoTable)
        Dim tateTable As tbl縦横展開DataTable = set縦展開DataTable(_b縦横側面を展開する)
        set縦横_出力ひも長(tateTable)

        If _b斜め立ち上げ Then
            '両方のテーブルを AsEnumerable() で繋ぐ
            Dim query = yokoTable.AsEnumerable().Concat(tateTable.AsEnumerable())

            'LINQを使ってソートし、List(Of tbl縦横展開Row) として取得する
            Dim sortedRows As List(Of tbl縦横展開Row) = query.OrderByDescending(Function(r) r.Field(Of Double)("f_d出力ひも長")) _
                                              .ThenBy(Function(r) row.Field(Of String)("f_s色")) _
                                              .ToList()
            For Each tt As tbl縦横展開Row In sortedRows
                tt.f_s記号 = output.GetBandMark(tt.f_i何本幅, tt.f_d出力ひも長, tt.f_s色)
            Next
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "DEBUG:{0}", New clsGroupDataRow(yokoTable).ToString())
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "DEBUG:{0}", New clsGroupDataRow(tateTable).ToString())
        End If

        '***底
        'このカテゴリーは先に行をつくる
        row = output.NextNewRow
        '横置き,縦置き
        For yokotate As Integer = 1 To 2
            Dim tmpTable As tbl縦横展開DataTable
            Dim sbMemo As New Text.StringBuilder

            If yokotate = 1 Then
                row.f_sタイプ = text横置き()
                'tmpTable = set横展開DataTable(_b縦横側面を展開する)
                tmpTable = yokoTable
                'sbMemo.Append(_Data.p_row底_縦横.Value("f_s横ひものメモ"))
                row.f_sメモ = _Data.p_row底_縦横.Value("f_s横ひものメモ")
                row.f_s周数 = textコマ数()
                row.f_s段数 = text左右(False)
                row.f_s高さ = text左右(True)
            Else
                row.f_sタイプ = text縦置き()
                'tmpTable = set縦展開DataTable(_b縦横側面を展開する)
                tmpTable = tateTable
                'sbMemo.Append(_Data.p_row底_縦横.Value("f_s縦ひものメモ"))
                row.f_sメモ = _Data.p_row底_縦横.Value("f_s縦ひものメモ")
                row.f_s周数 = textコマ数()
                row.f_s段数 = text上下(False)
                row.f_s高さ = text上下(True)
            End If
            If tmpTable Is Nothing OrElse tmpTable.Rows.Count = 0 Then
                Continue For
            End If
            'レコードあり
            'set縦横_出力ひも長(tmpTable)
            row = output.NextNewRow

            '長い順に記号を振る
            Dim tmps() As tbl縦横展開Row
            If Not _b斜め立ち上げ Then
                tmps = tmpTable.Select(Nothing, "f_iひも種 ASC, f_d出力ひも長 DESC, f_s色")
                For Each tt As tbl縦横展開Row In tmps
                    tt.f_s記号 = output.GetBandMark(tt.f_i何本幅, tt.f_d出力ひも長, tt.f_s色)
                Next
                g_clsLog.LogFormatMessage(clsLog.LogLevel.Debug, "DEBUG:{0}", New clsGroupDataRow(tmpTable).ToString())
            End If

            'リスト出力
            tmps = tmpTable.Select(Nothing, "f_iひも種 ASC, f_iひも番号 ASC")
            '0
            Dim lasttmp As tbl縦横展開Row = tmps(0)
            Dim contcount As Integer = 1
            If Not String.IsNullOrWhiteSpace(lasttmp.f_sメモ) Then
                If 0 < sbMemo.Length Then
                    sbMemo.Append(" "c)
                End If
                sbMemo.Append(lasttmp.f_sメモ)
            End If
            '1～tmps.Length - 1, tmps.Lengthは出力のみ
            For i As Integer = 1 To tmps.Length
                Dim tmp As tbl縦横展開Row = Nothing
                If i < tmps.Length Then
                    tmp = tmps(i)
                End If
                If tmp IsNot Nothing AndAlso
                lasttmp.f_iひも種 = tmp.f_iひも種 AndAlso lasttmp.f_s記号 = tmp.f_s記号 AndAlso
                    lasttmp.f_dひも長加算 = tmp.f_dひも長加算 AndAlso lasttmp.f_dひも長加算2 = tmp.f_dひも長加算2 Then
                    '同じひも種・記号の継続
                    contcount += 1
                    If Not String.IsNullOrWhiteSpace(tmp.f_sメモ) Then
                        If 0 < sbMemo.Length Then
                            sbMemo.Append(" "c)
                        End If
                        sbMemo.Append(tmp.f_sメモ)
                    End If

                Else
                    '異なるので、まず先のレコードをまとめ出力
                    row.f_s編みかた名 = lasttmp.f_sひも名
                    output.SetBandRow(contcount, lasttmp.f_i何本幅, lasttmp.f_d出力ひも長, lasttmp.f_s色)
                    row.f_s長さ = output.outLengthText(lasttmp.f_d長さ)
                    If lasttmp.f_dひも長加算 <> 0 OrElse lasttmp.f_dひも長加算2 <> 0 Then
                        row.f_s段数 = output.outLengthText(lasttmp.f_dひも長加算)
                        row.f_s高さ = output.outLengthText(lasttmp.f_dひも長加算2)
                    End If
                    row.f_sメモ = sbMemo.ToString
                    '
                    If contcount = 1 Then
                        row.f_s編みひも名 = String.Format("{0}", lasttmp.f_iひも番号)
                    Else
                        row.f_s編みひも名 = String.Format("{0} - {1}", lasttmp.f_iひも番号, lasttmp.f_iひも番号 + contcount - 1)
                    End If
                    Select Case lasttmp.f_sひも名
                        Case text横ひも()
                            row.f_s編みひも名 = String.Format("[{0}] {1}", p_i横ひもの本数, row.f_s編みひも名)
                            'row.f_i段数 = _i横のコマ数 + 2 * p_i編みひもの本数
                            row.f_s周数 = lasttmp.f_iVal1 + lasttmp.f_iVal2
                        Case text縦ひも()
                            row.f_s編みひも名 = String.Format("[{0}] {1}", p_i縦ひもの本数, row.f_s編みひも名)
                            'row.f_i段数 = _i縦のコマ数 + 2 * p_i編みひもの本数
                            row.f_s周数 = lasttmp.f_iVal1 + lasttmp.f_iVal2
                    End Select

                    row = output.NextNewRow

                    '現レコードから開始
                    If tmp IsNot Nothing Then
                        lasttmp = tmp
                        contcount = 1
                        sbMemo.Clear()
                        sbMemo.Append(tmp.f_sメモ)
                    End If
                End If
            Next
        Next
        output.SetBlankLine() '先に行をつくっているので


        '***側面と縁
        If 0 < _Data.p_tbl側面.Rows.Count Then
            row = output.NextNewRow
            row.f_sカテゴリー = text縁の始末()
            row.f_s長さ = g_clsSelectBasics.p_unit出力時の寸法単位.Str
            row.f_sひも長 = g_clsSelectBasics.p_unit出力時の寸法単位.Str
            row.f_s高さ = g_clsSelectBasics.p_unit出力時の寸法単位.Str

            order = "f_i番号 ASC , f_iひも番号 ASC"
            'リスト出力
            Dim lastname As String = ""
            For Each r As tbl側面Row In _Data.p_tbl側面.Select(Nothing, order)
                row = output.NextNewRow
                If r.f_i番号 = cHemNumber Then
                    row.f_sタイプ = text縁の始末()
                    row.f_s高さ = output.outLengthText(r.f_d高さ)
                Else
                    If _b縦横側面を展開する Then
                        row.f_s番号 = r.f_iひも番号.ToString
                    End If
                    If 0 < r.f_dひも長加算 Then
                        row.f_s高さ = output.outLengthText(r.f_dひも長加算)
                    End If
                End If
                If lastname <> r.f_s編みひも名 Then
                    row.f_s編みかた名 = r.f_s編みかた名
                    row.f_s編みひも名 = r.f_s編みひも名
                    lastname = r.f_s編みひも名
                End If
                row.f_s段数 = r.f_i段数
                row.f_s長さ = output.outLengthText(r.f_d周長)
                If 0 < r.f_iひも本数 Then
                    If 0 <= r.f_d連続ひも長 Then
                        If r.f_i番号 = cHemNumber AndAlso r.f_b集計対象外区分 Then
                            r.f_s記号 = ""
                            output.SetBandRowNoMark(r.f_iひも本数, r.f_i何本幅, r.f_d連続ひも長, r.f_s色)
                        Else
                            r.f_s記号 = output.SetBandRow(r.f_iひも本数, r.f_i何本幅, r.f_d連続ひも長, r.f_s色)
                        End If
                    End If

                End If
                row.f_sメモ = r.f_sメモ
            Next

            output.AddBlankLine()
        End If

        '***追加品
        output.OutAddParts(_frmMain.editAddParts)

        '***計算寸法
        row = output.NextNewRow
        row.f_sカテゴリー = text計算寸法()
        row.f_sひも本数 = text内側()
        row.f_sひも長 = text外側()
        row.f_s本幅 = textコマ数()

        row = output.NextNewRow
        row.f_s色 = text横寸法()
        row.f_s本幅 = _i横のコマ数
        row.f_sひも本数 = output.outLengthText(p_dコマベース_横)
        row.f_sひも長 = output.outLengthText(p_d縁厚さプラス_横)
        row.f_sメモ = textひも長加算_縦横端()
        row.f_s長さ = output.outLengthText(_dひも長加算_縦横端)

        row = output.NextNewRow
        row.f_s色 = text縦寸法()
        row.f_s本幅 = _i縦のコマ数
        row.f_sひも本数 = output.outLengthText(p_dコマベース_縦)
        row.f_sひも長 = output.outLengthText(p_d縁厚さプラス_縦)
        If Not _b斜め立ち上げ Then
            row.f_sメモ = textひも長加算_側面()
            row.f_s長さ = output.outLengthText(_dひも長加算_側面)
        End If

        row = output.NextNewRow
        row.f_s色 = text高さ寸法()
        If _b斜め立ち上げ Then '#118
            row.f_s本幅 = _d高さのコマ数
        Else
            row.f_s本幅 = _i高さのコマ数
        End If
        row.f_sひも本数 = output.outLengthText(p_dコマベース_高さ)
        row.f_sひも長 = output.outLengthText(p_d縁厚さプラス_高さ)
        row.f_sメモ = textマイひも長係数()
        row.f_s長さ = p_dマイひも長係数

        output.AddBlankLine()


        '開始位置の情報をセット
        calc_コマ配置計算()
        Dim startInfo As CBottomBaseBandInfo = setStartInfo()
        If startInfo IsNot Nothing Then
            '設定されていれば
            startInfo.setMyValue(True)

            '***開始位置
            row = output.NextNewRow
            row.f_sカテゴリー = text開始位置()
            row.f_sひも本数 = text上の縦ひも位置()
            row.f_sタイプ = text右側左側(_bコマ上縦ひも左側)
            row.f_s編みかた名 = text寸法() & output.outLengthTextWithUnit(_dコマの寸法)
            row.f_s編みひも名 = text要尺() & output.outLengthTextWithUnit(_dコマの要尺)

            '横ひも
            row = output.NextNewRow
            row.f_s番号 = startInfo.row横展開.f_iひも番号
            row.f_s記号 = startInfo.row横展開.f_s記号
            row.f_s色 = startInfo.row横展開.f_s色
            row.f_s本幅 = output.outLaneText(startInfo.row横展開.f_i何本幅)
            row.f_sひも長 = output.outLengthText(startInfo.row横展開.f_d出力ひも長)
            row.f_sタイプ = startInfo.row横展開.f_sひも名
            row.f_s編みかた名 = text左から() & startInfo.i左から何番目.ToString & text番目のコマ()
            row.f_s高さ = My.Resources.CalcOutFromFolding '折り位置から
            row.f_s長さ = My.Resources.CalcOutFromKnot 'コマから

            '左
            row = output.NextNewRow
            row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._左側)) '<コマの{0}> 
            row.f_s編みひも名 = startInfo.getDiffFoldingString(SideIndexEnum._左側, output)
            row.f_s高さ = output.outLengthText(startInfo.getFoldingLength(SideIndexEnum._左側))
            row.f_s長さ = output.outLengthText(startInfo.getBandLength(SideIndexEnum._左側))
            row.f_s段数 = startInfo.knots(SideIndexEnum._左側)

            '右
            row = output.NextNewRow
            row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._右側)) '<コマの{0}> 
            row.f_s編みひも名 = startInfo.getDiffFoldingString(SideIndexEnum._右側, output)
            row.f_s高さ = output.outLengthText(startInfo.getFoldingLength(SideIndexEnum._右側))
            row.f_s長さ = output.outLengthText(startInfo.getBandLength(SideIndexEnum._右側))
            row.f_s段数 = startInfo.knots(SideIndexEnum._右側)

            '縦ひも
            row = output.NextNewRow
            row.f_s番号 = startInfo.row縦展開.f_iひも番号
            row.f_s記号 = startInfo.row縦展開.f_s記号
            row.f_s色 = startInfo.row縦展開.f_s色
            row.f_s本幅 = output.outLaneText(startInfo.row縦展開.f_i何本幅)
            row.f_sひも長 = output.outLengthText(startInfo.row縦展開.f_d出力ひも長)
            row.f_sタイプ = startInfo.row縦展開.f_sひも名
            row.f_s編みかた名 = text上から() & startInfo.i上から何番目.ToString & text番目のコマ()
            row.f_s高さ = My.Resources.CalcOutFromFolding '折り位置から
            row.f_s長さ = My.Resources.CalcOutFromKnot 'コマから

            '上
            row = output.NextNewRow
            row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._上側)) '<コマの{0}> 
            row.f_s編みひも名 = startInfo.getDiffFoldingString(SideIndexEnum._上側, output)
            row.f_s高さ = output.outLengthText(startInfo.getFoldingLength(SideIndexEnum._上側))
            row.f_s長さ = output.outLengthText(startInfo.getBandLength(SideIndexEnum._上側))
            row.f_s段数 = startInfo.knots(SideIndexEnum._上側)

            '下
            row = output.NextNewRow
            row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._下側)) '<コマの{0}> 
            row.f_s編みひも名 = startInfo.getDiffFoldingString(SideIndexEnum._下側, output)
            row.f_s高さ = output.outLengthText(startInfo.getFoldingLength(SideIndexEnum._下側))
            row.f_s長さ = output.outLengthText(startInfo.getBandLength(SideIndexEnum._下側))
            row.f_s段数 = startInfo.knots(SideIndexEnum._下側)

            output.AddBlankLine()

            If _b斜め立ち上げ Then
                outputStartLineInfo(output)
            End If
        End If


        '集計値
        output.OutSummery() '間に空行

        'メモがあれば追記
        output.OutMemo()

        Return True
    End Function

    '開始ライン情報(斜め立ち上げ時)
    Private Sub outputStartLineInfo(ByVal output As clsOutput)
        Dim _i左から何番目 As Integer = _Data.p_row底_縦横.Value("f_i左から何番目")
        Dim _i上から何番目 As Integer = _Data.p_row底_縦横.Value("f_i上から何番目")
        Dim row As tblOutputRow

        row = output.NextNewRow
        row.f_sカテゴリー = text開始ライン()
        row.f_s編みかた名 = text寸法() & output.outLengthTextWithUnit(_dコマの寸法)
        row.f_s編みひも名 = text要尺() & output.outLengthTextWithUnit(_dコマの要尺)
        row.f_sメモ = text対角サイズ() & output.outLengthTextWithUnit(_dコマの寸法_対角)

        'コマが縦に並ぶライン
        row = output.NextNewRow
        row.f_s番号 = text左から() & _i左から何番目.ToString & My.Resources.CalcOutOrder & text横ひも() '番目の
        row.f_s編みかた名 = My.Resources.CalcOutFromFolding '折り位置から
        row.f_s編みひも名 = My.Resources.CalcOutArrowDown '↓
        row.f_s周数 = My.Resources.CalcOutFromKnot 'コマから
        row.f_s段数 = My.Resources.CalcOutArrowDown '↓
        row.f_s高さ = My.Resources.CalcOutFromKnot 'コマから
        row.f_s長さ = My.Resources.CalcOutArrowDown '↓

        row = output.NextNewRow
        row.f_s番号 = text上から()
        row.f_sひも長 = g_clsSelectBasics.p_unit出力時の寸法単位.Str
        row.f_sタイプ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._左側)) '<コマの{0}> 
        row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._左側))
        row.f_s編みひも名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._右側)) '<コマの{0}> 
        row.f_s周数 = CBottomBaseBandInfo.getSideString(SideIndexEnum._左側) & textコマ数()
        row.f_s段数 = CBottomBaseBandInfo.getSideString(SideIndexEnum._右側) & textコマ数()
        row.f_s高さ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._左側))
        row.f_s長さ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._右側))
        row.f_sメモ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._右側))

        For iv As Integer = 1 To _KnotFolderSpace.BottomBaseVerticalCount
            row = output.NextNewRow
            If _i上から何番目 = iv Then
                row.f_s番号 = String.Format("*{0}*", iv)
            Else
                row.f_s番号 = iv
            End If

            Dim komaInfo As New CBottomBaseBandInfo(Me, _i左から何番目, iv)
            If komaInfo.IsValid Then
                komaInfo.setMyValue(True)
                '横ひも
                row.f_s記号 = komaInfo.row横展開.f_s記号
                row.f_s本幅 = output.outLaneText(komaInfo.row横展開.f_i何本幅)
                row.f_sひも本数 = komaInfo.row横展開.f_sひも名
                row.f_sひも長 = output.outLengthText(komaInfo.row横展開.f_d出力ひも長)
                row.f_s色 = komaInfo.row横展開.f_s色

                '左
                row.f_sタイプ = komaInfo.getDiffFoldingString(SideIndexEnum._左側, output)
                row.f_s編みかた名 = output.outLengthText(komaInfo.getFoldingLength(SideIndexEnum._左側))
                row.f_s高さ = output.outLengthText(komaInfo.getBandLength(SideIndexEnum._左側))
                row.f_s周数 = textKnotUnit(komaInfo, SideIndexEnum._左側)

                '右
                row.f_sメモ = komaInfo.getDiffFoldingString(SideIndexEnum._右側, output)
                row.f_s編みひも名 = output.outLengthText(komaInfo.getFoldingLength(SideIndexEnum._右側))
                row.f_s長さ = output.outLengthText(komaInfo.getBandLength(SideIndexEnum._右側))
                row.f_s段数 = textKnotUnit(komaInfo, SideIndexEnum._右側)
            End If
        Next

        'コマが横に並ぶライン
        row = output.NextNewRow
        row.f_s番号 = text上から() & _i上から何番目.ToString & My.Resources.CalcOutOrder & text縦ひも() '番目の
        row.f_s編みかた名 = My.Resources.CalcOutFromFolding '折り位置から
        row.f_s編みひも名 = My.Resources.CalcOutArrowRight '→
        row.f_s周数 = My.Resources.CalcOutFromKnot 'コマから
        row.f_s段数 = My.Resources.CalcOutArrowRight '→
        row.f_s高さ = My.Resources.CalcOutFromKnot 'コマから
        row.f_s長さ = My.Resources.CalcOutArrowRight '→

        row = output.NextNewRow
        row.f_s番号 = text左から()
        row.f_sひも長 = g_clsSelectBasics.p_unit出力時の寸法単位.Str
        row.f_sタイプ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._上側)) '<コマの{0}> 
        row.f_s編みかた名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._上側))
        row.f_s編みひも名 = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._下側)) '<コマの{0}> 
        row.f_s周数 = CBottomBaseBandInfo.getSideString(SideIndexEnum._上側) & textコマ数()
        row.f_s段数 = CBottomBaseBandInfo.getSideString(SideIndexEnum._下側) & textコマ数()
        row.f_s高さ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._上側))
        row.f_s長さ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._下側))
        row.f_sメモ = String.Format(My.Resources.CalcOutKnotOf, CBottomBaseBandInfo.getSideString(SideIndexEnum._下側))

        For ih As Integer = 1 To _KnotFolderSpace.BottomBaseHorizontalCount
            row = output.NextNewRow
            If _i左から何番目 = ih Then
                row.f_s番号 = String.Format("*{0}*", ih)
            Else
                row.f_s番号 = ih
            End If

            Dim komaInfo As New CBottomBaseBandInfo(Me, ih, _i上から何番目)
            If komaInfo.IsValid Then
                komaInfo.setMyValue(True)
                '縦ひも
                row.f_s記号 = komaInfo.row縦展開.f_s記号
                row.f_s本幅 = output.outLaneText(komaInfo.row縦展開.f_i何本幅)
                row.f_sひも本数 = komaInfo.row縦展開.f_sひも名
                row.f_sひも長 = output.outLengthText(komaInfo.row縦展開.f_d出力ひも長)
                row.f_s色 = komaInfo.row縦展開.f_s色

                '上
                row.f_sタイプ = komaInfo.getDiffFoldingString(SideIndexEnum._上側, output)
                row.f_s編みかた名 = output.outLengthText(komaInfo.getFoldingLength(SideIndexEnum._上側))
                row.f_s高さ = output.outLengthText(komaInfo.getBandLength(SideIndexEnum._上側))
                row.f_s周数 = textKnotUnit(komaInfo, SideIndexEnum._上側)

                '下
                row.f_sメモ = komaInfo.getDiffFoldingString(SideIndexEnum._下側, output)
                row.f_s編みひも名 = output.outLengthText(komaInfo.getFoldingLength(SideIndexEnum._下側))
                row.f_s長さ = output.outLengthText(komaInfo.getBandLength(SideIndexEnum._下側))
                row.f_s段数 = textKnotUnit(komaInfo, SideIndexEnum._下側)
            End If
        Next

        output.AddBlankLine()
    End Sub

    Private Function textKnotUnit(ByVal komaInfo As CBottomBaseBandInfo, ByVal sideindex As SideIndexEnum) As String
        Dim knot As Integer = komaInfo.knots(sideindex)
        Dim len As Double = komaInfo.getBandLength(sideindex)
        Return String.Format("{0}+{1:F1}", knot, (len / _dコマベース要尺) - knot)
    End Function

#End Region

#Region "画面から文字列取得"

    Private Function textコマ数() As String
        Return _frmMain.tpageコマ数.Text
    End Function


    Private Function text追加品() As String
        Return _frmMain.tpage追加品.Text
    End Function

    Private Function text計算寸法() As String
        Return _frmMain.lbl計算寸法.Text
    End Function

    Private Function text横置き() As String
        Return _frmMain.grp横置き.Text
    End Function

    Private Function text縦置き() As String
        Return _frmMain.grp縦置き.Text
    End Function

    Private Function text横のコマ数() As String
        Return _frmMain.lbl横のコマ数.Text
    End Function

    Private Function text横ひも() As String
        Return _frmMain.lbl横ひも.Text
    End Function

    Private Function text縦のコマ数() As String
        Return _frmMain.lbl縦のコマ数.Text
    End Function

    Private Function text縦ひも() As String
        Return _frmMain.lbl縦ひも.Text
    End Function

    Private Function text高さのコマ数() As String
        Return _frmMain.lbl高さのコマ.Text
    End Function

    Private Function text縁の始末() As String
        Return _frmMain.tpage側面と縁.Text
    End Function

    Private Function text編みかた名() As String
        Return _frmMain.lbl編みかた名_側面.Text
    End Function

    Private Function text内側() As String
        Return _frmMain.rad目標寸法_内側.Text
    End Function

    Private Function text外側() As String
        Return _frmMain.rad目標寸法_外側.Text
    End Function

    Private Function text横寸法() As String
        Return _frmMain.lbl横寸法.Text
    End Function

    Private Function text縦寸法() As String
        Return _frmMain.lbl縦寸法.Text
    End Function

    Private Function text高さ寸法() As String
        Return _frmMain.lbl高さ寸法.Text
    End Function

    Private Function text本幅() As String
        Return _frmMain.lbl基本のひも幅_単位.Text
    End Function

    Private Function text個() As String
        Return _frmMain.lbl横のコマ数_単位.Text
    End Function

    Private Function text垂直ひも数() As String
        Return _frmMain.lbl垂直ひも数.Text
    End Function

    Private Function text開始位置() As String
        Return _frmMain.lbl開始位置.Text
    End Function

    Private Function text番目のコマ() As String
        Return _frmMain.lbl番目のコマ_l.Text
    End Function

    Private Function text左から() As String
        Return _frmMain.lbl左から.Text
    End Function

    Private Function text上から() As String
        Return _frmMain.lbl上から.Text
    End Function

    Private Function text四つ畳み編み() As String
        Return String.Format(My.Resources.FormCaption, "")
    End Function

    Private Function text高さのコマ() As String
        Return _frmMain.lbl高さのコマ.Text
    End Function

    Private Function text折り返しのコマ() As String
        Return _frmMain.lbl折り返しのコマ.Text
    End Function

    Private Function textコマ() As String
        Return _frmMain.lblコマ.Text
    End Function

    Private Function textひも長加算_縦横端() As String
        Return _frmMain.lblひも長加算_縦横端.Text
    End Function

    Private Function textひも長加算_側面() As String
        Return _frmMain.lblひも長加算_側面.Text
    End Function

    Private Function textマイひも長係数() As String
        Dim tmp As New frmSelectBand
        Return tmp.lblマイひも長係数.Text
    End Function

    Private Function text寸法() As String
        Return _frmMain.lbl寸法.Text
    End Function

    Private Function text要尺() As String
        Return _frmMain.lbl要尺.Text
    End Function

    Private Function text斜め立ち上げ() As String
        Return _frmMain.chk斜め立ち上げ.Text
    End Function
    Private Function text対角サイズ() As String
        Return _frmMain.lbl対角サイズ.Text
    End Function

    Private Function textコマ間のすき間() As String
        Return _frmMain.lblコマ間のすき間.Text
    End Function

    Private Function text開始ライン() As String
        Return _frmMain.chk開始ライン.Text
    End Function

    Private Function text底編み() As String
        Return _frmMain.chk底編み.Text
    End Function

    Public Function text上の縦ひも位置() As String
        Static cache As String = Nothing
        If cache Is Nothing Then
            Using dlg As New frmSelectBand()
                cache = dlg.text上の縦ひも位置
            End Using
        End If
        Return cache
    End Function

    Private Function text右側左側(ByVal isLeft As Boolean) As String
        If isLeft Then
            Return _frmMain.rad左側.Text
        Else
            Return _frmMain.rad右側.Text
        End If
    End Function

    Shared _ary左右() As String = My.Resources.CaptionExpand4To6.Split(",")
    Shared _ary上下() As String = My.Resources.CaptionExpand8To2.Split(",")

    Private Function text左右(ByVal is2 As Boolean) As String
        If is2 Then
            Return _ary左右(1)   '右
        Else
            Return _ary左右(0)  '左
        End If
    End Function

    Private Function text上下(ByVal is2 As Boolean) As String
        If is2 Then
            Return _ary上下(1)  '下
        Else
            Return _ary上下(0)  '上
        End If
    End Function


#End Region

    'Protected Overridable Sub Dispose(disposing As Boolean)
    Sub Dispose(Optional ByVal disposing As Boolean = True)
        If Not _disposedValue Then
            If disposing Then
                'マネージド リソースを破棄
                For i As Integer = 0 To cExpYTSCount - 1
                    If _tbl縦横展開(i) IsNot Nothing Then
                        _tbl縦横展開(i).Clear()
                        _tbl縦横展開(i).Dispose()
                        _tbl縦横展開(i) = Nothing
                    End If
                Next

                ' イベント登録があればここで RemoveHandler を呼ぶ

                ' 所有していないが参照を切っておく（循環参照防止）
                _Data = Nothing
                _frmMain = Nothing
            End If

            _disposedValue = True
        End If
    End Sub

End Class
