Imports DataAccess
Imports UI.WIN.MAIN.My.Resources
Imports System.Linq
Imports Newtonsoft.Json.Linq

Public Class frmKelurahan
#Region "Declaration"
    Private oFormMode As FORM_MODE = FORM_MODE.FORM_MODE_VIEW
    Private isLoad As Boolean = False
    Private oKELURAHAN As New Reference.clsKelurahan
#End Region
#Region "Function"
    Public Sub LoadMe(ByVal FormMode As Integer, Optional ByVal NoId As String = "")
        oFormMode = FormMode
        txtKDKELURAHAN.Text = NoId
    End Sub
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fn_ChangeFormState()
        fn_LoadLanguage()
        isLoad = True
    End Sub
    Public Sub fn_LoadLanguage()
        Try
            Me.Text = Kelurahan.TITLE

            lKECAMATAN.Text = Kelurahan.KDKECAMATAN & " *"
            lMEMO.Text = Kelurahan.MEMO & " *"
            chkISACTIVE.Text = Kelurahan.ISACTIVE
            chkISDEFAULT.Text = Kelurahan.ISDEFAULT
            lKODEPOS.Text = Kelurahan.KODEPOS & " *"

            btnSaveNew.Caption = Caption.FormSaveNew
            btnSaveClose.Caption = Caption.FormSaveClose
            btnClose.Caption = Caption.FormClose
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub Form_Closing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        sCode = txtMEMO.Text.Trim.ToUpper
    End Sub
    Private Sub fn_ChangeFormState()
        fn_LoadKDPROPINSI()

        Select Case oFormMode
            Case FORM_MODE.FORM_MODE_VIEW
                fn_ViewMode(True)
                fn_LoadData()
            Case FORM_MODE.FORM_MODE_ADD
                fn_ViewMode(False)
                fn_EmptyMe()
            Case FORM_MODE.FORM_MODE_EDIT
                fn_ViewMode(False)
                fn_LoadData()
            Case Else
                fn_ViewMode(True)
        End Select
    End Sub
    Private Sub fn_ViewMode(ByVal Status As Boolean)
        btnSaveNew.Enabled = Not Status
        btnSaveClose.Enabled = Not Status

        grdKDKECAMATAN.Properties.ReadOnly = Status
        txtMEMO.Properties.ReadOnly = Status
        chkISACTIVE.Properties.ReadOnly = Status
        chkISDEFAULT.Properties.ReadOnly = Status
        txtKODEPOS.Properties.ReadOnly = Status
        txtKDSATUSEHAT.Properties.ReadOnly = True
        txtKDSATUSEHAT_PARENT.Properties.ReadOnly = True

        If oFormMode = FORM_MODE.FORM_MODE_ADD Then
            txtKDKELURAHAN.Properties.ReadOnly = False
        Else
            txtKDKELURAHAN.Properties.ReadOnly = True
        End If
    End Sub
    Private Sub fn_EmptyMe()
        grdKDKECAMATAN.ResetText()
        txtMEMO.ResetText()

        chkISACTIVE.Checked = True
        chkISDEFAULT.Checked = False

        txtMEMO.ResetText()
        txtKDSATUSEHAT.ResetText()
        txtKDSATUSEHAT_PARENT.ResetText()
    End Sub
    Private Sub fn_LoadData()
        Try
            Dim ds = oKELURAHAN.GetData(txtKDKELURAHAN.Text)

            With ds
                grdKDKECAMATAN.Text = .KDKECAMATAN
                txtMEMO.Text = .MEMO
                chkISACTIVE.Checked = .ISACTIVE
                chkISDEFAULT.Checked = .ISDEFAULT
                txtKODEPOS.Text = .KODEPOS
                txtKDSATUSEHAT.Text = .KDSATUSEHAT
                txtKDSATUSEHAT_PARENT.Text = .KDSATUSEHAT_PARENT

                grdKDPROPINSI.Text = .M_KECAMATAN.M_KABUPATEN.KDPROPINSI

                If grdKDPROPINSI.Text <> "" Then
                    fn_LoadKDKABUPATEN(grdKDPROPINSI.EditValue)
                    grdKDKABUPATEN.Text = .M_KECAMATAN.KDKABUPATEN
                End If

                If grdKDKABUPATEN.Text <> "" Then
                    fn_LoadKECAMATAN(grdKDKABUPATEN.EditValue)
                    grdKDKECAMATAN.Text = .KDKECAMATAN
                End If
            End With
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Function fn_Validate() As Boolean
        Try
            fn_Validate = True
            If grdKDKECAMATAN.Text = String.Empty Then
                grdKDKECAMATAN.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                grdKDKECAMATAN.ErrorText = Statement.ErrorRequired

                grdKDKECAMATAN.Focus()
                fn_Validate = False
                Exit Function
            End If
            If txtKODEPOS.Text = String.Empty Then
                txtKODEPOS.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                txtKODEPOS.ErrorText = Statement.ErrorRequired

                txtKODEPOS.Focus()
                fn_Validate = False
                Exit Function
            End If
            If txtMEMO.Text = String.Empty Then
                txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                txtMEMO.ErrorText = Statement.ErrorRequired

                txtMEMO.Focus()
                fn_Validate = False
                Exit Function
            End If
            If txtKDSATUSEHAT.Text <> "" Then
                Dim dsCek = oKELURAHAN.GetDataByKodeSatuSehatKelurahan(txtKDSATUSEHAT.Text)
                If dsCek IsNot Nothing Then
                    MsgBox("Sudah ada kode satu sehat kelurahan " & dsCek.MEMO, MsgBoxStyle.Exclamation, Me.Text)
                    txtKDSATUSEHAT.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                    txtKDSATUSEHAT.ErrorText = Statement.ErrorRequired

                    txtKDSATUSEHAT.Focus()
                    fn_Validate = False
                    Exit Function
                End If
            End If
            'If oFormMode = FORM_MODE.FORM_MODE_ADD Then
            '    If oKELURAHAN.IsExist(txtMEMO.Text.ToUpper.Trim) = True Then
            '        txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
            '        txtMEMO.ErrorText = Statement.ErrorRegistered

            '        txtMEMO.Focus()
            '        fn_Validate = False
            '        Exit Function
            '    End If
            'Else
            '    If txtMEMO.Text.Trim.ToUpper <> oKELURAHAN.GetData(sNoId).MEMO Then
            '        If oKELURAHAN.IsExist(txtMEMO.Text.ToUpper.Trim) = True Then
            '            txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
            '            txtMEMO.ErrorText = Statement.ErrorRegistered

            '            txtMEMO.Focus()
            '            fn_Validate = False
            '            Exit Function
            '        End If
            '    End If
            'End If
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
    Private Function fn_Save() As Boolean
        Try
            ' ***** HEADER *****
            Dim ds = oKELURAHAN.GetStructureHeader
            With ds
                Try
                    .DATECREATED = oKELURAHAN.GetData(txtKDKELURAHAN.Text).DATECREATED
                Catch oErr As Exception
                    .DATECREATED = Now
                End Try
                .DATEUPDATED = Now

                .KDKELURAHAN = txtKDKELURAHAN.Text
                .KDKECAMATAN = IIf(String.IsNullOrEmpty(grdKDKECAMATAN.EditValue), String.Empty, grdKDKECAMATAN.EditValue)
                .MEMO = txtMEMO.Text
                .ISACTIVE = chkISACTIVE.Checked
                .ISDEFAULT = chkISDEFAULT.Checked
                .KODEPOS = txtKODEPOS.Text.ToString.Trim
                .KDSATUSEHAT = txtKDSATUSEHAT.Text.Trim
                .KDSATUSEHAT_PARENT = txtKDSATUSEHAT_PARENT.Text.Trim
            End With

            If oFormMode = FORM_MODE.FORM_MODE_ADD Then
                Try
                    fn_Save = oKELURAHAN.InsertData(ds)
                Catch oErr As Exception
                    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
                End Try
            ElseIf oFormMode = FORM_MODE.FORM_MODE_EDIT Then
                Try
                    fn_Save = oKELURAHAN.UpdateData(ds)
                Catch oErr As Exception
                    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
                End Try
            End If
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
            fn_Save = False
        End Try
    End Function
