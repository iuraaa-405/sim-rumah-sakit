Imports DataAccess.My.Resources

Namespace Reference
    Public Class clsKabupaten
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

            sMODUL = "KABUPATEN"
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As M_KABUPATEN
            If Not oConnection.GetConnection() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New M_KABUPATEN
        End Function
        Public Function GetData() As List(Of M_KABUPATEN)
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.M_KABUPATENs.OrderBy(Function(x) x.MEMO).ToList()
        End Function
        Public Function GetDataByKodePropinsi(ByVal KodePropinsi As String) As List(Of M_KABUPATEN)
            If Not oConnection.GetConnection() Then
                GetDataByKodePropinsi = Nothing
                Exit Function
            End If
            GetDataByKodePropinsi = oConnection.db.M_KABUPATENs.Where(Function(x) x.KDPROPINSI = KodePropinsi).OrderBy(Function(x) x.MEMO).ToList()
        End Function
        Public Function GetData(ByVal sKDKABUPATEN As String) As M_KABUPATEN
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.KDKABUPATEN = sKDKABUPATEN)
        End Function
        Public Function GetDataByKodeSatuSehatKabupaten(ByVal sKDSATUSEHATKABUPATEN As String) As M_KABUPATEN
            If Not oConnection.GetConnection() Then
                GetDataByKodeSatuSehatKabupaten = Nothing
                Exit Function
            End If
            GetDataByKodeSatuSehatKabupaten = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.KDSATUSEHAT = sKDSATUSEHATKABUPATEN)
        End Function
        Public Function GetDataByKodeBPJSKabupaten(ByVal sVCLAIM_KODEKABUPATEN As String) As M_KABUPATEN
            If Not oConnection.GetConnection() Then
                GetDataByKodeBPJSKabupaten = Nothing
                Exit Function
            End If
            GetDataByKodeBPJSKabupaten = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.VCLAIM_KODE = sVCLAIM_KODEKABUPATEN)
        End Function
        Public Function GetDataSync() As List(Of M_KABUPATEN)
            If Not oConnection.GetConnection() Then
                GetDataSync = Nothing
                Exit Function
            End If
            GetDataSync = oConnection.db.M_KABUPATENs.OrderBy(Function(x) x.MEMO).ToList()
        End Function
        Public Function GetDatakodebpjs(ByVal sVCLAIM_KODE As String) As M_KABUPATEN
            If Not oConnection.GetConnection() Then
                GetDatakodebpjs = Nothing
                Exit Function
            End If
            GetDatakodebpjs = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.VCLAIM_KODE = sVCLAIM_KODE)
        End Function
        Public Function IsExist(ByVal sMEMO As String) As Boolean
            If Not oConnection.GetConnection() Then
                IsExist = False
                Exit Function
            End If

            Dim ds = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.MEMO = sMEMO)

            If ds IsNot Nothing Then
                IsExist = True
            Else
                IsExist = False
            End If
        End Function
        Public Function InsertData(ByVal entity As M_KABUPATEN) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    InsertData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDKABUPATEN
                sSTATUS = "INSERT"

                If CheckDefault(0, entity.ISDEFAULT) = False Then
                    InsertData = False
                    Exit Function
                End If

                If entity.KDKABUPATEN = "" Then
                    'Generate Auto Number
                    Try
                        sLASTNUMBER = CInt(oConnection.db.M_KABUPATENs.OrderByDescending(Function(x) x.KDKABUPATEN).FirstOrDefault().KDKABUPATEN.Remove(0, (sMODUL & " _ ").Length)) + 1
                    Catch ex As Exception
                        sLASTNUMBER = 1
                    End Try
                    'End Generate

                    entity.KDKABUPATEN = sMODUL & "_" & AutoNumberCode(sLASTNUMBER)
                End If

                Try
                    oConnection.db.M_KABUPATENs.InsertOnSubmit(entity)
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
        Public Function UpdateData(ByVal entity As M_KABUPATEN) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDKABUPATEN
                sSTATUS = "UPDATE"

                If CheckDefault(0, entity.ISDEFAULT) = False Then
                    UpdateData = False
                    Exit Function
                End If

                Dim ds = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.KDKABUPATEN = entity.KDKABUPATEN)

                Try
                    oConnection.db.M_KABUPATENs.DeleteOnSubmit(ds)
                    oConnection.db.M_KABUPATENs.InsertOnSubmit(entity)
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
        Public Function DeleteData(ByVal sKDKABUPATEN As String) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    DeleteData = False
                    Exit Function
                End If

                sREFERENCE = sKDKABUPATEN
                sSTATUS = "DELETE"

                If CheckDefault(1, 0) = False Then
                    DeleteData = False
                    Exit Function
                End If

                Dim ds = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.KDKABUPATEN = sKDKABUPATEN)

                Try
                    oConnection.db.M_KABUPATENs.DeleteOnSubmit(ds)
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
        Public Function CheckDefault(ByVal sState As Integer, ByVal sDefault As Boolean) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    CheckDefault = False
                    Exit Function
                End If


                If sState = 0 Then
                    Dim ds = oConnection.db.M_KABUPATENs.Where(Function(x) x.ISDEFAULT = True)
                    If sDefault = True Then
                        For Each iLoop In ds
                            iLoop.ISDEFAULT = False
                        Next
                    Else
                        If ds.Count < 1 Then
                            MsgBox(Statement.CheckDefault, MsgBoxStyle.Exclamation)
                            CheckDefault = False
                            Exit Function
                        End If
                    End If
                Else
                    Dim ds = oConnection.db.M_KABUPATENs.Where(Function(x) x.ISDEFAULT = True)

                    If ds.Count < 1 Then
                        MsgBox(Statement.CheckDefault, MsgBoxStyle.Exclamation)
                        CheckDefault = False
                        Exit Function
                    End If
                End If
                CheckDefault = True
            Catch ex As Exception
                CheckDefault = False
                Throw ex
            End Try
        End Function
        Public Function Default_Kabupaten() As String
            Try
                If Not oConnection.GetConnection() Then
                    Default_Kabupaten = String.Empty
                    Exit Function
                End If

                Dim ds = oConnection.db.M_KABUPATENs.FirstOrDefault(Function(x) x.ISDEFAULT = True)
                If ds IsNot Nothing Then
                    Default_Kabupaten = ds.KDKABUPATEN
                Else
                    Default_Kabupaten = String.Empty
                End If
            Catch ex As Exception
                Default_Kabupaten = String.Empty
                Throw ex
            End Try
        End Function
    End Class
End Namespace