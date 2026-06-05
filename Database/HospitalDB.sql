-- =============================================
-- Hospital Management System - SQL Server Script
-- نظام إدارة المشفى - سكريبت قاعدة البيانات
-- =============================================

CREATE DATABASE HospitalDB;
GO

USE HospitalDB;
GO

-- ==================== جدول الأطباء ====================
CREATE TABLE Doctors (
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200),
    DateOfBirth DATE,
    DoctorType NVARCHAR(20) NOT NULL  -- 'Permanent', 'Trainee', 'Contract'
);

CREATE TABLE PermanentDoctors (
    DoctorId INT PRIMARY KEY FOREIGN KEY REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    BaseSalary FLOAT NOT NULL,
    HireDate DATE NOT NULL
);

CREATE TABLE TraineeDoctors (
    DoctorId INT PRIMARY KEY FOREIGN KEY REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    PermanentBaseSalary FLOAT NOT NULL,
    TrainingStart DATE NOT NULL,
    TrainingEnd DATE NULL
);

CREATE TABLE ContractDoctors (
    DoctorId INT PRIMARY KEY FOREIGN KEY REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    TotalTreatmentCost FLOAT NOT NULL DEFAULT 0
);

-- ==================== جدول المرضى ====================
CREATE TABLE Patients (
    PatientId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200),
    DateOfBirth DATE,
    PatientType NVARCHAR(20) NOT NULL  -- 'InPatient', 'OutPatient'
);

CREATE TABLE InPatients (
    PatientId INT PRIMARY KEY FOREIGN KEY REFERENCES Patients(PatientId) ON DELETE CASCADE,
    IsDischarge BIT NOT NULL DEFAULT 0,
    DischargeDate DATE NULL
);

CREATE TABLE OutPatients (
    PatientId INT PRIMARY KEY FOREIGN KEY REFERENCES Patients(PatientId) ON DELETE CASCADE,
    IsAdmitted BIT NOT NULL DEFAULT 0
);

-- ==================== جدول المعالجات ====================
CREATE TABLE Treatments (
    TreatmentId INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL FOREIGN KEY REFERENCES Patients(PatientId),
    TreatmentDate DATE NOT NULL DEFAULT GETDATE(),
    Cost FLOAT NOT NULL,
    TreatmentType NVARCHAR(20) NOT NULL  -- 'Internal', 'External'
);

CREATE TABLE InternalTreatments (
    TreatmentId INT PRIMARY KEY FOREIGN KEY REFERENCES Treatments(TreatmentId) ON DELETE CASCADE,
    DepartmentId INT NOT NULL,
    DischargeDate DATE NULL
);

-- أطباء المعالجة الداخلية (علاقة متعددة-لمتعددة)
CREATE TABLE TreatmentDoctors (
    TreatmentId INT FOREIGN KEY REFERENCES InternalTreatments(TreatmentId),
    DoctorId INT FOREIGN KEY REFERENCES Doctors(DoctorId),
    PRIMARY KEY (TreatmentId, DoctorId)
);

CREATE TABLE ExternalTreatments (
    TreatmentId INT PRIMARY KEY FOREIGN KEY REFERENCES Treatments(TreatmentId) ON DELETE CASCADE,
    ClinicId INT NOT NULL,
    DoctorId INT FOREIGN KEY REFERENCES Doctors(DoctorId),
    IsAdmitted BIT NOT NULL DEFAULT 0
);

GO

-- ==================== Stored Procedures ====================

-- إضافة طبيب مثبت
CREATE PROCEDURE sp_AddPermanentDoctor
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @DateOfBirth DATE,
    @BaseSalary FLOAT,
    @HireDate DATE
AS
BEGIN
    DECLARE @DoctorId INT;
    INSERT INTO Doctors (Name, Address, DateOfBirth, DoctorType)
    VALUES (@Name, @Address, @DateOfBirth, 'Permanent');
    SET @DoctorId = SCOPE_IDENTITY();
    INSERT INTO PermanentDoctors (DoctorId, BaseSalary, HireDate)
    VALUES (@DoctorId, @BaseSalary, @HireDate);
    SELECT @DoctorId AS NewDoctorId;
END
GO

