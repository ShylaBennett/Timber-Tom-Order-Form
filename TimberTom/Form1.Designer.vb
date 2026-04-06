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
        Me.txtItemNum = New System.Windows.Forms.TextBox()
        Me.txtQuantity = New System.Windows.Forms.TextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.lblOrderedItems = New System.Windows.Forms.Label()
        Me.lbl_Invoice = New System.Windows.Forms.Label()
        Me.lbxItems = New System.Windows.Forms.ListBox()
        Me.lbxReceipt = New System.Windows.Forms.ListBox()
        Me.lbl_ItemNum = New System.Windows.Forms.Label()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.btnCompleteOrder = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtItemNum
        '
        Me.txtItemNum.Location = New System.Drawing.Point(42, 48)
        Me.txtItemNum.Name = "txtItemNum"
        Me.txtItemNum.Size = New System.Drawing.Size(63, 20)
        Me.txtItemNum.TabIndex = 0
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New System.Drawing.Point(151, 48)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(62, 20)
        Me.txtQuantity.TabIndex = 1
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(37, 87)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 2
        Me.btnAdd.Text = "Add to Order"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'lblOrderedItems
        '
        Me.lblOrderedItems.AutoSize = True
        Me.lblOrderedItems.Location = New System.Drawing.Point(39, 127)
        Me.lblOrderedItems.Name = "lblOrderedItems"
        Me.lblOrderedItems.Size = New System.Drawing.Size(73, 13)
        Me.lblOrderedItems.TabIndex = 3
        Me.lblOrderedItems.Text = "Ordered Items"
        '
        'lbl_Invoice
        '
        Me.lbl_Invoice.AutoSize = True
        Me.lbl_Invoice.Location = New System.Drawing.Point(39, 327)
        Me.lbl_Invoice.Name = "lbl_Invoice"
        Me.lbl_Invoice.Size = New System.Drawing.Size(42, 13)
        Me.lbl_Invoice.TabIndex = 4
        Me.lbl_Invoice.Text = "Invoice"
        '
        'lbxItems
        '
        Me.lbxItems.FormattingEnabled = True
        Me.lbxItems.Location = New System.Drawing.Point(42, 154)
        Me.lbxItems.Name = "lbxItems"
        Me.lbxItems.Size = New System.Drawing.Size(412, 160)
        Me.lbxItems.TabIndex = 5
        '
        'lbxReceipt
        '
        Me.lbxReceipt.FormattingEnabled = True
        Me.lbxReceipt.Location = New System.Drawing.Point(42, 353)
        Me.lbxReceipt.Name = "lbxReceipt"
        Me.lbxReceipt.Size = New System.Drawing.Size(412, 173)
        Me.lbxReceipt.TabIndex = 6
        '
        'lbl_ItemNum
        '
        Me.lbl_ItemNum.AutoSize = True
        Me.lbl_ItemNum.Location = New System.Drawing.Point(39, 22)
        Me.lbl_ItemNum.Name = "lbl_ItemNum"
        Me.lbl_ItemNum.Size = New System.Drawing.Size(67, 13)
        Me.lbl_ItemNum.TabIndex = 7
        Me.lbl_ItemNum.Text = "Item Number"
        '
        'lblQuantity
        '
        Me.lblQuantity.AutoSize = True
        Me.lblQuantity.Location = New System.Drawing.Point(148, 22)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New System.Drawing.Size(46, 13)
        Me.lblQuantity.TabIndex = 8
        Me.lblQuantity.Text = "Quantity"
        '
        'btnCompleteOrder
        '
        Me.btnCompleteOrder.Location = New System.Drawing.Point(42, 543)
        Me.btnCompleteOrder.Name = "btnCompleteOrder"
        Me.btnCompleteOrder.Size = New System.Drawing.Size(101, 22)
        Me.btnCompleteOrder.TabIndex = 9
        Me.btnCompleteOrder.Text = "Complete Order"
        Me.btnCompleteOrder.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(221, 543)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(62, 22)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(375, 543)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(57, 22)
        Me.btnExit.TabIndex = 11
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(487, 577)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCompleteOrder)
        Me.Controls.Add(Me.lblQuantity)
        Me.Controls.Add(Me.lbl_ItemNum)
        Me.Controls.Add(Me.lbxReceipt)
        Me.Controls.Add(Me.lbxItems)
        Me.Controls.Add(Me.lbl_Invoice)
        Me.Controls.Add(Me.lblOrderedItems)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.txtItemNum)
        Me.Name = "Form1"
        Me.Text = "Timber Tom's Hardware"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtItemNum As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents lblOrderedItems As Label
    Friend WithEvents lbl_Invoice As Label
    Friend WithEvents lbxItems As ListBox
    Friend WithEvents lbxReceipt As ListBox
    Friend WithEvents lbl_ItemNum As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents btnCompleteOrder As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
End Class
