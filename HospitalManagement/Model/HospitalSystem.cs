using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
//--Developement Steps
//----------------------------------------------
//1.Create menu Driven - Display Menu()
//2.Register a patient- RegisterPatient()
//3.Display all patients- DisplayQueueStatus()
//4.process Next Patient - ProcessNextPaient()
//5.Add emergency patint - EmergencyCas()
//6.Exit

namespace HospitalManagement.Model
{
    public class HospitalSystem
    {
        //declare variable for stroing patient details
        static Queue patientQueue = new Queue();

        //entry point
        public static void Main(string[] args)
        {
            Console.WriteLine("Hospital Patient Management System");
            //call display menu
            while (true)
            {
                DisplayMenu();
                //get choice from the user
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RegisterPatient();
                        break;
                    case "2":
                        DisplayQueueStatus();
                        break;
                    case "3":
                        ProcessNextPatient();
                        break;
                    case "4":
                        EmergencyCase();
                        break;
                    case "5":
                        Console.WriteLine("Exiting system....");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.please try again");
                        break;
                        
                }
            }
        }

        #region display menu
        //1.display menu
        public static void DisplayMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Hospital Patient management Menu");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("1. Register a Patient");
            Console.WriteLine("2. Display all Patients");
            Console.WriteLine("3. Process Next Patient");
            Console.WriteLine("4. Emergency Case");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice (1-5): ");

        }
        #endregion
        #region Register Patient
        //2.Register a patient
        public static void RegisterPatient()
        {
            Console.WriteLine("Enter the Patient Name: ");
            string name = Console.ReadLine();

            //check Empty String
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid: Patient name shouldn't be Empty...!");
                return;
            }
            //if valid add to queue
            patientQueue.Enqueue(name);
            Console.WriteLine($"patient '{name}' added to queue."+$"Queue position: {patientQueue.Count}");

            Console.WriteLine();
            Console.WriteLine("press any key to Continue...");
            Console.ReadKey();

        }
        #endregion
        #region display all patients
        //3. Display all patients
        public static void DisplayQueueStatus()
        {
            //check queue is empty
            if( patientQueue.Count == 0)
            {
                Console.WriteLine("No Patient currently waiting.");
                return;
            }
            Console.WriteLine($"\nCurrent Queue {patientQueue.Count} patient:");
            Console.WriteLine("Next patient to be processed is: " + patientQueue.Peek());

            Console.WriteLine("\nFull Queue list:");
            int position = 1;
            foreach (string Patient in patientQueue)
            {
                Console.WriteLine($"{position++}.{Patient}");
            }
            Console.WriteLine();
            Console.WriteLine("press any key to continue...");
            Console.ReadKey();
        }
        #endregion

        #region process next patient
        //4 - Process Next Patient()
        public static void ProcessNextPatient()
        {
            if (patientQueue.Count == 0)
            {
                Console.WriteLine("No Patient currently waiting.");
                return;
            }
            //Get Next patient name
            string nextPatient = (string)patientQueue.Dequeue();
            Console.WriteLine($"Processing patient: {nextPatient}");
            Console.WriteLine($"{patientQueue.Count} patient remaining in queue.");

            Console.ReadKey();
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();

        }
        #endregion
        #region Emergency Case
        //5 - Emergency Case()
        public static void EmergencyCase()
        {
             // Get the emergency patient name
    Console.WriteLine("Enter the Patient Name: ");
    string name = Console.ReadLine();

    // Check for empty string
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Invalid: Patient name shouldn't be Empty...!");
        return;
    }

    // Add emergency patient to the queue
    Queue tempQueue = new Queue();
    tempQueue.Enqueue(name);

    // Add all existing patients from the main queue to the temporary queue
    int Emergencycounter = patientQueue.Count;
    for (int i = 0; i < Emergencycounter; i++)
    {
        tempQueue.Enqueue(patientQueue.Dequeue());
    }

    // Replace the old queue with the new one (emergency patient is now at the front)
    patientQueue = tempQueue;

    // Output the result
    Console.WriteLine($"Emergency patient '{name}' added to the front of the queue.");
    Console.WriteLine($"Queue position: {patientQueue.Count}");

    Console.WriteLine();
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();

        }
        #endregion

    }
}