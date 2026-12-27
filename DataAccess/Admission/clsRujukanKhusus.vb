Imports System.Threading

Namespace Admission
    Public Class clsRujukanKhusus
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
            sMODUL = "RUJUKAN_KHUSUS"

            oCounter = New Setting.clsCounter
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As S_RUJUKANKHUSUS_H
            If Not oConnection.GetConnection() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New S_RUJUKANKHUSUS_H
        End Function
        Public Function GetData() As List(Of S_RUJUKANKHUSUS_H)
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.S_RUJUKANKHUSUS_Hs.OrderByDescending(Function(x) x.KDRUJUKANKHUSUS).ToList()
        End Function
        Public Function GetDataByNomorRujukan(ByVal Paramater As String) As S_RUJUKANKHUSUS_H
            If Not oConnection.GetConnection() Then
                GetDataByNomorRujukan = Nothing
                Exit Function
            End If
            Dim ds = oConnection.db.S_RUJUKANKHUSUS_Hs.Where(Function(x) x.NOMORRUJUKAN = Paramater).OrderByDescending(Function(x) x.KDRUJUKANKHUSUS).ToList()
            GetDataByNomorRujukan = ds.FirstOrDefault
        End Function
        Public Function GetStructureDetail1List() As List(Of S_RUJUKANKHUSUS_D1)
            If Not oConnection.GetConnection() Then
                GetStructureDetail1List = Nothing
            End If
            GetStructureDetail1List = New List(Of S_RUJUKANKHUSUS_D1)
        End Function
        Public Function GetStructureDetail1() As S_RUJUKANKHUSUS_D1
            If Not oConnection.GetConnection() Then
                GetStructureDetail1 = Nothing
            End If
            GetStructureDetail1 = New S_RUJUKANKHUSUS_D1
        End Function
        Public Function GetStructureDetail2() As S_RUJUKANKHUSUS_D2
            If Not oConnection.GetConnection() Then
                GetStructureDetail2 = Nothing
            End If
            GetStructureDetail2 = New S_RUJUKANKHUSUS_D2
        End Function
        Public Function GetStructureDetail2List() As List(Of S_RUJUKANKHUSUS_D2)
            If Not oConnection.GetConnection() Then
                GetStructureDetail2List = Nothing
            End If
            GetStructureDetail2List = New List(Of S_RUJUKANKHUSUS_D2)
        End Function
        Public Function GetData(ByVal Parameter As String) As S_RUJUKANKHUSUS_H
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.S_RUJUKANKHUSUS_Hs.FirstOrDefault(Function(x) x.KDRUJUKANKHUSUS = Parameter)
        End Function
        Public Function GetDataDetail1() As List(Of S_RUJUKANKHUSUS_D1)
            If Not oConnection.GetConnection() Then
                GetDataDetail1 = Nothing
                Exit Function
            End If
            GetDataDetail1 = oConnection.db.S_RUJUKANKHUSUS_D1s.ToList()
        End Function
        Public Function GetDataDetail1(ByVal sKDLPK As String) As List(Of S_RUJUKANKHUSUS_D1)
            If Not oConnection.GetConnection() Then
                GetDataDetail1 = Nothing
                Exit Function
            End If
            GetDataDetail1 = oConnection.db.S_RUJUKANKHUSUS_D1s.Where(Function(x) x.KDRUJUKANKHUSUS = sKDLPK).ToList()
        End Function
        Public Function GetDataDetail2() As List(Of S_RUJUKANKHUSUS_D2)
            If Not oConnection.GetConnection() Then
                GetDataDetail2 = Nothing
                Exit Function
            End If
            GetDataDetail2 = oConnection.db.S_RUJUKANKHUSUS_D2s.ToList()
        End Function
        Public Function GetDataDetail2(ByVal sKDLPK As String) As List(Of S_RUJUKANKHUSUS_D2)
            If Not oConnection.GetConnection() Then
                GetDataDetail2 = Nothing
                Exit Function
            End If
            GetDataDetail2 = oConnection.db.S_RUJUKANKHUSUS_D2s.Where(Function(x) x.KDRUJUKANKHUSUS = sKDLPK).ToList()
        End Function
        Public Function InsertData(ByVal entity As S_RUJUKANKHUSUS_H, ByVal entityDetail_1 As List(Of S_RUJUKANKHUSUS_D1), ByVal entityDetail_2 As List(Of S_RUJUKANKHUSUS_D2)) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    InsertData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDRUJUKANKHUSUS
                sSTATUS = "INSERT"
                Try
                    sLASTNUMBER = oCounter.GetLastNumber(sMODUL, entity.DATECREATED)
                    If sLASTNUMBER = 0 Then
                        Try
                            oCounter.InsertData(sMODUL, entity.DATECREATED)
                            sLASTNUMBER = oCounter.GetLastNumber(sMODUL, entity.DATECREATED)
                        Catch ex As Exception
                            sLASTNUMBER = 0
                        End Try
                    End If

                    entity.KDRUJUKANKHUSUS = AutoNumber(sMODUL, sLASTNUMBER + 1, entity.DATECREATED)
                    For Each iLoop In entityDetail_1
                        iLoop.KDRUJUKANKHUSUS = entity.KDRUJUKANKHUSUS
                    Next
                    For Each iLoop In entityDetail_2
                        iLoop.KDRUJUKANKHUSUS = entity.KDRUJUKANKHUSUS
                    Next
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Try
                    oConnection.db.S_RUJUKANKHUSUS_Hs.InsertOnSubmit(entity)
                    oConnection.db.S_RUJUKANKHUSUS_D1s.InsertAllOnSubmit(entityDetail_1)
                    If entityDetail_2 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D2s.InsertAllOnSubmit(entityDetail_2)
                    End If
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Try
                    oCounter.UpdateData(sMODUL, sLASTNUMBER + 1, Month(entity.DATECREATED), Year(entity.DATECREATED))
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                InsertData = True
            Catch ex As Exception
                InsertData = False
                oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                Throw ex
            End Try
        End Function
        Public Function UpdateData(ByVal entity As S_RUJUKANKHUSUS_H, ByVal entityDetail_1 As List(Of S_RUJUKANKHUSUS_D1), ByVal entityDetail_2 As List(Of S_RUJUKANKHUSUS_D2)) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDRUJUKANKHUSUS
                sSTATUS = "UPDATE"

                Dim ds = oConnection.db.S_RUJUKANKHUSUS_Hs.FirstOrDefault(Function(x) x.KDRUJUKANKHUSUS = entity.KDRUJUKANKHUSUS)

                Try
                    oConnection.db.S_RUJUKANKHUSUS_Hs.DeleteOnSubmit(ds)
                    oConnection.db.S_RUJUKANKHUSUS_Hs.InsertOnSubmit(entity)
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Dim dsDetail_1 = oConnection.db.S_RUJUKANKHUSUS_D1s.Where(Function(x) x.KDRUJUKANKHUSUS = entity.KDRUJUKANKHUSUS)

                Try
                    If dsDetail_1 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D1s.DeleteAllOnSubmit(dsDetail_1)
                    End If
                    If entityDetail_1 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D1s.InsertAllOnSubmit(entityDetail_1)
                    End If
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                Dim dsDetail_2 = oConnection.db.S_RUJUKANKHUSUS_D2s.Where(Function(x) x.KDRUJUKANKHUSUS = entity.KDRUJUKANKHUSUS)

                Try
                    If dsDetail_2 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D2s.DeleteAllOnSubmit(dsDetail_2)
                    End If
                    If entityDetail_2 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D2s.InsertAllOnSubmit(entityDetail_2)
                    End If
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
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
        Public Function DeleteData(ByVal sKDRUJUKANKHUSUS As String) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    DeleteData = False
                    Exit Function
                End If

                sREFERENCE = sKDRUJUKANKHUSUS
                sSTATUS = "DELETE"

                Dim ds = oConnection.db.S_RUJUKANKHUSUS_Hs.FirstOrDefault(Function(x) x.KDRUJUKANKHUSUS = sKDRUJUKANKHUSUS)
                Dim dsDetail_1 = oConnection.db.S_RUJUKANKHUSUS_D1s.Where(Function(x) x.KDRUJUKANKHUSUS = sKDRUJUKANKHUSUS)
                Dim dsDetail_2 = oConnection.db.S_RUJUKANKHUSUS_D2s.Where(Function(x) x.KDRUJUKANKHUSUS = sKDRUJUKANKHUSUS)

                Try
                    oConnection.db.S_RUJUKANKHUSUS_Hs.DeleteOnSubmit(ds)
                    oConnection.db.S_RUJUKANKHUSUS_D1s.DeleteAllOnSubmit(dsDetail_1)
                    If dsDetail_2 IsNot Nothing Then
                        oConnection.db.S_RUJUKANKHUSUS_D2s.DeleteAllOnSubmit(dsDetail_2)
                    End If
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
                Catch ex As Exception
                    oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                    Throw ex
                End Try

                DeleteData = True
            Catch ex As Exception
                DeleteData = False
                oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                Throw ex
            End Try
        End Function
        'Public Function UpdateDataFix(ByVal isNew As Boolean) As Boolean
        '    Try
        '        If Not oConnection.GetConnection Then
        '            UpdateDataFix = False
        '            Exit Function
        '        End If


        '        Dim entity = oConnection.db.S_RUJUKANKHUSUS_Hs

        '        For Each iLoop In entity
        '            Dim sKDRUJUKANKHUSUS = iLoop.KDRUJUKANKHUSUS
        '            Dim entityDetail = oConnection.db.F_PENDAFTARAN_Ds.Where(Function(x) x.KDRUJUKANKHUSUS = sKDRUJUKANKHUSUS And x.SEQ < 100)
        '            Dim entityDetail_R = oConnection.db.F_PENDAFTARAN_Ds.Where(Function(x) x.KDRUJUKANKHUSUS = sKDRUJUKANKHUSUS And x.SEQ >= 100)

        '            Try
        '                If Not AutoJournal(iLoop, isNew) Then
        '                    Return False
        '                End If
        '            Catch ex As Exception
        '                Throw ex
        '            End Try

        '            Thread.Sleep(100)
        '        Next

        '        UpdateDataFix = True
        '    Catch ex As Exception
        '        UpdateDataFix = False
        '        Throw ex
        '    End Try
        'End Function
    End Class
End Namespace