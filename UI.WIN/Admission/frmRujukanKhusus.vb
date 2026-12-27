Imports DataAccess
Imports UI.WIN.MAIN.My.Resources
Imports System.Linq
Imports Newtonsoft.Json.Linq

Public Class frmRujukanKhusus
#Region "Declaration"
    Private oFormMode As FORM_MODE = FORM_MODE.FORM_MODE_VIEW
    Private isLoad As Boolean = False
    Private oRujukan As New Admission.clsRujukanKhusus
    Private sNoid As String

#End Region
#Region "Function"
    Public Sub LoadMe(ByVal FormMode As Integer, Optional ByVal NoId As String = "")
        oFormMode = FormMode
        sNoid = NoId
    End Sub
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fn_ChangeFormState()
        fn_LoadLanguage()
        isLoad = True
    End Sub
    Public Sub fn_LoadLanguage()
        Try
            Me.Text = Rujukan.TITLE

            lKDRUJUKANKHUSUS.Text = Rujukan.KDRUJUKAN

            btnSaveNew.Caption = Caption.FormSaveNew
            btnSaveClose.Caption = Caption.FormSaveClose
            btnClose.Caption = Caption.FormClose
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub Form_Closing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        sCode = txtCODE.Text.Trim.ToUpper
    End Sub
    Private Sub fn_ChangeFormState()
        fn_LoadKDDIAGNOSA()
        fn_LoadKDPROSEDUR()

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

        txtNOMORRUJUKAN.Properties.ReadOnly = Status
        txtDATERUJUKANAWAL.Properties.ReadOnly = True
        txtDATERUJUKANAKHIR.Properties.ReadOnly = True
        txtKDCUSTOMER.Properties.ReadOnly = True
        grvDetail_Diagnosa.OptionsBehavior.ReadOnly = Status
        grvDetail_Prosedur.OptionsBehavior.ReadOnly = Status

    End Sub
    Private Sub fn_EmptyMe()
        txtCODE.Text = "<--- AUTO --->"
        txtNOMORRUJUKAN.ResetText()
        txtKDCUSTOMER.ResetText()
        txtDATERUJUKANAWAL.ResetText()
        txtDATERUJUKANAKHIR.ResetText()
    End Sub
    Private Sub fn_LoadData()
        Try
            Dim ds = oRujukan.GetData(sNoid)

            With ds
                txtCODE.Text = .KDRUJUKANKHUSUS
                txtNOMORRUJUKAN.Text = .NOMORRUJUKAN
                txtKDCUSTOMER.Text = .KDCUSTOMER
                txtDATERUJUKANAWAL.Text = .DATE_RUJUKANAWAL
                txtDATERUJUKANAKHIR.Text = .DATE_RUJUKANAKHIR

                BindingSource1.DataSource = oRujukan.GetDataDetail1.Where(Function(x) x.KDRUJUKANKHUSUS = .KDRUJUKANKHUSUS).OrderBy(Function(x) x.SEQ).ToList()
                grdDetail_Diagnosa.DataSource = BindingSource1

                BindingSource2.DataSource = oRujukan.GetDataDetail2.Where(Function(x) x.KDRUJUKANKHUSUS = .KDRUJUKANKHUSUS).OrderBy(Function(x) x.SEQ).ToList()
                grdDetail_Prosedur.DataSource = BindingSource2

            End With
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Function fn_Validate() As Boolean
        Try
            fn_Validate = True
            If txtKDCUSTOMER.Text = String.Empty Then
                txtKDCUSTOMER.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                txtKDCUSTOMER.ErrorText = Statement.ErrorRequired

                txtKDCUSTOMER.Focus()
                fn_Validate = False
                Exit Function
            End If
            If txtNOMORRUJUKAN.Text = String.Empty Then
                txtNOMORRUJUKAN.ErrorIconAlignment = ErrorIconAlignment.MiddleRight
                txtNOMORRUJUKAN.ErrorText = Statement.ErrorRequired

                txtNOMORRUJUKAN.Focus()
                fn_Validate = False
                Exit Function
            End If

            grvDetail_Diagnosa.UpdateCurrentRow()

            If grvDetail_Diagnosa.RowCount < 2 Then
                MsgBox(Statement.ErrorDetail, MsgBoxStyle.Exclamation, Me.Text)
                fn_Validate = False
                Exit Function
            End If
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
    Private Function fn_RequestInsertRujukanKhusus(ByVal NomorRujukan As String) As String
        Try
            Dim oDoctor As New Reference.clsDoctor
            Dim jsonRequest As String = String.Empty
            Dim oDepartment As New Reference.clsDepartment

            Dim listDiagnosa As New List(Of String)

            For i As Integer = 0 To grvDetail_Diagnosa.RowCount - 2
                If i = 0 Then
                    listDiagnosa.Add(" { " & """kode"": """ & "P;" & grvDetail_Diagnosa.GetRowCellValue(i, colKDDIAGNOSA) & """ } ")
                Else
                    listDiagnosa.Add(" { " & """kode"": """ & "S;" & grvDetail_Diagnosa.GetRowCellValue(i, colKDDIAGNOSA) & """ } ")
                End If
            Next

            Dim listProsedur As New List(Of String)

            For i As Integer = 0 To grvDetail_Prosedur.RowCount - 2
                listProsedur.Add(" { " & """kode"": """ & grvDetail_Prosedur.GetRowCellValue(i, colKDPROSEDUR) & """ } ")
            Next

            jsonRequest = " { "
            jsonRequest &= """noRujukan"": """ & NomorRujukan & """, "
            jsonRequest &= """diagnosa"": "
            jsonRequest &= "[ "

            jsonRequest &= String.Join(",", listDiagnosa.ToArray)

            jsonRequest &= "], "

            jsonRequest &= """procedure"": "
            jsonRequest &= "[ "

            jsonRequest &= String.Join(",", listProsedur.ToArray)

            jsonRequest &= "], "
            jsonRequest &= """user"": """ & sUserID & """ "

            jsonRequest &= "} "

            fn_RequestInsertRujukanKhusus = jsonRequest

        Catch oErr As Exception
            fn_RequestInsertRujukanKhusus = ""
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
    Private Function fn_InsertRujukanKhusus(ByVal jsonRequest As String, ByVal uTime As Integer) As String
        Try
            Dim oSetKoneksi As New Brigging.clsSetKoneksi
            Dim dsDataSetKoneksi = oSetKoneksi.GetData().FirstOrDefault(Function(x) x.ISACTIVE = True And x.NAME_DISPLAY = "VCLAIM")

            If dsDataSetKoneksi IsNot Nothing Then
                Dim dsSetKoneksi = oSetKoneksi.InsertRujukanKhusus(dsDataSetKoneksi.ALAMATWEB, dsDataSetKoneksi.CONSID, dsDataSetKoneksi.SECREATKEY, dsDataSetKoneksi.USER_KEY, uTime, jsonRequest)

                If dsSetKoneksi <> "" Then
                    Dim allData = JObject.Parse(dsSetKoneksi)

                    Dim CodeResponse As String = String.Empty
                    Dim messageResponse As String = String.Empty

                    CodeResponse = IIf(IsDBNull(allData.Item("metaData").Item("code")) = True, "", allData.Item("metaData").Item("code"))
                    messageResponse = allData("metaData")("message").ToString

                    If CodeResponse = "200" Then
                        fn_InsertRujukanKhusus = allData("response")
                    Else
                        fn_InsertRujukanKhusus = ""
                        MsgBox(CodeResponse & " - " & messageResponse, MsgBoxStyle.Exclamation, Me.Text)
                        Exit Function
                    End If
                Else
                    fn_InsertRujukanKhusus = ""
                    MsgBox("Insert Rencana Kontrol Gagal", MsgBoxStyle.Exclamation, Me.Text)
                End If
            Else
                fn_InsertRujukanKhusus = ""
                MsgBox("Koneksi Tidak ditemukan", MsgBoxStyle.Exclamation, Me.Text)
            End If
        Catch oErr As Exception
            fn_InsertRujukanKhusus = ""
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
    Private Function fn_Save() As Boolean
        Try
            Dim jsonRequest As String = String.Empty
            Dim jsonResponse As String = String.Empty
            Dim oSetKoneksi As New Brigging.clsSetKoneksi
            Dim uTime As Integer = (DateTime.UtcNow - New DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds

            jsonRequest = fn_RequestInsertRujukanKhusus(txtNOMORRUJUKAN.Text)

            If jsonRequest <> "" Then
                jsonResponse = fn_InsertRujukanKhusus(jsonRequest, uTime)
                If jsonResponse <> "" Then
                    Dim dsDataSetKoneksi = oSetKoneksi.GetData().FirstOrDefault(Function(x) x.ISACTIVE = True And x.NAME_DISPLAY = "VCLAIM")
                    Dim DataDecrypt = JObject.Parse(oSetKoneksi.Decrypt(jsonResponse, dsDataSetKoneksi.CONSID & dsDataSetKoneksi.SECREATKEY & uTime))
                    txtDATERUJUKANAWAL.Text = DataDecrypt.Item("rujukan")("tglrujukan_awal").ToString()
                    txtDATERUJUKANAKHIR.Text = DataDecrypt.Item("rujukan")("tglrujukan_berakhir").ToString()
                Else
                    fn_Save = False
                    Exit Function
                End If
            Else
                fn_Save = False
                Exit Function
            End If

            ' ***** HEADER *****
            Dim ds = oRujukan.GetStructureHeader
            With ds
                Try
                    .DATECREATED = oRujukan.GetData(sNoid).DATECREATED
                Catch oErr As Exception
                    .DATECREATED = Now
                End Try

                .DATEUPDATED = Now
                .KDRUJUKANKHUSUS = sNoid
                .KDCUSTOMER = txtKDCUSTOMER.Text
                .NOMORRUJUKAN = txtNOMORRUJUKAN.Text
                .MEMO = jsonRequest
                .KDUSER = sUserID
                .DATE_RUJUKANAWAL = txtDATERUJUKANAWAL.Text
                .DATE_RUJUKANAKHIR = txtDATERUJUKANAKHIR.Text
                Try
                    .RESPON = oRujukan.GetData(sNoid).RESPON
                Catch oErr As Exception
                    .RESPON = jsonResponse
                End Try

            End With

            Dim arrDetail1 = oRujukan.GetStructureDetail1List
            For i As Integer = 0 To grvDetail_Diagnosa.RowCount - 2
                Dim dsDetail = oRujukan.GetStructureDetail1
                With dsDetail
                    .SEQ = i
                    .KDRUJUKANKHUSUS = ds.KDRUJUKANKHUSUS
                    .KDDIAGNOSA = grvDetail_Diagnosa.GetRowCellValue(i, colKDDIAGNOSA)
                    .REMARKS = ""
                End With
                arrDetail1.Add(dsDetail)
            Next
            ' ***** PROSEDUR *****
            Dim arrDetail2 = oRujukan.GetStructureDetail2List
            For i As Integer = 0 To grvDetail_Prosedur.RowCount - 2
                Dim dsDetail = oRujukan.GetStructureDetail2
                With dsDetail
                    .SEQ = i
                    .KDRUJUKANKHUSUS = ds.KDRUJUKANKHUSUS
                    .KDPROSEDUR = grvDetail_Prosedur.GetRowCellValue(i, colKDPROSEDUR)
                    .REMARKS = ""
                End With
                arrDetail2.Add(dsDetail)
            Next
            If oFormMode = FORM_MODE.FORM_MODE_ADD Then
                Try
                    fn_Save = oRujukan.InsertData(ds, arrDetail1, arrDetail2)
                Catch oErr As Exception
                    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
                End Try
            ElseIf oFormMode = FORM_MODE.FORM_MODE_EDIT Then
                Try
                    fn_Save = oRujukan.UpdateData(ds, arrDetail1, arrDetail2)
                    'CetakRegister(txtCODE.Text)
                Catch oErr As Exception
                    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
                End Try
            End If
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
            fn_Save = False
        End Try
    End Function
    Private Sub CetakRegister(ByVal KDRUJUKANKHUSUS As String)
        'Dim rpt As New xtraRujukan

        'Dim ds = oRujukan.GetData(KDRUJUKANKHUSUS)
        'rpt.bindingSource.DataSource = ds
        'Dim printTool As New DevExpress.XtraReports.UI.ReportPrintTool(rpt)
        'printTool.PrintDialog()
    End Sub
    Private Sub DeleteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem.Click
        If oFormMode = FORM_MODE.FORM_MODE_VIEW Then Exit Sub
        grvDetail_Diagnosa.DeleteSelectedRows()
    End Sub
    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        If oFormMode = FORM_MODE.FORM_MODE_VIEW Then Exit Sub
        grvDetail_Prosedur.DeleteSelectedRows()
    End Sub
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
    Private Sub fn_LoadKDDIAGNOSA()
        Dim oDIAGNOSA As New Reference.clsDiagnosa

        Try
            grdKDDIAGNOSA.DataSource = oDIAGNOSA.GetData.Where(Function(x) x.ISACTIVE = True).ToList()
            grdKDDIAGNOSA.ValueMember = "KDDIAGNOSA"
            grdKDDIAGNOSA.DisplayMember = "MEMO"

        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadKDPROSEDUR()
        Dim oPROSEDUR As New Reference.clsProsedur

        Try
            grdKDPROSEDUR.DataSource = oPROSEDUR.GetData.Where(Function(x) x.ISACTIVE = True).ToList()
            grdKDPROSEDUR.ValueMember = "KDPROSEDUR"
            grdKDPROSEDUR.DisplayMember = "MEMO"

        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub txtCARIRM_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCARIRM.KeyPress
        If Asc(e.KeyChar) = 13 Then
            fn_LoadKDCUSTOMER(txtCARIRM.Text)
        End If
    End Sub
    Private Sub fn_LoadKDCUSTOMER(ByVal Parameter As String)
        'Dim oDEPARTMENT As New Reference.clsDepartment
        Try
            Dim oRM As New Reference.clsCustomer

            Dim dsRM = (From x In oRM.GetDataList(Parameter, 0)
                        Select x.KDCUSTOMER, x.NAME_DISPLAY, x.TANGGALLAHIR, JENISKELAMIN = IIf(x.KDJENISKELAMIN = 1, "Laki-laki", "Perempuan")).OrderByDescending(Function(x) x.NAME_DISPLAY)

            grdKDCUSTOMER.Properties.DataSource = dsRM.ToList()
            grdKDCUSTOMER.Properties.ValueMember = "KDCUSTOMER"
            grdKDCUSTOMER.Properties.DisplayMember = "NAME_DISPLAY"

            grdKDCUSTOMER.ShowPopup()

        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub grdKDCUSTOMER_KeyPress(sender As Object, e As KeyPressEventArgs) Handles grdKDCUSTOMER.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtKDCUSTOMER.Text = grdKDCUSTOMER.EditValue
        End If
    End Sub
#End Region
End Class