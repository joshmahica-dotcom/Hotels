Imports MySql.Data.MySqlClient
Imports System.IO

Public Class Room

    Private con As New MySqlConnection("Server=localhost;Database=Hotelnigons;Uid=root;Pwd=;")

    ' ------------------------------
    ' LOAD FORM
    ' ------------------------------
    Private Sub Room_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load categories
        CmbCategoryroom.Items.Clear()
        CmbCategoryroom.Items.AddRange(New String() {"Deluxe Queen", "Deluxe King", "Deluxe Twin", "Family Room", "Junior Suite",
                                       "Big Family Room", "Studio Double"})
        CmbCategoryroom.SelectedIndex = 0

        ' Load existing rooms from DB
        LoadRooms()

    End Sub

    ' ------------------------------
    ' LOAD ROOMS FROM DATABASE
    ' ------------------------------
    Private Sub LoadRooms()
        FlowLayoutPanel1.Controls.Clear()
        Try
            Dim query As String = "SELECT * FROM Rooms"
            Using cmd As New MySqlCommand(query, con)
                con.Open()
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim id As Integer = reader("id")
                    Dim category As String = reader("Category").ToString()
                    Dim roomType As String = reader("RoomType").ToString()
                    Dim price As Decimal = Convert.ToDecimal(reader("Price"))

                    Dim img As Image = Nothing
                    If Not IsDBNull(reader("Image")) Then
                        Dim imgBytes As Byte() = DirectCast(reader("Image"), Byte())
                        Using ms As New MemoryStream(imgBytes)
                            img = Image.FromStream(ms)
                        End Using
                    End If

                    AddRoomCard(id, category, roomType, price, img)
                End While
                con.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading rooms: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ------------------------------
    ' ADD ROOM BUTTON
    ' ------------------------------
    Private Sub BtnAdd_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        Try
            If String.IsNullOrWhiteSpace(CmbCategoryroom.Text) OrElse
               String.IsNullOrWhiteSpace(TxtProductName.Text) OrElse
               String.IsNullOrWhiteSpace(TxtPrice.Text) Then

                MessageBox.Show("⚠ Please fill all fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Convert image to byte array
            Dim imgBytes As Byte() = Nothing
            If Pbroomimage.Image IsNot Nothing Then
                Using ms As New MemoryStream()
                    Pbroomimage.Image.Save(ms, Pbroomimage.Image.RawFormat)
                    imgBytes = ms.ToArray()
                End Using
            End If

            ' Insert room
            Dim query As String = "INSERT INTO Rooms (Category, RoomType, Price, Image) VALUES (@cat,@type,@price,@img); SELECT LAST_INSERT_ID();"
            Dim roomId As Integer
            Using cmd As New MySqlCommand(query, con)
                cmd.Parameters.AddWithValue("@cat", CmbCategoryroom.Text)
                cmd.Parameters.AddWithValue("@type", TxtProductName.Text)
                cmd.Parameters.AddWithValue("@price", Decimal.Parse(TxtPrice.Text))
                cmd.Parameters.AddWithValue("@img", imgBytes)

                con.Open()
                roomId = Convert.ToInt32(cmd.ExecuteScalar())
                con.Close()
            End Using

            MessageBox.Show("✅ Room added successfully!", "Success")

            ' Add card to FlowPanel
            AddRoomCard(roomId, CmbCategoryroom.Text, TxtProductName.Text, Decimal.Parse(TxtPrice.Text), Pbroomimage.Image)

            ClearFields()

        Catch ex As Exception
            MessageBox.Show("❌ Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ------------------------------
    ' CLEAR FIELDS
    ' ------------------------------
    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        CmbCategoryroom.SelectedIndex = 0
        TxtProductName.Clear()
        TxtPrice.Clear()
        Pbroomimage.Image = Nothing
    End Sub

    ' ------------------------------
    ' PICK ROOM IMAGE
    ' ------------------------------
    Private Sub Pbroomimage_Click(sender As Object, e As EventArgs) Handles Pbroomimage.Click
        Dim ofd As New OpenFileDialog With {.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp"}
        If ofd.ShowDialog() = DialogResult.OK Then
            Pbroomimage.Image = Image.FromFile(ofd.FileName)
        End If
    End Sub

    ' ------------------------------
    ' ADD ROOM CARD
    ' ------------------------------
    Private Sub AddRoomCard(roomId As Integer, category As String, roomType As String, price As Decimal, roomImage As Image)
        Dim card As New Panel With {
            .Width = 220,
            .Height = 300,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(10)
        }

        Dim pic As New PictureBox With {
            .Width = 200,
            .Height = 130,
            .Location = New Point(10, 10),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent
        }

        If roomImage IsNot Nothing Then pic.Image = roomImage

        Dim lblType As New Label With {.Text = "Room: " & roomType, .Location = New Point(10, 150), .AutoSize = True}
        Dim lblCat As New Label With {.Text = "Category: " & category, .Location = New Point(10, 170), .AutoSize = True}
        Dim lblPrice As New Label With {.Text = "Price: ₱" & price.ToString("N2"), .Location = New Point(10, 190), .AutoSize = True}

        ' UPDATE button
        Dim btnUpdate As New Button With {.Text = "Update", .Width = 90, .Height = 30, .BackColor = Color.LightBlue, .Location = New Point(10, 230)}
        AddHandler btnUpdate.Click, Sub()
                                        Try
                                            Dim frm As New UpdateRoom(roomId)
                                            If frm.ShowDialog() = DialogResult.OK Then
                                                lblType.Text = "Room: " & frm.TxtRoomNameUpdate.Text
                                                lblCat.Text = "Category: " & frm.CmbCategoryUpdate.Text
                                                lblPrice.Text = "Price: ₱" & Decimal.Parse(frm.TxtPriceUpdate.Text).ToString("N2")
                                                If frm.PbImageUpdate.Image IsNot Nothing Then
                                                    pic.Image = frm.PbImageUpdate.Image
                                                End If
                                            End If
                                        Catch ex As Exception
                                            MessageBox.Show("Error opening update: " & ex.Message)
                                        End Try
                                    End Sub


        ' DELETE button
        Dim btnDelete As New Button With {.Text = "Delete", .Width = 90, .Height = 30, .BackColor = Color.LightCoral, .Location = New Point(115, 230)}
        AddHandler btnDelete.Click, Sub()
                                        If MessageBox.Show("Delete this room?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                                            Try
                                                Dim delQuery As String = "DELETE FROM Rooms WHERE id=@id"
                                                Using cmd As New MySqlCommand(delQuery, con)
                                                    cmd.Parameters.AddWithValue("@id", roomId)
                                                    con.Open()
                                                    cmd.ExecuteNonQuery()
                                                    con.Close()
                                                End Using
                                                card.Dispose()
                                            Catch ex As Exception
                                                MessageBox.Show("Error deleting room: " & ex.Message)
                                                If con.State = ConnectionState.Open Then con.Close()
                                            End Try
                                        End If
                                    End Sub

        ' Add controls to card
        card.Controls.AddRange({pic, lblType, lblCat, lblPrice, btnUpdate, btnDelete})
        FlowLayoutPanel1.Controls.Add(card)
    End Sub

    Private Sub BtnHome_Click(sender As Object, e As EventArgs) Handles BtnHome.Click
        Dim frm As New Form1()
        frm.Show()

        ' OPTIONAL: hide this main menu form
        Me.Hide()
    End Sub

    Private Sub PicContact_Click(sender As Object, e As EventArgs) Handles PicContact.Click
        Dim frm As New Contact()
        frm.Show()
        Me.Hide()
    End Sub
End Class
