using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;
using WPFApp.Localization;
namespace WPFApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public CultureInfo Culture { get; set; }
        public string lang { get; set; }
        public void ChangeLanguage(string lang)
        {
            this.lang = lang;
            Culture = CultureInfo.GetCultureInfo(lang);
            TranslationSource.Instance.CurrentCulture = new System.Globalization.CultureInfo(lang);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);
        }
        public CultureInfo GetCultureInfo()
        {
            if(lang == "sr-RS")
            {
                return new CultureInfo("sr-Latn-RS");
            }
            return Culture;
        }
    }

}
