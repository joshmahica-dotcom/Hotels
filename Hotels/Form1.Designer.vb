<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Btnhome = New Button()
        Btnroom = New Button()
        Btndining = New Button()
        Btnpromotion = New Button()
        Lbltitle = New Label()
        PictureBox1 = New PictureBox()
        Btnlogout = New Button()
        Panel = New Panel()
        PtbChat = New PictureBox()
        Pnlroom = New Panel()
        Pnldining = New Panel()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        PictureBox3 = New PictureBox()
        Label15 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Lblroom11 = New Label()
        Lblroom10 = New Label()
        Lblroom9 = New Label()
        Lblroom8 = New Label()
        Lblroom7 = New Label()
        Lblroom6 = New Label()
        Lblroom5 = New Label()
        Lblroom4 = New Label()
        Label2 = New Label()
        Lblroom2 = New Label()
        Lblroom1 = New Label()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        Lblamenities = New Label()
        Lblsuite = New Label()
        LblRooms = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel.SuspendLayout()
        CType(PtbChat, ComponentModel.ISupportInitialize).BeginInit()
        Pnlroom.SuspendLayout()
        Pnldining.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Btnhome
        ' 
        Btnhome.Location = New Point(177, 30)
        Btnhome.Name = "Btnhome"
        Btnhome.Size = New Size(87, 26)
        Btnhome.TabIndex = 0
        Btnhome.Text = "Home"
        Btnhome.UseVisualStyleBackColor = True
        ' 
        ' Btnroom
        ' 
        Btnroom.Location = New Point(306, 30)
        Btnroom.Name = "Btnroom"
        Btnroom.Size = New Size(87, 26)
        Btnroom.TabIndex = 1
        Btnroom.Text = "Rooms"
        Btnroom.UseVisualStyleBackColor = True
        ' 
        ' Btndining
        ' 
        Btndining.Location = New Point(432, 30)
        Btndining.Name = "Btndining"
        Btndining.Size = New Size(87, 26)
        Btndining.TabIndex = 2
        Btndining.Text = "Dining"
        Btndining.UseVisualStyleBackColor = True
        ' 
        ' Btnpromotion
        ' 
        Btnpromotion.Location = New Point(563, 30)
        Btnpromotion.Name = "Btnpromotion"
        Btnpromotion.Size = New Size(87, 26)
        Btnpromotion.TabIndex = 3
        Btnpromotion.Text = "Promotion"
        Btnpromotion.UseVisualStyleBackColor = True
        ' 
        ' Lbltitle
        ' 
        Lbltitle.AutoSize = True
        Lbltitle.Font = New Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lbltitle.Location = New Point(28, 30)
        Lbltitle.Name = "Lbltitle"
        Lbltitle.Size = New Size(121, 22)
        Lbltitle.TabIndex = 4
        Lbltitle.Text = "Hotel Name "
        ' 
        ' PictureBox1
        ' 
        PictureBox1.ErrorImage = CType(resources.GetObject("PictureBox1.ErrorImage"), Image)
        PictureBox1.Image = My.Resources.Resources.contact_mail__1_
        PictureBox1.Location = New Point(992, 24)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(45, 32)
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' Btnlogout
        ' 
        Btnlogout.Location = New Point(1053, 30)
        Btnlogout.Name = "Btnlogout"
        Btnlogout.Size = New Size(87, 26)
        Btnlogout.TabIndex = 6
        Btnlogout.Text = "Log out"
        Btnlogout.UseVisualStyleBackColor = True
        ' 
        ' Panel
        ' 
        Panel.BackColor = SystemColors.WindowFrame
        Panel.Controls.Add(Btnpromotion)
        Panel.Controls.Add(Btnlogout)
        Panel.Controls.Add(Btnhome)
        Panel.Controls.Add(PictureBox1)
        Panel.Controls.Add(Btnroom)
        Panel.Controls.Add(Lbltitle)
        Panel.Controls.Add(Btndining)
        Panel.Dock = DockStyle.Top
        Panel.Location = New Point(0, 0)
        Panel.Name = "Panel"
        Panel.Size = New Size(1154, 83)
        Panel.TabIndex = 7
        ' 
        ' PtbChat
        ' 
        PtbChat.Image = My.Resources.Resources.technical_support
        PtbChat.Location = New Point(1102, 632)
        PtbChat.Name = "PtbChat"
        PtbChat.Size = New Size(38, 45)
        PtbChat.SizeMode = PictureBoxSizeMode.StretchImage
        PtbChat.TabIndex = 8
        PtbChat.TabStop = False
        ' 
        ' Pnlroom
        ' 
        Pnlroom.BackColor = Color.WhiteSmoke
        Pnlroom.Controls.Add(Lblroom11)
        Pnlroom.Controls.Add(Lblroom10)
        Pnlroom.Controls.Add(Lblroom9)
        Pnlroom.Controls.Add(Lblroom8)
        Pnlroom.Controls.Add(Lblroom7)
        Pnlroom.Controls.Add(Lblroom6)
        Pnlroom.Controls.Add(Lblroom5)
        Pnlroom.Controls.Add(Lblroom4)
        Pnlroom.Controls.Add(Label2)
        Pnlroom.Controls.Add(Lblroom2)
        Pnlroom.Controls.Add(Lblroom1)
        Pnlroom.Controls.Add(Label1)
        Pnlroom.Controls.Add(PictureBox2)
        Pnlroom.Controls.Add(Lblamenities)
        Pnlroom.Controls.Add(Lblsuite)
        Pnlroom.Controls.Add(LblRooms)
        Pnlroom.Location = New Point(306, 88)
        Pnlroom.Name = "Pnlroom"
        Pnlroom.Size = New Size(731, 283)
        Pnlroom.TabIndex = 9
        ' 
        ' Pnldining
        ' 
        Pnldining.BackColor = Color.WhiteSmoke
        Pnldining.Controls.Add(Label8)
        Pnldining.Controls.Add(Label7)
        Pnldining.Controls.Add(Label6)
        Pnldining.Controls.Add(Label5)
        Pnldining.Controls.Add(Label4)
        Pnldining.Controls.Add(Label3)
        Pnldining.Controls.Add(Label11)
        Pnldining.Controls.Add(Label12)
        Pnldining.Controls.Add(Label13)
        Pnldining.Controls.Add(Label14)
        Pnldining.Controls.Add(PictureBox3)
        Pnldining.Controls.Add(Label15)
        Pnldining.Controls.Add(Label16)
        Pnldining.Controls.Add(Label17)
        Pnldining.Location = New Point(296, 395)
        Pnldining.Name = "Pnldining"
        Pnldining.Size = New Size(741, 282)
        Pnldining.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(507, 134)
        Label8.Name = "Label8"
        Label8.Size = New Size(75, 16)
        Label8.TabIndex = 13
        Label8.Text = "EXAMPLE3"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(507, 93)
        Label7.Name = "Label7"
        Label7.Size = New Size(75, 16)
        Label7.TabIndex = 12
        Label7.Text = "EXAMPLE2"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(507, 59)
        Label6.Name = "Label6"
        Label6.Size = New Size(75, 16)
        Label6.TabIndex = 11
        Label6.Text = "EXAMPLE1"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(384, 134)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 16)
        Label5.TabIndex = 10
        Label5.Text = "FOOD6"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(384, 93)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 16)
        Label4.TabIndex = 9
        Label4.Text = "FOOD5"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(384, 59)
        Label3.Name = "Label3"
        Label3.Size = New Size(51, 16)
        Label3.TabIndex = 8
        Label3.Text = "FOOD4"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(242, 134)
        Label11.Name = "Label11"
        Label11.Size = New Size(51, 16)
        Label11.TabIndex = 7
        Label11.Text = "FOOD3"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(242, 93)
        Label12.Name = "Label12"
        Label12.Size = New Size(51, 16)
        Label12.TabIndex = 6
        Label12.Text = "FOOD2"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(242, 56)
        Label13.Name = "Label13"
        Label13.Size = New Size(51, 16)
        Label13.TabIndex = 5
        Label13.Text = "FOOD1"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(10, 230)
        Label14.Name = "Label14"
        Label14.Size = New Size(131, 18)
        Label14.TabIndex = 4
        Label14.Text = "DELUXE ROOMS"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(10, 8)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(210, 206)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 3
        PictureBox3.TabStop = False
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(507, 19)
        Label15.Name = "Label15"
        Label15.Size = New Size(142, 18)
        Label15.TabIndex = 2
        Label15.Text = "BAR AND LOUNGE"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(384, 19)
        Label16.Name = "Label16"
        Label16.Size = New Size(84, 18)
        Label16.TabIndex = 1
        Label16.Text = "PREMIUM "
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(242, 19)
        Label17.Name = "Label17"
        Label17.Size = New Size(67, 18)
        Label17.TabIndex = 0
        Label17.Text = "CASUAL"
        ' 
        ' Lblroom11
        ' 
        Lblroom11.AutoSize = True
        Lblroom11.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom11.Location = New Point(586, 134)
        Lblroom11.Name = "Lblroom11"
        Lblroom11.Size = New Size(43, 16)
        Lblroom11.TabIndex = 15
        Lblroom11.Text = "POOL"
        ' 
        ' Lblroom10
        ' 
        Lblroom10.AutoSize = True
        Lblroom10.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom10.Location = New Point(586, 93)
        Lblroom10.Name = "Lblroom10"
        Lblroom10.Size = New Size(95, 16)
        Lblroom10.TabIndex = 14
        Lblroom10.Text = "FITNESS GYM"
        ' 
        ' Lblroom9
        ' 
        Lblroom9.AutoSize = True
        Lblroom9.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom9.Location = New Point(586, 56)
        Lblroom9.Name = "Lblroom9"
        Lblroom9.Size = New Size(121, 16)
        Lblroom9.TabIndex = 13
        Lblroom9.Text = "TRANSPORTATION"
        ' 
        ' Lblroom8
        ' 
        Lblroom8.AutoSize = True
        Lblroom8.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom8.Location = New Point(445, 208)
        Lblroom8.Name = "Lblroom8"
        Lblroom8.Size = New Size(136, 16)
        Lblroom8.TabIndex = 12
        Lblroom8.Text = "PRESIDENTAL SUITE"
        ' 
        ' Lblroom7
        ' 
        Lblroom7.AutoSize = True
        Lblroom7.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom7.Location = New Point(445, 169)
        Lblroom7.Name = "Lblroom7"
        Lblroom7.Size = New Size(119, 16)
        Lblroom7.TabIndex = 11
        Lblroom7.Text = "CELEBRITY SUITE"
        ' 
        ' Lblroom6
        ' 
        Lblroom6.AutoSize = True
        Lblroom6.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom6.Location = New Point(445, 134)
        Lblroom6.Name = "Lblroom6"
        Lblroom6.Size = New Size(103, 16)
        Lblroom6.TabIndex = 10
        Lblroom6.Text = "GARDEN SUITE"
        ' 
        ' Lblroom5
        ' 
        Lblroom5.AutoSize = True
        Lblroom5.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom5.Location = New Point(445, 93)
        Lblroom5.Name = "Lblroom5"
        Lblroom5.Size = New Size(109, 16)
        Lblroom5.TabIndex = 9
        Lblroom5.Text = "PREMIUM SUITE"
        ' 
        ' Lblroom4
        ' 
        Lblroom4.AutoSize = True
        Lblroom4.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom4.Location = New Point(445, 56)
        Lblroom4.Name = "Lblroom4"
        Lblroom4.Size = New Size(94, 16)
        Lblroom4.TabIndex = 8
        Lblroom4.Text = "JUNIOR SUITE"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(242, 134)
        Label2.Name = "Label2"
        Label2.Size = New Size(191, 16)
        Label2.TabIndex = 7
        Label2.Text = "GRAND DELUXE TWIN  ROOM"
        ' 
        ' Lblroom2
        ' 
        Lblroom2.AutoSize = True
        Lblroom2.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom2.Location = New Point(242, 93)
        Lblroom2.Name = "Lblroom2"
        Lblroom2.Size = New Size(151, 16)
        Lblroom2.TabIndex = 6
        Lblroom2.Text = "GRAND DELUXE ROOM"
        ' 
        ' Lblroom1
        ' 
        Lblroom1.AutoSize = True
        Lblroom1.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Lblroom1.Location = New Point(242, 56)
        Lblroom1.Name = "Lblroom1"
        Lblroom1.Size = New Size(101, 16)
        Lblroom1.TabIndex = 5
        Lblroom1.Text = "DELUXE ROOM"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(10, 230)
        Label1.Name = "Label1"
        Label1.Size = New Size(131, 18)
        Label1.TabIndex = 4
        Label1.Text = "DELUXE ROOMS"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(10, 8)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(210, 206)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' Lblamenities
        ' 
        Lblamenities.AutoSize = True
        Lblamenities.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblamenities.Location = New Point(586, 19)
        Lblamenities.Name = "Lblamenities"
        Lblamenities.Size = New Size(89, 18)
        Lblamenities.TabIndex = 2
        Lblamenities.Text = "AMENITIES"
        ' 
        ' Lblsuite
        ' 
        Lblsuite.AutoSize = True
        Lblsuite.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lblsuite.Location = New Point(445, 19)
        Lblsuite.Name = "Lblsuite"
        Lblsuite.Size = New Size(63, 18)
        Lblsuite.TabIndex = 1
        Lblsuite.Text = "SUITES"
        ' 
        ' LblRooms
        ' 
        LblRooms.AutoSize = True
        LblRooms.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblRooms.Location = New Point(242, 19)
        LblRooms.Name = "LblRooms"
        LblRooms.Size = New Size(66, 18)
        LblRooms.TabIndex = 0
        LblRooms.Text = "ROOMS"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ScrollBar
        ClientSize = New Size(1154, 746)
        Controls.Add(Pnldining)
        Controls.Add(Pnlroom)
        Controls.Add(PtbChat)
        Controls.Add(Panel)
        Name = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel.ResumeLayout(False)
        Panel.PerformLayout()
        CType(PtbChat, ComponentModel.ISupportInitialize).EndInit()
        Pnlroom.ResumeLayout(False)
        Pnlroom.PerformLayout()
        Pnldining.ResumeLayout(False)
        Pnldining.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Btnhome As Button
    Friend WithEvents Btnroom As Button
    Friend WithEvents Btndining As Button
    Friend WithEvents Btnpromotion As Button
    Friend WithEvents Lbltitle As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btnlogout As Button
    Friend WithEvents Panel As Panel
    Friend WithEvents PtbChat As PictureBox
    Friend WithEvents Pnlroom As Panel
    Friend WithEvents Lblsuite As Label
    Friend WithEvents LblRooms As Label
    Friend WithEvents Lblamenities As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label

    Private Sub Btnstay_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Friend WithEvents Lblroom2 As Label
    Friend WithEvents Lblroom1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Lblroom4 As Label
    Friend WithEvents Lblroom7 As Label
    Friend WithEvents Lblroom6 As Label
    Friend WithEvents Lblroom5 As Label
    Friend WithEvents Lblroom8 As Label
    Friend WithEvents Lblroom11 As Label
    Friend WithEvents Lblroom10 As Label
    Friend WithEvents Lblroom9 As Label
    Friend WithEvents Pnldining As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
End Class