#End Region
#Region "Command Button"
    Private Sub frmItem_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F12
                btnClose_Click()
            Case Keys.F2
                If btnSaveNew.Enabled = True Then
                    btnSaveNew_Click()
                End If
            Case Keys.F3
                If btnSaveClose.Enabled = True Then
                    btnSaveClose_Click()
                End If
        End Select
    End Sub
    Private Sub btnSaveNew_Click() Handles btnSaveNew.ItemClick
        If fn_Validate() = False Then Exit Sub
        If MsgBox(Statement.SaveQuestion, MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then Exit Sub
        If fn_Save() = False Then
            MsgBox(Statement.SaveFail, MsgBoxStyle.Exclamation, Me.Text)
        Else
            MsgBox(Statement.SaveSuccess, MsgBoxStyle.Information, Me.Text)
            sStatusSave = "NEW"
            Me.Close()
        End If
    End Sub
    Private Sub btnSaveClose_Click() Handles btnSaveClose.ItemClick
        If fn_Validate() = False Then Exit Sub
        If MsgBox(Statement.SaveQuestion, MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then Exit Sub
        If fn_Save() = False Then
            MsgBox(Statement.SaveFail, MsgBoxStyle.Exclamation, Me.Text)
        Else
            MsgBox(Statement.SaveSuccess, MsgBoxStyle.Information, Me.Text)
            Me.Close()
        End If
    End Sub
    Private Sub btnClose_Click() Handles btnClose.ItemClick
        Me.Close()
    End Sub
#End Region
#Region "Lookup / Event"
    Private Sub fn_LoadKDPROPINSI()
        Dim oPRONISI As New Reference.clsPropinsi
        Try
            grdKDPROPINSI.Properties.DataSource = oPRONISI.GetData.Where(Function(x) x.ISACTIVE = True).ToList()
            grdKDPROPINSI.Properties.ValueMember = "KDPROPINSI"
            grdKDPROPINSI.Properties.DisplayMember = "MEMO"
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadKDKABUPATEN(ByVal KodePropinsi As String)
        Dim oKABUPATEN As New Reference.clsKabupaten
        Try
            Dim dsKABUPATEN = From x In oKABUPATEN.GetDataByKodePropinsi(KodePropinsi)
                              Where x.ISACTIVE = True
                              Select x.KDKABUPATEN, PROPINSI = x.M_PROPINSI.MEMO, x.MEMO

            grdKDKABUPATEN.Properties.DataSource = dsKABUPATEN.ToList()
            grdKDKABUPATEN.Properties.ValueMember = "KDKABUPATEN"
            grdKDKABUPATEN.Properties.DisplayMember = "MEMO"
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadKECAMATAN(ByVal KodeKabupaten As String)
        Dim oKECAMATAN As New Reference.clsKecamatan
        Try
            Dim dsKABUPATEN = From x In oKECAMATAN.GetDataByKodeKabupaten(KodeKabupaten)
                              Where x.ISACTIVE = True
                              Select x.KDKECAMATAN, PROPINSI = x.M_KABUPATEN.M_PROPINSI.MEMO, KABUPATEN = x.M_KABUPATEN.MEMO, x.MEMO

            grdKDKECAMATAN.Properties.DataSource = dsKABUPATEN.ToList()
            grdKDKECAMATAN.Properties.ValueMember = "KDKECAMATAN"
            grdKDKECAMATAN.Properties.DisplayMember = "MEMO"
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub grdKDSATUSEHAT_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDSATUSEHAT.EditValueChanged
        If isLoad = True Then
            If grvKDSATUSEHAT.GetFocusedRowCellValue("PARENT_CODE") Is Nothing Then
                Exit Sub
            End If

            txtKDSATUSEHAT.Text = grdKDSATUSEHAT.EditValue
            txtKDSATUSEHAT_PARENT.Text = grvKDSATUSEHAT.GetFocusedRowCellValue("PARENT_CODE")
        End If
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If grdKDKECAMATAN.Text <> "" Then
            Try
                Dim oPropinsi As New Reference.clsKecamatan
                Dim dsProinsi = oPropinsi.GetData(grdKDKECAMATAN.EditValue)
                Dim KodeParent As String = String.Empty

                If dsProinsi IsNot Nothing Then
                    KodeParent = dsProinsi.KDSATUSEHAT
                End If

                If KodeParent = "" Then
                    MsgBox("Kabupaten/Kota Parent Kosong", MsgBoxStyle.Exclamation, Me.Text)
                    Exit Sub
                End If

                Dim SatuSehat_token As String = frmReportKirimRMEBPJS.GetTokenAccessUpdate()

                Dim table As New DataTable("M_TABEL")
                table.Columns.Add("CODE", GetType(String))
                table.Columns.Add("PARENT_CODE", GetType(String))
                table.Columns.Add("BPS_CODE", GetType(String))
                table.Columns.Add("NAME", GetType(String))

                ' 1. Ambil respons mentah dari GetProvincesV2 (format "status: json")
                Dim res As String = SatusehatAuth.Getsubdistricts1(SatuSehat_Production, SatuSehat_token, CInt(KodeParent))

                ' 2. Pisahkan status dan body JSON
                Dim separatorIndex As Integer = res.IndexOf(":")
                If separatorIndex < 0 Then
                    Throw New Exception("Respons tidak valid: " & res)
                End If

                Dim statusCode As String = res.Substring(0, separatorIndex).Trim()
                Dim jsonBody As String = res.Substring(separatorIndex + 1).Trim()

                ' 3. Parse JSON sekali saja
                Dim ds As JObject = JObject.Parse(jsonBody)

                ' 4. Cek error
                If ds("error").Value(Of Boolean)() Then
                    Throw New Exception(ds("message").Value(Of String)())
                End If

                ' 5. Isi DataTable (perhatikan nama field huruf kecil)
                For Each item In ds("data")
                    table.Rows.Add(New String() {
                item("code").Value(Of String)(),
                item("parent_code").Value(Of String)(),
                item("bps_code").Value(Of String)(),
                item("name").Value(Of String)()
            })
                Next

                ' 6. Bind ke LookUpEdit
                grdKDSATUSEHAT.Properties.DataSource = table
                grdKDSATUSEHAT.Properties.ValueMember = "CODE"
                grdKDSATUSEHAT.Properties.DisplayMember = "NAME"

                grdKDSATUSEHAT.ShowPopup()

            Catch ex As Exception
                MessageBox.Show("Gagal memuat data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MsgBox("Kecamatan Kosong", MsgBoxStyle.Exclamation, Me.Text)
        End If
    End Sub
    Private Sub grdKDPROPINSI_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDPROPINSI.EditValueChanged
        If isLoad = True Then
            If grdKDPROPINSI.Text <> "" Then
                fn_LoadKDKABUPATEN(grdKDPROPINSI.EditValue)
            End If
        End If
    End Sub
    Private Sub grdKDKABUPATEN_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDKABUPATEN.EditValueChanged
        If isLoad = True Then
            If grdKDKABUPATEN.Text <> "" Then
                fn_LoadKECAMATAN(grdKDKABUPATEN.EditValue)
            End If
        End If
    End Sub
    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        If grdKDKECAMATAN.Text = "" Then
            MsgBox("Kecamatan Kosong", MsgBoxStyle.Exclamation, Me.Text)
            Exit Sub
        End If

        Dim frmKecamatan As New frmKecamatan
        Try
            frmKecamatan.LoadMe(FORM_MODE.FORM_MODE_EDIT, grdKDKECAMATAN.EditValue)
            frmKecamatan.ShowDialog(Me)
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        Finally
            If Not frmKecamatan Is Nothing Then frmKecamatan.Dispose()
            frmKecamatan = Nothing
        End Try
    End Sub
#End Region
End Class