using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueuingSystem
{
    public partial class Form1 : Form
    {
        public int num_delays_required = 1000;
        public int Queue_size = 32000;

        public int next_event_type;
        public int num_custs_delayed;
        public int num_in_q;
        public int server_status;

        public double area_num_in_q;
        public double area_server_status;
        public double total_of_delays;

        public double mean_interarrival = 1;
        public double mean_service = 0.5;
        public double sim_time;
        public double time_last_event;

        public double[] time_arrival;
        public double[] time_next_event;

        Random random = new Random(10000);
        public Form1()
        {
            InitializeComponent();

            time_arrival = new double[Queue_size];
            time_next_event = new double[3];
        }

        public void Run()
        {
            initialize();

            while (num_custs_delayed < num_delays_required)
            {
                timing();
                update_time_avg_stats();

                if (next_event_type == 1)
                    arrive();
                else
                    depart();

                time_last_event = sim_time;
            }

            // نحسب النتائج هنا مباشرة
            double avgDelay = total_of_delays / num_custs_delayed;
            double avgQueue = area_num_in_q / sim_time;
            double utilization = area_server_status / sim_time;

            MessageBox.Show(
                "Total Customers = " + num_custs_delayed + "\n" +
                "Average Delay = " + avgDelay.ToString("F2") + "\n" +
                "Average Queue = " + avgQueue.ToString("F2") + "\n" +
                "Utilization = " + utilization.ToString("F2")
            );
        }

        public void initialize()
        {
            sim_time = 0;
            server_status = 0;
            num_in_q = 0;
            time_last_event = 0;

            num_custs_delayed = 0;
            total_of_delays = 0;
            area_num_in_q = 0;
            area_server_status = 0;

            time_next_event[1] = sim_time + expon(mean_interarrival);
            time_next_event[2] = double.MaxValue;
        }

        public void Step()
        {
            timing();

            update_time_avg_stats();

            if (next_event_type == 1)
                arrive();
            else
                depart();

            time_last_event = sim_time;
        }
        void timing()
        {
            if (time_next_event[1] < time_next_event[2])
                next_event_type = 1;
            else
                next_event_type = 2;

            sim_time = time_next_event[next_event_type];
        }

        void update_time_avg_stats()
        {
            double lag = sim_time - time_last_event;

            area_num_in_q += num_in_q * lag;
            area_server_status += server_status * lag;
        }

        void arrive()
        {
            time_next_event[1] = sim_time + expon(mean_interarrival);

            if (server_status == 1)
            {
                num_in_q++;
                time_arrival[num_in_q] = sim_time;
            }
            else
            {
                num_custs_delayed++;
                server_status = 1;
                time_next_event[2] = sim_time + expon(mean_service);
            }
        }

        void depart()
        {
            if (num_in_q == 0)
            {
                server_status = 0;
                time_next_event[2] = double.MaxValue;
            }
            else
            {
                double delay = sim_time - time_arrival[1];
                total_of_delays += delay;

                num_custs_delayed++;
                num_in_q--;

                time_next_event[2] = sim_time + expon(mean_service);

                for (int i = 1; i <= num_in_q; i++)
                {
                    time_arrival[i] = time_arrival[i + 1];
                }
            }
        }

       
        void UpdateUI()
        {
            textBox4.Text = sim_time.ToString("F2");

            textBox5.Text = server_status.ToString();
            textBox2.Text = num_in_q.ToString();
            textBox3.Text = time_last_event.ToString("F2");

            textBox6.Text = time_next_event[1].ToString("F2");
            textBox7.Text = time_next_event[2].ToString("F2");

            textBox8.Text = num_custs_delayed.ToString();
            textBox9.Text = total_of_delays.ToString("F2");
            textBox10.Text = area_num_in_q.ToString("F2");
            textBox11.Text = area_server_status.ToString("F2");

            textBox13.Text = string.Join(",", time_arrival.Take(num_in_q));
        }
        double expon(double mean)
        {
            return -mean * Math.Log(random.NextDouble());
        }
      

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
            initialize();
            UpdateUI();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Step();
            Log("Time = " + sim_time.ToString("F2"));

            if (next_event_type == 1)
                Log("Event: Arrival");
            else
                Log("Event: Departure");

            UpdateUI();

        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            initialize();
            textBox12.Clear(); 
            UpdateUI();
        }
    }
}