-- إضافة طبيب متدرب
CREATE PROCEDURE sp_AddTraineeDoctor
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @DateOfBirth DATE,
    @PermanentBaseSalary FLOAT,
    @TrainingStart DATE
AS
BEGIN
    DECLARE @DoctorId INT;
    INSERT INTO Doctors (Name, Address, DateOfBirth, DoctorType)
    VALUES (@Name, @Address, @DateOfBirth, 'Trainee');
    SET @DoctorId = SCOPE_IDENTITY();
    INSERT INTO TraineeDoctors (DoctorId, PermanentBaseSalary, TrainingStart)
    VALUES (@DoctorId, @PermanentBaseSalary, @TrainingStart);
    SELECT @DoctorId AS NewDoctorId;
END
GO

-- إضافة طبيب متعاقد
CREATE PROCEDURE sp_AddContractDoctor
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @DateOfBirth DATE
AS
BEGIN
    DECLARE @DoctorId INT;
    INSERT INTO Doctors (Name, Address, DateOfBirth, DoctorType)
    VALUES (@Name, @Address, @DateOfBirth, 'Contract');
    SET @DoctorId = SCOPE_IDENTITY();
    INSERT INTO ContractDoctors (DoctorId, TotalTreatmentCost)
    VALUES (@DoctorId, 0);
    SELECT @DoctorId AS NewDoctorId;
END
GO

-- حذف طبيب
CREATE PROCEDURE sp_DeleteDoctor @DoctorId INT
AS
BEGIN
    DELETE FROM Doctors WHERE DoctorId = @DoctorId;
END
GO

-- إضافة مريض داخلي
CREATE PROCEDURE sp_AddInPatient
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @DateOfBirth DATE
AS
BEGIN
    DECLARE @PatientId INT;
    INSERT INTO Patients (Name, Address, DateOfBirth, PatientType)
    VALUES (@Name, @Address, @DateOfBirth, 'InPatient');
    SET @PatientId = SCOPE_IDENTITY();
    INSERT INTO InPatients (PatientId) VALUES (@PatientId);
    SELECT @PatientId AS NewPatientId;
END
GO

-- إضافة مريض خارجي
CREATE PROCEDURE sp_AddOutPatient
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @DateOfBirth DATE
AS
BEGIN
    DECLARE @PatientId INT;
    INSERT INTO Patients (Name, Address, DateOfBirth, PatientType)
    VALUES (@Name, @Address, @DateOfBirth, 'OutPatient');
    SET @PatientId = SCOPE_IDENTITY();
    INSERT INTO OutPatients (PatientId) VALUES (@PatientId);
    SELECT @PatientId AS NewPatientId;
END
GO

-- تخريج مريض
CREATE PROCEDURE sp_DischargePatient @PatientId INT
AS
BEGIN
    UPDATE InPatients SET IsDischarge = 1, DischargeDate = GETDATE() WHERE PatientId = @PatientId;
    UPDATE InternalTreatments SET DischargeDate = GETDATE()
    WHERE TreatmentId IN (SELECT TreatmentId FROM Treatments WHERE PatientId = @PatientId)
      AND DischargeDate IS NULL;
    SELECT @@ROWCOUNT AS AffectedRows;
END
GO

-- قبول مريض خارجي في العيادة
CREATE PROCEDURE sp_AdmitOutPatient
    @PatientId INT,
    @ClinicId INT,
    @DoctorId INT
AS
BEGIN
    UPDATE OutPatients SET IsAdmitted = 1 WHERE PatientId = @PatientId;
    INSERT INTO Treatments (PatientId, TreatmentDate, Cost, TreatmentType)
    VALUES (@PatientId, GETDATE(), 0, 'External');
    DECLARE @TreatmentId INT = SCOPE_IDENTITY();
    INSERT INTO ExternalTreatments (TreatmentId, ClinicId, DoctorId, IsAdmitted)
    VALUES (@TreatmentId, @ClinicId, @DoctorId, 1);
END
GO

-- إضافة معالجة داخلية
CREATE PROCEDURE sp_AddInternalTreatment
    @PatientId INT,
    @Cost FLOAT,
    @DepartmentId INT,
    @DoctorId INT
