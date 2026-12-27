Imports DataAccess.My.Resources

Namespace Reference
    Public Class clsPropinsi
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

            sMODUL = "PROPINSI"
        End Sub
        Protected Overrides Sub Finalize()
            MyBase.Finalize()
            oConnection = Nothing
            GC.SuppressFinalize(Me)
        End Sub
        Public Function GetStructureHeader() As M_PROPINSI
            If Not oConnection.GetConnection() Then
                GetStructureHeader = Nothing
            End If
            GetStructureHeader = New M_PROPINSI
        End Function
        Public Function GetData() As List(Of M_PROPINSI)
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.M_PROPINSIs.OrderBy(Function(x) x.MEMO).ToList()
        End Function
        Public Function GetData(ByVal sKDPROPINSI As String) As M_PROPINSI
            If Not oConnection.GetConnection() Then
                GetData = Nothing
                Exit Function
            End If
            GetData = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.KDPROPINSI = sKDPROPINSI)
        End Function
        Public Function GetDataByKodeSatuSehatProvinsi(ByVal sKDSATUSEHATPROPVINSI As String) As M_PROPINSI
            If Not oConnection.GetConnection() Then
                GetDataByKodeSatuSehatProvinsi = Nothing
                Exit Function
            End If
            GetDataByKodeSatuSehatProvinsi = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.KDSATUSEHAT = sKDSATUSEHATPROPVINSI)
        End Function
        Public Function GetDataByKodeBPJSProvinsi(ByVal sVCLAIM_KODEPROVINSI As String) As M_PROPINSI
            If Not oConnection.GetConnection() Then
                GetDataByKodeBPJSProvinsi = Nothing
                Exit Function
            End If
            GetDataByKodeBPJSProvinsi = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.VCLAIM_KODE = sVCLAIM_KODEPROVINSI)
        End Function
        Public Function GetDataSync() As List(Of M_PROPINSI)
            If Not oConnection.GetConnection() Then
                GetDataSync = Nothing
                Exit Function
            End If
            GetDataSync = oConnection.db.M_PROPINSIs.OrderBy(Function(x) x.MEMO).ToList()
        End Function
        Public Function GetDatakodebpjs(ByVal sVCLAIM_KODE As String) As M_PROPINSI
            If Not oConnection.GetConnection() Then
                GetDatakodebpjs = Nothing
                Exit Function
            End If
            GetDatakodebpjs = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.VCLAIM_KODE = sVCLAIM_KODE)
        End Function
        Public Function IsExist(ByVal sMEMO As String) As Boolean
            If Not oConnection.GetConnection() Then
                IsExist = False
                Exit Function
            End If

            Dim ds = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.MEMO = sMEMO)

            If ds IsNot Nothing Then
                IsExist = True
            Else
                IsExist = False
            End If
        End Function
        Public Function InsertData(ByVal entity As M_PROPINSI) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    InsertData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDPROPINSI
                sSTATUS = "INSERT"

                If CheckDefault(0, entity.ISDEFAULT) = False Then
                    InsertData = False
                    Exit Function
                End If

                If entity.KDPROPINSI = "" Then
                    'Generate Auto Number
                    Try
                        sLASTNUMBER = CInt(oConnection.db.M_PROPINSIs.OrderByDescending(Function(x) x.KDPROPINSI).FirstOrDefault().KDPROPINSI.Remove(0, (sMODUL & " _ ").Length)) + 1
                    Catch ex As Exception
                        sLASTNUMBER = 1
                    End Try
                    'End Generate

                    entity.KDPROPINSI = sMODUL & "_" & AutoNumberCode(sLASTNUMBER)
                End If

                Try
                    oConnection.db.M_PROPINSIs.InsertOnSubmit(entity)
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
        Public Function UpdateData(ByVal entity As M_PROPINSI) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    UpdateData = False
                    Exit Function
                End If

                sREFERENCE = entity.KDPROPINSI
                sSTATUS = "UPDATE"

                If CheckDefault(0, entity.ISDEFAULT) = False Then
                    UpdateData = False
                    Exit Function
                End If

                Dim ds = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.KDPROPINSI = entity.KDPROPINSI)

                Try
                    oConnection.db.M_PROPINSIs.DeleteOnSubmit(ds)
                    oConnection.db.M_PROPINSIs.InsertOnSubmit(entity)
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
        Public Function DeleteData(ByVal sKDPROPINSI As String) As Boolean
            Try
                If Not oConnection.GetConnection() Then
                    DeleteData = False
                    Exit Function
                End If

                sREFERENCE = sKDPROPINSI
                sSTATUS = "DELETE"

                If CheckDefault(1, 0) = False Then
                    DeleteData = False
                    Exit Function
                End If

                Dim ds = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.KDPROPINSI = sKDPROPINSI)

                Try
                    oConnection.db.M_PROPINSIs.DeleteOnSubmit(ds)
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
                    Dim ds = oConnection.db.M_PROPINSIs.Where(Function(x) x.ISDEFAULT = True)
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
                    Dim ds = oConnection.db.M_PROPINSIs.Where(Function(x) x.ISDEFAULT = True)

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
        Public Function Default_Propinsi() As String
            Try
                If Not oConnection.GetConnection() Then
                    Default_Propinsi = String.Empty
                    Exit Function
                End If

                Dim ds = oConnection.db.M_PROPINSIs.FirstOrDefault(Function(x) x.ISDEFAULT = True)
                If ds IsNot Nothing Then
                    Default_Propinsi = ds.KDPROPINSI
                Else
                    Default_Propinsi = String.Empty
                End If
            Catch ex As Exception
                Default_Propinsi = String.Empty
                Throw ex
            End Try
        End Function
    End Class
End Namespace