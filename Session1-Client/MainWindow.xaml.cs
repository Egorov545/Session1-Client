using System.Windows;
using System.Windows.Controls;
using Session1_Client.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Session1_Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Agent> _allAgents;
        private List<Client> _allClients;

        public MainWindow()
        {
            InitializeComponent();            
            LoadAgents();
        }

        private void miExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void miInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик Егоров Константин Павлович\nГруппа ИСП-41", "Справка");
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTab = TabControl.SelectedItem as TabItem;

            if (selectedTab != null)
            {
                switch (selectedTab.Header.ToString())
                {
                    case "Agent":
                        lbFilter.Content = "Фильтр Агентов по фамилии";
                        tbFilter.Text = "";
                        LoadAgents();
                        break;
                    case "Client":
                        lbFilter.Content = "Фильтр Клиентов (фамилия, телефон, email)";
                        tbFilter.Text = "";
                        LoadClients();
                        break;
                }
            }
        }

        private void LoadAgents()
        {
            try
            {
                _allAgents = APIMethod.Get<List<Agent>>("/api/Agents");
                AgentsGrid.ItemsSource = _allAgents;
            }
            catch
            {
                MessageBox.Show("Не удалось загрузить список агентов", "Ошибка");
            }
        }

        private void LoadClients()
        {
            try
            {
                _allClients = APIMethod.Get<List<Client>>("/api/Clients");
                ClientsGrid.ItemsSource = _allClients;
            }
            catch
            {
                MessageBox.Show("Не удалось загрузить список клиентов", "Ошибка");
            }
        }

        private void TbFilter_TextChanged(object sender, TextChangedEventArgs e)
        {            
            var selectedTab = TabControl.SelectedItem as TabItem;
            if (selectedTab == null) return;

            string filterText = tbFilter.Text.ToLower().Trim();

            switch (selectedTab.Header.ToString())
            {
                case "Agent":
                    FilterAgents(filterText);
                    break;
                case "Client":
                    FilterClients(filterText);
                    break;
            }
        }

        private void FilterAgents(string filterText)
        {
            if (_allAgents == null) return;

            if (string.IsNullOrEmpty(filterText))
            {
                AgentsGrid.ItemsSource = _allAgents;
            }
            else
            {
                var filteredAgents = _allAgents.Where(a =>
                    a.LastName != null && a.LastName.ToLower().Contains(filterText)
                ).ToList();

                AgentsGrid.ItemsSource = filteredAgents;
            }
        }

        private void FilterClients(string filterText)
        {
            if (_allClients == null) return;

            if (string.IsNullOrEmpty(filterText))
            {
                ClientsGrid.ItemsSource = _allClients;
            }
            else
            {
                var filteredClients = _allClients.Where(c =>
                    (c.LastName != null && c.LastName.ToLower().Contains(filterText)) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(filterText)) ||
                    (c.Email != null && c.Email.ToLower().Contains(filterText))
                ).ToList();

                ClientsGrid.ItemsSource = filteredClients;
            }
        }
    }
}