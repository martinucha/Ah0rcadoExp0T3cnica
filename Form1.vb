Imports System.Security.Cryptography

Public Class Form1

    Dim caja As Object
    Dim AC As Integer
    Dim Errores As Integer
    Dim Jugando As Boolean
    'Declaracion de la lista.
    Dim LetrasUsadas As New List(Of String)

    Sub Letras(ByVal Texto As String) 'ByVal => el valor original no se modifica 
        If Jugando Then
            'Si la lista contiene la letra ingresada anteriormente, sale del sub automaticamente.
            If LetrasUsadas.Contains(Texto) Then Exit Sub
            'Si la letra no fue ingresada anteriormente se agrega a la lista.
            LetrasUsadas.Add(Texto)
            Dim Aciertos As Boolean = False
            'Este For Each recorre todos los controles dentro del formulario.
            For Each caja In Controls
                'Si CAJA es un TextBox
                If TypeOf caja Is TextBox Then
                    'Compara lo que fue ingresado con la letra ingresada (Texto)
                    If caja.Text = Texto Then
                        'Si son iguales, el texto cambia a color negro
                        caja.Forecolor = Color.Black
                        'Marca que hubo un acierto.
                        Aciertos = True
                    End If
                End If
                'Si CAJA es un Boton
                If TypeOf caja Is Button Then
                    'Compara la letra del boton con la ingresada.
                    If caja.Text = Texto Then
                        'Si son iguales, el boton se desactiva.
                        caja.enabled = False

                    End If
                End If
            Next

            If Aciertos Then

            Else
                Errores = Errores + 1
            End If

            TXT_Errores.Text = Errores

            If Errores < 7 Then
                PictureBox1.Image = ImageList1.Images(Errores)
            ElseIf Errores >= 6 Then
                MsgBox("Perdiste :( ")
                ReInicio()
            End If
            Ganador()
        End If
    End Sub
    Sub ReInicio()
        Dim Aleatorio = New Random()
        Dim N As Integer
        Dim i As Integer
        i = 9

        N = Aleatorio.Next(0, ListaDePalabras.Items.Count)
        ListaDePalabras.SelectedIndex = N
        'Este For Each recorre todos los controles dentro del formulario.
        For Each caja In Controls
            'Si CAJA es un TextBox 
            If TypeOf caja Is TextBox Then
                'Le resta 1 a la variable I y empieza igual a la longitud de la palabra (8 letras)
                i = i - 1
                'Pone una letra de la palabra seleccionada en el TextBox
                'Mid(cadena, posicion, cantidad) => Extrae una letra de la palabra en la posicion I
                caja.Text = Mid(ListaDePalabras.SelectedItem, i, 1)
                'Cambia el color del texto del TextBox a blanco.
                caja.forecolor = Color.White
                'En el caso en el que el TextBox este desactivado, lo activa.
                caja.Enabled = True
            End If
            'Si CAJA es un Boton
            If TypeOf caja Is Button Then
                'En el caso en el que el Boton este desactivado, lo activa.
                caja.enabled = True
            End If
        Next

        TXT_Errores.Text = 0
        Errores = 0
        PictureBox1.Image = ImageList1.Images(0)
        Jugando = True
        LetrasUsadas.Clear()
    End Sub
    Sub Ganador()
        Dim a As Integer
        'Este For Each recorre todos los controles dentro del formulario.
        For Each caja In Controls
            'Verifica que el control CAJA sea un TextBox.
            If TypeOf caja Is TextBox Then
                'Verifica que el Tag del TextBox sea 1 (TextBox de las letras que se deben adivinar, el tag hace que se diferencien entre los otros elementos)
                If caja.tag = 1 Then
                    'Comprueba que el color del texto de la caja sea negro
                    If caja.Forecolor = Color.Black Then
                        'Le suma 1 al contador de letras descubiertas.
                        a = a + 1
                    End If
                End If
            End If
        Next
        'Si a llega a 8, quiere decir que se descubrio toda la palabra.
        If a = 8 Then
            MsgBox("Felicitaciones Ganaste!! :)")
            AC = AC + 1
            TXT_Aciertos.Text = AC
            ReInicio()
        End If

    End Sub
    '-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    '-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Letras(e.KeyCode.ToString())
        'KeyCode representa la letra presionada
        '.ToString convierte el codigo de tecla en una cadena de texto.
    End Sub
    Private Sub btn_iniciarJuego_Click(sender As Object, e As EventArgs) Handles btn_iniciarJuego.Click
        ReInicio()
    End Sub
    Private Sub Teclado(sender As Object, e As EventArgs) Handles Button1.Click, Button2.Click, Button3.Click, Button4.Click, Button5.Click, Button6.Click, Button7.Click, Button8.Click,
        Button9.Click, Button10.Click,
        Button11.Click, Button12.Click, Button13.Click, Button14.Click, Button15.Click,
        Button16.Click, Button17.Click, Button18.Click, Button19.Click, Button20.Click,
        Button21.Click, Button22.Click, Button23.Click, Button24.Click, Button25.Click,
        Button26.Click

        Letras(sender.Text) 'Accede al Sub Letras en la posicion A
        'Sender => activa el evento, por ejemplo un boton con la letra A.
        'Sender.Text => extrae el texto del boton que activo el evento, por ejemplo A

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AC = 0
        Errores = 0
        Jugando = False
    End Sub

    Private Sub btn_Reiniciar_Click(sender As Object, e As EventArgs) Handles btn_Reiniciar.Click
        ReInicio()
        AC = 0
        TXT_Aciertos.Text = 0
    End Sub


End Class
