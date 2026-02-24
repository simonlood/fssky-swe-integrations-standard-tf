namespace IFS.Service.Domain.Models.IntegrationModels;

public class Int_NewEmployee
{
    public string NewEmploymentConfigurationId { get; private set; }
    public string CompanyId { get; private set; } = string.Empty;
    public string DateFrom { get; private  set; } = string.Empty;
    public string DateTo { get; private set; } = string.Empty;
    public string StartDate { get; private set; } = string.Empty;
    public string EndDate { get; private set; } = string.Empty;
    public string SchedValidFrom { get; private set; } = string.Empty;
    public string SchedValidTo { get; private set; } = string.Empty;
    public string SalaryInfoValidFrom { get; private set; } = string.Empty;
    public string SalaryInfoValidTo { get; private set; } = string.Empty;
    public string EmpNo { get; private set; } = string.Empty;
    public string PersonId { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string InternalDisplayName { get; private set; } = string.Empty; 
    public string ExternalDisplayName { get; private set; } = string.Empty;
    public string TitleName { get; private set; } = string.Empty;
    public string InternalRemark { get; private set; } = string.Empty;
    public string Ssn { get; private set; } = string.Empty;
    public string? DateOfBirth { get; private set; }
    public int GenderId { get; private set; }
    public string AgreementId { get; private set; } = string.Empty;
    public string EmploymentType { get; private set; } = string.Empty;
    public double DegreeOfOccupation { get; private set; } 
    public string EmployeeStatus { get; set; }
    public string EmpCatName { get; set; } = string.Empty;
    public string WageClass { get; set; } = string.Empty;
    public string DaySchedCode { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public string TimeAttendTimeBase { get; set; }
    public string TimeBase { get; set; }
    public string RuleType { get; set; } 
    public string FlexibleWorkTime { get; set; }
    public bool OverTimeEntitled { get; set; }
    public bool EntitledToOvertime { get; set; }
    public bool ProtectedPerson { get; set; }
    public bool MasterEmployment { get; set; }
    public bool HaveChildren { get; set; }

    private Int_NewEmployee(
        string companyId,
        string dateFrom,
        string dateTo,
        string startDate,
        string endDate,
        string schedValidFrom,
        string schedValidTo,
        string salaryInfoValidFrom,
        string salaryInfoValidTo,
        string empNo,
        string firstName,
        string lastName,
        string internalDisplayName,
        string externalDisplayName,
        string internalRemark,
        string ssn,
        int genderId,
        string agreementId,
        string employmentType,
        double degreeOfOccupation,
        string empCatName,
        string dateOfBirth,
        string employeeStatus,
        string timeAttendTimeBase,
        string timeBase,
        string ruleType,
        string flexibleWorkTime,
        bool overTimeEntitled,
        string shift,
        string daySchedCode,
        string wageClass)
    {
        NewEmploymentConfigurationId = "WEB_EXTENDED";
        CompanyId = companyId;
        DateFrom = dateFrom;
        DateTo = dateTo;
        StartDate = startDate;
        EndDate = endDate;
        SchedValidFrom = schedValidFrom;
        SchedValidTo = schedValidTo;
        SalaryInfoValidFrom = salaryInfoValidFrom;
        SalaryInfoValidTo = salaryInfoValidTo;
        EmpNo = empNo;
        FirstName = firstName; 
        LastName = lastName;
        InternalDisplayName = internalDisplayName;
        ExternalDisplayName = externalDisplayName; 
        TitleName = $"{FirstName} {LastName}";  // custom
        InternalRemark = internalRemark;
        PersonId = empNo; 
        Ssn = ssn;
        DateOfBirth = dateOfBirth; 
        GenderId = genderId;
        AgreementId = agreementId;
        EmploymentType = employmentType;
        EmployeeStatus = employeeStatus;
        TimeAttendTimeBase = timeAttendTimeBase;
        TimeBase = timeBase;
        RuleType = ruleType;
        FlexibleWorkTime = flexibleWorkTime;
        DegreeOfOccupation = degreeOfOccupation;
        EmpCatName = empCatName;
        OverTimeEntitled = overTimeEntitled;
        EntitledToOvertime = overTimeEntitled;
        MasterEmployment = true;
        Shift = shift;
        DaySchedCode = daySchedCode;
        WageClass = wageClass;
    }


    public static Int_NewEmployee Create(
        string companyId,
        string dateFrom,
        string dateTo,
        string startDate,
        string endDate,
        string schedValidFrom,
        string schedValidTo,
        string salaryInfoValidFrom,
        string salaryInfoValidTo,
        string empNo,
        string firstName,
        string lastName,
        string internalDisplayName,
        string externalDisplayName,
        string internalRemark,
        string ssn,
        int genderId,
        string agreementId,
        string employmentType,
        double degreeOfOccupation,
        string empCatName,
        string dateOfBirth,
        string employeeStatus,
        string timeAttendTimeBase,
        string timeBase,
        string ruleType,
        string flexibleWorkTime,
        bool overTimeEntitled,
        string shift,
        string daySchedCode,
        string wageClass)
    {
        return new Int_NewEmployee(
            companyId,
            dateFrom,
            dateTo,
            startDate,
            endDate,
            schedValidFrom,
            schedValidTo,
            salaryInfoValidFrom,
            salaryInfoValidTo,
            empNo,
            firstName,
            lastName,
            internalDisplayName,
            externalDisplayName,
            internalRemark,
            ssn,
            genderId,
            agreementId,
            employmentType,
            degreeOfOccupation,
            empCatName,
            dateOfBirth,
            employeeStatus,
            timeAttendTimeBase,
            timeBase,
            ruleType,
            flexibleWorkTime,
            overTimeEntitled,
            shift,
            daySchedCode,
            wageClass);
    }
}
