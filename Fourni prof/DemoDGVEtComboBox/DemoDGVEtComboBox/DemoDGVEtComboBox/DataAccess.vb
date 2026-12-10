Module DataAccess
    Public Function ObtenirPersonnes() As List(Of Dictionary(Of String, Object))
        Return New List(Of Dictionary(Of String, Object)) From {
            New Dictionary(Of String, Object) From {{"ID", 1}, {"Nom", "Alice"}},
            New Dictionary(Of String, Object) From {{"ID", 2}, {"Nom", "Bob"}},
            New Dictionary(Of String, Object) From {{"ID", 3}, {"Nom", "Charlie"}},
            New Dictionary(Of String, Object) From {{"ID", 4}, {"Nom", "Diana"}},
            New Dictionary(Of String, Object) From {{"ID", 5}, {"Nom", "Eve"}}
        }
    End Function
End Module
