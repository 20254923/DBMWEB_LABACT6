using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        string connStr = "server=localhost;user=root;database=ClinicDB;port=1108;";
        MySqlConnection conn = new MySqlConnection(connStr);

        try
        {
            conn.Open();
            Console.WriteLine("Connected!");

            while (true)
            {
                Console.WriteLine("\n1.Insert Doctor");
                Console.WriteLine("2.Insert Medicine");
                Console.WriteLine("3.Create Prescription");
                Console.WriteLine("4.View Prescriptions");
                Console.WriteLine("5.Exit");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("First Name: ");
                    string fn = Console.ReadLine();

                    Console.Write("Last Name: ");
                    string ln = Console.ReadLine();

                    Console.Write("Specialty: ");
                    string sp = Console.ReadLine();

                    string sql = "INSERT INTO Doctor (FirstName, LastName, Specialty) VALUES (@a,@b,@c)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@a", fn);
                    cmd.Parameters.AddWithValue("@b", ln);
                    cmd.Parameters.AddWithValue("@c", sp);
                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Doctor added");
                }

                else if (choice == "2")
                {
                    Console.Write("Medicine Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Dosage: ");
                    string dose = Console.ReadLine();

                    Console.Write("Price: ");
                    string price = Console.ReadLine();

                    string sql = "INSERT INTO Medicine (MedicineName, Dosage, Price) VALUES (@a,@b,@c)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@a", name);
                    cmd.Parameters.AddWithValue("@b", dose);
                    cmd.Parameters.AddWithValue("@c", price);
                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Medicine added");
                }

                else if (choice == "3")
                {
                    Console.Write("DoctorID: ");
                    string d = Console.ReadLine();

                    Console.Write("MedicineID: ");
                    string m = Console.ReadLine();

                    Console.Write("Patient Name: ");
                    string p = Console.ReadLine();

                    string sql = "INSERT INTO Prescription (DoctorID, MedicineID, PatientName, PrescriptionDate) VALUES (@a,@b,@c,NOW())";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@a", d);
                    cmd.Parameters.AddWithValue("@b", m);
                    cmd.Parameters.AddWithValue("@c", p);
                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Prescription added");
                }

                else if (choice == "4")
                {
                    string sql = "SELECT p.PrescriptionID, p.PatientName, d.LastName, m.MedicineName " +
                                 "FROM Prescription p " +
                                 "JOIN Doctor d ON p.DoctorID=d.DoctorID " +
                                 "JOIN Medicine m ON p.MedicineID=m.MedicineID";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine("\n--- LIST ---");
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            reader["PrescriptionID"] + " | " +
                            reader["PatientName"] + " | " +
                            reader["LastName"] + " | " +
                            reader["MedicineName"]
                        );
                    }

                    reader.Close();
                }

                else if (choice == "5")
                {
                    conn.Close();
                    Console.WriteLine("Exit");
                    break;
                }

                else
                {
                    Console.WriteLine("Invalid");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Syntax Error: " + e.Message);
        }
    }
}