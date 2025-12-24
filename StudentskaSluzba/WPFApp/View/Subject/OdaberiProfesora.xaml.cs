using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using StudentskaSluzba.Model;
using System.Collections.Generic;
using System.Linq;
using WPFApp.DTO;
using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;

namespace WPFApp.View
{
    public partial class OdaberiProfesora : Window
    {
        
        public Profesor IzabraniProfesor { get; set; }
        private AddressController addressController;
        public OdaberiProfesora(AddressController addressController)
        {
            InitializeComponent();
            this.addressController = addressController;
            LoadProfesori();
            
        }

        private void LoadProfesori()
        {
            ProfesoriDAO dao = new ProfesoriDAO();
            List<Profesor> profesori = dao.GetAllProfessors();

            List<ProfesorDTO> dtoLista = new();
            foreach (var p in profesori)
            {
                var dto = new ProfesorDTO(addressController);
                dto.FromProfesor(p);
                dtoLista.Add(dto);
            }

            ProfesorList.ItemsSource = dtoLista;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (ProfesorList.SelectedItem is ProfesorDTO profesorDto)
            {
                IzabraniProfesor = profesorDto.ToProfesor();
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Morate izabrati profesora.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    // Pomoćna ekstenzija ako treba da dodamo FullName
    public static class ProfesorDTOExtensions
    {
        public static string FullName(this ProfesorDTO p) => p.Ime + " " + p.Prezime;
    }
}
