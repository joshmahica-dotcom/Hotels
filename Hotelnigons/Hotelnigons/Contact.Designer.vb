<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Contact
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Contact))
        PnlRoom = New Panel()
        PicContact = New PictureBox()
        BtnHome = New Button()
        BtnRooms = New Button()
        BtnLogout = New Button()
        BtnDinning = New Button()
        Panel1 = New Panel()
        Label1 = New Label()
        Panel2 = New Panel()
        Panel5 = New Panel()
        LinkLabel4 = New LinkLabel()
        Label4 = New Label()
        Panel6 = New Panel()
        LinkLabel3 = New LinkLabel()
        Label9 = New Label()
        LinkLabel2 = New LinkLabel()
        Label8 = New Label()
        LinkLabel1 = New LinkLabel()
        Label7 = New Label()
        Label5 = New Label()
        Panel3 = New Panel()
        Label6 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        PnlRoom.SuspendLayout()
        CType(PicContact, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel5.SuspendLayout()
        Panel6.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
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
        PnlRoom.Location = New Point(1, 0)
        PnlRoom.Name = "PnlRoom"
        PnlRoom.Size = New Size(1191, 72)
        PnlRoom.TabIndex = 8
        ' 
        ' PicContact
        ' 
        PicContact.BackColor = Color.Transparent
        PicContact.BackgroundImage = CType(resources.GetObject("PicContact.BackgroundImage"), Image)
        PicContact.Location = New Point(1115, 5)
        PicContact.Name = "PicContact"
        PicContact.Size = New Size(63, 53)
        PicContact.SizeMode = PictureBoxSizeMode.StretchImage
        PicContact.TabIndex = 9
        PicContact.TabStop = False
        ' 
        ' BtnHome
        ' 
        BtnHome.BackColor = Color.Transparent
        BtnHome.FlatAppearance.BorderSize = 2
        BtnHome.FlatStyle = FlatStyle.Flat
        BtnHome.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnHome.ForeColor = Color.Black
        BtnHome.Location = New Point(234, 12)
        BtnHome.Name = "BtnHome"
        BtnHome.Size = New Size(198, 46)
        BtnHome.TabIndex = 0
        BtnHome.Text = "     HOME"
        BtnHome.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnHome.UseVisualStyleBackColor = False
        ' 
        ' BtnRooms
        ' 
        BtnRooms.BackColor = Color.Transparent
        BtnRooms.FlatAppearance.BorderSize = 2
        BtnRooms.FlatStyle = FlatStyle.Flat
        BtnRooms.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnRooms.ForeColor = Color.Black
        BtnRooms.Location = New Point(430, 12)
        BtnRooms.Name = "BtnRooms"
        BtnRooms.Size = New Size(198, 46)
        BtnRooms.TabIndex = 1
        BtnRooms.Text = "   ROOMS"
        BtnRooms.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnRooms.UseVisualStyleBackColor = False
        ' 
        ' BtnLogout
        ' 
        BtnLogout.BackColor = Color.Transparent
        BtnLogout.FlatAppearance.BorderSize = 2
        BtnLogout.FlatStyle = FlatStyle.Flat
        BtnLogout.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnLogout.ForeColor = Color.Black
        BtnLogout.Image = CType(resources.GetObject("BtnLogout.Image"), Image)
        BtnLogout.Location = New Point(822, 12)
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
        BtnDinning.Location = New Point(626, 12)
        BtnDinning.Name = "BtnDinning"
        BtnDinning.Size = New Size(198, 46)
        BtnDinning.TabIndex = 2
        BtnDinning.Text = "   DININGS"
        BtnDinning.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnDinning.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Panel2)
        Panel1.Location = New Point(1, 70)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1191, 701)
        Panel1.TabIndex = 9
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(541, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(148, 32)
        Label1.TabIndex = 1
        Label1.Text = "CONTACT"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Panel5)
        Panel2.Controls.Add(Panel6)
        Panel2.Controls.Add(Panel3)
        Panel2.Location = New Point(44, 93)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1113, 474)
        Panel2.TabIndex = 0
        ' 
        ' Panel5
        ' 
        Panel5.BorderStyle = BorderStyle.FixedSingle
        Panel5.Controls.Add(LinkLabel4)
        Panel5.Controls.Add(Label4)
        Panel5.Location = New Point(750, 129)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(327, 163)
        Panel5.TabIndex = 4
        ' 
        ' LinkLabel4
        ' 
        LinkLabel4.AutoSize = True
        LinkLabel4.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LinkLabel4.Location = New Point(75, 62)
        LinkLabel4.Name = "LinkLabel4"
        LinkLabel4.Size = New Size(185, 25)
        LinkLabel4.TabIndex = 11
        LinkLabel4.TabStop = True
        LinkLabel4.Text = "www.kojohotels.com"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(128, 24)
        Label4.Name = "Label4"
        Label4.Size = New Size(83, 22)
        Label4.TabIndex = 2
        Label4.Text = "Website"
        ' 
        ' Panel6
        ' 
        Panel6.BorderStyle = BorderStyle.FixedSingle
        Panel6.Controls.Add(LinkLabel3)
        Panel6.Controls.Add(Label9)
        Panel6.Controls.Add(LinkLabel2)
        Panel6.Controls.Add(Label8)
        Panel6.Controls.Add(LinkLabel1)
        Panel6.Controls.Add(Label7)
        Panel6.Controls.Add(Label5)
        Panel6.Location = New Point(390, 129)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(327, 163)
        Panel6.TabIndex = 5
        ' 
        ' LinkLabel3
        ' 
        LinkLabel3.AutoSize = True
        LinkLabel3.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LinkLabel3.Location = New Point(122, 116)
        LinkLabel3.Name = "LinkLabel3"
        LinkLabel3.Size = New Size(134, 25)
        LinkLabel3.TabIndex = 10
        LinkLabel3.TabStop = True
        LinkLabel3.Text = "(032) 273 3187"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(15, 116)
        Label9.Name = "Label9"
        Label9.Size = New Size(113, 22)
        Label9.TabIndex = 9
        Label9.Text = "Freephone :"
        ' 
        ' LinkLabel2
        ' 
        LinkLabel2.AutoSize = True
        LinkLabel2.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LinkLabel2.Location = New Point(76, 91)
        LinkLabel2.Name = "LinkLabel2"
        LinkLabel2.Size = New Size(171, 25)
        LinkLabel2.TabIndex = 8
        LinkLabel2.TabStop = True
        LinkLabel2.Text = "63+967+290+8000"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(15, 94)
        Label8.Name = "Label8"
        Label8.Size = New Size(52, 22)
        Label8.TabIndex = 7
        Label8.Text = "Call :"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LinkLabel1.Location = New Point(76, 67)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(174, 25)
        LinkLabel1.TabIndex = 6
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "fo@kojohotels.com"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(15, 69)
        Label7.Name = "Label7"
        Label7.Size = New Size(67, 22)
        Label7.TabIndex = 5
        Label7.Text = "Email :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(105, 24)
        Label5.Name = "Label5"
        Label5.Size = New Size(122, 22)
        Label5.TabIndex = 2
        Label5.Text = "Contact Info"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(Label2)
        Panel3.Location = New Point(33, 129)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(327, 163)
        Panel3.TabIndex = 0
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(42, 94)
        Label6.Name = "Label6"
        Label6.Size = New Size(225, 22)
        Label6.TabIndex = 4
        Label6.Text = "Mandaue City, Philippines"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(10, 69)
        Label3.Name = "Label3"
        Label3.Size = New Size(316, 22)
        Label3.TabIndex = 3
        Label3.Text = "City Time Square International Drive,"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(39, 24)
        Label2.Name = "Label2"
        Label2.Size = New Size(215, 22)
        Label2.TabIndex = 2
        Label2.Text = "KOJO HOTEL - Manda"
        ' 
        ' Contact
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1191, 769)
        Controls.Add(Panel1)
        Controls.Add(PnlRoom)
        Name = "Contact"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Contact"
        PnlRoom.ResumeLayout(False)
        CType(PicContact, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlRoom As Panel
    Friend WithEvents BtnHome As Button
    Friend WithEvents BtnRooms As Button
    Friend WithEvents BtnLogout As Button
    Friend WithEvents BtnDinning As Button
    Friend WithEvents PicContact As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label7 As Label
    Friend WithEvents LinkLabel3 As LinkLabel
    Friend WithEvents Label9 As Label
    Friend WithEvents LinkLabel2 As LinkLabel
    Friend WithEvents Label8 As Label
    Friend WithEvents LinkLabel4 As LinkLabel
End Class
