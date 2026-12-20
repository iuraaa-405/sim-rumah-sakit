Imports QRCoder
Imports DataAccess

Public Class xtraKeteranganPulang
    Private Sub xtraSKKematian_BeforePrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles Me.BeforePrint
        lblJudul1.Text = sNPWP
        lblJudul2.Text = sCompany

        Dim TANGGALMENINGGAL As Object = GetCurrentColumnValue("TANGGALMENINGGAL")

        If TANGGALMENINGGAL IsNot Nothing Then
            If TANGGALMENINGGAL.ToString() <> "" Then
                lblHari.Text = NamaHariID(CDate(TANGGALMENINGGAL.ToString()))
            End If
        End If

        Dim oDoctor As New Reference.clsDoctor

        If menggunkanQR = False Then
            Try
                picTTD.Visible = True
                picQR.Visible = False

                Dim valueKDREG As Object = GetCurrentColumnValue("KDPENDAFTARAN")

                If valueKDREG IsNot Nothing Then
                    Dim oData As New Admission.clsPendaftaran
                    Dim dsData = oData.GetData(valueKDREG.ToString())
                    If dsData IsNot Nothing Then
                        Dim dsDoctor = oDoctor.GetData(dsData.KDDOCTOR)
                        If dsDoctor IsNot Nothing Then
                            If dsDoctor.KODETTD <> "" Then
                                Dim Alamat As String = sALAMATTTD & dsDoctor.KODETTD & ".jpg"
                                If FileIO.FileSystem.FileExists(Alamat) Then
                                    picTTD.Image = Image.FromFile(Alamat)
                                End If
                            End If
                        End If
                    End If

                End If
            Catch ex As Exception

            End Try
        Else
            Try
                picTTD.Visible = False
                picQR.Visible = True

                Dim valueKDREG As Object = GetCurrentColumnValue("KDPENDAFTARAN")

                If valueKDREG IsNot Nothing Then
                    Dim oData As New Admission.clsPendaftaran
                    Dim dsData = oData.GetData(valueKDREG.ToString())
                    If dsData IsNot Nothing Then
                        'Teks yang akan dimasukkan ke QR Code
                        Dim teksDokumen As String = "Nama Dokumen : SURAT KEMATIAN " & sCompany.ToUpper & vbCrLf &
                                                    "Tanggal Buat : " & dsData.DATECREATED.ToString("dd-MM-yyyy HH:mm:ss") & "" & vbCrLf &
                                                    "Tanggal Update : " & dsData.DATEUPDATED.ToString("dd-MM-yyyy HH:mm:ss") & "" & vbCrLf &
                                                    "Oleh : " & dsData.M_DOCTOR.NAME_DISPLAY

                        'Buat QR Code
                        Dim qrGenerator As New QRCodeGenerator()
                        Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(teksDokumen, QRCodeGenerator.ECCLevel.Q)
                        Dim qrCode As New QRCode(qrCodeData)

                        'Hasilkan gambar(ukuran 20 pixel per modul, dengan border putih)
                        Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20, Color.Black, Color.White, True)

                        'Tampilkan di XrPictureBox3 (DevExpress)
                        'XrPictureBox3 menerima gambar dalam bentuk Image atau byte array
                        picQR.Image = qrCodeImage

                        'Atau jika Anda ingin menggunakan byte array (alternatif):
                        'Using ms As New MemoryStream()
                        'qrCodeImage.Save(ms, ImageFormat.Png)
                        'XrPictureBox3.Image = Image.FromStream(ms)
                        'End Using

                        Console.WriteLine("QR Code berhasil dibuat dan ditampilkan!")
                    End If
                End If



            Catch ex As Exception
                MessageBox.Show("Error membuat QR Code: " & ex.Message)
            End Try
        End If
    End Sub
    Function NamaHariID(tgl As DateTime) As String
        Dim nama() As String = {"Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu"}
        Return nama(CInt(tgl.DayOfWeek))
    End Function
    'Private Sub picDokter_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles picDokter.BeforePrint
    '    Try
    '        'Dim gen As New QRCodeGenerator
    '        'Dim data = gen.CreateQrCode(sTandaTanganUser, QRCodeGenerator.ECCLevel.Q)
    '        'Dim code As New QRCode(data)
    '        'picDokter.Image = code.GetGraphic(6)
    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class