AS
BEGIN
    INSERT INTO Treatments (PatientId, TreatmentDate, Cost, TreatmentType)
    VALUES (@PatientId, GETDATE(), @Cost, 'Internal');
    DECLARE @TreatmentId INT = SCOPE_IDENTITY();
    INSERT INTO InternalTreatments (TreatmentId, DepartmentId) VALUES (@TreatmentId, @DepartmentId);
    INSERT INTO TreatmentDoctors (TreatmentId, DoctorId) VALUES (@TreatmentId, @DoctorId);
    -- تحديث تكلفة الطبيب المتعاقد
    UPDATE ContractDoctors SET TotalTreatmentCost = TotalTreatmentCost + @Cost WHERE DoctorId = @DoctorId;
    SELECT @TreatmentId AS NewTreatmentId;
END
GO

-- إضافة معالجة خارجية
CREATE PROCEDURE sp_AddExternalTreatment
    @PatientId INT,
    @Cost FLOAT,
    @ClinicId INT,
    @DoctorId INT
AS
BEGIN
    INSERT INTO Treatments (PatientId, TreatmentDate, Cost, TreatmentType)
    VALUES (@PatientId, GETDATE(), @Cost, 'External');
    DECLARE @TreatmentId INT = SCOPE_IDENTITY();
    INSERT INTO ExternalTreatments (TreatmentId, ClinicId, DoctorId, IsAdmitted)
    VALUES (@TreatmentId, @ClinicId, @DoctorId, 0);
    UPDATE ContractDoctors SET TotalTreatmentCost = TotalTreatmentCost + @Cost WHERE DoctorId = @DoctorId;
    SELECT @TreatmentId AS NewTreatmentId;
END
GO

-- تثبيت طبيب متدرب
CREATE PROCEDURE sp_PromoteTrainee
    @TraineeDoctorId INT,
    @NewSalary FLOAT
AS
BEGIN
    -- تحديث نوع الطبيب
    UPDATE Doctors SET DoctorType = 'Permanent' WHERE DoctorId = @TraineeDoctorId;
    UPDATE TraineeDoctors SET TrainingEnd = GETDATE() WHERE DoctorId = @TraineeDoctorId;
    -- نقل البيانات لجدول المثبتين
    INSERT INTO PermanentDoctors (DoctorId, BaseSalary, HireDate)
    VALUES (@TraineeDoctorId, @NewSalary, GETDATE());
    -- حذف من جدول المتدربين
    DELETE FROM TraineeDoctors WHERE DoctorId = @TraineeDoctorId;
END
GO

-- عرض جميع معالجات مريض
CREATE PROCEDURE sp_GetPatientTreatments @PatientId INT
AS
BEGIN
    SELECT t.TreatmentId, t.TreatmentDate, t.Cost, t.TreatmentType,
           it.DepartmentId, it.DischargeDate,
           et.ClinicId, et.DoctorId, et.IsAdmitted
    FROM Treatments t
    LEFT JOIN InternalTreatments it ON t.TreatmentId = it.TreatmentId
    LEFT JOIN ExternalTreatments et ON t.TreatmentId = et.TreatmentId
    WHERE t.PatientId = @PatientId
    ORDER BY t.TreatmentDate;
END
GO

-- عرض المرضى المعالجين خلال فترة
CREATE PROCEDURE sp_GetPatientsByPeriod
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SELECT DISTINCT p.PatientId, p.Name, p.Address, p.DateOfBirth, p.PatientType
    FROM Patients p
    JOIN Treatments t ON p.PatientId = t.PatientId
    WHERE t.TreatmentDate BETWEEN @FromDate AND @ToDate
    ORDER BY p.PatientId;
END
GO

-- عدد الأطباء المقيمين
CREATE PROCEDURE sp_CountResidentDoctors
AS
BEGIN
    SELECT COUNT(*) AS ResidentCount FROM Doctors WHERE DoctorType = 'Trainee';
END
GO

-- عدد المرضى في قسم خلال فترة
CREATE PROCEDURE sp_CountPatientsByDept
    @DepartmentId INT,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SELECT COUNT(DISTINCT t.PatientId) AS PatientCount
    FROM Treatments t
    JOIN InternalTreatments it ON t.TreatmentId = it.TreatmentId
    WHERE it.DepartmentId = @DepartmentId
      AND t.TreatmentDate BETWEEN @FromDate AND @ToDate;
END
GO
