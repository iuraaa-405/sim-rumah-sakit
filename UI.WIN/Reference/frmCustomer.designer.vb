<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustomer
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.txtKTP_IBU = New DevExpress.XtraEditors.TextEdit()
        Me.chkValidasiNIKdanBPJS = New DevExpress.XtraEditors.CheckEdit()
        Me.barManager = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barTop = New DevExpress.XtraBars.Bar()
        Me.btnSaveNew = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSaveClose = New DevExpress.XtraBars.BarButtonItem()
        Me.btnReporCustomer = New DevExpress.XtraBars.BarButtonItem()
        Me.btnClose = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSatuSehat = New DevExpress.XtraBars.BarSubItem()
        Me.btnPatientByID = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPatientByNIK = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPatientSearchNameBirthdateGender = New DevExpress.XtraBars.BarButtonItem()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.progressBarSave = New DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar()
        Me.progressSave = New DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar()
        Me.lblIDSATUSEHAT = New DevExpress.XtraEditors.LabelControl()
        Me.cboJENISKELAMIN = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.txtBILL_COUNTRY = New DevExpress.XtraEditors.TextEdit()
        Me.txtJENISPESERTA = New DevExpress.XtraEditors.TextEdit()
        Me.txtKDCUSTOMERLAMA = New DevExpress.XtraEditors.TextEdit()
        Me.btnAddPerusahaan = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddKesatuan = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddPenjamin = New DevExpress.XtraEditors.SimpleButton()
        Me.grdKDPENJAMIN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView10 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn13 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDPERUSAHAAN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView9 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn8 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDKESATUAN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnAddPangkat = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddStatusKeluarga = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddPekerjaan = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddSuku = New DevExpress.XtraEditors.SimpleButton()
        Me.txtKARTUBPJS = New DevExpress.XtraEditors.TextEdit()
        Me.txtNAMAKELUARGA = New DevExpress.XtraEditors.TextEdit()
        Me.grdKDSTATUSKELUARGA = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView7 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn10 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.chkSTATUSHIDUP = New DevExpress.XtraEditors.CheckEdit()
        Me.deTANGGLLAHIR = New DevExpress.XtraEditors.DateEdit()
        Me.txtTEMPATLAHIR = New DevExpress.XtraEditors.TextEdit()
        Me.grdKDSUKU = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView8 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn11 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.txtNRP = New DevExpress.XtraEditors.TextEdit()
        Me.rbWNI = New DevExpress.XtraEditors.RadioGroup()
        Me.cboKDSTATUSKAWIN = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.cboKDGOLONGANDARAH = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.grdKDAGAMA = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView6 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn9 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDPEKERJAAN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn7 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDPENDIDIKAN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn6 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDGOLONGAN = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn5 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.grdKDPANGKAT = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn4 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.txtKTP = New DevExpress.XtraEditors.TextEdit()
        Me.txtKDCUSTOMER = New DevExpress.XtraEditors.TextEdit()
        Me.chkISACTIVE = New DevExpress.XtraEditors.CheckEdit()
        Me.tabControl = New DevExpress.XtraTab.XtraTabControl()
        Me.tab1 = New DevExpress.XtraTab.XtraTabPage()
        Me.LayoutControl2 = New DevExpress.XtraLayout.LayoutControl()
        Me.txtFAX = New DevExpress.XtraEditors.TextEdit()
        Me.txtEMAIL = New DevExpress.XtraEditors.TextEdit()
        Me.txtWEBSITE = New DevExpress.XtraEditors.TextEdit()
        Me.txtMOBILE = New DevExpress.XtraEditors.TextEdit()
        Me.txtPHONE = New DevExpress.XtraEditors.TextEdit()
        Me.txtOTHER = New DevExpress.XtraEditors.TextEdit()
        Me.LayoutControlGroup2 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.lPHONE = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lMOBILE = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lEMAIL = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lWEBSITE = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lFAX = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lOTHER = New DevExpress.XtraLayout.LayoutControlItem()
        Me.tab2 = New DevExpress.XtraTab.XtraTabPage()
        Me.LayoutControl3 = New DevExpress.XtraLayout.LayoutControl()
        Me.txtKELURAHAN = New DevExpress.XtraEditors.TextEdit()
        Me.btnCariWilayah = New DevExpress.XtraEditors.SimpleButton()
        Me.txtKDKELURAHAN = New DevExpress.XtraEditors.TextEdit()
        Me.txtPROPINSI = New DevExpress.XtraEditors.TextEdit()
        Me.txtKABUPATEN = New DevExpress.XtraEditors.TextEdit()
        Me.txtKECAMATAN = New DevExpress.XtraEditors.TextEdit()
        Me.txtBILL_STREET = New DevExpress.XtraEditors.MemoEdit()
        Me.txtBILL_ZIP = New DevExpress.XtraEditors.TextEdit()
        Me.LayoutControlGroup3 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.lBILL_STREET = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPROPINSI = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem12 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lBILL_ZIP = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKABUPATEN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKECAMATAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKELURAHAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem13 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.tab3 = New DevExpress.XtraTab.XtraTabPage()
        Me.LayoutControl8 = New DevExpress.XtraLayout.LayoutControl()
        Me.txtMEMO = New DevExpress.XtraEditors.MemoEdit()
        Me.LayoutControlGroup8 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem33 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.txtNAME_DISPLAY = New DevExpress.XtraEditors.TextEdit()
        Me.LayoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.lNAME_DISPLAY = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem9 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lRM = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lGOLONGAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPEKERJAAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lSTATUSKAWIN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKTP = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lNRP = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKESATUAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPERUSAHAAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPENJAMIN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem8 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKDSTATUSKELUARGA = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem6 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPANGKAT = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem7 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lGOLONGANDARAH = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lAGAMA = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lSUKU = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lWNI = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lNAMAKELUARGA = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lTANGGALLAHIR = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lTEMPATLAHIR = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lPENDIDIKAN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem10 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.EmptySpaceItem1 = New DevExpress.XtraLayout.EmptySpaceItem()
        Me.LayoutControlItem11 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lBILL_COUNTRY = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lJENISKELAMIN = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lKARTUBPJS = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem17 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem14 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lSTATUSHIDUP = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem15 = New DevExpress.XtraLayout.LayoutControlItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.txtKTP_IBU.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkValidasiNIKdanBPJS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.barManager, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.progressBarSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.progressSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboJENISKELAMIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBILL_COUNTRY.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtJENISPESERTA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKDCUSTOMERLAMA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDPENJAMIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDPERUSAHAAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDKESATUAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKARTUBPJS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNAMAKELUARGA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDSTATUSKELUARGA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkSTATUSHIDUP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deTANGGLLAHIR.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deTANGGLLAHIR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTEMPATLAHIR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDSUKU.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNRP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbWNI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboKDSTATUSKAWIN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cboKDGOLONGANDARAH.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDAGAMA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDPEKERJAAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDPENDIDIKAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDGOLONGAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdKDPANGKAT.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKTP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKDCUSTOMER.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkISACTIVE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tabControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabControl.SuspendLayout()
        Me.tab1.SuspendLayout()
        CType(Me.LayoutControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl2.SuspendLayout()
        CType(Me.txtFAX.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEMAIL.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtWEBSITE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMOBILE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPHONE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtOTHER.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPHONE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lMOBILE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lEMAIL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lWEBSITE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lFAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lOTHER, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tab2.SuspendLayout()
        CType(Me.LayoutControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl3.SuspendLayout()
        CType(Me.txtKELURAHAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKDKELURAHAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPROPINSI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKABUPATEN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtKECAMATAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBILL_STREET.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBILL_ZIP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lBILL_STREET, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPROPINSI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lBILL_ZIP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKABUPATEN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKECAMATAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKELURAHAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem13, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tab3.SuspendLayout()
        CType(Me.LayoutControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl8.SuspendLayout()
        CType(Me.txtMEMO.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem33, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNAME_DISPLAY.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lNAME_DISPLAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lRM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lGOLONGAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPEKERJAAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lSTATUSKAWIN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKTP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lNRP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKESATUAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPERUSAHAAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPENJAMIN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKDSTATUSKELUARGA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPANGKAT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lGOLONGANDARAH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lAGAMA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lSUKU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lWNI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lNAMAKELUARGA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lTANGGALLAHIR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lTEMPATLAHIR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lPENDIDIKAN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lBILL_COUNTRY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lJENISKELAMIN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lKARTUBPJS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lSTATUSHIDUP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem15, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.Controls.Add(Me.txtKTP_IBU)
        Me.layoutControl.Controls.Add(Me.chkValidasiNIKdanBPJS)
        Me.layoutControl.Controls.Add(Me.lblIDSATUSEHAT)
        Me.layoutControl.Controls.Add(Me.cboJENISKELAMIN)
        Me.layoutControl.Controls.Add(Me.txtBILL_COUNTRY)
        Me.layoutControl.Controls.Add(Me.txtJENISPESERTA)
        Me.layoutControl.Controls.Add(Me.txtKDCUSTOMERLAMA)
        Me.layoutControl.Controls.Add(Me.btnAddPerusahaan)
        Me.layoutControl.Controls.Add(Me.btnAddKesatuan)
        Me.layoutControl.Controls.Add(Me.btnAddPenjamin)
        Me.layoutControl.Controls.Add(Me.grdKDPENJAMIN)
        Me.layoutControl.Controls.Add(Me.grdKDPERUSAHAAN)
        Me.layoutControl.Controls.Add(Me.grdKDKESATUAN)
        Me.layoutControl.Controls.Add(Me.btnAddPangkat)
        Me.layoutControl.Controls.Add(Me.btnAddStatusKeluarga)
        Me.layoutControl.Controls.Add(Me.btnAddPekerjaan)
        Me.layoutControl.Controls.Add(Me.btnAddSuku)
        Me.layoutControl.Controls.Add(Me.txtKARTUBPJS)
        Me.layoutControl.Controls.Add(Me.txtNAMAKELUARGA)
        Me.layoutControl.Controls.Add(Me.grdKDSTATUSKELUARGA)
        Me.layoutControl.Controls.Add(Me.chkSTATUSHIDUP)
        Me.layoutControl.Controls.Add(Me.deTANGGLLAHIR)
        Me.layoutControl.Controls.Add(Me.txtTEMPATLAHIR)
        Me.layoutControl.Controls.Add(Me.grdKDSUKU)
        Me.layoutControl.Controls.Add(Me.txtNRP)
        Me.layoutControl.Controls.Add(Me.rbWNI)
        Me.layoutControl.Controls.Add(Me.cboKDSTATUSKAWIN)
        Me.layoutControl.Controls.Add(Me.cboKDGOLONGANDARAH)
        Me.layoutControl.Controls.Add(Me.grdKDAGAMA)
        Me.layoutControl.Controls.Add(Me.grdKDPEKERJAAN)
        Me.layoutControl.Controls.Add(Me.grdKDPENDIDIKAN)
        Me.layoutControl.Controls.Add(Me.grdKDGOLONGAN)
        Me.layoutControl.Controls.Add(Me.grdKDPANGKAT)
        Me.layoutControl.Controls.Add(Me.txtKTP)
        Me.layoutControl.Controls.Add(Me.txtKDCUSTOMER)
        Me.layoutControl.Controls.Add(Me.chkISACTIVE)
        Me.layoutControl.Controls.Add(Me.tabControl)
        Me.layoutControl.Controls.Add(Me.txtNAME_DISPLAY)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(983, 195, 250, 350)
        Me.layoutControl.Root = Me.LayoutControlGroup1
        Me.layoutControl.Size = New System.Drawing.Size(757, 524)
        Me.layoutControl.TabIndex = 0
        Me.layoutControl.Text = "LayoutControl1"
        '
        'txtKTP_IBU
        '
        Me.txtKTP_IBU.EditValue = ""
        Me.txtKTP_IBU.EnterMoveNextControl = True
        Me.txtKTP_IBU.Location = New System.Drawing.Point(513, 59)
        Me.txtKTP_IBU.Name = "txtKTP_IBU"
        Me.txtKTP_IBU.Size = New System.Drawing.Size(232, 20)
        Me.txtKTP_IBU.StyleController = Me.layoutControl
        Me.txtKTP_IBU.TabIndex = 11
        '
        'chkValidasiNIKdanBPJS
        '
        Me.chkValidasiNIKdanBPJS.Location = New System.Drawing.Point(388, 12)
        Me.chkValidasiNIKdanBPJS.MenuManager = Me.barManager
        Me.chkValidasiNIKdanBPJS.Name = "chkValidasiNIKdanBPJS"
        Me.chkValidasiNIKdanBPJS.Properties.Caption = "Boleh Kosong NIK dan BPJS?"
        Me.chkValidasiNIKdanBPJS.Size = New System.Drawing.Size(181, 19)
        Me.chkValidasiNIKdanBPJS.StyleController = Me.layoutControl
        Me.chkValidasiNIKdanBPJS.TabIndex = 33
        '
        'barManager
        '
        Me.barManager.AllowQuickCustomization = False
        Me.barManager.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.barTop})
        Me.barManager.DockControls.Add(Me.barDockControlTop)
        Me.barManager.DockControls.Add(Me.barDockControlBottom)
        Me.barManager.DockControls.Add(Me.barDockControlLeft)
        Me.barManager.DockControls.Add(Me.barDockControlRight)
        Me.barManager.Form = Me
        Me.barManager.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btnSaveNew, Me.btnClose, Me.btnSaveClose, Me.btnReporCustomer, Me.btnSatuSehat, Me.btnPatientByNIK, Me.btnPatientSearchNameBirthdateGender, Me.btnPatientByID})
        Me.barManager.MainMenu = Me.barTop
        Me.barManager.MaxItemId = 13
        Me.barManager.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.progressBarSave, Me.progressSave})
        '
        'barTop
        '
        Me.barTop.BarName = "Main menu"
        Me.barTop.DockCol = 0
        Me.barTop.DockRow = 0
        Me.barTop.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom
        Me.barTop.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnSaveNew), New DevExpress.XtraBars.LinkPersistInfo(Me.btnSaveClose), New DevExpress.XtraBars.LinkPersistInfo(Me.btnReporCustomer), New DevExpress.XtraBars.LinkPersistInfo(Me.btnClose), New DevExpress.XtraBars.LinkPersistInfo(Me.btnSatuSehat)})
        Me.barTop.OptionsBar.DrawDragBorder = False
        Me.barTop.OptionsBar.MultiLine = True
        Me.barTop.OptionsBar.UseWholeRow = True
        Me.barTop.Text = "Main menu"
        '
        'btnSaveNew
        '
        Me.btnSaveNew.Caption = "F2 - Save && New"
        Me.btnSaveNew.Id = 2
        Me.btnSaveNew.Name = "btnSaveNew"
        '
        'btnSaveClose
        '
        Me.btnSaveClose.Caption = "F3 - Save && Close"
        Me.btnSaveClose.Id = 5
        Me.btnSaveClose.Name = "btnSaveClose"
        '
        'btnReporCustomer
        '
        Me.btnReporCustomer.Caption = "F5 - List Pasien"
        Me.btnReporCustomer.Id = 8
        Me.btnReporCustomer.Name = "btnReporCustomer"
        '
        'btnClose
        '
        Me.btnClose.Caption = "F12 - Close"
        Me.btnClose.Id = 3
        Me.btnClose.Name = "btnClose"
        '
        'btnSatuSehat
        '
        Me.btnSatuSehat.Caption = "Satu Sehat"
        Me.btnSatuSehat.Id = 9
        Me.btnSatuSehat.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnPatientByID), New DevExpress.XtraBars.LinkPersistInfo(Me.btnPatientByNIK), New DevExpress.XtraBars.LinkPersistInfo(Me.btnPatientSearchNameBirthdateGender)})
        Me.btnSatuSehat.Name = "btnSatuSehat"
        '
        'btnPatientByID
        '
        Me.btnPatientByID.Caption = "Patient - By ID"
        Me.btnPatientByID.Id = 12
        Me.btnPatientByID.Name = "btnPatientByID"
        '
        'btnPatientByNIK
        '
        Me.btnPatientByNIK.Caption = "Patient - By NIK"
        Me.btnPatientByNIK.Id = 10
        Me.btnPatientByNIK.Name = "btnPatientByNIK"
        '
        'btnPatientSearchNameBirthdateGender
        '
        Me.btnPatientSearchNameBirthdateGender.Caption = "Patient - Search Name, Birthdate, Gender"
        Me.btnPatientSearchNameBirthdateGender.Id = 11
        Me.btnPatientSearchNameBirthdateGender.Name = "btnPatientSearchNameBirthdateGender"
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(757, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 524)
        Me.barDockControlBottom.Size = New System.Drawing.Size(757, 22)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 524)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(757, 0)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 524)
        '
        'progressBarSave
        '
        Me.progressBarSave.Name = "progressBarSave"
        Me.progressBarSave.Stopped = True
        '
        'progressSave
        '
        Me.progressSave.Name = "progressSave"
        Me.progressSave.Paused = True
        '
        'lblIDSATUSEHAT
        '
        Me.lblIDSATUSEHAT.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIDSATUSEHAT.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lblIDSATUSEHAT.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lblIDSATUSEHAT.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lblIDSATUSEHAT.Location = New System.Drawing.Point(513, 83)
        Me.lblIDSATUSEHAT.Name = "lblIDSATUSEHAT"
        Me.lblIDSATUSEHAT.Size = New System.Drawing.Size(232, 20)
        Me.lblIDSATUSEHAT.StyleController = Me.layoutControl
        Me.lblIDSATUSEHAT.TabIndex = 32
        Me.lblIDSATUSEHAT.Text = "-"
        '
        'cboJENISKELAMIN
        '
        Me.cboJENISKELAMIN.Location = New System.Drawing.Point(513, 232)
        Me.cboJENISKELAMIN.MenuManager = Me.barManager
        Me.cboJENISKELAMIN.Name = "cboJENISKELAMIN"
        Me.cboJENISKELAMIN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cboJENISKELAMIN.Properties.Items.AddRange(New Object() {"Perempuan", "Laki-laki", "Tidak diketahui", "Tidak dapat ditentukan", "Tidak mengisi"})
        Me.cboJENISKELAMIN.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.cboJENISKELAMIN.Size = New System.Drawing.Size(232, 20)
        Me.cboJENISKELAMIN.StyleController = Me.layoutControl
        Me.cboJENISKELAMIN.TabIndex = 31
        '
        'txtBILL_COUNTRY
        '
        Me.txtBILL_COUNTRY.EnterMoveNextControl = True
        Me.txtBILL_COUNTRY.Location = New System.Drawing.Point(513, 256)
        Me.txtBILL_COUNTRY.Name = "txtBILL_COUNTRY"
        Me.txtBILL_COUNTRY.Size = New System.Drawing.Size(232, 20)
        Me.txtBILL_COUNTRY.StyleController = Me.layoutControl
        Me.txtBILL_COUNTRY.TabIndex = 10
        '
        'txtJENISPESERTA
        '
        Me.txtJENISPESERTA.EnterMoveNextControl = True
        Me.txtJENISPESERTA.Location = New System.Drawing.Point(137, 60)
        Me.txtJENISPESERTA.Name = "txtJENISPESERTA"
        Me.txtJENISPESERTA.Size = New System.Drawing.Size(237, 20)
        Me.txtJENISPESERTA.StyleController = Me.layoutControl
        Me.txtJENISPESERTA.TabIndex = 9
        '
        'txtKDCUSTOMERLAMA
        '
        Me.txtKDCUSTOMERLAMA.EditValue = ""
        Me.txtKDCUSTOMERLAMA.EnterMoveNextControl = True
        Me.txtKDCUSTOMERLAMA.Location = New System.Drawing.Point(257, 12)
        Me.txtKDCUSTOMERLAMA.Name = "txtKDCUSTOMERLAMA"
        Me.txtKDCUSTOMERLAMA.Size = New System.Drawing.Size(117, 20)
        Me.txtKDCUSTOMERLAMA.StyleController = Me.layoutControl
        Me.txtKDCUSTOMERLAMA.TabIndex = 11
        '
        'btnAddPerusahaan
        '
        Me.btnAddPerusahaan.Location = New System.Drawing.Point(344, 188)
        Me.btnAddPerusahaan.Name = "btnAddPerusahaan"
        Me.btnAddPerusahaan.Size = New System.Drawing.Size(30, 22)
        Me.btnAddPerusahaan.StyleController = Me.layoutControl
        Me.btnAddPerusahaan.TabIndex = 30
        Me.btnAddPerusahaan.Text = "+"
        '
        'btnAddKesatuan
        '
        Me.btnAddKesatuan.Location = New System.Drawing.Point(344, 110)
        Me.btnAddKesatuan.Name = "btnAddKesatuan"
        Me.btnAddKesatuan.Size = New System.Drawing.Size(30, 22)
        Me.btnAddKesatuan.StyleController = Me.layoutControl
        Me.btnAddKesatuan.TabIndex = 30
        Me.btnAddKesatuan.Text = "+"
        '
        'btnAddPenjamin
        '
        Me.btnAddPenjamin.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddPenjamin.Appearance.Options.UseFont = True
        Me.btnAddPenjamin.Location = New System.Drawing.Point(344, 84)
        Me.btnAddPenjamin.Name = "btnAddPenjamin"
        Me.btnAddPenjamin.Size = New System.Drawing.Size(30, 22)
        Me.btnAddPenjamin.StyleController = Me.layoutControl
        Me.btnAddPenjamin.TabIndex = 30
        Me.btnAddPenjamin.Text = "+"
        '
        'grdKDPENJAMIN
        '
        Me.grdKDPENJAMIN.EditValue = ""
        Me.grdKDPENJAMIN.EnterMoveNextControl = True
        Me.grdKDPENJAMIN.Location = New System.Drawing.Point(137, 84)
        Me.grdKDPENJAMIN.MenuManager = Me.barManager
        Me.grdKDPENJAMIN.Name = "grdKDPENJAMIN"
        Me.grdKDPENJAMIN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDPENJAMIN.Properties.NullText = ""
        Me.grdKDPENJAMIN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDPENJAMIN.Properties.View = Me.GridView10
        Me.grdKDPENJAMIN.Size = New System.Drawing.Size(203, 20)
        Me.grdKDPENJAMIN.StyleController = Me.layoutControl
        Me.grdKDPENJAMIN.TabIndex = 24
        '
        'GridView10
        '
        Me.GridView10.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn13})
        Me.GridView10.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView10.Name = "GridView10"
        Me.GridView10.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView10.OptionsView.ShowAutoFilterRow = True
        Me.GridView10.OptionsView.ShowGroupPanel = False
        '
        'GridColumn13
        '
        Me.GridColumn13.Caption = "Name Display"
        Me.GridColumn13.FieldName = "MEMO"
        Me.GridColumn13.Name = "GridColumn13"
        Me.GridColumn13.Visible = True
        Me.GridColumn13.VisibleIndex = 0
        '
        'grdKDPERUSAHAAN
        '
        Me.grdKDPERUSAHAAN.EditValue = ""
        Me.grdKDPERUSAHAAN.EnterMoveNextControl = True
        Me.grdKDPERUSAHAAN.Location = New System.Drawing.Point(137, 188)
        Me.grdKDPERUSAHAAN.MenuManager = Me.barManager
        Me.grdKDPERUSAHAAN.Name = "grdKDPERUSAHAAN"
        Me.grdKDPERUSAHAAN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDPERUSAHAAN.Properties.NullText = ""
        Me.grdKDPERUSAHAAN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDPERUSAHAAN.Properties.View = Me.GridView9
        Me.grdKDPERUSAHAAN.Size = New System.Drawing.Size(203, 20)
        Me.grdKDPERUSAHAAN.StyleController = Me.layoutControl
        Me.grdKDPERUSAHAAN.TabIndex = 25
        '
        'GridView9
        '
        Me.GridView9.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn8})
        Me.GridView9.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView9.Name = "GridView9"
        Me.GridView9.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView9.OptionsView.ShowAutoFilterRow = True
        Me.GridView9.OptionsView.ShowGroupPanel = False
        '
        'GridColumn8
        '
        Me.GridColumn8.Caption = "Name Display"
        Me.GridColumn8.FieldName = "NAME_DISPLAY"
        Me.GridColumn8.Name = "GridColumn8"
        Me.GridColumn8.Visible = True
        Me.GridColumn8.VisibleIndex = 0
        '
        'grdKDKESATUAN
        '
        Me.grdKDKESATUAN.EditValue = ""
        Me.grdKDKESATUAN.EnterMoveNextControl = True
        Me.grdKDKESATUAN.Location = New System.Drawing.Point(137, 110)
        Me.grdKDKESATUAN.MenuManager = Me.barManager
        Me.grdKDKESATUAN.Name = "grdKDKESATUAN"
        Me.grdKDKESATUAN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDKESATUAN.Properties.NullText = ""
        Me.grdKDKESATUAN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDKESATUAN.Properties.View = Me.GridView5
        Me.grdKDKESATUAN.Size = New System.Drawing.Size(203, 20)
        Me.grdKDKESATUAN.StyleController = Me.layoutControl
        Me.grdKDKESATUAN.TabIndex = 24
        '
        'GridView5
        '
        Me.GridView5.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn1, Me.GridColumn3})
        Me.GridView5.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView5.Name = "GridView5"
        Me.GridView5.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView5.OptionsView.ShowAutoFilterRow = True
        Me.GridView5.OptionsView.ShowGroupPanel = False
        '
        'GridColumn1
        '
        Me.GridColumn1.Caption = "Golongan"
        Me.GridColumn1.FieldName = "GOL"
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 0
        '
        'GridColumn3
        '
        Me.GridColumn3.Caption = "Name Display"
        Me.GridColumn3.FieldName = "MEMO"
        Me.GridColumn3.Name = "GridColumn3"
        Me.GridColumn3.Visible = True
        Me.GridColumn3.VisibleIndex = 1
        '
        'btnAddPangkat
        '
        Me.btnAddPangkat.Location = New System.Drawing.Point(344, 136)
        Me.btnAddPangkat.Name = "btnAddPangkat"
        Me.btnAddPangkat.Size = New System.Drawing.Size(30, 22)
        Me.btnAddPangkat.StyleController = Me.layoutControl
        Me.btnAddPangkat.TabIndex = 29
        Me.btnAddPangkat.Text = "+"
        '
        'btnAddStatusKeluarga
        '
        Me.btnAddStatusKeluarga.Location = New System.Drawing.Point(344, 240)
        Me.btnAddStatusKeluarga.Name = "btnAddStatusKeluarga"
        Me.btnAddStatusKeluarga.Size = New System.Drawing.Size(30, 22)
        Me.btnAddStatusKeluarga.StyleController = Me.layoutControl
        Me.btnAddStatusKeluarga.TabIndex = 28
        Me.btnAddStatusKeluarga.Text = "+"
        '
        'btnAddPekerjaan
        '
        Me.btnAddPekerjaan.Location = New System.Drawing.Point(344, 162)
        Me.btnAddPekerjaan.Name = "btnAddPekerjaan"
        Me.btnAddPekerjaan.Size = New System.Drawing.Size(30, 22)
        Me.btnAddPekerjaan.StyleController = Me.layoutControl
        Me.btnAddPekerjaan.TabIndex = 29
        Me.btnAddPekerjaan.Text = "+"
        '
        'btnAddSuku
        '
        Me.btnAddSuku.Location = New System.Drawing.Point(344, 214)
        Me.btnAddSuku.Name = "btnAddSuku"
        Me.btnAddSuku.Size = New System.Drawing.Size(30, 22)
        Me.btnAddSuku.StyleController = Me.layoutControl
        Me.btnAddSuku.TabIndex = 28
        Me.btnAddSuku.Text = "+"
        '
        'txtKARTUBPJS
        '
        Me.txtKARTUBPJS.EditValue = ""
        Me.txtKARTUBPJS.EnterMoveNextControl = True
        Me.txtKARTUBPJS.Location = New System.Drawing.Point(513, 107)
        Me.txtKARTUBPJS.Name = "txtKARTUBPJS"
        Me.txtKARTUBPJS.Size = New System.Drawing.Size(232, 20)
        Me.txtKARTUBPJS.StyleController = Me.layoutControl
        Me.txtKARTUBPJS.TabIndex = 10
        '
        'txtNAMAKELUARGA
        '
        Me.txtNAMAKELUARGA.EditValue = ""
        Me.txtNAMAKELUARGA.EnterMoveNextControl = True
        Me.txtNAMAKELUARGA.Location = New System.Drawing.Point(137, 266)
        Me.txtNAMAKELUARGA.Name = "txtNAMAKELUARGA"
        Me.txtNAMAKELUARGA.Size = New System.Drawing.Size(237, 20)
        Me.txtNAMAKELUARGA.StyleController = Me.layoutControl
        Me.txtNAMAKELUARGA.TabIndex = 11
        '
        'grdKDSTATUSKELUARGA
        '
        Me.grdKDSTATUSKELUARGA.EditValue = ""
        Me.grdKDSTATUSKELUARGA.EnterMoveNextControl = True
        Me.grdKDSTATUSKELUARGA.Location = New System.Drawing.Point(137, 240)
        Me.grdKDSTATUSKELUARGA.MenuManager = Me.barManager
        Me.grdKDSTATUSKELUARGA.Name = "grdKDSTATUSKELUARGA"
        Me.grdKDSTATUSKELUARGA.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDSTATUSKELUARGA.Properties.NullText = ""
        Me.grdKDSTATUSKELUARGA.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDSTATUSKELUARGA.Properties.View = Me.GridView7
        Me.grdKDSTATUSKELUARGA.Size = New System.Drawing.Size(203, 20)
        Me.grdKDSTATUSKELUARGA.StyleController = Me.layoutControl
        Me.grdKDSTATUSKELUARGA.TabIndex = 24
        '
        'GridView7
        '
        Me.GridView7.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn10})
        Me.GridView7.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView7.Name = "GridView7"
        Me.GridView7.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView7.OptionsView.ShowAutoFilterRow = True
        Me.GridView7.OptionsView.ShowGroupPanel = False
        '
        'GridColumn10
        '
        Me.GridColumn10.Caption = "Name Display"
        Me.GridColumn10.FieldName = "MEMO"
        Me.GridColumn10.Name = "GridColumn10"
        Me.GridColumn10.Visible = True
        Me.GridColumn10.VisibleIndex = 0
        '
        'chkSTATUSHIDUP
        '
        Me.chkSTATUSHIDUP.Location = New System.Drawing.Point(657, 12)
        Me.chkSTATUSHIDUP.MenuManager = Me.barManager
        Me.chkSTATUSHIDUP.Name = "chkSTATUSHIDUP"
        Me.chkSTATUSHIDUP.Properties.Caption = "Status Hidup?"
        Me.chkSTATUSHIDUP.Properties.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked
        Me.chkSTATUSHIDUP.Size = New System.Drawing.Size(88, 19)
        Me.chkSTATUSHIDUP.StyleController = Me.layoutControl
        Me.chkSTATUSHIDUP.TabIndex = 15
        Me.chkSTATUSHIDUP.TabStop = False
        '
        'deTANGGLLAHIR
        '
        Me.deTANGGLLAHIR.EditValue = Nothing
        Me.deTANGGLLAHIR.EnterMoveNextControl = True
        Me.deTANGGLLAHIR.Location = New System.Drawing.Point(513, 179)
        Me.deTANGGLLAHIR.Name = "deTANGGLLAHIR"
        Me.deTANGGLLAHIR.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deTANGGLLAHIR.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deTANGGLLAHIR.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm"
        Me.deTANGGLLAHIR.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.deTANGGLLAHIR.Size = New System.Drawing.Size(232, 20)
        Me.deTANGGLLAHIR.StyleController = Me.layoutControl
        Me.deTANGGLLAHIR.TabIndex = 5
        '
        'txtTEMPATLAHIR
        '
        Me.txtTEMPATLAHIR.EditValue = ""
        Me.txtTEMPATLAHIR.EnterMoveNextControl = True
        Me.txtTEMPATLAHIR.Location = New System.Drawing.Point(513, 155)
        Me.txtTEMPATLAHIR.Name = "txtTEMPATLAHIR"
        Me.txtTEMPATLAHIR.Size = New System.Drawing.Size(232, 20)
        Me.txtTEMPATLAHIR.StyleController = Me.layoutControl
        Me.txtTEMPATLAHIR.TabIndex = 10
        '
        'grdKDSUKU
        '
        Me.grdKDSUKU.EditValue = ""
        Me.grdKDSUKU.EnterMoveNextControl = True
        Me.grdKDSUKU.Location = New System.Drawing.Point(137, 214)
        Me.grdKDSUKU.MenuManager = Me.barManager
        Me.grdKDSUKU.Name = "grdKDSUKU"
        Me.grdKDSUKU.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDSUKU.Properties.NullText = ""
        Me.grdKDSUKU.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDSUKU.Properties.View = Me.GridView8
        Me.grdKDSUKU.Size = New System.Drawing.Size(203, 20)
        Me.grdKDSUKU.StyleController = Me.layoutControl
        Me.grdKDSUKU.TabIndex = 24
        '
        'GridView8
        '
        Me.GridView8.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn11})
        Me.GridView8.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView8.Name = "GridView8"
        Me.GridView8.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView8.OptionsView.ShowAutoFilterRow = True
        Me.GridView8.OptionsView.ShowGroupPanel = False
        '
        'GridColumn11
        '
        Me.GridColumn11.Caption = "Name Display"
        Me.GridColumn11.FieldName = "MEMO"
        Me.GridColumn11.Name = "GridColumn11"
        Me.GridColumn11.Visible = True
        Me.GridColumn11.VisibleIndex = 0
        '
        'txtNRP
        '
        Me.txtNRP.EditValue = ""
        Me.txtNRP.EnterMoveNextControl = True
        Me.txtNRP.Location = New System.Drawing.Point(513, 131)
        Me.txtNRP.Name = "txtNRP"
        Me.txtNRP.Size = New System.Drawing.Size(232, 20)
        Me.txtNRP.StyleController = Me.layoutControl
        Me.txtNRP.TabIndex = 11
        '
        'rbWNI
        '
        Me.rbWNI.Location = New System.Drawing.Point(513, 203)
        Me.rbWNI.MenuManager = Me.barManager
        Me.rbWNI.Name = "rbWNI"
        Me.rbWNI.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Ya"), New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Bukan")})
        Me.rbWNI.Size = New System.Drawing.Size(232, 25)
        Me.rbWNI.StyleController = Me.layoutControl
        Me.rbWNI.TabIndex = 25
        '
        'cboKDSTATUSKAWIN
        '
        Me.cboKDSTATUSKAWIN.Location = New System.Drawing.Point(513, 304)
        Me.cboKDSTATUSKAWIN.Name = "cboKDSTATUSKAWIN"
        Me.cboKDSTATUSKAWIN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cboKDSTATUSKAWIN.Properties.Items.AddRange(New Object() {"BELUM MENIKAH", "MENIKAH", "JANDA", "DUDA", "-"})
        Me.cboKDSTATUSKAWIN.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.cboKDSTATUSKAWIN.Size = New System.Drawing.Size(232, 20)
        Me.cboKDSTATUSKAWIN.StyleController = Me.layoutControl
        Me.cboKDSTATUSKAWIN.TabIndex = 7
        '
        'cboKDGOLONGANDARAH
        '
        Me.cboKDGOLONGANDARAH.Location = New System.Drawing.Point(513, 280)
        Me.cboKDGOLONGANDARAH.Name = "cboKDGOLONGANDARAH"
        Me.cboKDGOLONGANDARAH.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cboKDGOLONGANDARAH.Properties.Items.AddRange(New Object() {"A", "B", "AB", "O", "-"})
        Me.cboKDGOLONGANDARAH.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.cboKDGOLONGANDARAH.Size = New System.Drawing.Size(232, 20)
        Me.cboKDGOLONGANDARAH.StyleController = Me.layoutControl
        Me.cboKDGOLONGANDARAH.TabIndex = 6
        '
        'grdKDAGAMA
        '
        Me.grdKDAGAMA.EditValue = ""
        Me.grdKDAGAMA.EnterMoveNextControl = True
        Me.grdKDAGAMA.Location = New System.Drawing.Point(513, 352)
        Me.grdKDAGAMA.MenuManager = Me.barManager
        Me.grdKDAGAMA.Name = "grdKDAGAMA"
        Me.grdKDAGAMA.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDAGAMA.Properties.NullText = ""
        Me.grdKDAGAMA.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDAGAMA.Properties.View = Me.GridView6
        Me.grdKDAGAMA.Size = New System.Drawing.Size(232, 20)
        Me.grdKDAGAMA.StyleController = Me.layoutControl
        Me.grdKDAGAMA.TabIndex = 23
        '
        'GridView6
        '
        Me.GridView6.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn9})
        Me.GridView6.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView6.Name = "GridView6"
        Me.GridView6.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView6.OptionsView.ShowAutoFilterRow = True
        Me.GridView6.OptionsView.ShowGroupPanel = False
        '
        'GridColumn9
        '
        Me.GridColumn9.Caption = "Name Display"
        Me.GridColumn9.FieldName = "MEMO"
        Me.GridColumn9.Name = "GridColumn9"
        Me.GridColumn9.Visible = True
        Me.GridColumn9.VisibleIndex = 0
        '
        'grdKDPEKERJAAN
        '
        Me.grdKDPEKERJAAN.EditValue = ""
        Me.grdKDPEKERJAAN.EnterMoveNextControl = True
        Me.grdKDPEKERJAAN.Location = New System.Drawing.Point(137, 162)
        Me.grdKDPEKERJAAN.MenuManager = Me.barManager
        Me.grdKDPEKERJAAN.Name = "grdKDPEKERJAAN"
        Me.grdKDPEKERJAAN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDPEKERJAAN.Properties.NullText = ""
        Me.grdKDPEKERJAAN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDPEKERJAAN.Properties.View = Me.GridView4
        Me.grdKDPEKERJAAN.Size = New System.Drawing.Size(203, 20)
        Me.grdKDPEKERJAAN.StyleController = Me.layoutControl
        Me.grdKDPEKERJAAN.TabIndex = 23
        '
        'GridView4
        '
        Me.GridView4.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn7})
        Me.GridView4.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView4.Name = "GridView4"
        Me.GridView4.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView4.OptionsView.ShowAutoFilterRow = True
        Me.GridView4.OptionsView.ShowGroupPanel = False
        '
        'GridColumn7
        '
        Me.GridColumn7.Caption = "Name Display"
        Me.GridColumn7.FieldName = "MEMO"
        Me.GridColumn7.Name = "GridColumn7"
        Me.GridColumn7.Visible = True
        Me.GridColumn7.VisibleIndex = 0
        '
        'grdKDPENDIDIKAN
        '
        Me.grdKDPENDIDIKAN.EditValue = ""
        Me.grdKDPENDIDIKAN.EnterMoveNextControl = True
        Me.grdKDPENDIDIKAN.Location = New System.Drawing.Point(137, 290)
        Me.grdKDPENDIDIKAN.MenuManager = Me.barManager
        Me.grdKDPENDIDIKAN.Name = "grdKDPENDIDIKAN"
        Me.grdKDPENDIDIKAN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDPENDIDIKAN.Properties.NullText = ""
        Me.grdKDPENDIDIKAN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDPENDIDIKAN.Properties.View = Me.GridView3
        Me.grdKDPENDIDIKAN.Size = New System.Drawing.Size(237, 20)
        Me.grdKDPENDIDIKAN.StyleController = Me.layoutControl
        Me.grdKDPENDIDIKAN.TabIndex = 23
        '
        'GridView3
        '
        Me.GridView3.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn6})
        Me.GridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView3.Name = "GridView3"
        Me.GridView3.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView3.OptionsView.ShowAutoFilterRow = True
        Me.GridView3.OptionsView.ShowGroupPanel = False
        '
        'GridColumn6
        '
        Me.GridColumn6.Caption = "Name Display"
        Me.GridColumn6.FieldName = "MEMO"
        Me.GridColumn6.Name = "GridColumn6"
        Me.GridColumn6.Visible = True
        Me.GridColumn6.VisibleIndex = 0
        '
        'grdKDGOLONGAN
        '
        Me.grdKDGOLONGAN.EditValue = ""
        Me.grdKDGOLONGAN.EnterMoveNextControl = True
        Me.grdKDGOLONGAN.Location = New System.Drawing.Point(513, 328)
        Me.grdKDGOLONGAN.MenuManager = Me.barManager
        Me.grdKDGOLONGAN.Name = "grdKDGOLONGAN"
        Me.grdKDGOLONGAN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDGOLONGAN.Properties.NullText = ""
        Me.grdKDGOLONGAN.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDGOLONGAN.Properties.View = Me.GridView2
        Me.grdKDGOLONGAN.Size = New System.Drawing.Size(232, 20)
        Me.grdKDGOLONGAN.StyleController = Me.layoutControl
        Me.grdKDGOLONGAN.TabIndex = 23
        '
        'GridView2
        '
        Me.GridView2.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn5})
        Me.GridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView2.OptionsView.ShowAutoFilterRow = True
        Me.GridView2.OptionsView.ShowGroupPanel = False
        '
        'GridColumn5
        '
        Me.GridColumn5.Caption = "Name Display"
        Me.GridColumn5.FieldName = "MEMO"
        Me.GridColumn5.Name = "GridColumn5"
        Me.GridColumn5.Visible = True
        Me.GridColumn5.VisibleIndex = 0
        '
        'grdKDPANGKAT
        '
        Me.grdKDPANGKAT.EditValue = ""
        Me.grdKDPANGKAT.EnterMoveNextControl = True
        Me.grdKDPANGKAT.Location = New System.Drawing.Point(137, 136)
        Me.grdKDPANGKAT.MenuManager = Me.barManager
        Me.grdKDPANGKAT.Name = "grdKDPANGKAT"
        Me.grdKDPANGKAT.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.grdKDPANGKAT.Properties.NullText = ""
        Me.grdKDPANGKAT.Properties.PopupFormMinSize = New System.Drawing.Size(600, 300)
        Me.grdKDPANGKAT.Properties.View = Me.GridView1
        Me.grdKDPANGKAT.Size = New System.Drawing.Size(203, 20)
        Me.grdKDPANGKAT.StyleController = Me.layoutControl
        Me.grdKDPANGKAT.TabIndex = 23
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn4})
        Me.GridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView1.OptionsView.ShowAutoFilterRow = True
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'GridColumn4
        '
        Me.GridColumn4.Caption = "Name Display"
        Me.GridColumn4.FieldName = "MEMO"
        Me.GridColumn4.Name = "GridColumn4"
        Me.GridColumn4.Visible = True
        Me.GridColumn4.VisibleIndex = 0
        '
        'txtKTP
        '
        Me.txtKTP.EditValue = ""
        Me.txtKTP.EnterMoveNextControl = True
        Me.txtKTP.Location = New System.Drawing.Point(513, 35)
        Me.txtKTP.Name = "txtKTP"
        Me.txtKTP.Size = New System.Drawing.Size(232, 20)
        Me.txtKTP.StyleController = Me.layoutControl
        Me.txtKTP.TabIndex = 10
        '
        'txtKDCUSTOMER
        '
        Me.txtKDCUSTOMER.EditValue = ""
        Me.txtKDCUSTOMER.EnterMoveNextControl = True
        Me.txtKDCUSTOMER.Location = New System.Drawing.Point(137, 12)
        Me.txtKDCUSTOMER.Name = "txtKDCUSTOMER"
        Me.txtKDCUSTOMER.Size = New System.Drawing.Size(116, 20)
        Me.txtKDCUSTOMER.StyleController = Me.layoutControl
        Me.txtKDCUSTOMER.TabIndex = 10
        '
        'chkISACTIVE
        '
        Me.chkISACTIVE.Location = New System.Drawing.Point(573, 12)
        Me.chkISACTIVE.MenuManager = Me.barManager
        Me.chkISACTIVE.Name = "chkISACTIVE"
        Me.chkISACTIVE.Properties.Caption = "Active?"
        Me.chkISACTIVE.Properties.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked
        Me.chkISACTIVE.Size = New System.Drawing.Size(80, 19)
        Me.chkISACTIVE.StyleController = Me.layoutControl
        Me.chkISACTIVE.TabIndex = 14
        Me.chkISACTIVE.TabStop = False
        '
        'tabControl
        '
        Me.tabControl.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.tabControl.Appearance.Options.UseBackColor = True
        Me.tabControl.Location = New System.Drawing.Point(12, 376)
        Me.tabControl.Name = "tabControl"
        Me.tabControl.SelectedTabPage = Me.tab1
        Me.tabControl.Size = New System.Drawing.Size(733, 136)
        Me.tabControl.TabIndex = 12
        Me.tabControl.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.tab1, Me.tab2, Me.tab3})
        '
        'tab1
        '
        Me.tab1.Controls.Add(Me.LayoutControl2)
        Me.tab1.Name = "tab1"
        Me.tab1.Size = New System.Drawing.Size(727, 108)
        Me.tab1.Text = "Contact"
        '
        'LayoutControl2
        '
        Me.LayoutControl2.Controls.Add(Me.txtFAX)
        Me.LayoutControl2.Controls.Add(Me.txtEMAIL)
        Me.LayoutControl2.Controls.Add(Me.txtWEBSITE)
        Me.LayoutControl2.Controls.Add(Me.txtMOBILE)
        Me.LayoutControl2.Controls.Add(Me.txtPHONE)
        Me.LayoutControl2.Controls.Add(Me.txtOTHER)
        Me.LayoutControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl2.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControl2.Name = "LayoutControl2"
        Me.LayoutControl2.Root = Me.LayoutControlGroup2
        Me.LayoutControl2.Size = New System.Drawing.Size(727, 108)
        Me.LayoutControl2.TabIndex = 0
        Me.LayoutControl2.Text = "LayoutControl2"
        '
        'txtFAX
        '
        Me.txtFAX.EnterMoveNextControl = True
        Me.txtFAX.Location = New System.Drawing.Point(117, 76)
        Me.txtFAX.Name = "txtFAX"
        Me.txtFAX.Size = New System.Drawing.Size(581, 20)
        Me.txtFAX.StyleController = Me.LayoutControl2
        Me.txtFAX.TabIndex = 5
        '
        'txtEMAIL
        '
        Me.txtEMAIL.EnterMoveNextControl = True
        Me.txtEMAIL.Location = New System.Drawing.Point(117, 4)
        Me.txtEMAIL.Name = "txtEMAIL"
        Me.txtEMAIL.Size = New System.Drawing.Size(581, 20)
        Me.txtEMAIL.StyleController = Me.LayoutControl2
        Me.txtEMAIL.TabIndex = 7
        '
        'txtWEBSITE
        '
        Me.txtWEBSITE.EnterMoveNextControl = True
        Me.txtWEBSITE.Location = New System.Drawing.Point(117, 52)
        Me.txtWEBSITE.Name = "txtWEBSITE"
        Me.txtWEBSITE.Size = New System.Drawing.Size(581, 20)
        Me.txtWEBSITE.StyleController = Me.LayoutControl2
        Me.txtWEBSITE.TabIndex = 9
        '
        'txtMOBILE
        '
        Me.txtMOBILE.EnterMoveNextControl = True
        Me.txtMOBILE.Location = New System.Drawing.Point(117, -20)
        Me.txtMOBILE.Name = "txtMOBILE"
        Me.txtMOBILE.Size = New System.Drawing.Size(581, 20)
        Me.txtMOBILE.StyleController = Me.LayoutControl2
        Me.txtMOBILE.TabIndex = 6
        '
        'txtPHONE
        '
        Me.txtPHONE.EnterMoveNextControl = True
        Me.txtPHONE.Location = New System.Drawing.Point(117, -44)
        Me.txtPHONE.Name = "txtPHONE"
        Me.txtPHONE.Size = New System.Drawing.Size(581, 20)
        Me.txtPHONE.StyleController = Me.LayoutControl2
        Me.txtPHONE.TabIndex = 4
        '
        'txtOTHER
        '
        Me.txtOTHER.EnterMoveNextControl = True
        Me.txtOTHER.Location = New System.Drawing.Point(117, 28)
        Me.txtOTHER.Name = "txtOTHER"
        Me.txtOTHER.Size = New System.Drawing.Size(581, 20)
        Me.txtOTHER.StyleController = Me.LayoutControl2
        Me.txtOTHER.TabIndex = 8
        '
        'LayoutControlGroup2
        '
        Me.LayoutControlGroup2.CustomizationFormText = "LayoutControlGroup2"
        Me.LayoutControlGroup2.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup2.GroupBordersVisible = False
        Me.LayoutControlGroup2.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.lPHONE, Me.lMOBILE, Me.lEMAIL, Me.lWEBSITE, Me.lFAX, Me.lOTHER})
        Me.LayoutControlGroup2.Location = New System.Drawing.Point(0, -56)
        Me.LayoutControlGroup2.Name = "LayoutControlGroup2"
        Me.LayoutControlGroup2.Size = New System.Drawing.Size(710, 164)
        Me.LayoutControlGroup2.TextVisible = False
        '
        'lPHONE
        '
        Me.lPHONE.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPHONE.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPHONE.Control = Me.txtPHONE
        Me.lPHONE.CustomizationFormText = "Phone :"
        Me.lPHONE.Location = New System.Drawing.Point(0, 0)
        Me.lPHONE.Name = "lPHONE"
        Me.lPHONE.Size = New System.Drawing.Size(690, 24)
        Me.lPHONE.Text = "Phone :"
        Me.lPHONE.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPHONE.TextSize = New System.Drawing.Size(100, 20)
        Me.lPHONE.TextToControlDistance = 5
        '
        'lMOBILE
        '
        Me.lMOBILE.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lMOBILE.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lMOBILE.Control = Me.txtMOBILE
        Me.lMOBILE.CustomizationFormText = "Mobile :"
        Me.lMOBILE.Location = New System.Drawing.Point(0, 24)
        Me.lMOBILE.Name = "lMOBILE"
        Me.lMOBILE.Size = New System.Drawing.Size(690, 24)
        Me.lMOBILE.Text = "Mobile :"
        Me.lMOBILE.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lMOBILE.TextSize = New System.Drawing.Size(100, 20)
        Me.lMOBILE.TextToControlDistance = 5
        '
        'lEMAIL
        '
        Me.lEMAIL.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lEMAIL.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lEMAIL.Control = Me.txtEMAIL
        Me.lEMAIL.CustomizationFormText = "Email :"
        Me.lEMAIL.Location = New System.Drawing.Point(0, 48)
        Me.lEMAIL.Name = "lEMAIL"
        Me.lEMAIL.Size = New System.Drawing.Size(690, 24)
        Me.lEMAIL.Text = "Email :"
        Me.lEMAIL.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lEMAIL.TextSize = New System.Drawing.Size(100, 20)
        Me.lEMAIL.TextToControlDistance = 5
        '
        'lWEBSITE
        '
        Me.lWEBSITE.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lWEBSITE.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lWEBSITE.Control = Me.txtWEBSITE
        Me.lWEBSITE.Location = New System.Drawing.Point(0, 96)
        Me.lWEBSITE.Name = "lWEBSITE"
        Me.lWEBSITE.Size = New System.Drawing.Size(690, 24)
        Me.lWEBSITE.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lWEBSITE.TextSize = New System.Drawing.Size(100, 20)
        Me.lWEBSITE.TextToControlDistance = 5
        '
        'lFAX
        '
        Me.lFAX.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lFAX.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lFAX.Control = Me.txtFAX
        Me.lFAX.Location = New System.Drawing.Point(0, 120)
        Me.lFAX.Name = "lFAX"
        Me.lFAX.Size = New System.Drawing.Size(690, 24)
        Me.lFAX.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lFAX.TextSize = New System.Drawing.Size(100, 20)
        Me.lFAX.TextToControlDistance = 5
        '
        'lOTHER
        '
        Me.lOTHER.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lOTHER.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lOTHER.Control = Me.txtOTHER
        Me.lOTHER.Location = New System.Drawing.Point(0, 72)
        Me.lOTHER.Name = "lOTHER"
        Me.lOTHER.Size = New System.Drawing.Size(690, 24)
        Me.lOTHER.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lOTHER.TextSize = New System.Drawing.Size(100, 20)
        Me.lOTHER.TextToControlDistance = 5
        '
        'tab2
        '
        Me.tab2.Controls.Add(Me.LayoutControl3)
        Me.tab2.Name = "tab2"
        Me.tab2.Size = New System.Drawing.Size(727, 108)
        Me.tab2.Text = "Address"
        '
        'LayoutControl3
        '
        Me.LayoutControl3.Controls.Add(Me.txtKELURAHAN)
        Me.LayoutControl3.Controls.Add(Me.btnCariWilayah)
        Me.LayoutControl3.Controls.Add(Me.txtKDKELURAHAN)
        Me.LayoutControl3.Controls.Add(Me.txtPROPINSI)
        Me.LayoutControl3.Controls.Add(Me.txtKABUPATEN)
        Me.LayoutControl3.Controls.Add(Me.txtKECAMATAN)
        Me.LayoutControl3.Controls.Add(Me.txtBILL_STREET)
        Me.LayoutControl3.Controls.Add(Me.txtBILL_ZIP)
        Me.LayoutControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl3.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControl3.Name = "LayoutControl3"
        Me.LayoutControl3.Root = Me.LayoutControlGroup3
        Me.LayoutControl3.Size = New System.Drawing.Size(727, 108)
        Me.LayoutControl3.TabIndex = 0
        Me.LayoutControl3.Text = "LayoutControl3"
        '
        'txtKELURAHAN
        '
        Me.txtKELURAHAN.EnterMoveNextControl = True
        Me.txtKELURAHAN.Location = New System.Drawing.Point(137, 108)
        Me.txtKELURAHAN.Name = "txtKELURAHAN"
        Me.txtKELURAHAN.Size = New System.Drawing.Size(453, 20)
        Me.txtKELURAHAN.StyleController = Me.LayoutControl3
        Me.txtKELURAHAN.TabIndex = 9
        '
        'btnCariWilayah
        '
        Me.btnCariWilayah.Location = New System.Drawing.Point(594, 36)
        Me.btnCariWilayah.Name = "btnCariWilayah"
        Me.btnCariWilayah.Size = New System.Drawing.Size(104, 22)
        Me.btnCariWilayah.StyleController = Me.LayoutControl3
        Me.btnCariWilayah.TabIndex = 10
        Me.btnCariWilayah.Text = "Cari Wilayah"
        '
        'txtKDKELURAHAN
        '
        Me.txtKDKELURAHAN.EnterMoveNextControl = True
        Me.txtKDKELURAHAN.Location = New System.Drawing.Point(594, 108)
        Me.txtKDKELURAHAN.Name = "txtKDKELURAHAN"
        Me.txtKDKELURAHAN.Size = New System.Drawing.Size(104, 20)
        Me.txtKDKELURAHAN.StyleController = Me.LayoutControl3
        Me.txtKDKELURAHAN.TabIndex = 9
        '
        'txtPROPINSI
        '
        Me.txtPROPINSI.EnterMoveNextControl = True
        Me.txtPROPINSI.Location = New System.Drawing.Point(137, 36)
        Me.txtPROPINSI.Name = "txtPROPINSI"
        Me.txtPROPINSI.Size = New System.Drawing.Size(453, 20)
        Me.txtPROPINSI.StyleController = Me.LayoutControl3
        Me.txtPROPINSI.TabIndex = 8
        '
        'txtKABUPATEN
        '
        Me.txtKABUPATEN.EnterMoveNextControl = True
        Me.txtKABUPATEN.Location = New System.Drawing.Point(137, 60)
        Me.txtKABUPATEN.Name = "txtKABUPATEN"
        Me.txtKABUPATEN.Size = New System.Drawing.Size(453, 20)
        Me.txtKABUPATEN.StyleController = Me.LayoutControl3
        Me.txtKABUPATEN.TabIndex = 8
        '
        'txtKECAMATAN
        '
        Me.txtKECAMATAN.EnterMoveNextControl = True
        Me.txtKECAMATAN.Location = New System.Drawing.Point(137, 84)
        Me.txtKECAMATAN.Name = "txtKECAMATAN"
        Me.txtKECAMATAN.Size = New System.Drawing.Size(453, 20)
        Me.txtKECAMATAN.StyleController = Me.LayoutControl3
        Me.txtKECAMATAN.TabIndex = 8
        '
        'txtBILL_STREET
        '
        Me.txtBILL_STREET.EnterMoveNextControl = True
        Me.txtBILL_STREET.Location = New System.Drawing.Point(137, 12)
        Me.txtBILL_STREET.Name = "txtBILL_STREET"
        Me.txtBILL_STREET.Size = New System.Drawing.Size(561, 20)
        Me.txtBILL_STREET.StyleController = Me.LayoutControl3
        Me.txtBILL_STREET.TabIndex = 4
        '
        'txtBILL_ZIP
        '
        Me.txtBILL_ZIP.EnterMoveNextControl = True
        Me.txtBILL_ZIP.Location = New System.Drawing.Point(137, 132)
        Me.txtBILL_ZIP.Name = "txtBILL_ZIP"
        Me.txtBILL_ZIP.Size = New System.Drawing.Size(561, 20)
        Me.txtBILL_ZIP.StyleController = Me.LayoutControl3
        Me.txtBILL_ZIP.TabIndex = 7
        '
        'LayoutControlGroup3
        '
        Me.LayoutControlGroup3.CustomizationFormText = "LayoutControlGroup3"
        Me.LayoutControlGroup3.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup3.GroupBordersVisible = False
        Me.LayoutControlGroup3.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.lBILL_STREET, Me.lPROPINSI, Me.LayoutControlItem12, Me.lBILL_ZIP, Me.lKABUPATEN, Me.lKECAMATAN, Me.lKELURAHAN, Me.LayoutControlItem13})
        Me.LayoutControlGroup3.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup3.Name = "LayoutControlGroup3"
        Me.LayoutControlGroup3.Size = New System.Drawing.Size(710, 164)
        Me.LayoutControlGroup3.TextVisible = False
        '
        'lBILL_STREET
        '
        Me.lBILL_STREET.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lBILL_STREET.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lBILL_STREET.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lBILL_STREET.AppearanceItemCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap
        Me.lBILL_STREET.Control = Me.txtBILL_STREET
        Me.lBILL_STREET.CustomizationFormText = "Street :"
        Me.lBILL_STREET.Location = New System.Drawing.Point(0, 0)
        Me.lBILL_STREET.Name = "lBILL_STREET"
        Me.lBILL_STREET.Size = New System.Drawing.Size(690, 24)
        Me.lBILL_STREET.Text = "Street :"
        Me.lBILL_STREET.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lBILL_STREET.TextSize = New System.Drawing.Size(120, 20)
        Me.lBILL_STREET.TextToControlDistance = 5
        '
        'lPROPINSI
        '
        Me.lPROPINSI.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPROPINSI.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPROPINSI.Control = Me.txtPROPINSI
        Me.lPROPINSI.Location = New System.Drawing.Point(0, 24)
        Me.lPROPINSI.Name = "lPROPINSI"
        Me.lPROPINSI.Size = New System.Drawing.Size(582, 24)
        Me.lPROPINSI.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPROPINSI.TextSize = New System.Drawing.Size(120, 20)
        Me.lPROPINSI.TextToControlDistance = 5
        '
        'LayoutControlItem12
        '
        Me.LayoutControlItem12.Control = Me.btnCariWilayah
        Me.LayoutControlItem12.Location = New System.Drawing.Point(582, 24)
        Me.LayoutControlItem12.Name = "LayoutControlItem12"
        Me.LayoutControlItem12.Size = New System.Drawing.Size(108, 72)
        Me.LayoutControlItem12.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem12.TextVisible = False
        '
        'lBILL_ZIP
        '
        Me.lBILL_ZIP.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lBILL_ZIP.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lBILL_ZIP.AppearanceItemCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap
        Me.lBILL_ZIP.Control = Me.txtBILL_ZIP
        Me.lBILL_ZIP.CustomizationFormText = "Zip Code :"
        Me.lBILL_ZIP.Location = New System.Drawing.Point(0, 120)
        Me.lBILL_ZIP.Name = "lBILL_ZIP"
        Me.lBILL_ZIP.Size = New System.Drawing.Size(690, 24)
        Me.lBILL_ZIP.Text = "Zip Code :"
        Me.lBILL_ZIP.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lBILL_ZIP.TextSize = New System.Drawing.Size(120, 20)
        Me.lBILL_ZIP.TextToControlDistance = 5
        '
        'lKABUPATEN
        '
        Me.lKABUPATEN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKABUPATEN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKABUPATEN.Control = Me.txtKABUPATEN
        Me.lKABUPATEN.Location = New System.Drawing.Point(0, 48)
        Me.lKABUPATEN.Name = "lKABUPATEN"
        Me.lKABUPATEN.Size = New System.Drawing.Size(582, 24)
        Me.lKABUPATEN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKABUPATEN.TextSize = New System.Drawing.Size(120, 20)
        Me.lKABUPATEN.TextToControlDistance = 5
        '
        'lKECAMATAN
        '
        Me.lKECAMATAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKECAMATAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKECAMATAN.Control = Me.txtKECAMATAN
        Me.lKECAMATAN.Location = New System.Drawing.Point(0, 72)
        Me.lKECAMATAN.Name = "lKECAMATAN"
        Me.lKECAMATAN.Size = New System.Drawing.Size(582, 24)
        Me.lKECAMATAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKECAMATAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lKECAMATAN.TextToControlDistance = 5
        '
        'lKELURAHAN
        '
        Me.lKELURAHAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKELURAHAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKELURAHAN.Control = Me.txtKELURAHAN
        Me.lKELURAHAN.Location = New System.Drawing.Point(0, 96)
        Me.lKELURAHAN.Name = "lKELURAHAN"
        Me.lKELURAHAN.Size = New System.Drawing.Size(582, 24)
        Me.lKELURAHAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKELURAHAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lKELURAHAN.TextToControlDistance = 5
        '
        'LayoutControlItem13
        '
        Me.LayoutControlItem13.AppearanceItemCaption.Options.UseTextOptions = True
        Me.LayoutControlItem13.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LayoutControlItem13.Control = Me.txtKDKELURAHAN
        Me.LayoutControlItem13.Location = New System.Drawing.Point(582, 96)
        Me.LayoutControlItem13.Name = "LayoutControlItem13"
        Me.LayoutControlItem13.Size = New System.Drawing.Size(108, 24)
        Me.LayoutControlItem13.Text = "Kode Kelurahan * :"
        Me.LayoutControlItem13.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem13.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem13.TextToControlDistance = 0
        Me.LayoutControlItem13.TextVisible = False
        '
        'tab3
        '
        Me.tab3.Controls.Add(Me.LayoutControl8)
        Me.tab3.Name = "tab3"
        Me.tab3.Size = New System.Drawing.Size(727, 108)
        Me.tab3.Text = "Other"
        '
        'LayoutControl8
        '
        Me.LayoutControl8.Controls.Add(Me.txtMEMO)
        Me.LayoutControl8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl8.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControl8.Name = "LayoutControl8"
        Me.LayoutControl8.Root = Me.LayoutControlGroup8
        Me.LayoutControl8.Size = New System.Drawing.Size(727, 108)
        Me.LayoutControl8.TabIndex = 0
        Me.LayoutControl8.Text = "LayoutControl8"
        '
        'txtMEMO
        '
        Me.txtMEMO.EnterMoveNextControl = True
        Me.txtMEMO.Location = New System.Drawing.Point(12, 12)
        Me.txtMEMO.Name = "txtMEMO"
        Me.txtMEMO.Size = New System.Drawing.Size(703, 84)
        Me.txtMEMO.StyleController = Me.LayoutControl8
        Me.txtMEMO.TabIndex = 4
        '
        'LayoutControlGroup8
        '
        Me.LayoutControlGroup8.CustomizationFormText = "LayoutControlGroup8"
        Me.LayoutControlGroup8.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup8.GroupBordersVisible = False
        Me.LayoutControlGroup8.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem33})
        Me.LayoutControlGroup8.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup8.Name = "LayoutControlGroup8"
        Me.LayoutControlGroup8.Size = New System.Drawing.Size(727, 108)
        Me.LayoutControlGroup8.TextVisible = False
        '
        'LayoutControlItem33
        '
        Me.LayoutControlItem33.AppearanceItemCaption.Options.UseTextOptions = True
        Me.LayoutControlItem33.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LayoutControlItem33.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LayoutControlItem33.Control = Me.txtMEMO
        Me.LayoutControlItem33.CustomizationFormText = "Catatan :"
        Me.LayoutControlItem33.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem33.Name = "LayoutControlItem33"
        Me.LayoutControlItem33.Size = New System.Drawing.Size(707, 88)
        Me.LayoutControlItem33.Text = "Catatan :"
        Me.LayoutControlItem33.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem33.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem33.TextToControlDistance = 0
        Me.LayoutControlItem33.TextVisible = False
        '
        'txtNAME_DISPLAY
        '
        Me.txtNAME_DISPLAY.EditValue = ""
        Me.txtNAME_DISPLAY.EnterMoveNextControl = True
        Me.txtNAME_DISPLAY.Location = New System.Drawing.Point(137, 36)
        Me.txtNAME_DISPLAY.Name = "txtNAME_DISPLAY"
        Me.txtNAME_DISPLAY.Size = New System.Drawing.Size(237, 20)
        Me.txtNAME_DISPLAY.StyleController = Me.layoutControl
        Me.txtNAME_DISPLAY.TabIndex = 9
        '
        'LayoutControlGroup1
        '
        Me.LayoutControlGroup1.CustomizationFormText = "LayoutControlGroup1"
        Me.LayoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup1.GroupBordersVisible = False
        Me.LayoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.lNAME_DISPLAY, Me.LayoutControlItem9, Me.lRM, Me.lGOLONGAN, Me.lPEKERJAAN, Me.lSTATUSKAWIN, Me.lKTP, Me.lNRP, Me.LayoutControlItem5, Me.lKESATUAN, Me.lPERUSAHAAN, Me.lPENJAMIN, Me.LayoutControlItem2, Me.LayoutControlItem3, Me.LayoutControlItem8, Me.lKDSTATUSKELUARGA, Me.LayoutControlItem6, Me.lPANGKAT, Me.LayoutControlItem7, Me.lGOLONGANDARAH, Me.lAGAMA, Me.lSUKU, Me.LayoutControlItem4, Me.lWNI, Me.lNAMAKELUARGA, Me.lTANGGALLAHIR, Me.lTEMPATLAHIR, Me.lPENDIDIKAN, Me.LayoutControlItem10, Me.EmptySpaceItem1, Me.LayoutControlItem11, Me.lBILL_COUNTRY, Me.lJENISKELAMIN, Me.lKARTUBPJS, Me.LayoutControlItem17, Me.LayoutControlItem14, Me.LayoutControlItem1, Me.lSTATUSHIDUP, Me.LayoutControlItem15})
        Me.LayoutControlGroup1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup1.Name = "Root"
        Me.LayoutControlGroup1.Size = New System.Drawing.Size(757, 524)
        Me.LayoutControlGroup1.TextVisible = False
        '
        'lNAME_DISPLAY
        '
        Me.lNAME_DISPLAY.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lNAME_DISPLAY.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lNAME_DISPLAY.Control = Me.txtNAME_DISPLAY
        Me.lNAME_DISPLAY.CustomizationFormText = "Display Name * :"
        Me.lNAME_DISPLAY.Location = New System.Drawing.Point(0, 24)
        Me.lNAME_DISPLAY.Name = "lNAME_DISPLAY"
        Me.lNAME_DISPLAY.Size = New System.Drawing.Size(366, 24)
        Me.lNAME_DISPLAY.Text = "Display Name * :"
        Me.lNAME_DISPLAY.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lNAME_DISPLAY.TextSize = New System.Drawing.Size(120, 20)
        Me.lNAME_DISPLAY.TextToControlDistance = 5
        '
        'LayoutControlItem9
        '
        Me.LayoutControlItem9.Control = Me.tabControl
        Me.LayoutControlItem9.CustomizationFormText = "LayoutControlItem9"
        Me.LayoutControlItem9.Location = New System.Drawing.Point(0, 364)
        Me.LayoutControlItem9.Name = "LayoutControlItem9"
        Me.LayoutControlItem9.Size = New System.Drawing.Size(737, 140)
        Me.LayoutControlItem9.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem9.TextVisible = False
        '
        'lRM
        '
        Me.lRM.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lRM.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lRM.Control = Me.txtKDCUSTOMER
        Me.lRM.Location = New System.Drawing.Point(0, 0)
        Me.lRM.Name = "lRM"
        Me.lRM.Size = New System.Drawing.Size(245, 24)
        Me.lRM.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lRM.TextSize = New System.Drawing.Size(120, 20)
        Me.lRM.TextToControlDistance = 5
        '
        'lGOLONGAN
        '
        Me.lGOLONGAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lGOLONGAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lGOLONGAN.Control = Me.grdKDGOLONGAN
        Me.lGOLONGAN.Location = New System.Drawing.Point(376, 316)
        Me.lGOLONGAN.Name = "lGOLONGAN"
        Me.lGOLONGAN.Size = New System.Drawing.Size(361, 24)
        Me.lGOLONGAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lGOLONGAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lGOLONGAN.TextToControlDistance = 5
        '
        'lPEKERJAAN
        '
        Me.lPEKERJAAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPEKERJAAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPEKERJAAN.Control = Me.grdKDPEKERJAAN
        Me.lPEKERJAAN.Location = New System.Drawing.Point(0, 150)
        Me.lPEKERJAAN.Name = "lPEKERJAAN"
        Me.lPEKERJAAN.Size = New System.Drawing.Size(332, 26)
        Me.lPEKERJAAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPEKERJAAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lPEKERJAAN.TextToControlDistance = 5
        '
        'lSTATUSKAWIN
        '
        Me.lSTATUSKAWIN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lSTATUSKAWIN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lSTATUSKAWIN.Control = Me.cboKDSTATUSKAWIN
        Me.lSTATUSKAWIN.Location = New System.Drawing.Point(376, 292)
        Me.lSTATUSKAWIN.Name = "lSTATUSKAWIN"
        Me.lSTATUSKAWIN.Size = New System.Drawing.Size(361, 24)
        Me.lSTATUSKAWIN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lSTATUSKAWIN.TextSize = New System.Drawing.Size(120, 20)
        Me.lSTATUSKAWIN.TextToControlDistance = 5
        '
        'lKTP
        '
        Me.lKTP.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKTP.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKTP.Control = Me.txtKTP
        Me.lKTP.Location = New System.Drawing.Point(376, 23)
        Me.lKTP.Name = "lKTP"
        Me.lKTP.Size = New System.Drawing.Size(361, 24)
        Me.lKTP.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKTP.TextSize = New System.Drawing.Size(120, 20)
        Me.lKTP.TextToControlDistance = 5
        '
        'lNRP
        '
        Me.lNRP.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lNRP.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lNRP.Control = Me.txtNRP
        Me.lNRP.Location = New System.Drawing.Point(376, 119)
        Me.lNRP.Name = "lNRP"
        Me.lNRP.Size = New System.Drawing.Size(361, 24)
        Me.lNRP.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lNRP.TextSize = New System.Drawing.Size(120, 20)
        Me.lNRP.TextToControlDistance = 5
        Me.lNRP.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.Control = Me.btnAddPekerjaan
        Me.LayoutControlItem5.Location = New System.Drawing.Point(332, 150)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem5.TextVisible = False
        '
        'lKESATUAN
        '
        Me.lKESATUAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKESATUAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKESATUAN.Control = Me.grdKDKESATUAN
        Me.lKESATUAN.Location = New System.Drawing.Point(0, 98)
        Me.lKESATUAN.Name = "lKESATUAN"
        Me.lKESATUAN.Size = New System.Drawing.Size(332, 26)
        Me.lKESATUAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKESATUAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lKESATUAN.TextToControlDistance = 5
        '
        'lPERUSAHAAN
        '
        Me.lPERUSAHAAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPERUSAHAAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPERUSAHAAN.Control = Me.grdKDPERUSAHAAN
        Me.lPERUSAHAAN.Location = New System.Drawing.Point(0, 176)
        Me.lPERUSAHAAN.Name = "lPERUSAHAAN"
        Me.lPERUSAHAAN.Size = New System.Drawing.Size(332, 26)
        Me.lPERUSAHAAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPERUSAHAAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lPERUSAHAAN.TextToControlDistance = 5
        '
        'lPENJAMIN
        '
        Me.lPENJAMIN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPENJAMIN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPENJAMIN.Control = Me.grdKDPENJAMIN
        Me.lPENJAMIN.Location = New System.Drawing.Point(0, 72)
        Me.lPENJAMIN.Name = "lPENJAMIN"
        Me.lPENJAMIN.Size = New System.Drawing.Size(332, 26)
        Me.lPENJAMIN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPENJAMIN.TextSize = New System.Drawing.Size(120, 20)
        Me.lPENJAMIN.TextToControlDistance = 5
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.btnAddPenjamin
        Me.LayoutControlItem2.Location = New System.Drawing.Point(332, 72)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem2.TextVisible = False
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.btnAddKesatuan
        Me.LayoutControlItem3.Location = New System.Drawing.Point(332, 98)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem3.TextVisible = False
        '
        'LayoutControlItem8
        '
        Me.LayoutControlItem8.Control = Me.btnAddPerusahaan
        Me.LayoutControlItem8.Location = New System.Drawing.Point(332, 176)
        Me.LayoutControlItem8.Name = "LayoutControlItem8"
        Me.LayoutControlItem8.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem8.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem8.TextVisible = False
        '
        'lKDSTATUSKELUARGA
        '
        Me.lKDSTATUSKELUARGA.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKDSTATUSKELUARGA.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKDSTATUSKELUARGA.Control = Me.grdKDSTATUSKELUARGA
        Me.lKDSTATUSKELUARGA.Location = New System.Drawing.Point(0, 228)
        Me.lKDSTATUSKELUARGA.Name = "lKDSTATUSKELUARGA"
        Me.lKDSTATUSKELUARGA.Size = New System.Drawing.Size(332, 26)
        Me.lKDSTATUSKELUARGA.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKDSTATUSKELUARGA.TextSize = New System.Drawing.Size(120, 20)
        Me.lKDSTATUSKELUARGA.TextToControlDistance = 5
        '
        'LayoutControlItem6
        '
        Me.LayoutControlItem6.Control = Me.btnAddStatusKeluarga
        Me.LayoutControlItem6.Location = New System.Drawing.Point(332, 228)
        Me.LayoutControlItem6.Name = "LayoutControlItem6"
        Me.LayoutControlItem6.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem6.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem6.TextVisible = False
        '
        'lPANGKAT
        '
        Me.lPANGKAT.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPANGKAT.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPANGKAT.Control = Me.grdKDPANGKAT
        Me.lPANGKAT.Location = New System.Drawing.Point(0, 124)
        Me.lPANGKAT.Name = "lPANGKAT"
        Me.lPANGKAT.Size = New System.Drawing.Size(332, 26)
        Me.lPANGKAT.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPANGKAT.TextSize = New System.Drawing.Size(120, 20)
        Me.lPANGKAT.TextToControlDistance = 5
        '
        'LayoutControlItem7
        '
        Me.LayoutControlItem7.Control = Me.btnAddPangkat
        Me.LayoutControlItem7.Location = New System.Drawing.Point(332, 124)
        Me.LayoutControlItem7.Name = "LayoutControlItem7"
        Me.LayoutControlItem7.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem7.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem7.TextVisible = False
        '
        'lGOLONGANDARAH
        '
        Me.lGOLONGANDARAH.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lGOLONGANDARAH.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lGOLONGANDARAH.Control = Me.cboKDGOLONGANDARAH
        Me.lGOLONGANDARAH.Location = New System.Drawing.Point(376, 268)
        Me.lGOLONGANDARAH.Name = "lGOLONGANDARAH"
        Me.lGOLONGANDARAH.Size = New System.Drawing.Size(361, 24)
        Me.lGOLONGANDARAH.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lGOLONGANDARAH.TextSize = New System.Drawing.Size(120, 20)
        Me.lGOLONGANDARAH.TextToControlDistance = 5
        '
        'lAGAMA
        '
        Me.lAGAMA.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lAGAMA.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lAGAMA.Control = Me.grdKDAGAMA
        Me.lAGAMA.Location = New System.Drawing.Point(376, 340)
        Me.lAGAMA.Name = "lAGAMA"
        Me.lAGAMA.Size = New System.Drawing.Size(361, 24)
        Me.lAGAMA.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lAGAMA.TextSize = New System.Drawing.Size(120, 20)
        Me.lAGAMA.TextToControlDistance = 5
        '
        'lSUKU
        '
        Me.lSUKU.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lSUKU.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lSUKU.Control = Me.grdKDSUKU
        Me.lSUKU.Location = New System.Drawing.Point(0, 202)
        Me.lSUKU.Name = "lSUKU"
        Me.lSUKU.Size = New System.Drawing.Size(332, 26)
        Me.lSUKU.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lSUKU.TextSize = New System.Drawing.Size(120, 20)
        Me.lSUKU.TextToControlDistance = 5
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.Control = Me.btnAddSuku
        Me.LayoutControlItem4.Location = New System.Drawing.Point(332, 202)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Size = New System.Drawing.Size(34, 26)
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem4.TextVisible = False
        '
        'lWNI
        '
        Me.lWNI.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lWNI.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lWNI.Control = Me.rbWNI
        Me.lWNI.Location = New System.Drawing.Point(376, 191)
        Me.lWNI.Name = "lWNI"
        Me.lWNI.Size = New System.Drawing.Size(361, 29)
        Me.lWNI.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lWNI.TextSize = New System.Drawing.Size(120, 20)
        Me.lWNI.TextToControlDistance = 5
        '
        'lNAMAKELUARGA
        '
        Me.lNAMAKELUARGA.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lNAMAKELUARGA.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lNAMAKELUARGA.Control = Me.txtNAMAKELUARGA
        Me.lNAMAKELUARGA.Location = New System.Drawing.Point(0, 254)
        Me.lNAMAKELUARGA.Name = "lNAMAKELUARGA"
        Me.lNAMAKELUARGA.Size = New System.Drawing.Size(366, 24)
        Me.lNAMAKELUARGA.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lNAMAKELUARGA.TextSize = New System.Drawing.Size(120, 20)
        Me.lNAMAKELUARGA.TextToControlDistance = 5
        '
        'lTANGGALLAHIR
        '
        Me.lTANGGALLAHIR.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lTANGGALLAHIR.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lTANGGALLAHIR.Control = Me.deTANGGLLAHIR
        Me.lTANGGALLAHIR.Location = New System.Drawing.Point(376, 167)
        Me.lTANGGALLAHIR.Name = "lTANGGALLAHIR"
        Me.lTANGGALLAHIR.Size = New System.Drawing.Size(361, 24)
        Me.lTANGGALLAHIR.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lTANGGALLAHIR.TextSize = New System.Drawing.Size(120, 20)
        Me.lTANGGALLAHIR.TextToControlDistance = 5
        '
        'lTEMPATLAHIR
        '
        Me.lTEMPATLAHIR.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lTEMPATLAHIR.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lTEMPATLAHIR.Control = Me.txtTEMPATLAHIR
        Me.lTEMPATLAHIR.Location = New System.Drawing.Point(376, 143)
        Me.lTEMPATLAHIR.Name = "lTEMPATLAHIR"
        Me.lTEMPATLAHIR.Size = New System.Drawing.Size(361, 24)
        Me.lTEMPATLAHIR.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lTEMPATLAHIR.TextSize = New System.Drawing.Size(120, 20)
        Me.lTEMPATLAHIR.TextToControlDistance = 5
        '
        'lPENDIDIKAN
        '
        Me.lPENDIDIKAN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lPENDIDIKAN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lPENDIDIKAN.Control = Me.grdKDPENDIDIKAN
        Me.lPENDIDIKAN.Location = New System.Drawing.Point(0, 278)
        Me.lPENDIDIKAN.Name = "lPENDIDIKAN"
        Me.lPENDIDIKAN.Size = New System.Drawing.Size(366, 86)
        Me.lPENDIDIKAN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lPENDIDIKAN.TextSize = New System.Drawing.Size(120, 20)
        Me.lPENDIDIKAN.TextToControlDistance = 5
        '
        'LayoutControlItem10
        '
        Me.LayoutControlItem10.Control = Me.txtKDCUSTOMERLAMA
        Me.LayoutControlItem10.Location = New System.Drawing.Point(245, 0)
        Me.LayoutControlItem10.Name = "LayoutControlItem10"
        Me.LayoutControlItem10.Size = New System.Drawing.Size(121, 24)
        Me.LayoutControlItem10.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem10.TextVisible = False
        '
        'EmptySpaceItem1
        '
        Me.EmptySpaceItem1.AllowHotTrack = False
        Me.EmptySpaceItem1.Location = New System.Drawing.Point(366, 0)
        Me.EmptySpaceItem1.Name = "EmptySpaceItem1"
        Me.EmptySpaceItem1.Size = New System.Drawing.Size(10, 364)
        Me.EmptySpaceItem1.TextSize = New System.Drawing.Size(0, 0)
        '
        'LayoutControlItem11
        '
        Me.LayoutControlItem11.AppearanceItemCaption.Options.UseTextOptions = True
        Me.LayoutControlItem11.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LayoutControlItem11.Control = Me.txtJENISPESERTA
        Me.LayoutControlItem11.Location = New System.Drawing.Point(0, 48)
        Me.LayoutControlItem11.Name = "LayoutControlItem11"
        Me.LayoutControlItem11.Size = New System.Drawing.Size(366, 24)
        Me.LayoutControlItem11.Text = "Jenis Peserta :"
        Me.LayoutControlItem11.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem11.TextSize = New System.Drawing.Size(120, 20)
        Me.LayoutControlItem11.TextToControlDistance = 5
        '
        'lBILL_COUNTRY
        '
        Me.lBILL_COUNTRY.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lBILL_COUNTRY.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lBILL_COUNTRY.Control = Me.txtBILL_COUNTRY
        Me.lBILL_COUNTRY.Location = New System.Drawing.Point(376, 244)
        Me.lBILL_COUNTRY.Name = "lBILL_COUNTRY"
        Me.lBILL_COUNTRY.Size = New System.Drawing.Size(361, 24)
        Me.lBILL_COUNTRY.Text = "Negara :"
        Me.lBILL_COUNTRY.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lBILL_COUNTRY.TextSize = New System.Drawing.Size(120, 20)
        Me.lBILL_COUNTRY.TextToControlDistance = 5
        '
        'lJENISKELAMIN
        '
        Me.lJENISKELAMIN.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lJENISKELAMIN.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lJENISKELAMIN.Control = Me.cboJENISKELAMIN
        Me.lJENISKELAMIN.Location = New System.Drawing.Point(376, 220)
        Me.lJENISKELAMIN.Name = "lJENISKELAMIN"
        Me.lJENISKELAMIN.Size = New System.Drawing.Size(361, 24)
        Me.lJENISKELAMIN.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lJENISKELAMIN.TextSize = New System.Drawing.Size(120, 20)
        Me.lJENISKELAMIN.TextToControlDistance = 5
        '
        'lKARTUBPJS
        '
        Me.lKARTUBPJS.AppearanceItemCaption.Options.UseTextOptions = True
        Me.lKARTUBPJS.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lKARTUBPJS.Control = Me.txtKARTUBPJS
        Me.lKARTUBPJS.Location = New System.Drawing.Point(376, 95)
        Me.lKARTUBPJS.Name = "lKARTUBPJS"
        Me.lKARTUBPJS.Size = New System.Drawing.Size(361, 24)
        Me.lKARTUBPJS.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.lKARTUBPJS.TextSize = New System.Drawing.Size(120, 20)
        Me.lKARTUBPJS.TextToControlDistance = 5
        '
        'LayoutControlItem17
        '
        Me.LayoutControlItem17.AppearanceItemCaption.Options.UseTextOptions = True
        Me.LayoutControlItem17.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LayoutControlItem17.Control = Me.lblIDSATUSEHAT
        Me.LayoutControlItem17.Location = New System.Drawing.Point(376, 71)
        Me.LayoutControlItem17.Name = "LayoutControlItem17"
        Me.LayoutControlItem17.Size = New System.Drawing.Size(361, 24)
        Me.LayoutControlItem17.Text = "IHS :"
        Me.LayoutControlItem17.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem17.TextSize = New System.Drawing.Size(120, 20)
        Me.LayoutControlItem17.TextToControlDistance = 5
        '
        'LayoutControlItem14
        '
        Me.LayoutControlItem14.Control = Me.chkValidasiNIKdanBPJS
        Me.LayoutControlItem14.Location = New System.Drawing.Point(376, 0)
        Me.LayoutControlItem14.Name = "LayoutControlItem14"
        Me.LayoutControlItem14.Size = New System.Drawing.Size(185, 23)
        Me.LayoutControlItem14.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem14.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.chkISACTIVE
        Me.LayoutControlItem1.CustomizationFormText = "LayoutControlItem1"
        Me.LayoutControlItem1.Location = New System.Drawing.Point(561, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(84, 23)
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'lSTATUSHIDUP
        '
        Me.lSTATUSHIDUP.Control = Me.chkSTATUSHIDUP
        Me.lSTATUSHIDUP.Location = New System.Drawing.Point(645, 0)
        Me.lSTATUSHIDUP.Name = "lSTATUSHIDUP"
        Me.lSTATUSHIDUP.Size = New System.Drawing.Size(92, 23)
        Me.lSTATUSHIDUP.TextSize = New System.Drawing.Size(0, 0)
        Me.lSTATUSHIDUP.TextVisible = False
        '
        'LayoutControlItem15
        '
        Me.LayoutControlItem15.AppearanceItemCaption.Options.UseTextOptions = True
        Me.LayoutControlItem15.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LayoutControlItem15.Control = Me.txtKTP_IBU
        Me.LayoutControlItem15.Location = New System.Drawing.Point(376, 47)
        Me.LayoutControlItem15.Name = "LayoutControlItem15"
        Me.LayoutControlItem15.Size = New System.Drawing.Size(361, 24)
        Me.LayoutControlItem15.Text = "No KTP Ibu :"
        Me.LayoutControlItem15.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem15.TextSize = New System.Drawing.Size(120, 20)
        Me.LayoutControlItem15.TextToControlDistance = 5
        '
        'frmCustomer
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(757, 546)
        Me.Controls.Add(Me.layoutControl)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.Name = "frmCustomer"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.txtKTP_IBU.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkValidasiNIKdanBPJS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.barManager, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.progressBarSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.progressSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboJENISKELAMIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBILL_COUNTRY.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtJENISPESERTA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKDCUSTOMERLAMA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDPENJAMIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDPERUSAHAAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDKESATUAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKARTUBPJS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNAMAKELUARGA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDSTATUSKELUARGA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkSTATUSHIDUP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deTANGGLLAHIR.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deTANGGLLAHIR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTEMPATLAHIR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDSUKU.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNRP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbWNI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboKDSTATUSKAWIN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cboKDGOLONGANDARAH.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDAGAMA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDPEKERJAAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDPENDIDIKAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDGOLONGAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdKDPANGKAT.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKTP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKDCUSTOMER.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkISACTIVE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tabControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabControl.ResumeLayout(False)
        Me.tab1.ResumeLayout(False)
        CType(Me.LayoutControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl2.ResumeLayout(False)
        CType(Me.txtFAX.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEMAIL.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtWEBSITE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMOBILE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPHONE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtOTHER.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPHONE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lMOBILE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lEMAIL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lWEBSITE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lFAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lOTHER, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tab2.ResumeLayout(False)
        CType(Me.LayoutControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl3.ResumeLayout(False)
        CType(Me.txtKELURAHAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKDKELURAHAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPROPINSI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKABUPATEN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtKECAMATAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBILL_STREET.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBILL_ZIP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lBILL_STREET, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPROPINSI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lBILL_ZIP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKABUPATEN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKECAMATAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKELURAHAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem13, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tab3.ResumeLayout(False)
        CType(Me.LayoutControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl8.ResumeLayout(False)
        CType(Me.txtMEMO.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem33, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNAME_DISPLAY.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lNAME_DISPLAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lRM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lGOLONGAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPEKERJAAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lSTATUSKAWIN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKTP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lNRP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKESATUAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPERUSAHAAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPENJAMIN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKDSTATUSKELUARGA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPANGKAT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lGOLONGANDARAH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lAGAMA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lSUKU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lWNI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lNAMAKELUARGA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lTANGGALLAHIR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lTEMPATLAHIR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lPENDIDIKAN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lBILL_COUNTRY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lJENISKELAMIN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lKARTUBPJS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lSTATUSHIDUP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem15, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents LayoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents tabControl As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents tab1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents tab2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents lNAME_DISPLAY As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem9 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControl2 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents txtWEBSITE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtOTHER As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtEMAIL As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtMOBILE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtFAX As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtPHONE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlGroup2 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents lPHONE As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lMOBILE As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lEMAIL As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControl3 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents LayoutControlGroup3 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents txtBILL_STREET As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents txtBILL_ZIP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tab3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents LayoutControl8 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents LayoutControlGroup8 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents txtMEMO As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LayoutControlItem33 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents barManager As DevExpress.XtraBars.BarManager
    Friend WithEvents barTop As DevExpress.XtraBars.Bar
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btnSaveNew As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnClose As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnSaveClose As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents progressBarSave As DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar
    Friend WithEvents progressSave As DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar
    Friend WithEvents lBILL_STREET As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lBILL_ZIP As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents chkISACTIVE As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtNAME_DISPLAY As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtKTP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtKDCUSTOMER As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lRM As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lKTP As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents grdKDAGAMA As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView6 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn9 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDPEKERJAAN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn7 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDPENDIDIKAN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn6 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDGOLONGAN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn5 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDPANGKAT As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn4 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lPANGKAT As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lGOLONGAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lPENDIDIKAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lPEKERJAAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lAGAMA As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents rbWNI As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents cboKDSTATUSKAWIN As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents cboKDGOLONGANDARAH As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents lGOLONGANDARAH As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lSTATUSKAWIN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lWNI As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtNRP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lNRP As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtTEMPATLAHIR As DevExpress.XtraEditors.TextEdit
    Friend WithEvents grdKDSUKU As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView8 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn11 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lSUKU As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lTEMPATLAHIR As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents deTANGGLLAHIR As DevExpress.XtraEditors.DateEdit
    Friend WithEvents lTANGGALLAHIR As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents chkSTATUSHIDUP As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents lSTATUSHIDUP As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtNAMAKELUARGA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents grdKDSTATUSKELUARGA As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView7 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn10 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lKDSTATUSKELUARGA As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lNAMAKELUARGA As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtKARTUBPJS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lKARTUBPJS As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtPROPINSI As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtKABUPATEN As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtKECAMATAN As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lKECAMATAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lKABUPATEN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lPROPINSI As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnAddStatusKeluarga As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAddPekerjaan As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAddSuku As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem6 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnAddPangkat As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LayoutControlItem7 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnAddPerusahaan As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAddKesatuan As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAddPenjamin As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents grdKDPENJAMIN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView10 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn13 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDPERUSAHAAN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView9 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn8 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents grdKDKESATUAN As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lKESATUAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lPERUSAHAAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lPENJAMIN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem8 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents txtKDCUSTOMERLAMA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem10 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtJENISPESERTA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents EmptySpaceItem1 As DevExpress.XtraLayout.EmptySpaceItem
    Friend WithEvents LayoutControlItem11 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtKDKELURAHAN As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem13 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtKELURAHAN As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnCariWilayah As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LayoutControlItem12 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lKELURAHAN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtBILL_COUNTRY As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lBILL_COUNTRY As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents cboJENISKELAMIN As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents lJENISKELAMIN As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnReporCustomer As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnSatuSehat As DevExpress.XtraBars.BarSubItem
    Friend WithEvents btnPatientByNIK As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnPatientSearchNameBirthdateGender As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lblIDSATUSEHAT As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LayoutControlItem17 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnPatientByID As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lWEBSITE As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lFAX As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lOTHER As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents chkValidasiNIKdanBPJS As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LayoutControlItem14 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents txtKTP_IBU As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem15 As DevExpress.XtraLayout.LayoutControlItem
End Class
