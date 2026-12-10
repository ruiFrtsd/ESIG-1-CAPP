<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.cmbSimple = New System.Windows.Forms.ComboBox()
        Me.cmbKVP = New System.Windows.Forms.ComboBox()
        Me.dgvDemo = New System.Windows.Forms.DataGridView()
        Me.btnAfficher = New System.Windows.Forms.Button()
        Me.lblCmbSimple = New System.Windows.Forms.Label()
        Me.lblDgv = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvColNom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvDemo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbSimple
        '
        Me.cmbSimple.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSimple.FormattingEnabled = True
        Me.cmbSimple.Location = New System.Drawing.Point(12, 325)
        Me.cmbSimple.Name = "cmbSimple"
        Me.cmbSimple.Size = New System.Drawing.Size(152, 28)
        Me.cmbSimple.TabIndex = 1
        '
        'cmbKVP
        '
        Me.cmbKVP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKVP.FormattingEnabled = True
        Me.cmbKVP.Location = New System.Drawing.Point(12, 405)
        Me.cmbKVP.Name = "cmbKVP"
        Me.cmbKVP.Size = New System.Drawing.Size(152, 28)
        Me.cmbKVP.TabIndex = 2
        '
        'dgvDemo
        '
        Me.dgvDemo.AllowUserToAddRows = False
        Me.dgvDemo.AllowUserToDeleteRows = False
        Me.dgvDemo.AllowUserToResizeColumns = False
        Me.dgvDemo.AllowUserToResizeRows = False
        Me.dgvDemo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDemo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvColID, Me.dgvColNom})
        Me.dgvDemo.Location = New System.Drawing.Point(12, 63)
        Me.dgvDemo.MultiSelect = False
        Me.dgvDemo.Name = "dgvDemo"
        Me.dgvDemo.ReadOnly = True
        Me.dgvDemo.RowHeadersVisible = False
        Me.dgvDemo.RowHeadersWidth = 62
        Me.dgvDemo.RowTemplate.Height = 28
        Me.dgvDemo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDemo.Size = New System.Drawing.Size(218, 217)
        Me.dgvDemo.TabIndex = 3
        '
        'btnAfficher
        '
        Me.btnAfficher.Location = New System.Drawing.Point(12, 463)
        Me.btnAfficher.Name = "btnAfficher"
        Me.btnAfficher.Size = New System.Drawing.Size(152, 34)
        Me.btnAfficher.TabIndex = 4
        Me.btnAfficher.Text = "Afficher valeurs"
        Me.btnAfficher.UseVisualStyleBackColor = True
        '
        'lblCmbSimple
        '
        Me.lblCmbSimple.AutoSize = True
        Me.lblCmbSimple.Location = New System.Drawing.Point(8, 302)
        Me.lblCmbSimple.Name = "lblCmbSimple"
        Me.lblCmbSimple.Size = New System.Drawing.Size(118, 20)
        Me.lblCmbSimple.TabIndex = 5
        Me.lblCmbSimple.Text = "ComBox simple"
        '
        'lblDgv
        '
        Me.lblDgv.AutoSize = True
        Me.lblDgv.Location = New System.Drawing.Point(12, 31)
        Me.lblDgv.Name = "lblDgv"
        Me.lblDgv.Size = New System.Drawing.Size(112, 20)
        Me.lblDgv.TabIndex = 6
        Me.lblDgv.Text = "DataGridView:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 382)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(222, 20)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "ComboBox avec KeyValuePair"
        '
        'dgvColNom
        '
        Me.dgvColNom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dgvColNom.HeaderText = "Nom"
        Me.dgvColNom.MinimumWidth = 8
        Me.dgvColNom.Name = "dgvColNom"
        Me.dgvColNom.ReadOnly = True
        '
        'dgvColID
        '
        Me.dgvColID.HeaderText = "ID"
        Me.dgvColID.MinimumWidth = 8
        Me.dgvColID.Name = "dgvColID"
        Me.dgvColID.ReadOnly = True
        Me.dgvColID.Visible = False
        Me.dgvColID.Width = 150
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(444, 529)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblDgv)
        Me.Controls.Add(Me.lblCmbSimple)
        Me.Controls.Add(Me.btnAfficher)
        Me.Controls.Add(Me.dgvDemo)
        Me.Controls.Add(Me.cmbKVP)
        Me.Controls.Add(Me.cmbSimple)
        Me.Name = "Form1"
        Me.Text = "Demo DataGridView et ComboBox"
        CType(Me.dgvDemo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbSimple As ComboBox
    Friend WithEvents cmbKVP As ComboBox
    Friend WithEvents dgvDemo As DataGridView
    Friend WithEvents btnAfficher As Button
    Friend WithEvents lblCmbSimple As Label
    Friend WithEvents lblDgv As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvColID As DataGridViewTextBoxColumn
    Friend WithEvents dgvColNom As DataGridViewTextBoxColumn
End Class
