using System;
using System.Data;
using System.Data.SqlClient;

namespace HospitalSystemADO
{
    public static class DBHelper
    {
        // *** غيّر هذا الاتصال حسب إعدادات السيرفر لديك ***
        private static readonly string _connectionString =
            "Server=.;Database=HospitalDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // تنفيذ استعلام بدون نتيجة (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string storedProcedure, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(storedProcedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // تنفيذ استعلام مع نتيجة واحدة (Scalar)
        public static object ExecuteScalar(string storedProcedure, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(storedProcedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // تنفيذ استعلام مع DataTable
        public static DataTable ExecuteQuery(string storedProcedure, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(storedProcedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // تنفيذ استعلام نصي مع DataTable
        public static DataTable ExecuteQueryText(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.Text;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // إضافة طبيب مثبت
        public static int AddPermanentDoctor(string name, string address, DateTime dob, double salary, DateTime hireDate)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddPermanentDoctor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                cmd.Parameters.AddWithValue("@BaseSalary", salary);
                cmd.Parameters.AddWithValue("@HireDate", hireDate);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // إضافة طبيب متدرب
        public static int AddTraineeDoctor(string name, string address, DateTime dob, double baseSalary, DateTime trainingStart)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddTraineeDoctor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                cmd.Parameters.AddWithValue("@PermanentBaseSalary", baseSalary);
                cmd.Parameters.AddWithValue("@TrainingStart", trainingStart);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // إضافة طبيب متعاقد
        public static int AddContractDoctor(string name, string address, DateTime dob)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddContractDoctor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // حذف طبيب
        public static void DeleteDoctor(int doctorId)
        {
            ExecuteNonQuery("sp_DeleteDoctor", new SqlParameter("@DoctorId", doctorId));
        }

        // إضافة مريض داخلي
        public static int AddInPatient(string name, string address, DateTime dob)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddInPatient", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // إضافة مريض خارجي
        public static int AddOutPatient(string name, string address, DateTime dob)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddOutPatient", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // تخريج مريض
        public static void DischargePatient(int patientId)
        {
            ExecuteNonQuery("sp_DischargePatient", new SqlParameter("@PatientId", patientId));
        }

        // قبول مريض خارجي
        public static void AdmitOutPatient(int patientId, int clinicId, int doctorId)
        {
            ExecuteNonQuery("sp_AdmitOutPatient",
                new SqlParameter("@PatientId", patientId),
                new SqlParameter("@ClinicId", clinicId),
                new SqlParameter("@DoctorId", doctorId));
        }

        // إضافة معالجة داخلية
        public static int AddInternalTreatment(int patientId, double cost, int deptId, int doctorId)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddInternalTreatment", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", patientId);
                cmd.Parameters.AddWithValue("@Cost", cost);
                cmd.Parameters.AddWithValue("@DepartmentId", deptId);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // إضافة معالجة خارجية
        public static int AddExternalTreatment(int patientId, double cost, int clinicId, int doctorId)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddExternalTreatment", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", patientId);
                cmd.Parameters.AddWithValue("@Cost", cost);
                cmd.Parameters.AddWithValue("@ClinicId", clinicId);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // تثبيت طبيب متدرب
        public static void PromoteTrainee(int doctorId, double newSalary)
        {
            ExecuteNonQuery("sp_PromoteTrainee",
                new SqlParameter("@TraineeDoctorId", doctorId),
                new SqlParameter("@NewSalary", newSalary));
        }

        // عرض معالجات مريض
        public static DataTable GetPatientTreatments(int patientId)
        {
            return ExecuteQuery("sp_GetPatientTreatments", new SqlParameter("@PatientId", patientId));
        }

        // عرض المرضى خلال فترة
        public static DataTable GetPatientsByPeriod(DateTime from, DateTime to)
        {
            return ExecuteQuery("sp_GetPatientsByPeriod",
                new SqlParameter("@FromDate", from),
                new SqlParameter("@ToDate", to));
        }

        // عدد الأطباء المقيمين
        public static int CountResidentDoctors()
        {
            return (int)ExecuteScalar("sp_CountResidentDoctors");
        }

        // عدد المرضى في قسم خلال فترة
        public static int CountPatientsByDept(int deptId, DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_CountPatientsByDept", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DepartmentId", deptId);
                cmd.Parameters.AddWithValue("@FromDate", from);
                cmd.Parameters.AddWithValue("@ToDate", to);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // جلب كل الأطباء
        public static DataTable GetAllDoctors()
        {
            return ExecuteQueryText(@"
                SELECT d.DoctorId, d.Name, d.Address, d.DateOfBirth, d.DoctorType,
                       pd.BaseSalary, pd.HireDate,
                       td.PermanentBaseSalary, td.TrainingStart, td.TrainingEnd,
                       cd.TotalTreatmentCost
                FROM Doctors d
                LEFT JOIN PermanentDoctors pd ON d.DoctorId = pd.DoctorId
                LEFT JOIN TraineeDoctors td ON d.DoctorId = td.DoctorId
                LEFT JOIN ContractDoctors cd ON d.DoctorId = cd.DoctorId
                ORDER BY d.DoctorId");
        }

        // جلب كل المرضى
        public static DataTable GetAllPatients()
        {
            return ExecuteQueryText(@"
                SELECT p.PatientId, p.Name, p.Address, p.DateOfBirth, p.PatientType,
                       ip.IsDischarge, ip.DischargeDate,
                       op.IsAdmitted
                FROM Patients p
                LEFT JOIN InPatients ip ON p.PatientId = ip.PatientId
                LEFT JOIN OutPatients op ON p.PatientId = op.PatientId
                ORDER BY p.PatientId");
        }
    }
}
