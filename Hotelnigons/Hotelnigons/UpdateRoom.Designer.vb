<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpdateRoom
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
        PnlInventory = New Panel()
        Label1 = New Label()
        PbImageUpdate = New PictureBox()
        LblAddproduct = New Label()
        BtnCancel = New Button()
        LblPrice = New Label()
        LblCategory = New Label()
        LblRoomName = New Label()
        TxtRoomNameUpdate = New TextBox()
        TxtPriceUpdate = New TextBox()
        CmbCategoryUpdate = New ComboBox()
        BtnSaveUpdate = New Button()
        PnlInventory.SuspendLayout()
        CType(PbImageUpdate, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PnlInventory
        ' 
        PnlInventory.BorderStyle = BorderStyle.FixedSingle
        PnlInventory.Controls.Add(Label1)
        PnlInventory.Controls.Add(PbImageUpdate)
        PnlInventory.Controls.Add(LblAddproduct)
        PnlInventory.Controls.Add(BtnCancel)
        PnlInventory.Controls.Add(LblPrice)
        PnlInventory.Controls.Add(LblCategory)
        PnlInventory.Controls.Add(LblRoomName)
        PnlInventory.Controls.Add(TxtRoomNameUpdate)
        PnlInventory.Controls.Add(TxtPriceUpdate)
        PnlInventory.Controls.Add(CmbCategoryUpdate)
        PnlInventory.Controls.Add(BtnSaveUpdate)
        PnlInventory.Location = New Point(12, 12)
        PnlInventory.Name = "PnlInventory"
        PnlInventory.Size = New Size(823, 197)
        PnlInventory.TabIndex = 21
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(211, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(117, 18)
        Label1.TabIndex = 35
        Label1.Text = "ROOM IMAGE"
        ' 
        ' PbImageUpdate
        ' 
        PbImageUpdate.BorderStyle = BorderStyle.FixedSingle
        PbImageUpdate.Location = New Point(211, 69)
        PbImageUpdate.Name = "PbImageUpdate"
        PbImageUpdate.Size = New Size(151, 110)
        PbImageUpdate.SizeMode = PictureBoxSizeMode.StretchImage
        PbImageUpdate.TabIndex = 34
        PbImageUpdate.TabStop = False
        ' 
        ' LblAddproduct
        ' 
        LblAddproduct.AutoSize = True
        LblAddproduct.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblAddproduct.ForeColor = Color.Black
        LblAddproduct.Location = New Point(1, 3)
        LblAddproduct.Name = "LblAddproduct"
        LblAddproduct.Size = New Size(235, 25)
        LblAddproduct.TabIndex = 33
        LblAddproduct.Text = "ADD NEW PRODUCT"
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Location = New Point(722, 158)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(79, 25)
        BtnCancel.TabIndex = 28
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' LblPrice
        ' 
        LblPrice.AutoSize = True
        LblPrice.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblPrice.ForeColor = Color.Black
        LblPrice.Location = New Point(619, 50)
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
        LblCategory.Location = New Point(8, 50)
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
        LblRoomName.Location = New Point(380, 50)
        LblRoomName.Name = "LblRoomName"
        LblRoomName.Size = New Size(112, 18)
        LblRoomName.TabIndex = 20
        LblRoomName.Text = "ROOM NAME"
        ' 
        ' TxtRoomNameUpdate
        ' 
        TxtRoomNameUpdate.BorderStyle = BorderStyle.FixedSingle
        TxtRoomNameUpdate.Location = New Point(383, 69)
        TxtRoomNameUpdate.Name = "TxtRoomNameUpdate"
        TxtRoomNameUpdate.Size = New Size(170, 23)
        TxtRoomNameUpdate.TabIndex = 4
        ' 
        ' TxtPriceUpdate
        ' 
        TxtPriceUpdate.BorderStyle = BorderStyle.FixedSingle
        TxtPriceUpdate.Location = New Point(622, 69)
        TxtPriceUpdate.Name = "TxtPriceUpdate"
        TxtPriceUpdate.Size = New Size(170, 23)
        TxtPriceUpdate.TabIndex = 7
        ' 
        ' CmbCategoryUpdate
        ' 
        CmbCategoryUpdate.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCategoryUpdate.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CmbCategoryUpdate.Location = New Point(13, 70)
        CmbCategoryUpdate.Name = "CmbCategoryUpdate"
        CmbCategoryUpdate.Size = New Size(170, 21)
        CmbCategoryUpdate.TabIndex = 9
        ' 
        ' BtnSaveUpdate
        ' 
        BtnSaveUpdate.Location = New Point(616, 158)
        BtnSaveUpdate.Name = "BtnSaveUpdate"
        BtnSaveUpdate.Size = New Size(79, 25)
        BtnSaveUpdate.TabIndex = 12
        BtnSaveUpdate.Text = "Save"
        BtnSaveUpdate.UseVisualStyleBackColor = True
        ' 
        ' UpdateRoom
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(843, 212)
        Controls.Add(PnlInventory)
        Name = "UpdateRoom"
        Text = "UpdateRoom"
        PnlInventory.ResumeLayout(False)
        PnlInventory.PerformLayout()
        CType(PbImageUpdate, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlInventory As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PbImageUpdate As PictureBox
    Friend WithEvents LblAddproduct As Label
    Friend WithEvents BtnCancel As Button
    Friend WithEvents LblPrice As Label
    Friend WithEvents LblCategory As Label
    Friend WithEvents LblRoomName As Label
    Friend WithEvents TxtRoomNameUpdate As TextBox
    Friend WithEvents TxtPriceUpdate As TextBox
    Friend WithEvents CmbCategoryUpdate As ComboBox
    Friend WithEvents BtnSaveUpdate As Button
End Class
