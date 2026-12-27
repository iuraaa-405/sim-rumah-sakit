Imports System.Threading

Namespace EMedrek
    Public Class clsDigital_RJ_38
        Public oConnection As Setting.clsConnectionMain = Nothing
        Public oError As Setting.clsError = Nothing
        Public sMODUL As String = ""
        Public sREFERENCE As String = ""
        Public sSTATUS As String = ""
        Public sLASTNUMBER As Integer = 0

        Public oCounter As Setting.clsCounter = Nothing

        Public Sub New()
            oConnection = New Setting.clsConnectionMain
            oError = New Setting.clsError
            sMODUL = "DIGITAL_RJ_38"

            oCounter = New Setting.clsCounter
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As S_DIGITAL_RJ_38
            If Not oConnection.GetConnectionRME() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New S_DIGITAL_RJ_38
        End Function
        Public Function GetStructureDetail() As S_DIGITAL_RJ_38_DETIL
            If Not oConnection.GetConnectionRME Then
                GetStructureDetail = Nothing
            End If
            GetStructureDetail = New S_DIGITAL_RJ_38_DETIL
        End Function
        Public Function GetStructureDetailList() As List(Of S_DIGITAL_RJ_38_DETIL)
            If Not oConnection.GetConnectionRME Then
                GetStructureDetailList = Nothing
            End If
            GetStructureDetailList = New List(Of S_DIGITAL_RJ_38_DETIL)
        End Function
        'Public Function GetData() As List(Of S_DIGITAL_RJ_38)
        '    If Not oConnection.GetConnectionRME() Then
        '        GetData = Nothing
        '        Exit Function
        '    End If
        '    GetData = oConnection.dbRME.S_DIGITAL_RJ_38s.OrderByDescending(Function(x) x.KDKUNJUNGAN).ToList()
        'End Function
        Public Function GetDataByRM(ByVal kdcustomer As String) As List(Of S_DIGITAL_RJ_38)
            If Not oConnection.GetConnectionRME() Then
                GetDataByRM = Nothing
                Exit Function
            End If
            GetDataByRM = oConnection.dbRME.S_DIGITAL_RJ_38s.Where(Function(x) x.A_IDENTITASPASIEN_LIST.KDCUSTOMER = kdcustomer).OrderByDescending(Function(x) x.KDKUNJUNGAN).ToList()
        End Function
        Public Function GetDataByKunjungan(ByVal sKDKUNJUNGAN As String) As List(Of S_DIGITAL_RJ_38)
            If Not oConnection.GetConnectionRME() Then
                GetDataByKunjungan = Nothing
                Exit Function
            End If
            GetDataByKunjungan = oConnection.dbRME.S_DIGITAL_RJ_38s.Where(Function(x) x.KDKUNJUNGAN = sKDKUNJUNGAN).OrderByDescending(Function(x) x.DATECREATED).ToList()
        End Function
        Public Function GetDataByKodeIdentitas(ByVal sKDIDENTITAS As Integer) As List(Of S_DIGITAL_RJ_38)
            If Not oConnection.GetConnectionRME() Then
                GetDataByKodeIdentitas = Nothing
                Exit Function
            End If
            GetDataByKodeIdentitas = oConnection.dbRME.S_DIGITAL_RJ_38s.Where(Function(x) x.KDIDENTITAS = sKDIDENTITAS).OrderByDescending(Function(x) x.DATECREATED).ToList()
        End Function
        Public Function GetData(ByVal Parameter As String) As S_DIGITAL_RJ_38
            If Not oConnection.GetConnectionRME() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.dbRME.S_DIGITAL_RJ_38s.FirstOrDefault(Function(x) x.KDKUNJUNGAN = Parameter)
        End Function
        'Public Function GetDatadanSeq(ByVal Parameter As String) As S_DIGITAL_RJ_38
        '    If Not oConnection.GetConnectionRME() Then
        '        GetDatadanSeq = Nothing
        '        Exit Function
        '    End If
        '    GetDatadanSeq = oConnection.dbRME.S_DIGITAL_RJ_38s.FirstOrDefault(Function(x) x.KDKUNJUNGAN & x.SEQ = Parameter)
        'End Function
        'Public Function GetDataSeq(ByVal Parameter As String) As S_DIGITAL_RJ_38
        '    If Not oConnection.GetConnectionRME() Then
        '        GetDataSeq = Nothing
        '        Exit Function
        '    End If
        '    GetDataSeq = oConnection.dbRME.S_DIGITAL_RJ_38s.Where(Function(x) x.KDKUNJUNGAN = Parameter).OrderByDescending(Function(x) x.SEQ).FirstOrDefault()
        'End Function
        Public Function GetDataDetail(ByVal Parameter As String) As List(Of S_DIGITAL_RJ_38_DETIL)
            If Not oConnection.GetConnectionRME Then
                GetDataDetail = Nothing
                Exit Function
            End If
            GetDataDetail = oConnection.dbRME.S_DIGITAL_RJ_38_DETILs.Where(Function(x) x.KDKUNJUNGAN = Parameter).ToList()
        End Function
        Public Function InsertData(ByVal entity As S_DIGITAL_RJ_38, ByVal entityDetail As List(Of S_DIGITAL_RJ_38_DETIL)) As String
            Try
                If Not oConnection.GetConnectionRME() Then
                    InsertData = ""
                    Exit Function
                End If

                sREFERENCE = entity.KDKUNJUNGAN
                sSTATUS = "INSERT"

                Try
                    sLASTNUMBER = oCounter.GetLastNumber(sMODUL, entity.DATE)
                    If sLASTNUMBER = 0 Then
                        Try
                            oCounter.InsertData(sMODUL, entity.DATE)
                            sLASTNUMBER = oCounter.GetLastNumber(sMODUL, entity.DATE)
                        Catch ex As Exception
                            sLASTNUMBER = 0
                        End Try
                    End If

                    entity.KDKUNJUNGAN = AutoNumber(sMODUL, sLASTNUMBER + 1, entity.DATE)
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Dim oData As New Grouper.clsR_Identitas_Grouper_Data
                Dim WaktuServer As DateTime = oData.fn_LoadWaktuServer()
                entity.DATECREATED = WaktuServer
                entity.DATEUPDATED = WaktuServer

                Try
                    oConnection.dbRME.S_DIGITAL_RJ_38s.InsertOnSubmit(entity)
                    oConnection.dbRME.S_DIGITAL_RJ_38_DETILs.InsertAllOnSubmit(entityDetail)
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try
                Try
                    oConnection.dbRME.SubmitChanges()
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Try
                    oCounter.UpdateData(sMODUL, sLASTNUMBER + 1, Month(entity.DATE), Year(entity.DATE))
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                InsertData = entity.KDKUNJUNGAN
            Catch ex As Exception
                InsertData = False
                oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                Throw ex
            End Try
        End Function
        Public Function UpdateData(ByVal entity As S_DIGITAL_RJ_38, ByVal entityDetail As List(Of S_DIGITAL_RJ_38_DETIL)) As Boolean
            Try
                If Not oConnection.GetConnectionRME() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDKUNJUNGAN
                sSTATUS = "UPDATE"

                Dim oData As New Grouper.clsR_Identitas_Grouper_Data
                Dim WaktuServer As DateTime = oData.fn_LoadWaktuServer()
                entity.DATEUPDATED = WaktuServer

                Dim ds = oConnection.dbRME.S_DIGITAL_RJ_38s.FirstOrDefault(Function(x) x.KDKUNJUNGAN = entity.KDKUNJUNGAN)
                Dim dsDetail = oConnection.dbRME.S_DIGITAL_RJ_38_DETILs.Where(Function(x) x.KDKUNJUNGAN = entity.KDKUNJUNGAN)

                Try
                    oConnection.dbRME.S_DIGITAL_RJ_38s.DeleteOnSubmit(ds)
                    oConnection.dbRME.S_DIGITAL_RJ_38s.InsertOnSubmit(entity)

                    oConnection.dbRME.S_DIGITAL_RJ_38_DETILs.DeleteAllOnSubmit(dsDetail)
                    oConnection.dbRME.S_DIGITAL_RJ_38_DETILs.InsertAllOnSubmit(entityDetail)
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Try
                    oConnection.dbRME.SubmitChanges()
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                UpdateData = True
            Catch ex As Exception
                UpdateData = False
                oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                Throw ex
            End Try
        End Function
        Public Function DeleteData(ByVal Parameter As String) As Boolean
            Try
                If Not oConnection.GetConnectionRME Then
                    DeleteData = False
                    Exit Function
                End If

                DeleteData = True

                Dim ds = oConnection.dbRME.S_DIGITAL_RJ_38s.FirstOrDefault(Function(x) x.KDKUNJUNGAN = Parameter)
                Dim oData As New Grouper.clsR_Identitas_Grouper_Data

                If ds IsNot Nothing Then
                    Dim WaktuServer As DateTime = oData.fn_LoadWaktuServer()
                    ds.DATEUPDATED = WaktuServer
                    ds.SDIGITALRJ38_227 = "DELETE"
                    oConnection.dbRME.SubmitChanges()
                End If

            Catch ex As Exception
                DeleteData = False
                Throw ex
            End Try
        End Function
    End Class
End Namespace