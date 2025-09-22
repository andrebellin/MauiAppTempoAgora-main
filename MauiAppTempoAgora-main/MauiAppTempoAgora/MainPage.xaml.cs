using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System.Net.Http; // <- necessário para HttpRequestException

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = $"Latitude: {t.lat} \n" +
                                                $"Longitude: {t.lon} \n" +
                                                $"Nascer do Sol: {t.sunrise} \n" +
                                                $"Por do Sol: {t.sunset} \n" +
                                                $"Temperatura Máxima: {t.temp_max} \n" +
                                                $"Temperatura Mínima: {t.temp_min} \n" +
                                                $"Velocidade do Vento: {t.speed} \n" +
                                                $"Visibilidade: {t.visibility} \n" +
                                                $"Descrição do Clima: {t.description} \n";

                        lbl_res.Text = dados_previsao;
                    }
                    else
                    {
                        lbl_res.Text = "Sem dados de Previsão";
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }
            }
            catch (HttpRequestException)
            {
                await DisplayAlert("Sem conexão",
                    "Você precisa estar conectado à internet para usar o app.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }
}
