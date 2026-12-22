Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmGauge
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        txtコマ寸法係数a = New TextBox()
        txtコマ寸法係数b = New TextBox()
        txtコマ要尺係数a = New TextBox()
        txtコマ要尺係数b = New TextBox()
        lblコマ寸法係数a = New Label()
        lblコマ寸法係数b = New Label()
        lblコマ要尺係数a = New Label()
        lblコマ要尺係数b = New Label()
        dgvData = New ctrDataGridView()
        f_sバンドの種類名 = New DataGridViewTextBoxColumn()
        f_i本幅 = New DataGridViewTextBoxColumn()
        f_dひも幅 = New DataGridViewTextBoxColumn()
        f_dコマ寸法計算値 = New DataGridViewTextBoxColumn()
        f_dコマ要尺計算値 = New DataGridViewTextBoxColumn()
        f_b係数取得区分 = New DataGridViewCheckBoxColumn()
        f_dコマ寸法実測値 = New DataGridViewTextBoxColumn()
        f_dコマ要尺実測値 = New DataGridViewTextBoxColumn()
        f_b実測値使用区分 = New DataGridViewCheckBoxColumn()
        f_s備考 = New DataGridViewTextBoxColumn()
        BindingSourceゲージ = New BindingSource(components)
        f_d実測値使用区分 = New DataGridViewCheckBoxColumn()
        btnキャンセル = New Button()
        btnOK = New Button()
        cmb対象バンドの種類名 = New ComboBox()
        lbl対象バンドの種類名 = New Label()
        btnリセット = New Button()
        btn係数取得 = New Button()
        lbl設定時の寸法単位 = New Label()
        lbl単位 = New Label()
        ToolTip1 = New ToolTip(components)
        CType(dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSourceゲージ, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtコマ寸法係数a
        ' 
        txtコマ寸法係数a.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtコマ寸法係数a.Location = New System.Drawing.Point(315, 32)
        txtコマ寸法係数a.Name = "txtコマ寸法係数a"
        txtコマ寸法係数a.ReadOnly = True
        txtコマ寸法係数a.Size = New System.Drawing.Size(116, 26)
        txtコマ寸法係数a.TabIndex = 3
        txtコマ寸法係数a.TextAlign = HorizontalAlignment.Right
        ToolTip1.SetToolTip(txtコマ寸法係数a, "1コマの寸法、ひも幅に対する係数、1が2D値")
        ' 
        ' txtコマ寸法係数b
        ' 
        txtコマ寸法係数b.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtコマ寸法係数b.Location = New System.Drawing.Point(434, 32)
        txtコマ寸法係数b.Name = "txtコマ寸法係数b"
        txtコマ寸法係数b.ReadOnly = True
        txtコマ寸法係数b.Size = New System.Drawing.Size(116, 26)
        txtコマ寸法係数b.TabIndex = 5
        txtコマ寸法係数b.TextAlign = HorizontalAlignment.Right
        ToolTip1.SetToolTip(txtコマ寸法係数b, "1コマの寸法、プラスする係数、0が2D値・1がひも幅")
        ' 
        ' txtコマ要尺係数a
        ' 
        txtコマ要尺係数a.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtコマ要尺係数a.Location = New System.Drawing.Point(553, 32)
        txtコマ要尺係数a.Name = "txtコマ要尺係数a"
        txtコマ要尺係数a.ReadOnly = True
        txtコマ要尺係数a.Size = New System.Drawing.Size(116, 26)
        txtコマ要尺係数a.TabIndex = 7
        txtコマ要尺係数a.TextAlign = HorizontalAlignment.Right
        ToolTip1.SetToolTip(txtコマ要尺係数a, "1コマに必要な長さ、ひも幅に対する係数、1が2D値")
        ' 
        ' txtコマ要尺係数b
        ' 
        txtコマ要尺係数b.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtコマ要尺係数b.Location = New System.Drawing.Point(672, 32)
        txtコマ要尺係数b.Name = "txtコマ要尺係数b"
        txtコマ要尺係数b.ReadOnly = True
        txtコマ要尺係数b.Size = New System.Drawing.Size(116, 26)
        txtコマ要尺係数b.TabIndex = 9
        txtコマ要尺係数b.TextAlign = HorizontalAlignment.Right
        ToolTip1.SetToolTip(txtコマ要尺係数b, "1コマに必要な長さ、プラスする係数、0が2D値・1がひも幅")
        ' 
        ' lblコマ寸法係数a
        ' 
        lblコマ寸法係数a.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblコマ寸法係数a.AutoSize = True
        lblコマ寸法係数a.Location = New System.Drawing.Point(333, 6)
        lblコマ寸法係数a.Name = "lblコマ寸法係数a"
        lblコマ寸法係数a.Size = New System.Drawing.Size(93, 19)
        lblコマ寸法係数a.TabIndex = 2
        lblコマ寸法係数a.Text = "コマ寸法係数a"
        ' 
        ' lblコマ寸法係数b
        ' 
        lblコマ寸法係数b.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblコマ寸法係数b.AutoSize = True
        lblコマ寸法係数b.Location = New System.Drawing.Point(451, 6)
        lblコマ寸法係数b.Name = "lblコマ寸法係数b"
        lblコマ寸法係数b.Size = New System.Drawing.Size(94, 19)
        lblコマ寸法係数b.TabIndex = 4
        lblコマ寸法係数b.Text = "コマ寸法係数b"
        ' 
        ' lblコマ要尺係数a
        ' 
        lblコマ要尺係数a.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblコマ要尺係数a.AutoSize = True
        lblコマ要尺係数a.Location = New System.Drawing.Point(570, 6)
        lblコマ要尺係数a.Name = "lblコマ要尺係数a"
        lblコマ要尺係数a.Size = New System.Drawing.Size(93, 19)
        lblコマ要尺係数a.TabIndex = 6
        lblコマ要尺係数a.Text = "コマ要尺係数a"
        ' 
        ' lblコマ要尺係数b
        ' 
        lblコマ要尺係数b.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblコマ要尺係数b.AutoSize = True
        lblコマ要尺係数b.Location = New System.Drawing.Point(688, 6)
        lblコマ要尺係数b.Name = "lblコマ要尺係数b"
        lblコマ要尺係数b.Size = New System.Drawing.Size(94, 19)
        lblコマ要尺係数b.TabIndex = 8
        lblコマ要尺係数b.Text = "コマ要尺係数b"
        ' 
        ' dgvData
        ' 
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        dgvData.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvData.AutoGenerateColumns = False
        dgvData.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvData.Columns.AddRange(New DataGridViewColumn() {f_sバンドの種類名, f_i本幅, f_dひも幅, f_dコマ寸法計算値, f_dコマ要尺計算値, f_b係数取得区分, f_dコマ寸法実測値, f_dコマ要尺実測値, f_b実測値使用区分, f_s備考})
        dgvData.DataSource = BindingSourceゲージ
        dgvData.Location = New System.Drawing.Point(12, 66)
        dgvData.Name = "dgvData"
        dgvData.RowHeadersWidth = 51
        dgvData.RowTemplate.Height = 29
        dgvData.Size = New System.Drawing.Size(779, 299)
        dgvData.TabIndex = 12
        ' 
        ' f_sバンドの種類名
        ' 
        f_sバンドの種類名.DataPropertyName = "f_sバンドの種類名"
        f_sバンドの種類名.HeaderText = "f_sバンドの種類名"
        f_sバンドの種類名.MinimumWidth = 6
        f_sバンドの種類名.Name = "f_sバンドの種類名"
        f_sバンドの種類名.Visible = False
        f_sバンドの種類名.Width = 125
        ' 
        ' f_i本幅
        ' 
        f_i本幅.DataPropertyName = "f_i本幅"
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        f_i本幅.DefaultCellStyle = DataGridViewCellStyle1
        f_i本幅.HeaderText = "本幅"
        f_i本幅.MinimumWidth = 6
        f_i本幅.Name = "f_i本幅"
        f_i本幅.ReadOnly = True
        f_i本幅.ToolTipText = "何本幅か"
        f_i本幅.Width = 125
        ' 
        ' f_dひも幅
        ' 
        f_dひも幅.DataPropertyName = "f_dひも幅"
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        f_dひも幅.DefaultCellStyle = DataGridViewCellStyle2
        f_dひも幅.HeaderText = "ひも幅"
        f_dひも幅.MinimumWidth = 6
        f_dひも幅.Name = "f_dひも幅"
        f_dひも幅.ReadOnly = True
        f_dひも幅.ToolTipText = "本幅に相当するひも幅"
        f_dひも幅.Width = 125
        ' 
        ' f_dコマ寸法計算値
        ' 
        f_dコマ寸法計算値.DataPropertyName = "f_dコマ寸法計算値"
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        f_dコマ寸法計算値.DefaultCellStyle = DataGridViewCellStyle3
        f_dコマ寸法計算値.HeaderText = "コマ寸法計算値"
        f_dコマ寸法計算値.MinimumWidth = 6
        f_dコマ寸法計算値.Name = "f_dコマ寸法計算値"
        f_dコマ寸法計算値.ReadOnly = True
        f_dコマ寸法計算値.ToolTipText = "係数をもとに計算したコマのサイズ"
        f_dコマ寸法計算値.Width = 125
        ' 
        ' f_dコマ要尺計算値
        ' 
        f_dコマ要尺計算値.DataPropertyName = "f_dコマ要尺計算値"
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        f_dコマ要尺計算値.DefaultCellStyle = DataGridViewCellStyle4
        f_dコマ要尺計算値.HeaderText = "コマ要尺計算値"
        f_dコマ要尺計算値.MinimumWidth = 6
        f_dコマ要尺計算値.Name = "f_dコマ要尺計算値"
        f_dコマ要尺計算値.ReadOnly = True
        f_dコマ要尺計算値.ToolTipText = "係数をもとに計算した1コマ編むのに必要な長さ"
        f_dコマ要尺計算値.Width = 125
        ' 
        ' f_b係数取得区分
        ' 
        f_b係数取得区分.DataPropertyName = "f_b係数取得区分"
        f_b係数取得区分.HeaderText = "係数取得区分"
        f_b係数取得区分.MinimumWidth = 6
        f_b係数取得区分.Name = "f_b係数取得区分"
        f_b係数取得区分.ToolTipText = "係数の計算に実測値を使用する場合チェックをONにする"
        f_b係数取得区分.Width = 125
        ' 
        ' f_dコマ寸法実測値
        ' 
        f_dコマ寸法実測値.DataPropertyName = "f_dコマ寸法実測値"
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        f_dコマ寸法実測値.DefaultCellStyle = DataGridViewCellStyle5
        f_dコマ寸法実測値.HeaderText = "コマ寸法実測値"
        f_dコマ寸法実測値.MinimumWidth = 6
        f_dコマ寸法実測値.Name = "f_dコマ寸法実測値"
        f_dコマ寸法実測値.ToolTipText = "1コマの寸法(コマの中央-コマの中央)の実測値"
        f_dコマ寸法実測値.Width = 125
        ' 
        ' f_dコマ要尺実測値
        ' 
        f_dコマ要尺実測値.DataPropertyName = "f_dコマ要尺実測値"
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter
        f_dコマ要尺実測値.DefaultCellStyle = DataGridViewCellStyle6
        f_dコマ要尺実測値.HeaderText = "コマ要尺実測値"
        f_dコマ要尺実測値.MinimumWidth = 6
        f_dコマ要尺実測値.Name = "f_dコマ要尺実測値"
        f_dコマ要尺実測値.ToolTipText = "1コマを編むのに必要な長さ"
        f_dコマ要尺実測値.Width = 125
        ' 
        ' f_b実測値使用区分
        ' 
        f_b実測値使用区分.DataPropertyName = "f_b実測値使用区分"
        f_b実測値使用区分.HeaderText = "実測値使用区分"
        f_b実測値使用区分.MinimumWidth = 6
        f_b実測値使用区分.Name = "f_b実測値使用区分"
        f_b実測値使用区分.ToolTipText = "ひもの計算に使う値、ONの時実測値・OFFの時計算値"
        f_b実測値使用区分.Width = 125
        ' 
        ' f_s備考
        ' 
        f_s備考.DataPropertyName = "f_s備考"
        f_s備考.HeaderText = "備考"
        f_s備考.MinimumWidth = 6
        f_s備考.Name = "f_s備考"
        f_s備考.Width = 125
        ' 
        ' BindingSourceゲージ
        ' 
        BindingSourceゲージ.DataMember = "tblGauge"
        BindingSourceゲージ.DataSource = GetType(Tables.dstWork)
        ' 
        ' f_d実測値使用区分
        ' 
        f_d実測値使用区分.DataPropertyName = "f_d実測値使用区分"
        f_d実測値使用区分.HeaderText = "実測値使用区分"
        f_d実測値使用区分.MinimumWidth = 6
        f_d実測値使用区分.Name = "f_d実測値使用区分"
        f_d実測値使用区分.Width = 125
        ' 
        ' btnキャンセル
        ' 
        btnキャンセル.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnキャンセル.Location = New System.Drawing.Point(682, 379)
        btnキャンセル.Name = "btnキャンセル"
        btnキャンセル.Size = New System.Drawing.Size(111, 44)
        btnキャンセル.TabIndex = 16
        btnキャンセル.Text = "キャンセル(&C)"
        ToolTip1.SetToolTip(btnキャンセル, "変更を保存せずに終了します")
        btnキャンセル.UseVisualStyleBackColor = True
        ' 
        ' btnOK
        ' 
        btnOK.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnOK.Location = New System.Drawing.Point(563, 379)
        btnOK.Name = "btnOK"
        btnOK.Size = New System.Drawing.Size(111, 44)
        btnOK.TabIndex = 15
        btnOK.Text = "OK(&O)"
        ToolTip1.SetToolTip(btnOK, "変更を保存して終了します")
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' cmb対象バンドの種類名
        ' 
        cmb対象バンドの種類名.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cmb対象バンドの種類名.DropDownStyle = ComboBoxStyle.DropDownList
        cmb対象バンドの種類名.FormattingEnabled = True
        cmb対象バンドの種類名.Location = New System.Drawing.Point(158, 6)
        cmb対象バンドの種類名.Name = "cmb対象バンドの種類名"
        cmb対象バンドの種類名.Size = New System.Drawing.Size(147, 27)
        cmb対象バンドの種類名.TabIndex = 1
        ToolTip1.SetToolTip(cmb対象バンドの種類名, "対象のバンドの種類名を選択")
        ' 
        ' lbl対象バンドの種類名
        ' 
        lbl対象バンドの種類名.AutoSize = True
        lbl対象バンドの種類名.Location = New System.Drawing.Point(12, 9)
        lbl対象バンドの種類名.Name = "lbl対象バンドの種類名"
        lbl対象バンドの種類名.Size = New System.Drawing.Size(121, 19)
        lbl対象バンドの種類名.TabIndex = 0
        lbl対象バンドの種類名.Text = "対象バンドの種類名"
        ' 
        ' btnリセット
        ' 
        btnリセット.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnリセット.Location = New System.Drawing.Point(12, 379)
        btnリセット.Name = "btnリセット"
        btnリセット.Size = New System.Drawing.Size(111, 44)
        btnリセット.TabIndex = 13
        btnリセット.Text = "リセット(&R)"
        ToolTip1.SetToolTip(btnリセット, "実測値として入力した値をすべてクリアし初期値に戻す")
        btnリセット.UseVisualStyleBackColor = True
        ' 
        ' btn係数取得
        ' 
        btn係数取得.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btn係数取得.Location = New System.Drawing.Point(129, 379)
        btn係数取得.Name = "btn係数取得"
        btn係数取得.Size = New System.Drawing.Size(111, 44)
        btn係数取得.TabIndex = 14
        btn係数取得.Text = "係数取得(&E)"
        ToolTip1.SetToolTip(btn係数取得, "入力した実測値をもとに係数を取得する")
        btn係数取得.UseVisualStyleBackColor = True
        ' 
        ' lbl設定時の寸法単位
        ' 
        lbl設定時の寸法単位.AutoSize = True
        lbl設定時の寸法単位.Location = New System.Drawing.Point(285, 38)
        lbl設定時の寸法単位.Name = "lbl設定時の寸法単位"
        lbl設定時の寸法単位.Size = New System.Drawing.Size(0, 19)
        lbl設定時の寸法単位.TabIndex = 11
        ' 
        ' lbl単位
        ' 
        lbl単位.AutoSize = True
        lbl単位.Location = New System.Drawing.Point(239, 38)
        lbl単位.Name = "lbl単位"
        lbl単位.Size = New System.Drawing.Size(40, 19)
        lbl単位.TabIndex = 10
        lbl単位.Text = "単位:"
        ' 
        ' frmGauge
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(800, 431)
        Controls.Add(lbl設定時の寸法単位)
        Controls.Add(lbl単位)
        Controls.Add(btn係数取得)
        Controls.Add(btnリセット)
        Controls.Add(cmb対象バンドの種類名)
        Controls.Add(lbl対象バンドの種類名)
        Controls.Add(btnキャンセル)
        Controls.Add(btnOK)
        Controls.Add(dgvData)
        Controls.Add(lblコマ要尺係数b)
        Controls.Add(lblコマ要尺係数a)
        Controls.Add(lblコマ寸法係数b)
        Controls.Add(lblコマ寸法係数a)
        Controls.Add(txtコマ要尺係数b)
        Controls.Add(txtコマ要尺係数a)
        Controls.Add(txtコマ寸法係数b)
        Controls.Add(txtコマ寸法係数a)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmGauge"
        StartPosition = FormStartPosition.CenterParent
        Text = "ゲージ"
        CType(dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSourceゲージ, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents txtコマ寸法係数a As TextBox
    Friend WithEvents txtコマ寸法係数b As TextBox
    Friend WithEvents txtコマ要尺係数a As TextBox
    Friend WithEvents txtコマ要尺係数b As TextBox
    Friend WithEvents lblコマ寸法係数a As Label
    Friend WithEvents lblコマ寸法係数b As Label
    Friend WithEvents lblコマ要尺係数a As Label
    Friend WithEvents lblコマ要尺係数b As Label
    Friend WithEvents dgvData As ctrDataGridView
    Friend WithEvents btnキャンセル As Button
    Friend WithEvents btnOK As Button
    Friend WithEvents BindingSourceゲージ As BindingSource
    Friend WithEvents cmb対象バンドの種類名 As ComboBox
    Friend WithEvents lbl対象バンドの種類名 As Label
    Friend WithEvents btnリセット As Button
    Friend WithEvents btn係数取得 As Button
    Friend WithEvents f_d実測値使用区分 As DataGridViewCheckBoxColumn
    Friend WithEvents lbl設定時の寸法単位 As Label
    Friend WithEvents lbl単位 As Label
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents f_sバンドの種類名 As DataGridViewTextBoxColumn
    Friend WithEvents f_i本幅 As DataGridViewTextBoxColumn
    Friend WithEvents f_dひも幅 As DataGridViewTextBoxColumn
    Friend WithEvents f_dコマ寸法計算値 As DataGridViewTextBoxColumn
    Friend WithEvents f_dコマ要尺計算値 As DataGridViewTextBoxColumn
    Friend WithEvents f_b係数取得区分 As DataGridViewCheckBoxColumn
    Friend WithEvents f_dコマ寸法実測値 As DataGridViewTextBoxColumn
    Friend WithEvents f_dコマ要尺実測値 As DataGridViewTextBoxColumn
    Friend WithEvents f_b実測値使用区分 As DataGridViewCheckBoxColumn
    Friend WithEvents f_s備考 As DataGridViewTextBoxColumn
End Class
