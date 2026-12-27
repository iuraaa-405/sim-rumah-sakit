Imports DataAccess
Imports UI.WIN.MAIN.My.Resources
Imports System.Linq
Imports System.Data.SqlClient

Public Class frmKelurahanList
    Implements ILanguage

    Private oFormMode As FORM_MODE = FORM_MODE.FORM_MODE_VIEW
    Private oKELURAHAN As New Reference.clsKelurahan
    Private isLoad As Boolean = False

#Region "Function"
    Private Sub Me_Load() Handles Me.Load
        Me.Text = Kelurahan.TITLE

        fn_LoadSecurity()

        isLoad = True

        Try
            grv.RestoreLayoutFromRegistry("HKEY_CURRENT_USER\Software\SIMRS\SW\" & sUserID & "\" & Me.Text)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Me_FormClosed(sender As System.Object, e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            grv.SaveLayoutToRegistry("HKEY_CURRENT_USER\Software\SIMRS\SW\" & sUserID & "\" & Me.Text)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub fn_LoadSecurity()
        Try
            Dim oOtority As New Setting.clsOtority
            Dim oUser As New Setting.clsUser

            Dim ds = (From x In oOtority.GetDataDetail
                      Join y In oUser.GetData
                     On x.KDOTORITY Equals y.KDOTORITY
                      Where x.MODUL = "KELURAHAN" _
                     And y.KDUSER = sUserID
                      Select x.ISADD, x.ISDELETE, x.ISUPDATE, x.ISPRINT, x.ISVIEW).FirstOrDefault

            Try
                picAdd.Enabled = ds.ISADD
                picDelete.Enabled = ds.ISDELETE
                picUpdate.Enabled = ds.ISUPDATE
                picPrint.Enabled = ds.ISPRINT
                picRefresh.Enabled = ds.ISVIEW

                If ds.ISVIEW = True Then
                    fn_LoadKDPROPINSI()
                    fn_LoadData()

                    If grdKDKECAMATAN.Text <> "" Then
                        fn_LoadLanguage()
                    End If
                End If
            Catch oErr As Exception
                MsgBox(Statement.SecurityNotInstalled, MsgBoxStyle.Exclamation, Me.Text)

                picAdd.Enabled = False
                picDelete.Enabled = False
                picUpdate.Enabled = False
                picPrint.Enabled = False
                picRefresh.Enabled = False
            End Try
        Catch oErr As Exception
            MsgBox(Statement.SecurityNotInstalled, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Public Sub fn_LoadLanguage() Implements ILanguage.fn_LoadLanguage
        Try
            Me.Text = Kelurahan.TITLE

            grv.Columns("PROPINSI").Caption = Propinsi.MEMO
            grv.Columns("KABUPATEN").Caption = Kabupaten.MEMO
            grv.Columns("KECAMATAN").Caption = Kecamatan.MEMO
            grv.Columns("KODEPOS").Caption = Kelurahan.KODEPOS
            grv.Columns("MEMO").Caption = Kelurahan.MEMO
            grv.Columns("ISACTIVE").Caption = Kelurahan.ISACTIVE
            grv.Columns("ISDEFAULT").Caption = Kelurahan.ISDEFAULT

            ColumnChooserToolStripMenuItem.Text = Caption.ColumnChooser
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadData()
        'Try
        '    Dim ds = From x In oKELURAHAN.GetData
        '             Select x.KDKELURAHAN, KodeSatuSehat = x.KDSATUSEHAT, PROPINSI = x.M_KECAMATAN.M_KABUPATEN.M_PROPINSI.MEMO, KABUPATEN = x.M_KECAMATAN.M_KABUPATEN.MEMO, KECAMATAN = x.M_KECAMATAN.MEMO, x.KODEPOS, x.MEMO, x.ISACTIVE, x.ISDEFAULT

        '    grd.DataSource = ds.ToList

        '    fn_LoadFormatData()
        'Catch oErr As Exception
        '    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        'End Try

        Try
            If grdKDKECAMATAN.Text = "" Then Exit Sub
            If grdKDKECAMATAN.Text = "[EditValue is null]" Then Exit Sub

            Dim oConn As New SqlConnection
            Dim oComm As New SqlCommand
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim SQL As String

            Dim sConn As String = Decrypt(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SIMRS\SW\", "Database", "").ToString())

            oConn = New SqlConnection(sConn)
            If oConn.State = ConnectionState.Closed Then
                oConn.Open()
            End If

            SQL = "SELECT  "

            'If chkTop1000.Checked = True Then
            '    SQL &=  "TOP 1000  "
            'End If

            SQL &= "A.KDKELURAHAN "
            SQL &= ", KodeSatuSehat = A.KDSATUSEHAT "
            SQL &= ", PROPINSI = D.MEMO "
            SQL &= ", KABUPATEN = C.MEMO "
            SQL &= ", KECAMATAN = B.MEMO "
            SQL &= ", A.KODEPOS "
            SQL &= ", A.MEMO "
            SQL &= ", A.ISACTIVE "
            SQL &= ", A.ISDEFAULT "
            SQL &= "FROM "
            SQL &= "M_KELURAHAN A "
            SQL &= "INNER JOIN M_KECAMATAN B "
            SQL &= "ON A.KDKECAMATAN = B.KDKECAMATAN "
            SQL &= "INNER JOIN M_KABUPATEN C "
            SQL &= "ON B.KDKABUPATEN = C.KDKABUPATEN "
            SQL &= "INNER JOIN M_PROPINSI D "
            SQL &= "ON C.KDPROPINSI = D.KDPROPINSI "
            SQL &= "WHERE "
            SQL &= "A.KDKECAMATAN = '" & grdKDKECAMATAN.EditValue & "' "

            oComm.Connection = oConn
            oComm.CommandText = SQL
            oComm.CommandTimeout = 120
            oComm.CommandType = CommandType.Text

            da = New SqlDataAdapter(oComm)
            da.Fill(ds, "HISTORY")

            grd.MainView = grv
            grd.DataSource = ds.Tables("HISTORY")
            grd.ForceInitialize()

            fn_LoadFormatData()

            If oConn.State = ConnectionState.Open Then
                oConn.Close()
            End If

        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub fn_LoadFormatData()
        For iLoop As Integer = 0 To grv.Columns.Count - 1
            If grv.Columns(iLoop).ColumnType.Name = "Decimal" Then
                grv.Columns(iLoop).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                grv.Columns(iLoop).DisplayFormat.FormatString = "{0:n2}"
                grv.Columns(iLoop).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            ElseIf grv.Columns(iLoop).ColumnType.Name = "DateTime" Then
                grv.Columns(iLoop).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                grv.Columns(iLoop).DisplayFormat.FormatString = "{0:dd/MM/yyyy}"
            End If
        Next

        grv.Columns("KDKELURAHAN").Visible = False
        grv.Columns("ISDEFAULT").Visible = False
        grv.Columns("ISACTIVE").Visible = False

        grv.Columns("KDKELURAHAN").OptionsColumn.ShowInCustomizationForm = False
    End Sub
    Private Sub ColumnChooserToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ColumnChooserToolStripMenuItem.Click
        grv.ShowCustomization()
    End Sub
    Private Function fn_DeleteData(ByVal sKDKELURAHAN As String) As Boolean
        Try
            oKELURAHAN.DeleteData(sKDKELURAHAN)
            fn_DeleteData = True
        Catch oErr As Exception
            fn_DeleteData = False
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Function
#End Region
#Region "Command Button"
    Private Sub frmMember_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.A
                If e.Alt = True And picAdd.Enabled = True Then
                    picAdd_Click()
                End If
            Case Keys.E
                If e.Alt = True And picUpdate.Enabled = True Then
                    picUpdate_Click()
                End If
            Case Keys.D
                If e.Alt = True And picDelete.Enabled = True Then
                    picDelete_Click()
                End If
            Case Keys.P
                If e.Alt = True And picPrint.Enabled = True Then
                    picPrint_Click()
                End If
            Case Keys.R
                If e.Alt = True And picRefresh.Enabled = True Then
                    picRefresh_Click()
                End If
        End Select
    End Sub
    Private Sub grv_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grv.DoubleClick
        If grv.GetFocusedRowCellValue("KDKELURAHAN") Is Nothing Then
            Exit Sub
        End If

        Dim frmKELURAHAN As New frmKELURAHAN
        Try
            frmKELURAHAN.LoadMe(FORM_MODE.FORM_MODE_VIEW, grv.GetFocusedRowCellValue("KDKELURAHAN"))
            frmKELURAHAN.ShowDialog(Me)
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
    Private Sub picAdd_Click() Handles picAdd.Click
        Dim frmKELURAHAN As New frmKELURAHAN
        Try
            frmKELURAHAN.LoadMe(FORM_MODE.FORM_MODE_ADD)
            frmKELURAHAN.ShowDialog(Me)
            fn_LoadSecurity()
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        Finally
            If Not frmKELURAHAN Is Nothing Then frmKELURAHAN.Dispose()
            frmKELURAHAN = Nothing

            Dim rowHandle As Integer = grv.LocateByValue(rowHandle, grv.Columns("MEMO"), sCode)
            If rowHandle > 0 Then grv.FocusedRowHandle = rowHandle

            If sStatusSave = "NEW" Then
                sStatusSave = "NONE"
                picAdd_Click()
            End If
        End Try
    End Sub
    Private Sub picUpdate_Click() Handles picUpdate.Click
        If grv.GetFocusedRowCellValue("KDKELURAHAN") Is Nothing Then
            Exit Sub
        End If
        Dim frmKELURAHAN As New frmKELURAHAN
        Try
            frmKELURAHAN.LoadMe(FORM_MODE.FORM_MODE_EDIT, grv.GetFocusedRowCellValue("KDKELURAHAN"))
            frmKELURAHAN.ShowDialog(Me)
            fn_LoadSecurity()
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        Finally
            If Not frmKELURAHAN Is Nothing Then frmKELURAHAN.Dispose()
            frmKELURAHAN = Nothing

            Dim rowHandle As Integer = grv.LocateByValue(rowHandle, grv.Columns("MEMO"), sCode)
            If rowHandle > 0 Then grv.FocusedRowHandle = rowHandle

            If sStatusSave = "NEW" Then
                sStatusSave = "NONE"
                picAdd_Click()
            End If
        End Try
    End Sub
    Private Sub picDelete_Click() Handles picDelete.Click
        If grv.GetFocusedRowCellValue("KDKELURAHAN") Is Nothing Then
            Exit Sub
        End If
        If MsgBox(Statement.DeleteQuestion, MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.No Then Exit Sub
        If fn_DeleteData(grv.GetFocusedRowCellValue("KDKELURAHAN")) = False Then
            MsgBox(Statement.DeleteFail, MsgBoxStyle.Exclamation, Me.Text)
            Exit Sub
        End If
        MsgBox(Statement.DeleteSuccess, MsgBoxStyle.Information, Me.Text)
        fn_LoadSecurity()
    End Sub
    Private Sub picPrint_Click() Handles picPrint.Click
        'Try
        '    Dim xtraKELURAHAN As New xtraKELURAHAN

        '    Dim sKDKELURAHAN As New List(Of String)
        '    For i As Integer = 0 To grv.RowCount - 1
        '        sKDKELURAHAN.Add(grv.GetRowCellValue(i, "KDKELURAHAN"))
        '    Next

        '    Dim ds = oKELURAHAN.GetData.Where(Function(x) sKDKELURAHAN.Contains(x.KDKELURAHAN)).ToList

        '    xtraKELURAHAN.bindingSource.DataSource = ds
        '    Dim printTool As New DevExpress.XtraReports.UI.ReportPrintTool(xtraKELURAHAN)
        '    printTool.ShowPreviewDialog(DevExpress.LookAndFeel.UserLookAndFeel.Default)
        'Catch oErr As Exception
        '    MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        'End Try
    End Sub
    Private Sub picRefresh_Click() Handles picRefresh.Click
        fn_LoadSecurity()
    End Sub
    Private Sub grdKDPROPINSI_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDPROPINSI.EditValueChanged
        'If isLoad = False Then Exit Sub
        If grdKDPROPINSI.Text <> "" Then
            fn_LoadKDKABUPATEN(grdKDPROPINSI.EditValue)
        End If
    End Sub
    Private Sub grdKDKABUPATEN_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDKABUPATEN.EditValueChanged
        'If isLoad = False Then Exit Sub
        If grdKDKABUPATEN.Text <> "" Then
            fn_LoadKECAMATAN(grdKDKABUPATEN.EditValue)
        End If
    End Sub
    Private Sub grdKDKECAMATAN_EditValueChanged(sender As Object, e As EventArgs) Handles grdKDKECAMATAN.EditValueChanged
        'If isLoad = False Then Exit Sub
        If grdKDKECAMATAN.Text <> "" Then
            fn_LoadData()
        End If
    End Sub
    Private Sub fn_LoadKDPROPINSI()
        Dim oPRONISI As New Reference.clsPropinsi
        Try
            grdKDPROPINSI.Properties.DataSource = oPRONISI.GetData.Where(Function(x) x.ISACTIVE = True).ToList()
            grdKDPROPINSI.Properties.ValueMember = "KDPROPINSI"
            grdKDPROPINSI.Properties.DisplayMember = "MEMO"

            grdKDPROPINSI.Text = oPRONISI.Default_Propinsi()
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

            grdKDKABUPATEN.Text = oKABUPATEN.Default_Kabupaten()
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

            grdKDKECAMATAN.Text = oKECAMATAN.Default_Kecamatan()
        Catch oErr As Exception
            MsgBox(Statement.ErrorStatement & vbCrLf & oErr.Message, MsgBoxStyle.Exclamation, Me.Text)
        End Try
    End Sub
#End Region
End Class