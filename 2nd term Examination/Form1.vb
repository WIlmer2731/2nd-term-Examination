Public Class Form1

    Private ArtworkTitles As New List(Of String)()
    Private ArtworkArtists As New List(Of String)()
    Private ArtworkPrices As New List(Of Double)()
    Private ArtworkCategories As New List(Of String)()


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboCategory.Items.AddRange({"Painting", "Sculpture", "Digital Art"})
    End Sub

    '
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If String.IsNullOrWhiteSpace(txtTitle.Text) OrElse
           String.IsNullOrWhiteSpace(txtArtist.Text) OrElse
           String.IsNullOrWhiteSpace(txtPrice.Text) OrElse
           cboCategory.SelectedIndex = -1 Then

            MessageBox.Show("Please fill in all fields before adding an artwork.", "Missing Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Dim price As Double
        If Not Double.TryParse(txtPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Please enter a valid, positive price.", "Invalid Price",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        ArtworkTitles.Add(txtTitle.Text)
        ArtworkArtists.Add(txtArtist.Text)
        ArtworkPrices.Add(price)
        ArtworkCategories.Add(cboCategory.SelectedItem.ToString())


        lstArtworks.Items.Add($"{txtTitle.Text} by {txtArtist.Text} - {cboCategory.SelectedItem} - ₱{price:N2}")


        txtTitle.Clear()
        txtArtist.Clear()
        txtPrice.Clear()
        cboCategory.SelectedIndex = -1
        txtTitle.Focus()
    End Sub


    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        If ArtworkTitles.Count = 0 Then
            lblResult.Text = "No artworks to analyze."
            Exit Sub
        End If

        Dim totalArtworks = ArtworkTitles.Count
        Dim averagePrice = ArtworkPrices.Average()
        Dim highestPrice = ArtworkPrices.Max()
        Dim lowestPrice = ArtworkPrices.Min()

        Dim highestIndex = ArtworkPrices.IndexOf(highestPrice)
        Dim lowestIndex = ArtworkPrices.IndexOf(lowestPrice)


        Dim categoryCount As New Dictionary(Of String, Integer)
        For Each category In ArtworkCategories
            If categoryCount.ContainsKey(category) Then
                categoryCount(category) += 1
            Else
                categoryCount(category) = 1
            End If
        Next


        lblResult.Text =
            $"Total Artworks: {totalArtworks}" & vbCrLf &
            $"Average Price: ₱{averagePrice:N2}" & vbCrLf &
            $"Highest Priced: {ArtworkTitles(highestIndex)} by {ArtworkArtists(highestIndex)}" & vbCrLf &
            $"Lowest Priced: {ArtworkTitles(lowestIndex)} by {ArtworkArtists(lowestIndex)}" & vbCrLf &
            $"Category Breakdown: {String.Join(", ", categoryCount.Select(Function(kv) $"{kv.Key}: {kv.Value}"))}"
    End Sub

End Class
