using System;
using System.Data;

namespace HospitalSystemADO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   نظام إدارة المشفى - ADO.NET + SQL   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1.  إضافة طبيب");
                Console.WriteLine("2.  حذف طبيب");
                Console.WriteLine("3.  إضافة مريض");
                Console.WriteLine("4.  قبول مريض في العيادة الخارجية");
                Console.WriteLine("5.  إضافة معالجة");
                Console.WriteLine("6.  تخريج مريض");
                Console.WriteLine("7.  تثبيت طبيب متدرب");
                Console.WriteLine("8.  عرض معالجات مريض");
                Console.WriteLine("9.  المرضى المعالجون خلال فترة");
                Console.WriteLine("10. عدد الأطباء المقيمين");
                Console.WriteLine("11. عدد المرضى في قسم خلال فترة");
                Console.WriteLine("12. عرض جميع الأطباء");
                Console.WriteLine("13. عرض جميع المرضى");
                Console.WriteLine("0.  خروج");
                Console.Write("\nاختر: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddDoctor(); break;
                        case "2": DeleteDoctor(); break;
                        case "3": AddPatient(); break;
                        case "4": AdmitOutpatient(); break;
                        case "5": AddTreatment(); break;
                        case "6": DischargePatient(); break;
                        case "7": PromoteTrainee(); break;
                        case "8": ShowPatientTreatments(); break;
                        case "9": ShowPatientsByPeriod(); break;
                        case "10": CountResidents(); break;
                        case "11": CountPatientsByDept(); break;
                        case "12": ShowAllDoctors(); break;
                        case "13": ShowAllPatients(); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("اختيار غير صحيح."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"خطأ: {ex.Message}");
                }

                if (running && choice != "0") Pause();
            }
        }

        static void AddDoctor()
        {
            Console.WriteLine("-- إضافة طبيب --");
            Console.Write("الاسم: "); string name = Console.ReadLine();
            Console.Write("العنوان: "); string address = Console.ReadLine();
            Console.Write("تاريخ الميلاد (yyyy-MM-dd): "); DateTime dob = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("النوع: 1-مثبت  2-متدرب  3-متعاقد");
            string type = Console.ReadLine();

            int newId = 0;
            if (type == "1")
            {
                Console.Write("الراتب الأساسي: "); double salary = double.Parse(Console.ReadLine());
                Console.Write("تاريخ التعيين (yyyy-MM-dd): "); DateTime hired = DateTime.Parse(Console.ReadLine());
                newId = DBHelper.AddPermanentDoctor(name, address, dob, salary, hired);
            }
            else if (type == "2")
            {
                Console.Write("راتب المثبت المرجعي: "); double baseSalary = double.Parse(Console.ReadLine());
                Console.Write("تاريخ بداية التدريب (yyyy-MM-dd): "); DateTime start = DateTime.Parse(Console.ReadLine());
                newId = DBHelper.AddTraineeDoctor(name, address, dob, baseSalary, start);
            }
            else if (type == "3")
            {
                newId = DBHelper.AddContractDoctor(name, address, dob);
            }

            Console.WriteLine($"تمت إضافة الطبيب برقم: {newId}");
        }

        static void DeleteDoctor()
        {
            Console.Write("رقم الطبيب: "); int id = int.Parse(Console.ReadLine());
            DBHelper.DeleteDoctor(id);
            Console.WriteLine("تم حذف الطبيب.");
        }

        static void AddPatient()
        {
            Console.WriteLine("-- إضافة مريض --");
            Console.Write("الاسم: "); string name = Console.ReadLine();
            Console.Write("العنوان: "); string address = Console.ReadLine();
            Console.Write("تاريخ الميلاد (yyyy-MM-dd): "); DateTime dob = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("النوع: 1-داخلي  2-خارجي");
            string type = Console.ReadLine();

            int newId = type == "1"
                ? DBHelper.AddInPatient(name, address, dob)
                : DBHelper.AddOutPatient(name, address, dob);

            Console.WriteLine($"تمت إضافة المريض برقم: {newId}");
        }

        static void AdmitOutpatient()
        {
            Console.Write("رقم المريض: "); int pid = int.Parse(Console.ReadLine());
            Console.Write("رقم العيادة: "); int cid = int.Parse(Console.ReadLine());
            Console.Write("رقم الطبيب: "); int did = int.Parse(Console.ReadLine());
            DBHelper.AdmitOutPatient(pid, cid, did);
            Console.WriteLine("تم قبول المريض في العيادة.");
        }

        static void AddTreatment()
        {
            Console.Write("رقم المريض: "); int pid = int.Parse(Console.ReadLine());
            Console.Write("الكلفة: "); double cost = double.Parse(Console.ReadLine());
            Console.WriteLine("نوع المعالجة: 1-داخلية  2-خارجية");
            string type = Console.ReadLine();

            if (type == "1")
            {
                Console.Write("رقم القسم: "); int dept = int.Parse(Console.ReadLine());
                Console.Write("رقم الطبيب المشرف: "); int did = int.Parse(Console.ReadLine());
                int tid = DBHelper.AddInternalTreatment(pid, cost, dept, did);
                Console.WriteLine($"تمت إضافة المعالجة الداخلية برقم: {tid}");
            }
            else
            {
                Console.Write("رقم العيادة: "); int clinic = int.Parse(Console.ReadLine());
                Console.Write("رقم الطبيب: "); int did = int.Parse(Console.ReadLine());
                int tid = DBHelper.AddExternalTreatment(pid, cost, clinic, did);
                Console.WriteLine($"تمت إضافة المعالجة الخارجية برقم: {tid}");
            }
        }

        static void DischargePatient()
        {
            Console.Write("رقم المريض: "); int pid = int.Parse(Console.ReadLine());
            DBHelper.DischargePatient(pid);
            Console.WriteLine("تم تخريج المريض.");
        }

        static void PromoteTrainee()
        {
            Console.Write("رقم الطبيب المتدرب: "); int id = int.Parse(Console.ReadLine());
            Console.Write("الراتب الجديد كمثبت: "); double salary = double.Parse(Console.ReadLine());
            DBHelper.PromoteTrainee(id, salary);
            Console.WriteLine("تم تثبيت الطبيب بنجاح.");
        }

        static void ShowPatientTreatments()
        {
            Console.Write("رقم المريض: "); int pid = int.Parse(Console.ReadLine());
            DataTable dt = DBHelper.GetPatientTreatments(pid);
            Console.WriteLine($"=== معالجات المريض {pid} ===");
            PrintTable(dt);
        }

        static void ShowPatientsByPeriod()
        {
            Console.Write("من تاريخ (yyyy-MM-dd): "); DateTime from = DateTime.Parse(Console.ReadLine());
            Console.Write("إلى تاريخ (yyyy-MM-dd): "); DateTime to = DateTime.Parse(Console.ReadLine());
            DataTable dt = DBHelper.GetPatientsByPeriod(from, to);
            Console.WriteLine("=== المرضى المعالجون ===");
            PrintTable(dt);
        }

        static void CountResidents()
        {
            int count = DBHelper.CountResidentDoctors();
            Console.WriteLine($"عدد الأطباء المقيمين (المتدربين): {count}");
        }

        static void CountPatientsByDept()
        {
            Console.Write("رقم القسم: "); int dept = int.Parse(Console.ReadLine());
            Console.Write("من تاريخ (yyyy-MM-dd): "); DateTime from = DateTime.Parse(Console.ReadLine());
            Console.Write("إلى تاريخ (yyyy-MM-dd): "); DateTime to = DateTime.Parse(Console.ReadLine());
            int count = DBHelper.CountPatientsByDept(dept, from, to);
            Console.WriteLine($"عدد المرضى في القسم {dept}: {count}");
        }

        static void ShowAllDoctors()
        {
            DataTable dt = DBHelper.GetAllDoctors();
            Console.WriteLine("=== قائمة الأطباء ===");
            PrintTable(dt);
        }

        static void ShowAllPatients()
        {
            DataTable dt = DBHelper.GetAllPatients();
            Console.WriteLine("=== قائمة المرضى ===");
            PrintTable(dt);
        }

        static void PrintTable(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                Console.WriteLine("لا توجد نتائج.");
                return;
            }
            // طباعة أسماء الأعمدة
            foreach (DataColumn col in dt.Columns)
                Console.Write($"{col.ColumnName,-20}");
            Console.WriteLine();
            Console.WriteLine(new string('-', dt.Columns.Count * 20));
            // طباعة البيانات
            foreach (DataRow row in dt.Rows)
            {
                foreach (var item in row.ItemArray)
                    Console.Write($"{(item == DBNull.Value ? "---" : item.ToString()),-20}");
                Console.WriteLine();
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nاضغط أي مفتاح للمتابعة...");
            Console.ReadKey();
        }
    }
}
