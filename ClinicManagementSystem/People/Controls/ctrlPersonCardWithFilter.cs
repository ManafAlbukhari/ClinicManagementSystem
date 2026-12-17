using BusinessLayer;
using ClinicManagementSystem.Patients;
using ClinicManagementSystem.Patients.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.People
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        private int _PersonID = -1;
        public int PersonID
        {
            get
            {
                return ctrlPersonCard1.PersonID;
            }
        }

        private clsPerson _Person;
        public clsPerson SelectedPersonInfo
        {
            get
            {
                return ctrlPersonCard1.SelectedPersonInfo;
            }
        }

        private bool _FilterEnbaled = true;
        public bool FilterEnbaled
        {
            set
            {
                _FilterEnbaled = value;
                gbFilter.Enabled = _FilterEnbaled;
            }

            get
            {
                return _FilterEnbaled;
            }
        }
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbPeople.SelectedValue = PersonID;
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        private void _LoadAllPeopleInComboBox()
        {
            DataTable dtPeople = clsPerson.GetAllPeople();

            DataRow Row = dtPeople.NewRow();

            Row["PersonID"] = 0;
            Row["FullName"] = "--Select Person--";
            Row["DateOfBirth"] = DateTime.Now;
            Row["Gender"] = "";
            Row["Phone"] = "";
            Row["Email"] = "";
            Row["Address"] = "";
            Row["Nationality"] = "";
            Row["ImagePath"] = "";

            dtPeople.Rows.InsertAt(Row, 0);

            cbPeople.DataSource = dtPeople;
            cbPeople.DisplayMember = "FullName";
            cbPeople.ValueMember = "PersonID";
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            _LoadAllPeopleInComboBox();
        }

        private void cbPeople_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
            int PersonID = (int)cbPeople.SelectedValue;

            if (PersonID == 0)
                return;

            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.DataBack += Frm_DataBack;
            frm.ShowDialog();

            _LoadAllPeopleInComboBox();

            if(PersonID != -1)
                cbPeople.SelectedValue = PersonID;

        }

        private void Frm_DataBack(object sender, int PersonID)
        {
            ctrlPersonCard1.LoadPersonInfo(PersonID);

        }

    }
}
