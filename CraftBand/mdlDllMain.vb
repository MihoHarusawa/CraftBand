Imports System.Drawing
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Windows.Forms
Imports CraftBand.clsLog
Imports CraftBand.DllParameters
Imports Microsoft.Win32

Public Module mdlDllMain


    Public g_clsMasterTables As clsMasterTables
    Public g_clsSelectBasics As clsSelectBasics
    Public g_clsLog As clsLog
    Public g_isHeadlessMode As Boolean = False '#110

    '実行中のプログラム
    Enum enumExeName
        Nodef = 0
        CraftBandMesh
        CraftBandSquare45
        CraftBandKnot
        CraftBandSquare
        CraftBandHexagon
    End Enum
    Public g_enumExeName As enumExeName = enumExeName.Nodef

    '省略名
    Dim _ShortNames() As String = {"", "Mesh", "Square45", "Knot", "Square", "Hexagon"}
    Public Function GetShortExeName(ByVal exename As enumExeName) As String
        Return _ShortNames(exename)
    End Function

    '処理プログラムか？
    Public Function IsCraftBandExe(ByVal exename As enumExeName) As Boolean
        Return [Enum].IsDefined(GetType(enumExeName), exename) AndAlso
        exename <> enumExeName.Nodef
    End Function
    Public Function IsCraftBandExe() As Boolean
        Return IsCraftBandExe(g_enumExeName)
    End Function

    '処理プログラムのEXE名
    Public Function GetCraftBandExeName(ByVal exename As enumExeName) As String
        If Not IsCraftBandExe(exename) Then
            Return Nothing
        End If
        Return exename.ToString & ".exe"
    End Function

    'DLL共通パラメータ
    Public Class DllParameters
        Public Log As clsLog = Nothing

        Public Property MasterTablesFilePath As String
        Public Property ListOutMark As String

        Public Property Message As String
        Public Property IsSettingSave As Boolean

        Enum ProcessCode
            NormalEnd = 0   '正常終了
            DialogResultNG = 1  'ダイアログの結果がOK以外(×など)

            HeadlessExecuteError = 5 'ヘッドレスモードの実行に失敗
            DllFinalizeError = 8 'DLLの終了処理に失敗(マスター保存失敗など)
            Exception = 9   '例外発生
            '
            InvalidData = 97 'データの識別に失敗など、実行不可
            InvalidArgument = 98 '引数エラーなど、実行不可
            DllInitializeError = 99 'DLLの開始処理に失敗(マスターがないなど)、実行不可
        End Enum

        Public Property EndCode As ProcessCode

#Region "前回値の保持"

        Dim _KeyValue As New Dictionary(Of String, String)
        Sub New(ByVal lastdataString As String)
            If String.IsNullOrWhiteSpace(lastdataString) Then
                Exit Sub
            End If
            lastdataString.Replace(vbCrLf, vbLf)
            Dim ary() As String = lastdataString.Split(vbLf)
            For Each str As String In ary
                If String.IsNullOrWhiteSpace(str) Then
                    Continue For
                End If
                Dim eqpos As Integer = str.IndexOf("=")
                If 0 < eqpos Then
                    If _KeyValue.ContainsKey(str.Substring(0, eqpos)) Then
                        '重複は1点目のみ
                        Continue For
                    End If
                    _KeyValue.Add(str.Substring(0, eqpos), str.Substring(eqpos + 1).Trim)
                Else
                    'キーなしはNG
                End If
            Next
        End Sub

        Friend Function GetLastData(ByVal key As String, ByRef str As String) As Boolean
            If Not _KeyValue.ContainsKey(key) Then
                Return False
            End If
            str = _KeyValue(key)
            Return True
        End Function

        Friend Function GetLastData(ByVal key As String, ByRef pos As Size) As Boolean
            Dim str As String = Nothing
            If Not GetLastData(key, str) OrElse String.IsNullOrWhiteSpace(str) Then
                Return False
            End If
            pos.Width = 0
            pos.Height = 0
            Dim ary() As String = str.Split(",")
            If 0 < ary.Length Then
                pos.Width = Val(ary(0))
            End If
            If 1 < ary.Length Then
                pos.Height = Val(ary(1))
            End If
            Return 0 < pos.Width AndAlso 0 < pos.Height
        End Function

        Friend Function GetLastData(ByVal key As String, ByRef int As Integer) As Boolean
            Dim str As String = Nothing
            If Not GetLastData(key, str) OrElse String.IsNullOrWhiteSpace(str) Then
                Return False
            End If
            If Integer.TryParse(str, int) Then
                Return True
            Else
                Return False
            End If
        End Function

        Friend Function GetLastData(ByVal key As String, ByRef val As Boolean) As Boolean
            Dim str As String = Nothing
            If Not GetLastData(key, str) OrElse String.IsNullOrWhiteSpace(str) Then
                Return False
            End If
            If Boolean.TryParse(str, val) Then
                Return True
            Else
                Return False
            End If
        End Function

        Friend Function SetLastData(ByVal key As String, ByVal str As String) As Boolean
            If _KeyValue.ContainsKey(key) Then
                _KeyValue(key) = str
                Return False 'update
            Else
                _KeyValue.Add(key, str)
                Return True 'add
            End If
        End Function

        Friend Function SetLastData(ByVal key As String, ByVal pos As Size) As Boolean
            Dim str As String = String.Format("{0},{1}", pos.Width, pos.Height)
            Return SetLastData(key, str)
        End Function

        Friend Function SetLastData(ByVal key As String, ByVal int As Integer) As Boolean
            Return SetLastData(key, int.ToString)
        End Function
        Friend Function SetLastData(ByVal key As String, ByVal val As Boolean) As Boolean
            Return SetLastData(key, val.ToString)
        End Function


        Function LastDataString() As String
            Dim sb As New System.Text.StringBuilder
            For Each key As String In _KeyValue.Keys
                sb.AppendFormat("{0}={1}", key, _KeyValue(key)).AppendLine()
            Next
            Return sb.ToString
        End Function
