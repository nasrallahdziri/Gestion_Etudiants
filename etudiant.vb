Module etudiant
    Public Structure Etudiants
        Dim nom, prenom As String
        Dim note As String
    End Structure
    Public ListeEtudiants As New List(Of Etudiants)
    Function Ajouter(E As Etudiants)
        If Not Existe(E.nom) Then
            ListeEtudiants.Add(E)
            MessageBox.Show("ajout effectué avec succes")
        Else
            MessageBox.Show("l'etudiant existe deja !", "erreur")
        End If
        Return E

    End Function
    Function Existe(ch As String)
        Dim test As Boolean = False
        For Each et As Etudiants In ListeEtudiants
            If et.nom = ch Then
                test = True

            End If
        Next
        Return test
    End Function

End Module
