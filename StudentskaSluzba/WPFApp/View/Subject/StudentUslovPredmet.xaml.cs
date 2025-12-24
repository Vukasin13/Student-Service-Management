using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace WPFApp.View
{
    public partial class StudentUslovPredmet : Window
    {
        public ObservableCollection<Student> Studenti { get; set; }
        private StudentController studentController;

        public StudentUslovPredmet(StudentController studentController, int id1, int id2, int mode)
        {
            InitializeComponent();
            DataContext = this;
            this.studentController = studentController;
            if(mode == 0)
                Studenti = new ObservableCollection<Student>(studentController.GetAllStKojiSlusajuObaPredmeta(id1, id2));
            if(mode == 1)
                Studenti = new ObservableCollection<Student>(studentController.GetAllStKojiSlusajuJedanAliNeIDrugiPredmet(id1, id2));

        }
    }
}
