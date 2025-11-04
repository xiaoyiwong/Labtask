using System;
using Microsoft.Maui.Controls;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    private readonly string[] triviaList =
    {
        "Oryx is the God-King of the Hive, ruler of the Taken, and master of the sword logic.",
        "Through the Darkness, Oryx could shape reality itself and create the Taken army.",
        "His throne world, the Dreadnaught, floats in Saturn’s rings as a fortress of the Deep.",
        "Oryx once slew his own Worm God to gain the power of the Tablets of Ruin.",
        "Only those who understand death as a weapon can challenge the Taken King."
};

    private readonly Random random = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnShowTriviaClicked(object sender, EventArgs e)
    {
        int index = random.Next(triviaList.Length);
        TriviaText.Text = triviaList[index];
    }
}