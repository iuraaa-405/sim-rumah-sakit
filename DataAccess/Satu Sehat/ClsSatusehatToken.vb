Namespace Setting
    Public Class ClsSatusehatToken
        Public oConnection As Setting.clsConnectionUser = Nothing
        Public oError As Setting.clsError = Nothing
        Public sMODUL As String = ""
        Public sREFERENCE As String = ""
        Public sSTATUS As String = ""

        Public Sub New(Optional ByVal sConnection As String = "")
            oConnection = New Setting.clsConnectionUser
            If sConnection = "" Then
                oError = New Setting.clsError
            Else
                oError = New Setting.clsError("TAX")
            End If
            sMODUL = "TOKEN"
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As SatusehatToken
            If Not oConnection.GetConnection() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New SatusehatToken
        End Function
        Public Function GetData() As SatusehatToken
            GetData = Nothing

            If Not oConnection.GetConnection() Then
                Exit Function
            End If

            If oConnection.db Is Nothing Then
                Exit Function
            End If

            Dim cutoff As DateTime = DateTime.UtcNow.AddSeconds(30)

            GetData = oConnection.db.SatusehatTokens _
        .Where(Function(x) x.IsRevoked = False AndAlso x.ExpiresAt > cutoff) _
        .OrderByDescending(Function(x) x.ExpiresAt) _
        .FirstOrDefault()
        End Function
        Public Function InsertData(ByVal entity As SatusehatToken) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    InsertData = False
                    Exit Function
                End If

                sREFERENCE = entity.Id
                sSTATUS = "INSERT"

                Try
                    oConnection.db.SatusehatTokens.InsertOnSubmit(entity)
                Catch ex As Exception

                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
                Catch ex As Exception

                    Throw ex
                End Try

                InsertData = True
            Catch ex As Exception
                InsertData = False

                Throw ex
            End Try
        End Function
        Public Function UpdateData(ByVal entity As SatusehatToken) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.Id
                sSTATUS = "UPDATE"

                Dim ds = oConnection.db.SatusehatTokens.FirstOrDefault(Function(x) x.Id = entity.Id)

                Try
                    oConnection.db.SatusehatTokens.DeleteOnSubmit(ds)
                    oConnection.db.SatusehatTokens.InsertOnSubmit(entity)
                Catch ex As Exception

                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
                Catch ex As Exception

                    Throw ex
                End Try

                UpdateData = True
            Catch ex As Exception
                UpdateData = False

                Throw ex
            End Try
        End Function
        Public Function DeleteData(ByVal Id As Integer) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    DeleteData = False
                    Exit Function
                End If

                sREFERENCE = Id
                sSTATUS = "DELETE"

                Dim ds = oConnection.db.SatusehatTokens.FirstOrDefault(Function(x) x.Id = Id)

                Try
                    oConnection.db.SatusehatTokens.DeleteOnSubmit(ds)
                Catch ex As Exception

                    Throw ex
                End Try
                Try
                    oConnection.db.SubmitChanges()
                Catch ex As Exception

                    Throw ex
                End Try

                DeleteData = True
            Catch ex As Exception
                DeleteData = False

                Throw ex
            End Try
        End Function
    End Class
End Namespace