#End Region

    End Class

    Friend __paras As DllParameters
    Friend __encShiftJis As System.Text.Encoding
    Friend __cmdArg As clsCommandLine

    Public Function Initialize(ByVal paras As DllParameters, ByVal cmdArg As clsCommandLine) As Boolean
        __cmdArg = cmdArg
        g_clsLog = paras.Log
        g_isHeadlessMode = cmdArg.IsHeadlessMode

        If paras.Log Is Nothing Then
            '起動に必要なパラメータがありません。
            paras.Message = My.Resources.ErrNoInitializeParameters
            Return False
        End If
        __paras = paras

        'shift_jisを扱えるようにする
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
        __encShiftJis = System.Text.Encoding.GetEncoding("shift_jis")

        '高DPI対応の設定を行う(#120)
        Dim dpiSetOk As Boolean = Application.SetHighDpiMode(HighDpiMode.SystemAware)
        logStartupEnvironment(dpiSetOk, g_isHeadlessMode)

        '*ログとEXE名
        Dim exename As String = IO.Path.GetFileNameWithoutExtension(g_clsLog.ExePath)
        For Each enumExe As enumExeName In GetType(enumExeName).GetEnumValues
            If [String].Compare(exename, enumExe.ToString, True) = 0 Then
                g_enumExeName = enumExe
                Exit For
            End If
        Next

        '*設定データ(マスターテーブル)
        g_clsMasterTables = New clsMasterTables 'まだ使えません

        '保存した名前を得る
        Dim masterTablesFilePath As String = __paras.MasterTablesFilePath
        If String.IsNullOrWhiteSpace(masterTablesFilePath) Then
            '名前がない時は共通ファイルから取得
            masterTablesFilePath = GetCommonMasterPath(g_enumExeName)
        End If

        '各EXEによる起動は設定ファイル必須
        If IsCraftBandExe() Then
            If String.IsNullOrWhiteSpace(masterTablesFilePath) Then
                '名前がない時(初回)
                If Not g_isHeadlessMode Then
                    Dim dlg As New frmBasics
                    Dim fname As String = IO.Path.ChangeExtension(clsMasterTables.DefaultFileName, clsMasterTables.MyExtention)
                    dlg.SaveFileDialogMasterTable.FileName = IO.Path.Combine(System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), fname)
                    If dlg.SaveFileDialogMasterTable.ShowDialog() <> DialogResult.OK Then
                        '設定データを保存するファイルが指定されませんでした。
                        paras.Message = My.Resources.ErrMasterTableFileCancel
                        Return False
                    End If
                    masterTablesFilePath = dlg.SaveFileDialogMasterTable.FileName
                End If

                If IO.File.Exists(masterTablesFilePath) Then
                    '既存ファイルがあれば読み取る
                    If Not g_clsMasterTables.LoadFile(masterTablesFilePath, True) Then
                        '指定ファイル'{0}'から設定データを読み取ることができませんでした。
                        paras.Message = My.Resources.ErrReadMasterTableFile
                        Return False
                    End If

                Else
                    '既存ファイルがない時の初期値
                    Dim default_exe As String = IO.Path.ChangeExtension(g_clsLog.ExePath, clsMasterTables.MyExtention)
                    Dim default_master As String = IO.Path.ChangeExtension(IO.Path.Combine(IO.Path.GetDirectoryName(g_clsLog.ExePath), clsMasterTables.DefaultFileName), clsMasterTables.MyExtention)
                    If g_clsMasterTables.LoadFile(default_exe, False) Then
                        '読めた
                        g_clsLog.LogFormatMessage(clsLog.LogLevel.Detail, "MasterTables.LoadFile={0}", default_exe)
                    ElseIf g_clsMasterTables.LoadFile(default_master, False) Then
                        '読めた
                        g_clsLog.LogFormatMessage(clsLog.LogLevel.Detail, "MasterTables.LoadFile={0}", default_master)
                    Else
                        '読めないので初期値から
                        g_clsLog.LogFormatMessage(clsLog.LogLevel.Detail, "MasterTables.New={0}", masterTablesFilePath)
                        g_clsMasterTables.SetAvairable() '使える状態にする
                    End If
                    '名前のみセット
                    g_clsMasterTables.MasterTablesFilePath = masterTablesFilePath
                End If

            Else
                '名前がある(再処理)
                If Not IO.File.Exists(masterTablesFilePath) Then
                    '新拡張子への移行可
                    masterTablesFilePath = IO.Path.ChangeExtension(masterTablesFilePath, clsMasterTables.MyExtention)
                End If
                '既存ファイルがあれば読み取る
                If Not g_clsMasterTables.LoadFile(masterTablesFilePath, True) Then
                    '指定ファイル'{0}'から設定データを読み取ることができませんでした。
                    paras.Message = String.Format(My.Resources.ErrReadMasterTableFile, masterTablesFilePath)
                    Return False
                End If
                g_clsLog.LogFormatMessage(clsLog.LogLevel.Steps, "MasterTables.LoadFile={0}", masterTablesFilePath)
            End If

            '*基本設定 ※g_clsMasterTablesが有効になってから
            g_clsSelectBasics = New clsSelectBasics(__paras.ListOutMark)
        End If

        Return True
    End Function

    '*DLL終了処理
    'isSave:保存処理をする時True
    '戻り値:保存エラーはfalse
    Public Function Finalize(ByVal isSave As Boolean) As Boolean
        If __paras Is Nothing Then
            Return False
        End If

        Dim ret As Boolean = True
        If isSave Then
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Detail, "LastDataString={0}", __paras.LastDataString)
            '保存対象のみ
            If IsCraftBandExe() Then
                If Not g_clsMasterTables.Save() Then
                    '設定データのファイル'{0}への保存に失敗しました。
                    __paras.Message = String.Format(My.Resources.ErrSaveMasterTableFile, g_clsMasterTables.MasterTablesFilePath)
                    ret = False
                End If
                __paras.MasterTablesFilePath = g_clsMasterTables.MasterTablesFilePath
                __paras.ListOutMark = g_clsSelectBasics.p_sリスト出力記号
                g_clsSelectBasics.save()

                '"設定ファイル" パスをログ出力
                g_clsLog.LogFormatMessage(LogLevel.Basic, "{0} {1}", My.Resources.LOG_MasterConfigFile, g_clsMasterTables.MasterTablesFilePath)
                '共通ファイルに記録
                saveCommonMasterPath(g_clsMasterTables.MasterTablesFilePath)
            End If
        Else
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Steps, "Skip Saving Master(IsDirty={0}) And SelectBasics", g_clsMasterTables.IsDirty)
        End If
        g_clsSelectBasics = Nothing
        g_clsMasterTables = Nothing

        _frmColorRepeat = Nothing
        _frmColorChange = Nothing

        'g_clsLogはexe側
        Return ret
    End Function



    '*メイン処理 フォーム/ヘッドレス実行
    '__parasに結果を入れて返す, Messageは警告もあり
    Public Function MainProcess(ByVal mainForm As Windows.Forms.Form) As Boolean

        'データファイルの読み込み
        Dim _commonActions As ICommonActions = TryCast(mainForm, ICommonActions)
        If Not _commonActions.SetInitialFilePath(__cmdArg) Then
            __paras.EndCode = ProcessCode.InvalidData
            __paras.Message = __cmdArg.Message
            Return False
        End If

        '実行
        Dim ret As Boolean
        __paras.EndCode = ProcessCode.NormalEnd ' = 0
        __paras.IsSettingSave = False

        If __cmdArg.IsHeadlessMode Then
            'ヘッドレスモードで実行
            If Not _commonActions.frmMain_SubLoad() OrElse
                Not __cmdArg.ExecuteHeadlessMode(mainForm) Then
                __paras.EndCode = ProcessCode.HeadlessExecuteError
                ret = False
            End If
            __paras.Message = __cmdArg.Message
            g_clsLog.LogResourceMessage(clsLog.LogLevel.Steps, "LOG_HeadlessEnd", ret)
        Else
            'フォーム表示
            AttachLayoutLogger(mainForm)
            Try
                If mainForm.ShowDialog = DialogResult.OK Then
                    __paras.IsSettingSave = True
                Else
                    'abort,cancelなど
                    __paras.EndCode = ProcessCode.DialogResultNG '1
                End If
            Finally
                DetachLayoutLogger(mainForm)
            End Try            'ダイアログ表示終了
            g_clsLog.LogResourceMessage(clsLog.LogLevel.Steps, "LOG_FormEnd", ret)
        End If

        'DLLの終了処理
        If Not mdlDllMain.Finalize(__paras.IsSettingSave) Then
            __paras.IsSettingSave = False
            __paras.EndCode = ProcessCode.DllFinalizeError
            Return False
        End If

        Return ret
    End Function



    Private Const MASTER_SECTION As String = "MasterFilePath"

    '共通ファイルに記録
    Private Sub saveCommonMasterPath(ByVal masterFilePath As String)
        For Each enumExe As enumExeName In GetType(enumExeName).GetEnumValues
            If Not IsCraftBandExe(enumExe) Then
                Continue For
            End If
            If enumExe = g_enumExeName Then
                '自分は上書き
                SetCommonData(MASTER_SECTION, enumExe.ToString, masterFilePath)
            Else
                '以外の空にもセット
                If String.IsNullOrEmpty(GetCommonData(MASTER_SECTION, enumExe.ToString)) Then
                    SetCommonData(MASTER_SECTION, enumExe.ToString, masterFilePath)
                End If
            End If
        Next
    End Sub

    '共通ファイルから取得
    Public Function GetCommonMasterPath(ByVal enumExe As enumExeName) As String
        Return GetCommonData(MASTER_SECTION, enumExe.ToString)
    End Function

