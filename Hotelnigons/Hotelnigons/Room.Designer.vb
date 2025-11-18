<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Room
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Room))
        BtnLogout = New Button()
        BtnDinning = New Button()
        BtnRooms = New Button()
        BtnHome = New Button()
        PnlDashboard = New Panel()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        PnlInventory = New Panel()
        Label1 = New Label()
        Pbroomimage = New PictureBox()
        LblAddproduct = New Label()
        BtnClear = New Button()
        LblPrice = New Label()
        LblCategory = New Label()
        LblRoomName = New Label()
        TxtProductName = New TextBox()
        TxtPrice = New TextBox()
        CmbCategoryroom = New ComboBox()
        BtnAdd = New Button()
        PicRoom = New PictureBox()
        PnlRoom = New Panel()
        PicContact = New PictureBox()
        PnlDashboard.SuspendLayout()
        PnlInventory.SuspendLayout()
        CType(Pbroomimage, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicRoom, ComponentModel.ISupportInitialize).BeginInit()
        PnlRoom.SuspendLayout()
        CType(PicContact, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnLogout
        ' 
        BtnLogout.BackColor = Color.Transparent
        BtnLogout.FlatAppearance.BorderSize = 2
        BtnLogout.FlatStyle = FlatStyle.Flat
        BtnLogout.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnLogout.ForeColor = Color.Black
        BtnLogout.Image = CType(resources.GetObject("BtnLogout.Image"), Image)
        BtnLogout.Location = New Point(822, 13)
        BtnLogout.Name = "BtnLogout"
        BtnLogout.Size = New Size(198, 46)
        BtnLogout.TabIndex = 5
        BtnLogout.Text = "    LOG OUT"
        BtnLogout.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnLogout.UseVisualStyleBackColor = False
        ' 
        ' BtnDinning
        ' 
        BtnDinning.BackColor = Color.Transparent
        BtnDinning.FlatAppearance.BorderSize = 2
        BtnDinning.FlatStyle = FlatStyle.Flat
        BtnDinning.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnDinning.ForeColor = Color.Black
        BtnDinning.Location = New Point(626, 13)
        BtnDinning.Name = "BtnDinning"
        BtnDinning.Size = New Size(198, 46)
        BtnDinning.TabIndex = 2
        BtnDinning.Text = "   DININGS"
        BtnDinning.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnDinning.UseVisualStyleBackColor = False
        ' 
        ' BtnRooms
        ' 
        BtnRooms.BackColor = Color.Transparent
        BtnRooms.FlatAppearance.BorderSize = 2
        BtnRooms.FlatStyle = FlatStyle.Flat
        BtnRooms.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnRooms.ForeColor = Color.Black
        BtnRooms.Location = New Point(430, 13)
        BtnRooms.Name = "BtnRooms"
        BtnRooms.Size = New Size(198, 46)
        BtnRooms.TabIndex = 1
        BtnRooms.Text = "   ROOMS"
        BtnRooms.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnRooms.UseVisualStyleBackColor = False
        ' 
        ' BtnHome
        ' 
        BtnHome.BackColor = Color.Transparent
        BtnHome.FlatAppearance.BorderSize = 2
        BtnHome.FlatStyle = FlatStyle.Flat
        BtnHome.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnHome.ForeColor = Color.Black
        BtnHome.Location = New Point(234, 13)
        BtnHome.Name = "BtnHome"
        BtnHome.Size = New Size(198, 46)
        BtnHome.TabIndex = 0
        BtnHome.Text = "     HOME"
        BtnHome.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnHome.UseVisualStyleBackColor = False
        ' 
        ' PnlDashboard
        ' 
        PnlDashboard.BackColor = SystemColors.Control
        PnlDashboard.Controls.Add(FlowLayoutPanel1)
        PnlDashboard.Controls.Add(PnlInventory)
        PnlDashboard.Location = New Point(0, 72)
        PnlDashboard.Name = "PnlDashboard"
        PnlDashboard.Size = New Size(1191, 701)
        PnlDashboard.TabIndex = 4
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.AutoScroll = True
        FlowLayoutPanel1.BackColor = Color.Transparent
        FlowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle
        FlowLayoutPanel1.Location = New Point(118, 241)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(980, 442)
        FlowLayoutPanel1.TabIndex = 21
        ' 
        ' PnlInventory
        ' 
        PnlInventory.BorderStyle = BorderStyle.FixedSingle
        PnlInventory.Controls.Add(Label1)
        PnlInventory.Controls.Add(Pbroomimage)
        PnlInventory.Controls.Add(LblAddproduct)
        PnlInventory.Controls.Add(BtnClear)
        PnlInventory.Controls.Add(LblPrice)
        PnlInventory.Controls.Add(LblCategory)
        PnlInventory.Controls.Add(LblRoomName)
        PnlInventory.Controls.Add(TxtProductName)
        PnlInventory.Controls.Add(TxtPrice)
        PnlInventory.Controls.Add(CmbCategoryroom)
        PnlInventory.Controls.Add(BtnAdd)
        PnlInventory.Location = New Point(118, 43)
        PnlInventory.Name = "PnlInventory"
        PnlInventory.Size = New Size(980, 204)
        PnlInventory.TabIndex = 20
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(282, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(117, 18)
        Label1.TabIndex = 35
        Label1.Text = "ROOM IMAGE"
        ' 
        ' Pbroomimage
        ' 
        Pbroomimage.BorderStyle = BorderStyle.FixedSingle
        Pbroomimage.Location = New Point(282, 70)
        Pbroomimage.Name = "Pbroomimage"
        Pbroomimage.Size = New Size(151, 110)
        Pbroomimage.SizeMode = PictureBoxSizeMode.StretchImage
        Pbroomimage.TabIndex = 34
        Pbroomimage.TabStop = False
        ' 
        ' LblAddproduct
        ' 
        LblAddproduct.AutoSize = True
        LblAddproduct.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblAddproduct.ForeColor = Color.Black
        LblAddproduct.Location = New Point(1, 3)
        LblAddproduct.Name = "LblAddproduct"
        LblAddproduct.Size = New Size(194, 25)
        LblAddproduct.TabIndex = 33
        LblAddproduct.Text = "ADD NEW ROOM"
        ' 
        ' BtnClear
        ' 
        BtnClear.Location = New Point(834, 155)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(79, 25)
        BtnClear.TabIndex = 28
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = True
        ' 
        ' LblPrice
        ' 
        LblPrice.AutoSize = True
        LblPrice.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblPrice.ForeColor = Color.Black
        LblPrice.Location = New Point(728, 50)
        LblPrice.Name = "LblPrice"
        LblPrice.Size = New Size(58, 18)
        LblPrice.TabIndex = 22
        LblPrice.Text = "PRICE"
        ' 
        ' LblCategory
        ' 
        LblCategory.AutoSize = True
        LblCategory.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblCategory.ForeColor = Color.Black
        LblCategory.Location = New Point(35, 50)
        LblCategory.Name = "LblCategory"
        LblCategory.Size = New Size(99, 18)
        LblCategory.TabIndex = 21
        LblCategory.Text = "CATEGORY"
        ' 
        ' LblRoomName
        ' 
        LblRoomName.AutoSize = True
        LblRoomName.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblRoomName.ForeColor = Color.Black
        LblRoomName.Location = New Point(475, 51)
        LblRoomName.Name = "LblRoomName"
        LblRoomName.Size = New Size(112, 18)
        LblRoomName.TabIndex = 20
        LblRoomName.Text = "ROOM NAME"
        ' 
        ' TxtProductName
        ' 
        TxtProductName.BorderStyle = BorderStyle.FixedSingle
        TxtProductName.Location = New Point(478, 70)
        TxtProductName.Name = "TxtProductName"
        TxtProductName.Size = New Size(170, 23)
        TxtProductName.TabIndex = 4
        ' 
        ' TxtPrice
        ' 
        TxtPrice.BorderStyle = BorderStyle.FixedSingle
        TxtPrice.Location = New Point(731, 69)
        TxtPrice.Name = "TxtPrice"
        TxtPrice.Size = New Size(170, 23)
        TxtPrice.TabIndex = 7
        ' 
        ' CmbCategoryroom
        ' 
        CmbCategoryroom.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCategoryroom.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CmbCategoryroom.Location = New Point(40, 70)
        CmbCategoryroom.Name = "CmbCategoryroom"
        CmbCategoryroom.Size = New Size(170, 21)
        CmbCategoryroom.TabIndex = 9
        ' 
        ' BtnAdd
        ' 
        BtnAdd.Location = New Point(728, 155)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(79, 25)
        BtnAdd.TabIndex = 12
        BtnAdd.Text = " Add "
        BtnAdd.UseVisualStyleBackColor = True
        ' 
        ' PicRoom
        ' 
        PicRoom.BackColor = SystemColors.ControlDark
        PicRoom.BackgroundImage = CType(resources.GetObject("PicRoom.BackgroundImage"), Image)
        PicRoom.Image = CType(resources.GetObject("PicRoom.Image"), Image)
        PicRoom.Location = New Point(12, 12)
        PicRoom.Name = "PicRoom"
        PicRoom.Size = New Size(62, 53)
        PicRoom.SizeMode = PictureBoxSizeMode.StretchImage
        PicRoom.TabIndex = 6
        PicRoom.TabStop = False
        ' 
        ' PnlRoom
        ' 
        PnlRoom.BackColor = SystemColors.ControlDarkDark
        PnlRoom.BackgroundImage = CType(resources.GetObject("PnlRoom.BackgroundImage"), Image)
        PnlRoom.Controls.Add(PicContact)
        PnlRoom.Controls.Add(BtnHome)
        PnlRoom.Controls.Add(BtnRooms)
        PnlRoom.Controls.Add(BtnLogout)
        PnlRoom.Controls.Add(BtnDinning)
        PnlRoom.Location = New Point(0, 0)
        PnlRoom.Name = "PnlRoom"
        PnlRoom.Size = New Size(1191, 72)
        PnlRoom.TabIndex = 7
        ' 
        ' PicContact
        ' 
        PicContact.BackColor = Color.Transparent
        PicContact.BackgroundImage = CType(resources.GetObject("PicContact.BackgroundImage"), Image)
        PicContact.Location = New Point(1116, 6)
        PicContact.Name = "PicContact"
        PicContact.Size = New Size(63, 53)
        PicContact.SizeMode = PictureBoxSizeMode.StretchImage
        PicContact.TabIndex = 9
        PicContact.TabStop = False
        ' 
        ' Room
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1191, 769)
        Controls.Add(PnlRoom)
        Controls.Add(PicRoom)
        Controls.Add(PnlDashboard)
        Name = "Room"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Room"
        PnlDashboard.ResumeLayout(False)
        PnlInventory.ResumeLayout(False)
        PnlInventory.PerformLayout()
        CType(Pbroomimage, ComponentModel.ISupportInitialize).EndInit()
        CType(PicRoom, ComponentModel.ISupportInitialize).EndInit()
        PnlRoom.ResumeLayout(False)
        CType(PicContact, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents BtnLogout As Button
    Friend WithEvents BtnDinning As Button
    Friend WithEvents BtnRooms As Button
    Friend WithEvents BtnHome As Button
    Friend WithEvents PnlDashboard As Panel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents PnlInventory As Panel
    Friend WithEvents LblAddproduct As Label
    Friend WithEvents BtnClear As Button
    Friend WithEvents LblPrice As Label
    Friend WithEvents LblCategory As Label
    Friend WithEvents LblRoomName As Label
    Friend WithEvents TxtProductName As TextBox
    Friend WithEvents TxtPrice As TextBox
    Friend WithEvents CmbCategoryroom As ComboBox
    Friend WithEvents BtnAdd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Pbroomimage As PictureBox
    Friend WithEvents PicRoom As PictureBox
    Friend WithEvents PnlRoom As Panel
    Friend WithEvents PicContact As PictureBox
End Class
