<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        BtnLogout = New Button()
        BtnDinning = New Button()
        BtnRooms = New Button()
        BtnHome = New Button()
        PicMenu = New PictureBox()
        PnlMenu = New Panel()
        PicContact = New PictureBox()
        PicMenu2 = New PictureBox()
        CType(PicMenu, ComponentModel.ISupportInitialize).BeginInit()
        PnlMenu.SuspendLayout()
        CType(PicContact, ComponentModel.ISupportInitialize).BeginInit()
        CType(PicMenu2, ComponentModel.ISupportInitialize).BeginInit()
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
        BtnLogout.Location = New Point(824, 13)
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
        BtnDinning.Location = New Point(628, 13)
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
        BtnRooms.Location = New Point(433, 13)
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
        BtnHome.Location = New Point(237, 13)
        BtnHome.Name = "BtnHome"
        BtnHome.Size = New Size(198, 46)
        BtnHome.TabIndex = 0
        BtnHome.Text = "     HOME"
        BtnHome.TextImageRelation = TextImageRelation.ImageBeforeText
        BtnHome.UseVisualStyleBackColor = False
        ' 
        ' PicMenu
        ' 
        PicMenu.BackColor = Color.Transparent
        PicMenu.Image = CType(resources.GetObject("PicMenu.Image"), Image)
        PicMenu.Location = New Point(12, 12)
        PicMenu.Name = "PicMenu"
        PicMenu.Size = New Size(62, 53)
        PicMenu.SizeMode = PictureBoxSizeMode.StretchImage
        PicMenu.TabIndex = 3
        PicMenu.TabStop = False
        ' 
        ' PnlMenu
        ' 
        PnlMenu.BackColor = SystemColors.ControlDarkDark
        PnlMenu.BackgroundImage = CType(resources.GetObject("PnlMenu.BackgroundImage"), Image)
        PnlMenu.Controls.Add(PicContact)
        PnlMenu.Controls.Add(PicMenu2)
        PnlMenu.Controls.Add(BtnLogout)
        PnlMenu.Controls.Add(BtnDinning)
        PnlMenu.Controls.Add(BtnHome)
        PnlMenu.Controls.Add(BtnRooms)
        PnlMenu.Location = New Point(-1, 2)
        PnlMenu.Name = "PnlMenu"
        PnlMenu.Size = New Size(1192, 72)
        PnlMenu.TabIndex = 6
        ' 
        ' PicContact
        ' 
        PicContact.BackColor = Color.Transparent
        PicContact.BackgroundImage = CType(resources.GetObject("PicContact.BackgroundImage"), Image)
        PicContact.Location = New Point(1117, 6)
        PicContact.Name = "PicContact"
        PicContact.Size = New Size(63, 53)
        PicContact.SizeMode = PictureBoxSizeMode.StretchImage
        PicContact.TabIndex = 8
        PicContact.TabStop = False
        ' 
        ' PicMenu2
        ' 
        PicMenu2.BackColor = SystemColors.ControlDark
        PicMenu2.BackgroundImage = CType(resources.GetObject("PicMenu2.BackgroundImage"), Image)
        PicMenu2.Image = CType(resources.GetObject("PicMenu2.Image"), Image)
        PicMenu2.Location = New Point(13, 10)
        PicMenu2.Name = "PicMenu2"
        PicMenu2.Size = New Size(62, 53)
        PicMenu2.SizeMode = PictureBoxSizeMode.StretchImage
        PicMenu2.TabIndex = 7
        PicMenu2.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1191, 769)
        Controls.Add(PnlMenu)
        Controls.Add(PicMenu)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        CType(PicMenu, ComponentModel.ISupportInitialize).EndInit()
        PnlMenu.ResumeLayout(False)
        CType(PicContact, ComponentModel.ISupportInitialize).EndInit()
        CType(PicMenu2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents BtnLogout As Button
    Friend WithEvents BtnDinning As Button
    Friend WithEvents BtnRooms As Button
    Friend WithEvents BtnHome As Button
    Friend WithEvents PicMenu As PictureBox
    Friend WithEvents PnlMenu As Panel
    Friend WithEvents PicMenu2 As PictureBox
    Friend WithEvents PicContact As PictureBox

End Class
