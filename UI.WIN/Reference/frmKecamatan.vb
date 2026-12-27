Imports DataAccess
Imports UI.WIN.MAIN.My.Resources
Imports System.Linq
Imports Newtonsoft.Json.Linq

Public Class frmKecamatan
#Region "Declaration"
    Private oFormMode As FORM_MODE = FORM_MODE.FORM_MODE_VIEW
    Private isLoad As Boolean = False
    Private oKECAMATAN As New Reference.clsKecamatan
#End Region
#Region "Function"
    Public Sub LoadMe(ByVal FormMode As Integer, Optional ByVal NoId As String = "")
        oFormMode = FormMode
        txtKDKECAMATAN.Text = NoId
    End Sub
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fn_ChangeFormState()
        fn_LoadLanguage()
        isLoad = True
    End Sub
    Public Sub fn_LoadLanguage()
        Try
            Me.Text = Kecamatan.TITLE

            lKABUPATEN.Text = Kecamatan.KDKABUPATEN & " *"
            lMEMO.Text = Kecamatan.MEMO & " *"
            chkISACTIVE.Text = Kecamatan.ISACTIVE
            chkISDEFAULT.Text = Kecamatan.ISDEFAULT
            lVCLAIM_KODE.Text = Kecamatan.VCLAIM_KODE & " *"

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
        fn_LoadKDKABUPATEN()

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

        grdKDKABUPATEN.Properties.ReadOnly = Status
        txtMEMO.Properties.ReadOnly = Status
        chkISACTIVE.Properties.ReadOnly = Status
        chkISDEFAULT.Properties.ReadOnly = Status
        txtVCLAIM_KODE.Properties.ReadOnly = True
        txtKDSATUSEHAT.Properties.ReadOnly = True
        txtKDSATUSEHAT_PARENT.Properties.ReadOnly = True

        If oFormMode = FORM_MODE.FORM_MODE_ADD Then
            txtKDKECAMATAN.Properties.ReadOnly = False
        Else
            txtKDKECAMATAN.Properties.ReadOnly = True
        End If
    End Sub
    Private Sub fn_EmptyMe()
        grdKDKABUPATEN.ResetText()
        txtMEMO.ResetText()

        chkISACTIVE.Checked = True
        chkISDEFAULT.Checked = False

        txtMEMO.ResetText()
        txtVCLAIM_KODE.ResetText()
        txtKDSATUSEHAT.ResetText()
        txtKDSATUSEHAT_PARENT.ResetText()
    End Sub
    Private Sub fn_LoadData()
        Try
            Dim ds = oKECAMATAN.GetData(txtKDKECAMATAN.Text)

            With ds
                grdKDKABUPATEN.Text = .KDKABUPATEN
                txtMEMO.Text = .MEMO
                chkISACTIVE.Checked = .ISACTIVE
                chkISDEFAULT.Checked = .ISDEFAULT
                txtVCLAIM_KODE.Text = .VCLAIM_KODE
                txtKDSATUSEHAT.Text = .KDSATUSEHAT
                txtKDSATUSEHAT_PARENT.Text = .KDSATUSEHAT_PARENT
            End With
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Function fn_Validate() As Boolean
        Try
            fn_Validate = True
            If grdKDKABUPATEN.Text = String.Empty Then
                grdKDKABUPATEN.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                grdKDKABUPATEN.ErrorText = Statement.ErrorRequired

                grdKDKABUPATEN.Focus()
                fn_Validate = False
                Exit Function
            End If
            'If txtVCLAIM_KODE.Text = String.Empty Then
            '    txtVCLAIM_KODE.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
            '    txtVCLAIM_KODE.ErrorText = Statement.ErrorRequired

            '    txtVCLAIM_KODE.Focus()
            '    fn_Validate = False
            '    Exit Function
            'End If
            If txtMEMO.Text = String.Empty Then
                txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                txtMEMO.ErrorText = Statement.ErrorRequired

                txtMEMO.Focus()
                fn_Validate = False
                Exit Function
            End If
            'If oFormMode = FORM_MODE.FORM_MODE_ADD Then
            '    If oKECAMATAN.IsExist(txtMEMO.Text.ToUpper.Trim, grdKDKABUPATEN.EditValue) = True Then
            '        txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
            '        txtMEMO.ErrorText = Statement.ErrorRegistered

            '        txtMEMO.Focus()
            '        fn_Validate = False
            '        Exit Function
            '    End If
            'Else
            '    If txtMEMO.Text.Trim.ToUpper <> oKECAMATAN.GetData(sNoId).MEMO Then
            '        If oKECAMATAN.IsExist(txtMEMO.Text.ToUpper.Trim, grdKDKABUPATEN.EditValue) = True Then
            '            txtMEMO.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
            '            txtMEMO.ErrorText = Statement.ErrorRegistered

            '            txtMEMO.Focus()
            '            fn_Validate = False
            '            Exit Function
            '        End If
            '    End If
            'End If
            If txtKDSATUSEHAT.Text <> "" Then
                Dim dsCek = oKECAMATAN.GetDataByKodeSatuSehatKecamatan(txtKDSATUSEHAT.Text)
                If dsCek IsNot Nothing Then
                    MsgBox("Sudah ada kode satu sehat kecamatan " & dsCek.MEMO, MsgBoxStyle.Exclamation, Me.Text)
                    txtKDSATUSEHAT.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                    txtKDSATUSEHAT.ErrorText = Statement.ErrorRequired

                    txtKDSATUSEHAT.Focus()
                    fn_Validate = False
                    Exit Function
                End If
            End If
            If txtVCLAIM_KODE.Text <> "" Then
                Dim dsCek = oKECAMATAN.GetDataByKodeBPJSKecamatan(txtVCLAIM_KODE.Text)
                If dsCek IsNot Nothing Then
                    MsgBox("Sudah ada kode BPJS kecamatan " & dsCek.MEMO, MsgBoxStyle.Exclamation, Me.Text)
                    txtVCLAIM_KODE.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                    txtVCLAIM_KODE.ErrorText = Statement.ErrorRequired

                    txtVCLAIM_KODE.Focus()
                    fn_Validate = False
                    Exit Function
                End If
            End If
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
    Private Function fn_Save() As Boolean
        Try
            ' ***** HEADER *****
            Dim ds = oKECAMATAN.GetStructureHeader
            With ds
                Try
                    .DATECREATED = oKECAMATAN.GetData(txtKDKECAMATAN.Text).DATECREATED
                Catch oErr As Exception
                    .DATECREATED = Now
                End Try
                .DATEUPDATED = Now
                .KDKECAMATAN = txtKDKECAMATAN.Text
                .KDKABUPATEN = IIf(String.IsNullOrEmpty(grdKDKABUPATEN.EditValue), String.Empty, grdKDKABUPATEN.EditValue)
                Dim oKabupaten As New Reference.clsKabupaten
                .KDPROPINSI = oKabupaten.GetData(.KDKABUPATEN).KDPROPINSI
                .MEMO = txtMEMO.Text
                .ISACTIVE = chkISACTIVE.Checked
                .ISDEFAULT = chkISDEFAULT.Checked
                .VCLAIM_KODE = txtVCLAIM_KODE.Text.Trim
                .KDSATUSEHAT = txtKDSATUSEHAT.Text.Trim
                .KDSATUSEHAT_PARENT = txtKDSATUSEHAT_PARENT.Text.Trim
            End With

            If oFormMode = FORM_MODE.FORM_MODE_ADD Then
                Try
                    fn_Save = oKECAMATAN.InsertData(ds)
                Catch oErr As Exception
                    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
                End Try
            ElseIf oFormMode = FORM_MODE.FORM_MODE_EDIT Then
                Try
                    fn_Save = oKECAMATAN.UpdateData(ds)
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
    Private Sub fn_LoadKDKABUPATEN()
        Dim oKABUPATEN As New Reference.clsKabupaten
        Try
            Dim dsKABUPATEN = From x In oKABUPATEN.GetData
                              Where x.ISACTIVE = True
                              Select x.KDKABUPATEN, PROPINSI = x.M_PROPINSI.MEMO, x.MEMO

            grdKDKABUPATEN.Properties.DataSource = dsKABUPATEN.ToList()
            grdKDKABUPATEN.Properties.ValueMember = "KDKABUPATEN"
            grdKDKABUPATEN.Properties.DisplayMember = "MEMO"
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadKecamatan(ByVal KodePropinsi As String)
        Try
            Dim oSetKoneksi As New Brigging.clsSetKoneksi
            Dim uTime As Integer = 0

            If sVclaim_ConsId <> "" Then
                uTime = (DateTime.UtcNow - New DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds
                Dim dsSetKoneksi = oSetKoneksi.GetDataVClaimReferensiKecamatan(sVclaim_Url, sVclaim_ConsId, sVclaim_SecreatKey, sVclaim_UserKey, uTime, KodePropinsi)

                If dsSetKoneksi <> "" Then
                    Try
                        Dim allData = JObject.Parse(dsSetKoneksi)

                        Dim table As DataTable

                        table = New DataTable("M_TABEL")
                        table.Columns.Add("kode")
                        table.Columns.Add("nama")

                        Dim dsData = oSetKoneksi.Decrypt(allData("response"), sVclaim_ConsId & sVclaim_SecreatKey & uTime)
                        Dim ds = JObject.Parse(dsData)

                        For Each item In ds("list")
                            table.Rows.Add(New String() {item("kode"), item("nama")})
                        Next

                        grdKECAMATAN.Properties.DataSource = table
                        grdKECAMATAN.Properties.ValueMember = "kode"
                        grdKECAMATAN.Properties.DisplayMember = "nama"

                        grdKECAMATAN.ShowPopup()

                    Catch oErr As Exception
                        MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message & vbCrLf & vbCrLf & "Result : " & vbCrLf & dsSetKoneksi, MsgBoxStyle.Exclamation, Me.Text)
                    End Try
                End If
            Else
                MsgBox("Koneksi Tidak ditemukan", MsgBoxStyle.Exclamation, Me.Text)
            End If

        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub grdKDKABUPATEN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles grdKDKABUPATEN.KeyPress
        If grdKDKABUPATEN.Text = String.Empty Then Exit Sub
        Dim oKabupaten As New Reference.clsKabupaten
        If Asc(e.KeyChar) = 13 Then
            fn_LoadKecamatan(oKabupaten.GetData(grdKDKABUPATEN.EditValue).VCLAIM_KODE)
        End If
    End Sub
    Private Sub grdKECAMATAN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles grdKECAMATAN.KeyPress
        If grdKECAMATAN.Text = String.Empty Then Exit Sub
        If Asc(e.KeyChar) = 13 Then
            txtVCLAIM_KODE.Text = grdKECAMATAN.EditValue
            txtMEMO.Text = grdKECAMATAN.Text
        End If
    End Sub
    Private Sub grdKECAMATAN_EditValueChanged(sender As Object, e As EventArgs) Handles grdKECAMATAN.EditValueChanged
        If isLoad = True Then
            If grdKECAMATAN.Text = String.Empty Then Exit Sub
            txtVCLAIM_KODE.Text = grdKECAMATAN.EditValue
            txtMEMO.Text = grdKECAMATAN.Text
        End If
    End Sub
    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        If grdKDKABUPATEN.Text = String.Empty Then Exit Sub
        Dim oKabupaten As New Reference.clsKabupaten
        fn_LoadKecamatan(oKabupaten.GetData(grdKDKABUPATEN.EditValue).VCLAIM_KODE)
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If grdKDKABUPATEN.Text <> "" Then
            Try
                Dim oPropinsi As New Reference.clsKabupaten
                Dim dsProinsi = oPropinsi.GetData(grdKDKABUPATEN.EditValue)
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
                Dim res As String = SatusehatAuth.Getdistricts1(SatuSehat_Production, SatuSehat_token, CInt(KodeParent))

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
            MsgBox("Kabupaten/Kota Kosong", MsgBoxStyle.Exclamation, Me.Text)
        End If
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
    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        If grdKDKABUPATEN.Text = "" Then
            MsgBox("Kabupaten/Kota Kosong", MsgBoxStyle.Exclamation, Me.Text)
            Exit Sub
        End If

        Dim frmKABUPATEN As New frmKabupaten
        Try
            frmKABUPATEN.LoadMe(FORM_MODE.FORM_MODE_EDIT, grdKDKABUPATEN.EditValue)
            frmKABUPATEN.ShowDialog(Me)
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        Finally
            If Not frmKABUPATEN Is Nothing Then frmKABUPATEN.Dispose()
            frmKABUPATEN = Nothing
        End Try
    End Sub
#End Region
End Class