Imports SoftwareLocker
Module Program
    Public Sub Main()
        Dim t As New TrialMaker("TMTest1", Application.StartupPath + "\\RegFile.reg",
                               Application.StartupPath + "\\TMSetp.dbf",
                              "Edmon A. Flancia" & vbNewLine & "09237499046" & vbNewLine & "09204372173", 180, 5000000, "528")
        Dim MyOwnKey As Byte() = {97, 250, 1, 5, 84, 21, 7, 63, _
            4, 54, 87, 56, 123, 10, 3, 62, _
            7, 9, 20, 36, 37, 21, 101, 57}
        t.TripleDESKey = MyOwnKey
        Dim RT As New TrialMaker.RunTypes
        RT = t.ShowDialog()
        Dim is_trial As Boolean
        If Not RT = TrialMaker.RunTypes.Expired Then
            If RT = TrialMaker.RunTypes.Full Then
                is_trial = False
            End If
            Application.Run(New MainForm())
        Else
            is_trial = True
        End If
    End Sub
End Module
