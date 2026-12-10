Imports DataAccess.My.Resources

Namespace Reference
    Public Class clsSetCounter
        Public oConnection As Setting.clsConnectionMain = Nothing
        Public oError As Setting.clsError = Nothing
        Public sMODUL As String = ""
        Public sREFERENCE As String = ""
        Public sSTATUS As String = ""
        Public sLASTNUMBER As Integer = 0

        Public Sub New(Optional ByVal sConnection As String = "")
            If sConnection = "" Then
                oConnection = New Setting.clsConnectionMain
                oError = New Setting.clsError
            Else
                oConnection = New Setting.clsConnectionMain("TAX")
                oError = New Setting.clsError("TAX")
            End If

            sMODUL = "SET_COUNTER"
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As SET_COUNTER
            If Not oConnection.GetConnection() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New SET_COUNTER
        End Function
        Public Function GetData() As List(Of SET_COUNTER)
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.SET_COUNTERs.OrderBy(Function(x) x.KDCOUNTER).ToList()
        End Function
        Public Function GetData(ByVal sKDCOUNTER As String, ByVal sYEAR As String, ByVal sMONTH As String, ByVal sDAY As String) As SET_COUNTER
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.SET_COUNTERs.FirstOrDefault(Function(x) x.KDCOUNTER = sKDCOUNTER And x.YEAR = sYEAR And x.MONTH = sMONTH And x.DAY = sDAY)
        End Function
        Public Function GetDataSync() As List(Of SET_COUNTER)
            If Not oConnection.GetConnection() Then
                GetDataSync = Nothing
                Exit Function
            End If
            GetDataSync = oConnection.db.SET_COUNTERs.OrderBy(Function(x) x.KDCOUNTER).ToList()
        End Function
        Public Function InsertData(ByVal entity As SET_COUNTER) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    InsertData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDCOUNTER
                sSTATUS = "INSERT"

                Try
                    oConnection.db.SET_COUNTERs.InsertOnSubmit(entity)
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

                InsertData = True
            Catch ex As Exception
                InsertData = False
                oError.InsertData(sMODUL, sSTATUS, ex.ToString, sREFERENCE)
                Throw ex
            End Try
        End Function
        Public Function UpdateData(ByVal entity As SET_COUNTER) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDCOUNTER
                sSTATUS = "UPDATE"

                Dim ds = oConnection.db.SET_COUNTERs.FirstOrDefault(Function(x) x.KDCOUNTER = entity.KDCOUNTER And x.YEAR = entity.YEAR And x.MONTH = entity.MONTH And x.DAY = entity.DAY)

                Try
                    oConnection.db.SET_COUNTERs.DeleteOnSubmit(ds)
                    oConnection.db.SET_COUNTERs.InsertOnSubmit(entity)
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
        Public Function DeleteData(ByVal sKDCOUNTER As String, ByVal sYEAR As String, ByVal sMONTH As String, ByVal sDAY As String) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    DeleteData = False
                    Exit Function
                End If

                sREFERENCE = sKDCOUNTER
                sSTATUS = "DELETE"

                Dim ds = oConnection.db.SET_COUNTERs.FirstOrDefault(Function(x) x.KDCOUNTER = sKDCOUNTER)

                Try
                    oConnection.db.SET_COUNTERs.DeleteOnSubmit(ds)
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
    End Class
End Namespace