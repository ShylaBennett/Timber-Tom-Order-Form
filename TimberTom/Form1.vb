Imports System.Net.Security
'----------------------------------------------------------------------------
'Program Info
'----------------------------------------------------------------------------
'Program: Timber Tom's Hardware
'Date: 12/02/2024
'Author: Shyla Bennett
'Operation: This program allows you to order items from Timber Tom's Hardware.
'It will display the item number, item name, quantity, price, and total price.
'
'
'
'
'
'-----------------------------------------------------------------------------
'Change Log
'-----------------------------------------------------------------------------
'Date                         Programmer                      Change
'-----------------------------------------------------------------------------
'12/02/2024                  Shyla Bennett                   Initial Version
Public Class Form1
    'Declare global variables
    Dim arr_Nums() As Integer = {"100", "101", "200", "201", "203", "305", "306"}
    Dim arr_Items() As String = {"Wrench          ", "Pipe Wrench          ", "Rip saw          ", "Framing Hammer   ", "Framing square      ", "Solder (roll)          ", "Paste          "}
    Dim arr_Price() As Decimal = {"3.50", "5.75", "16.23", "32.50", "27.50", "6.34", "4.26"}
    Dim Total As Decimal
    Dim itemTotal As Decimal
    Dim quantityTotal As Decimal
    Const tax As Decimal = 0.15
    Dim taxTotal As Decimal
    Const Timber As String = "Timber Tom's Hardware"
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        'validate input
        Dim isValid As Boolean
        Dim quantityValid As Boolean
        For intCounter = 0 To arr_Nums.Count - 1

            If Not IsNumeric(txtItemNum.Text) Or txtItemNum.Text = "" Or txtItemNum.Text <> CStr(arr_Nums(intCounter)) Then
                isValid = False
            ElseIf Not IsNumeric(txtQuantity.Text) Or txtQuantity.Text = "" Then
                quantityValid = False
            Else
                itemTotal = arr_Price(intCounter)
                quantityTotal = itemTotal * txtQuantity.Text
                Total += quantityTotal
                isValid = True
                quantityValid = True
                lbxItems.Items.Add($"{arr_Nums(intCounter)}{vbTab}{arr_Items(intCounter)}{vbTab}{txtQuantity.Text}{vbTab}${arr_Price(intCounter):0.#0}{vbTab}${quantityTotal:0.#0}")
                Exit For
            End If
        Next

        'Display error message
        If isValid = False Then
            MsgBox("Enter a valid item and quantity number.")
        End If
        txtQuantity.Clear()
        txtItemNum.Clear()
        txtItemNum.Focus()

    End Sub

    Private Sub btnCompleteOrder_Click(sender As Object, e As EventArgs) Handles btnCompleteOrder.Click
        'Display list
        lbxReceipt.Items.Clear()
        lbxReceipt.Items.Add($"{Timber}")
        For intcounter = 0 To lbxItems.Items.Count - 1
            lbxReceipt.Items.Add(lbxItems.Items(intcounter))
        Next
        'calculate tax
        taxTotal = Total * tax

        'Display total
        lbxReceipt.Items.Add($"Tax:${taxTotal:0.#0}")
        lbxReceipt.Items.Add($"Total:${Total + taxTotal:0.#0}")
        lbxReceipt.Items.Add($"Order Date: {Now}")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        'Clear all fields
        txtItemNum.Clear()
        txtQuantity.Clear()
        lbxItems.Items.Clear()
        lbxReceipt.Items.Clear()
        txtItemNum.Focus()
        Total = 0
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        'Exit program
        Close()
    End Sub
End Class
