Imports System.Net.Mail
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView

Module Editor_Module
    'Private Email As MailMessage

    'Sub SendEmail(ReceiverEmail As String, SenderEmail As String, EmailSubject As String, HTML_EmailBody As String)

    '    Try
    '        Dim EmailAdd As String
    '        EmailAdd = ReceiverEmail

    '        Dim Recipients As String() = EmailAdd.Split(";"c)

    '        Dim SMTP As New SmtpClient

    '        Email = New MailMessage

    '        For Each Reciever As String In Recipients
    '            Email.To.Add(New MailAddress(Reciever.ToString()))
    '        Next


    '        Email.From = New MailAddress(SenderEmail)

    '        Email.Subject = EmailSubject

    '        'Email.Subject = "Sample Email for Pick-up " & po & "/" & sup & "/" & rec & " "
    '        Email.Body = HTML_EmailBody

    '        Email.IsBodyHtml = True

    '        ' Set high importance
    '        Email.Priority = MailPriority.High

    '        'AddHandler SMTP.SendCompleted, AddressOf SendCompletedCallback

    '        SMTP.Host = "Hostname.com"
    '        SMTP.SendAsync(Email, Nothing)

    '    Catch ex As Exception

    '        Console.WriteLine("An error occurred: " & ex.Message)
    '    End Try

    '    Email_List = "" 'clear the list of Emails
    'End Sub

End Module