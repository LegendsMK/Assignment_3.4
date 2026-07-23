using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Assignment_3._4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        
            //Initialize the list
            BindingList<Coffee> coffeeList = new BindingList<Coffee>();

            //Populate the list
            coffeeList.Add(new Coffee("Americano", 3.50, "Large", "Dark", "Black"));
            coffeeList.Add(new Coffee("Espresso", 4.00, "Small", "Dark", "With Milk"));
            coffeeList.Add(new Coffee("Cafecito", 2.50, "Very Small", "Dark", "With Milk"));

            //Bind the list to the DataGridView
            dataGridView1.DataSource = coffeeList;
        }
    }
}
