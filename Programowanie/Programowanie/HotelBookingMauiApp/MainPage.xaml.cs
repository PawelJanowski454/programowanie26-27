
/*
Zadanie – Rezerwacja pokoju hotelowego
Napisz aplikację w .NET MAUI, która pozwala przygotować prostą rezerwację pokoju hotelowego.

Użytkownik powinien podać następujące informacje:
- Imię i nazwisko – Entry,
- Adres e-mail – Entry,
- Data przyjazdu – DatePicker,
- Liczba nocy – Stepper (od 1 do 14),
- Liczba osób – Stepper (od 1 do 4),
- Rodzaj pokoju – Picker:
  - Pokój jednoosobowy – 200 zł / noc,
  - Pokój dwuosobowy – 300 zł / noc,
  - Apartament – 500 zł / noc,
- Śniadanie – Switch – dodatkowo 40 zł za osobę za każdą noc,
- Miejsce parkingowe – CheckBox – dodatkowo 30 zł za każdą noc,
- przycisk Oblicz koszt – Button,
- Label wyświetlający podsumowanie rezerwacji.

Aktualna liczba nocy oraz liczba osób powinna być wyświetlana obok odpowiednich kontrolek Stepper. Wykorzystaj do tego binding, tak aby wartości zmieniały się automatycznie.
Po naciśnięciu przycisku Oblicz koszt aplikacja powinna obliczyć całkowity koszt pobytu.

Przykład:
Imię i nazwisko: Jan Kowalskio
Data przyjazdu: 15.10.2026
Liczba nocy: 3
Liczba osób: 2
Pokój: Pokój dwuosobowy
Śniadanie: TAK
Parking: TAK
Koszt pokoju: 3 × 300 zł = 900 zł
Śniadanie: 3 × 2 × 40 zł = 240 zł
Parking: 3 × 30 zł = 90 zł
Łącznie: 1230 zł
W podsumowaniu wyświetl imię i nazwisko klienta, datę przyjazdu, wybrany rodzaj pokoju, liczbę nocy, liczbę osób oraz całkowity koszt rezerwacji.

Dodatkowe wymagania:
- użytkownik nie może wybrać daty przyjazdu wcześniejszej niż dzisiejsza,
- przed wykonaniem obliczeń sprawdź, czy użytkownik podał imię i nazwisko oraz wybrał rodzaj pokoju,
- jeśli dane są niepoprawne lub niekompletne, wyświetl odpowiedni komunikat.
ab
Dla chętnych: dodaj Slider pozwalający ustawić rabat od 0% do 20%. Aktualna wartość rabatu powinna być wyświetlana za pomocą Label i bindingu. Rabat należy uwzględnić w końcowej cenie rezerwacji.

*/

namespace HotelBookingMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        DatePickerPrzyjazd.MinimumDate = DateTime.Today;

        PickerPokoj.Items.Add("Pokój jednoosobowy");
        PickerPokoj.Items.Add("Pokój dwuosobowy");
        PickerPokoj.Items.Add("Apartament");
    }

    private void OnObliczKlik(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntryImie.Text))
        {
            LabelPodsumowanie.Text = "Podaj imię i nazwisko.";
            return;
        }

        if (PickerPokoj.SelectedIndex == -1)
        {
            LabelPodsumowanie.Text = "Wybierz rodzaj pokoju.";
            return;
        }

        int noce = (int)StepperNoce.Value;
        int osoby = (int)StepperOsoby.Value;

        int cenaPokoju = 0;
        if (PickerPokoj.SelectedIndex == 0)
        {
            cenaPokoju = 200;
        }
        else if (PickerPokoj.SelectedIndex == 1)
        {
            cenaPokoju = 300;
        }
        else
        {
            cenaPokoju = 500;
        }

        int kosztPokoju = noce * cenaPokoju;

        int kosztSniadania = 0;
        if (SwitchSniadanie.IsToggled)
        {
            kosztSniadania = noce * osoby * 40;
        }

        int kosztParkingu = 0;
        if (CheckBoxParking.IsChecked)
        {
            kosztParkingu = noce * 30;
        }

        int razem = kosztPokoju + kosztSniadania + kosztParkingu;

        string pokoj = PickerPokoj.Items[PickerPokoj.SelectedIndex];
        string data = DatePickerPrzyjazd.Date.ToString("dd.MM.yyyy");

        LabelPodsumowanie.Text = "Klient: " + EntryImie.Text + "\n" +
                         "E-mail: " + EntryEmail.Text + "\n" +
                         "Data przyjazdu: " + data + "\n" +
                         "Pokój: " + pokoj + "\n" +
                         "Liczba nocy: " + noce + "\n" +
                         "Liczba osób: " + osoby + "\n" +
                         "Koszt pokoju: " + kosztPokoju + " zł\n" +
                         "Śniadanie: " + kosztSniadania + " zł\n" +
                         "Parking: " + kosztParkingu + " zł\n" +
                         "Łącznie: " + razem + " zł";
    }
}