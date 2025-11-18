Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Drawing2D

Public Class UpdateRoom

    ' ------------------------------
    ' VARIABLES
    ' ------------------------------
    Public RoomID As Integer
    Private con As New MySqlConnection("Server=localhost;Database=Hotelnigons;Uid=root;Pwd=;")

    ' ------------------------------
    ' CONSTRUCTOR
    ' ------------------------------
    Public Sub New(id As Integer)
        InitializeComponent()
        RoomID = id

        ' Set form properties for better appearance
        Me.StartPosition = FormStartPosition.CenterParent  ' Center over parent form
        Me.FormBorderStyle = FormBorderStyle.FixedDialog   ' Fixed size popup
        Me.MaximizeBox = False
        Me.MinimizeBox = False
    End Sub

    ' ------------------------------
    ' FORM LOAD
    ' ------------------------------
    Private Sub UpdateRoom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Load categories (can be replaced with DB query if you have a categories table)
            CmbCategoryUpdate.Items.Clear()
            CmbCategoryUpdate.Items.AddRange(New String() {"Standard", "Deluxe", "Suite", "Family", "Presidential"})

            ' Load room data
            LoadRoomData()
        Catch ex As Exception
            MessageBox.Show("Error loading form: " & ex.Message)
        End Try
    End Sub

    ' ------------------------------
    ' LOAD ROOM DATA
    ' ------------------------------
    Private Sub LoadRoomData()
        Try
            Dim query As String = "SELECT * FROM Rooms WHERE id=@id"
            Using cmd As New MySqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", RoomID)
                con.Open()
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        CmbCategoryUpdate.Text = reader("Category").ToString()
                        TxtRoomNameUpdate.Text = reader("RoomType").ToString()
                        TxtPriceUpdate.Text = reader("Price").ToString()

                        ' Load image safely
                        If Not IsDBNull(reader("Image")) Then
                            Dim imgBytes As Byte() = DirectCast(reader("Image"), Byte())
                            Using ms As New MemoryStream(imgBytes)
                                ' Clone to avoid GDI+ locked file errors
                                PbImageUpdate.Image = New Bitmap(Image.FromStream(ms))
                            End Using
                        End If
                    End If
                End Using
                con.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading room: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ------------------------------
    ' PICK NEW IMAGE
    ' ------------------------------
    Private Sub PbImageUpdate_Click(sender As Object, e As EventArgs) Handles PbImageUpdate.Click
        Try
            Using ofd As New OpenFileDialog()
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
                If ofd.ShowDialog() = DialogResult.OK Then
                    Using tmpImg As Image = Image.FromFile(ofd.FileName)
                        ' Resize immediately for preview
                        PbImageUpdate.Image = ResizeImage(tmpImg, 800, 600)
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error selecting image: " & ex.Message)
        End Try
    End Sub

    ' ------------------------------
    ' RESIZE IMAGE FUNCTION
    ' ------------------------------
    Private Function ResizeImage(original As Image, maxWidth As Integer, maxHeight As Integer) As Image
        Dim ratioX As Double = maxWidth / original.Width
        Dim ratioY As Double = maxHeight / original.Height
        Dim ratio As Double = Math.Min(ratioX, ratioY)
        Dim newWidth As Integer = CInt(original.Width * ratio)
        Dim newHeight As Integer = CInt(original.Height * ratio)

        Dim newImg As New Bitmap(newWidth, newHeight)
        Using g As Graphics = Graphics.FromImage(newImg)
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.DrawImage(original, 0, 0, newWidth, newHeight)
        End Using
        Return newImg
    End Function

    ' ------------------------------
    ' SAVE UPDATE
    ' ------------------------------
    Private Sub BtnSaveUpdate_Click(sender As Object, e As EventArgs) Handles BtnSaveUpdate.Click
        Try
            ' Validate price
            Dim price As Decimal
            If Not Decimal.TryParse(TxtPriceUpdate.Text, price) Then
                MessageBox.Show("Enter a valid price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Convert and resize image before saving
            Dim imgBytes As Byte() = Nothing
            If PbImageUpdate.Image IsNot Nothing Then
                Using resizedImg As Image = ResizeImage(PbImageUpdate.Image, 800, 600)
                    Using ms As New MemoryStream()
                        resizedImg.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                        imgBytes = ms.ToArray()
                    End Using
                End Using
            End If

            ' Update database
            Using cmd As New MySqlCommand("UPDATE Rooms SET Category=@cat, RoomType=@name, Price=@price, Image=@img WHERE id=@id", con)
                cmd.Parameters.AddWithValue("@cat", CmbCategoryUpdate.Text)
                cmd.Parameters.AddWithValue("@name", TxtRoomNameUpdate.Text)
                cmd.Parameters.AddWithValue("@price", price)
                cmd.Parameters.AddWithValue("@img", If(imgBytes, DBNull.Value))
                cmd.Parameters.AddWithValue("@id", RoomID)

                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            MessageBox.Show("✅ Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error updating room: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ------------------------------
    ' CANCEL BUTTON
    ' ------------------------------
    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Me.Close()
    End Sub

End Class