#Region "画面関係(#120)"

    ' SetHighDpiMode の戻り値 (dpiSetOk) と cmdArg.IsHeadlessMode を受け取って Basic ログへ出力
    Private Sub LogStartupEnvironment(ByVal dpiSetOk As Boolean, ByVal isHeadless As Boolean)
        If g_clsLog Is Nothing Then Return

        Dim sysDpi As Integer = 96
        Try
            Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
                sysDpi = CInt(Math.Round(g.DpiX))
            End Using
        Catch
        End Try

        Dim compat As String = Environment.GetEnvironmentVariable("__COMPAT_LAYER")
        If String.IsNullOrEmpty(compat) Then compat = "(none)"

        Dim textScale As String = "N/A"
        Try
            Dim v As Object = Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Accessibility", "TextScaleFactor", Nothing)
            If v IsNot Nothing Then textScale = v.ToString()
        Catch
        End Try

        Dim screens As New System.Text.StringBuilder()
        Dim idx As Integer = 0
        For Each s As Screen In Screen.AllScreens
            If idx > 0 Then screens.Append(" | ")
            screens.AppendFormat("#{0}{1} B={2} WA={3}", idx, If(s.Primary, "*", ""), s.Bounds, s.WorkingArea)
            idx += 1
        Next

        g_clsLog.LogFormatMessage(
        clsLog.LogLevel.Basic,
        "Env: OS={0}, Net={1}, Headless={2}, HighDpiSetOk={3}, Mode={4}, SysDpi={5}({6}%), CompatLayer={7}, TextScale={8}, DefaultFont={9}/{10:F1}pt",
        Environment.OSVersion.Version,
        RuntimeInformation.FrameworkDescription,
        isHeadless,
        dpiSetOk,
        Application.HighDpiMode,
        sysDpi,
        CInt(Math.Round(sysDpi * 100.0 / 96.0)),
        compat,
        textScale,
        SystemFonts.DefaultFont.Name,
        SystemFonts.DefaultFont.SizeInPoints)

        g_clsLog.LogFormatMessage(clsLog.LogLevel.Basic, "Screens: {0}", screens.ToString())
    End Sub


    Private Sub AttachLayoutLogger(ByVal frm As Form)
        If frm Is Nothing OrElse g_clsLog Is Nothing Then Return
        AddHandler frm.Load, AddressOf OnMainFormLoad
        AddHandler frm.Shown, AddressOf OnMainFormShown
        AddHandler frm.FormClosing, AddressOf OnMainFormFormClosing
    End Sub

    Private Sub DetachLayoutLogger(ByVal frm As Form)
        If frm Is Nothing Then Return
        RemoveHandler frm.Load, AddressOf OnMainFormLoad
        RemoveHandler frm.Shown, AddressOf OnMainFormShown
        RemoveHandler frm.FormClosing, AddressOf OnMainFormFormClosing
    End Sub

    Private Sub OnMainFormLoad(ByVal sender As Object, ByVal e As EventArgs)
        LogFormLayout(TryCast(sender, Form), "LoadAfter", False)
    End Sub

    Private Sub OnMainFormShown(ByVal sender As Object, ByVal e As EventArgs)
        Dim frm As Form = TryCast(sender, Form)
        ClampToWorkingArea(frm)
        LogFormLayout(TryCast(sender, Form), "Shown", True)
    End Sub

    Private Sub OnMainFormFormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs)
        LogFormLayout(TryCast(sender, Form), "Closing", True)
    End Sub

    Private Function ToFormClientRect(ByVal frm As Form, ByVal ctrl As Control) As Rectangle
        If frm Is Nothing OrElse ctrl Is Nothing OrElse ctrl.IsDisposed OrElse ctrl.Parent Is Nothing Then Return Rectangle.Empty
        Return frm.RectangleToClient(ctrl.Parent.RectangleToScreen(ctrl.Bounds))
    End Function

    Private Sub CollectBadControls(ByVal frm As Form, ByVal parent As Control, ByVal statusRect As Rectangle, ByVal issues As List(Of String))
        For Each ctrl As Control In parent.Controls
            If Not ctrl.Visible Then Continue For
            If TypeOf ctrl Is StatusStrip OrElse TypeOf ctrl Is MenuStrip Then Continue For
            If TypeOf ctrl Is TabControl Then
                Dim tabRect As Rectangle = ToFormClientRect(frm, ctrl)
                If Not statusRect.IsEmpty AndAlso tabRect.Bottom > statusRect.Top Then
                    issues.Add(String.Format("{0}(TabBelow:{1}>{2})", ctrl.Name, tabRect.Bottom, statusRect.Top))
                End If
                Continue For
            End If
            If TypeOf ctrl Is Panel OrElse TypeOf ctrl Is GroupBox OrElse TypeOf ctrl Is SplitContainer Then
                CollectBadControls(frm, ctrl, statusRect, issues)
                Continue For
            End If

            Dim r As Rectangle = ToFormClientRect(frm, ctrl)
            Dim reasons As New List(Of String)()
            If Not statusRect.IsEmpty AndAlso r.IntersectsWith(statusRect) Then reasons.Add("Overlap")
            If Not statusRect.IsEmpty AndAlso r.Bottom > statusRect.Top Then reasons.Add("BelowStatus")
            If r.Bottom > frm.ClientSize.Height OrElse r.Right > frm.ClientSize.Width Then reasons.Add("OutClient")
            If reasons.Count > 0 Then
                issues.Add(String.Format("{0}({1})", ctrl.Name, String.Join("/", reasons)))
            End If
        Next
    End Sub

    Private Sub LogFormLayout(ByVal frm As Form, ByVal tag As String, ByVal checkControls As Boolean)
        If frm Is Nothing OrElse frm.IsDisposed OrElse g_clsLog Is Nothing Then Return
        Try
            Dim wa As Rectangle = Screen.FromControl(frm).WorkingArea
            Dim statusStrip As StatusStrip = Nothing
            Dim tabCtrl As TabControl = Nothing
            For Each ctrl As Control In frm.Controls
                If statusStrip Is Nothing AndAlso TypeOf ctrl Is StatusStrip Then statusStrip = DirectCast(ctrl, StatusStrip)
                If tabCtrl Is Nothing AndAlso TypeOf ctrl Is TabControl Then tabCtrl = DirectCast(ctrl, TabControl)
            Next

            Dim statusRect As Rectangle = If(statusStrip Is Nothing, Rectangle.Empty, ToFormClientRect(frm, statusStrip))
            Dim tabRect As Rectangle = If(tabCtrl Is Nothing, Rectangle.Empty, ToFormClientRect(frm, tabCtrl))
            Dim outWA As Boolean = (frm.WindowState = FormWindowState.Normal AndAlso Not wa.Contains(frm.Bounds))

            Dim issuesText As String = "(skip)"
            If checkControls AndAlso frm.WindowState <> FormWindowState.Minimized Then
                Dim issues As New List(Of String)()
                CollectBadControls(frm, frm, statusRect, issues)
                issuesText = If(issues.Count = 0, "(none)", String.Join(",", issues))
            End If

            g_clsLog.LogFormatMessage(
                clsLog.LogLevel.Basic,
                "Layout[{0}] Dpi={1}, Scale={2}/{3}->{4}, Font={5}/{6:F1}pt, Size={7}, Client={8}, Min={9}, Loc={10}, State={11}, Restore={12}, WA={13}, Tab={14}, Status={15}, OutWA={16}, Issues={17}",
                tag,
                frm.DeviceDpi,
                frm.AutoScaleMode,
                frm.AutoScaleDimensions,
                frm.CurrentAutoScaleDimensions,
                frm.Font.Name,
                frm.Font.SizeInPoints,
                frm.Size,
                frm.ClientSize,
                frm.MinimumSize,
                frm.Location,
                frm.WindowState,
                frm.RestoreBounds,
                wa,
                tabRect,
                statusRect,
                outWA,
                issuesText)
        Catch ex As Exception
            g_clsLog.LogFormatMessage(clsLog.LogLevel.Basic, "LogFormLayout Error[{0}]: {1}", tag, ex.Message)
        End Try
    End Sub

    '表示位置の調整（作業領域内に収める）
    Private Sub ClampToWorkingArea(ByVal frm As Form)
        If frm Is Nothing OrElse frm.IsDisposed Then Return
        If frm.WindowState <> FormWindowState.Normal Then Return

        Dim wa As Rectangle = Screen.FromControl(frm).WorkingArea
        Dim newW As Integer = frm.Width
        Dim newH As Integer = frm.Height

        ' 保存サイズが作業領域より大きい場合だけ縮小（MinimumSize未満にはしない）
        If newW > wa.Width Then
            newW = Math.Max(frm.MinimumSize.Width, wa.Width)
            If newW > frm.Width Then newW = frm.Width
        End If
        If newH > wa.Height Then
            newH = Math.Max(frm.MinimumSize.Height, wa.Height)
            If newH > frm.Height Then newH = frm.Height
        End If

        ' 右下からはみ出す分を戻しつつ、最後に左上(wa.Left/Top)を優先してタイトルバーを守る
        Dim newX As Integer = Math.Max(wa.Left, Math.Min(frm.Left, wa.Right - newW))
        Dim newY As Integer = Math.Max(wa.Top, Math.Min(frm.Top, wa.Bottom - newH))

        If newX <> frm.Left OrElse newY <> frm.Top OrElse newW <> frm.Width OrElse newH <> frm.Height Then
            Dim before As Rectangle = frm.Bounds
            frm.SetBounds(newX, newY, newW, newH)
            If g_clsLog IsNot Nothing Then
                g_clsLog.LogFormatMessage(
                    clsLog.LogLevel.Basic,
                    "Clamp[Shown] Before={0}, After={1}, WA={2}, Min={3}",
                    before, frm.Bounds, wa, frm.MinimumSize)
            End If
        End If
    End Sub

#End Region

End Module
