Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim test As Boolean = True
        Dim nom, prenom As String
        Dim note As Double
        Dim etudiant As Etudiants
        ErrorProvider1.Clear()
        nom = txtNom.Text.Trim()
        prenom = txtPrenom.Text.Trim()
        If nom = "" Then
            ErrorProvider1.SetError(txtPrenom, "veuillez indiquer le nom")
            test = False
        End If
        If prenom = "" Then
            ErrorProvider1.SetError(txtPrenom, "veuillez indiquer le prenom")
            test = False
        End If
        If Not Double.TryParse(txtNote.Text, note) Then
            ErrorProvider1.SetError(txtNote, "veuillez entrer un note numerique ")
            test = False
        ElseIf note < 0 OrElse note > 20 Then
            ErrorProvider1.SetError(txtNote, "veuillez introduire un note entre 0 et 20 ")
            test = False

        End If

        If test Then
            etudiant.nom = nom
            etudiant.prenom = prenom
            etudiant.note = note
            Ajouter(etudiant)
        End If
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        txtNom.Text = ""
        txtPrenom.Text = ""
        txtNote.Text = ""
        txtNom.Focus()

    End Sub

    Private Sub btnAfficher_Click(sender As Object, e As EventArgs) Handles btnAfficher.Click
        dgvEtudiants.Rows.Clear()
        If ListeEtudiants.Count = 0 Then
            MessageBox.Show("aucun etudiant enregistré", "information ")

        End If
        For Each et As Etudiants In ListeEtudiants
            dgvEtudiants.Rows.Add(et.nom, et.prenom, et.note)
        Next

    End Sub

    Private Sub txtNote_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNote.KeyPress
        MessageBox.Show("vous aves cliquer " & e.KeyChar)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.Handled = True Then
            e.Handled = True
        End If

    End Sub
End Class
