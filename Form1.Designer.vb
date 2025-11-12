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
        components = New ComponentModel.Container()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtNom = New TextBox()
        txtPrenom = New TextBox()
        txtNote = New TextBox()
        btnAjouter = New Button()
        btnAfficher = New Button()
        btnAnnuler = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        dgvEtudiants = New DataGridView()
        nom = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(113, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(39, 20)
        Label1.TabIndex = 0
        Label1.Text = "nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(113, 151)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 20)
        Label2.TabIndex = 1
        Label2.Text = "prenom "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(113, 225)
        Label3.Name = "Label3"
        Label3.Size = New Size(39, 20)
        Label3.TabIndex = 2
        Label3.Text = "note"
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(195, 58)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(125, 27)
        txtNom.TabIndex = 3
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(195, 151)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(125, 27)
        txtPrenom.TabIndex = 4
        ' 
        ' txtNote
        ' 
        txtNote.Location = New Point(195, 225)
        txtNote.Name = "txtNote"
        txtNote.Size = New Size(125, 27)
        txtNote.TabIndex = 5
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Location = New Point(171, 297)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(94, 29)
        btnAjouter.TabIndex = 6
        btnAjouter.Text = "ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' btnAfficher
        ' 
        btnAfficher.Location = New Point(285, 297)
        btnAfficher.Name = "btnAfficher"
        btnAfficher.Size = New Size(94, 29)
        btnAfficher.TabIndex = 7
        btnAfficher.Text = "afficher"
        btnAfficher.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Location = New Point(412, 297)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(94, 29)
        btnAnnuler.TabIndex = 8
        btnAnnuler.Text = "annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvEtudiants
        ' 
        dgvEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEtudiants.Columns.AddRange(New DataGridViewColumn() {nom, Column2, Column3})
        dgvEtudiants.Location = New Point(421, 57)
        dgvEtudiants.Name = "dgvEtudiants"
        dgvEtudiants.RowHeadersWidth = 51
        dgvEtudiants.Size = New Size(441, 188)
        dgvEtudiants.TabIndex = 9
        ' 
        ' nom
        ' 
        nom.HeaderText = "nom"
        nom.MinimumWidth = 6
        nom.Name = "nom"
        nom.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "prenom"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "note"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1053, 450)
        Controls.Add(dgvEtudiants)
        Controls.Add(btnAnnuler)
        Controls.Add(btnAfficher)
        Controls.Add(btnAjouter)
        Controls.Add(txtNote)
        Controls.Add(txtPrenom)
        Controls.Add(txtNom)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents txtNote As TextBox
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnAfficher As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents dgvEtudiants As DataGridView
    Friend WithEvents nom As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn

End Class
