using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Doctors.Controls
{
    public partial class ctrlDoctorCardWithFilter : UserControl
    {
        public int DoctorID
        {
            get
            {
                return ctrlDoctorCard1.DoctorID;
            }
        }

        public clsDoctor SelectedDoctorInfo
        {
            get
            {
                return ctrlDoctorCard1.SelectedDoctorInfo;
            }
        }

        public ctrlDoctorCardWithFilter()
        {
            InitializeComponent();
        }

        private void _FillDoctorsInComboBox()
        {
            DataTable dtDoctors = clsDoctor.GetAllDoctors();

            DataRow Row = dtDoctors.NewRow();
            Row["DoctorID"] = 0;
            Row["PersonID"] = 0;
            Row["FullName"] = "--Select Patient--";
            Row["DateOfBirth"] = DateTime.Now;
            Row["GenderCaption"] = "";
            Row["Phone"] = "";
            Row["Nationality"] = "";

            dtDoctors.Rows.InsertAt(Row, 0);

            cbDoctors.DataSource = dtDoctors;
            cbDoctors.DisplayMember = "FullName";
            cbDoctors.ValueMember = "DoctorID";
        }

        private void ctrlDoctorCardWithFilter_Load(object sender, EventArgs e)
        {
            _FillDoctorsInComboBox();
        }

        private void cbDoctors_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int DoctorID = (int)cbDoctors.SelectedValue;

            if (DoctorID == 0)
                return;

            ctrlDoctorCard1.LoadDoctorInfo(DoctorID);
        }
    }
}
