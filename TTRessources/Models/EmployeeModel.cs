using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TTRessources.Models
{
    public class EmployeeModel
    {
        public int Employee_Number { get; set; }
        public string Employee_Name { get; set; }
        public int project_number { get; set; }
        public string project_desc { get; set; }
        public string descriptionProjet { get; set; }
        public string task_desc { get; set; }
        public string task_number { get; set; }
        public string descriptionTache { get; set; }
        public int Project_Id { get; set; }
        public int Task_ID { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public decimal budget_de_base { get; set; }
        public decimal budget_actuel { get; set; }
        public decimal cumul { get; set; }
        public decimal HPC { get; set; }
        public int is_approved { get; set; }
        public int is_new { get; set; }
        public string statut_Approuve { get; set; }
        public string id_assignement { get; set; }

        public decimal HeuresReportees { get; set; }
        public decimal heure1 { get; set; }
        public decimal heure2 { get; set; }
        public decimal heure3 { get; set; }
        public decimal heure4 { get; set; }
        public decimal heure5 { get; set; }
        public decimal heure6 { get; set; }
        public decimal heure7 { get; set; }
        public decimal heure8 { get; set; }
        public decimal heure9 { get; set; }
        public decimal heure10 { get; set; }
        public decimal heure11 { get; set; }
        public decimal heure12 { get; set; }
        public int heure1_id { get; set; }
        public int heure2_id { get; set; }
        public int heure3_id { get; set; }
        public int heure4_id { get; set; }
        public int heure5_id { get; set; }
        public int heure6_id { get; set; }
        public int heure7_id { get; set; }
        public int heure8_id { get; set; }
        public int heure9_id { get; set; }
        public int heure10_id { get; set; }
        public int heure11_id { get; set; }
        public int heure12_id { get; set; }
        public int BossNbr { get; set; }
        public string Bossname { get; set; }
        public int emp_is_active { get; set; }
    }

    public class WeekValueWithDate
    {
        public string date { get; set; }
        public decimal hours { get; set; }
        public int? id { get; set; }
    }

    public class EmployeeOption
    {
        public int EmpNum { get; set; }
        public string EmpName { get; set; }
    }

    public class JobTitleOption
    {
        public int JobTitleNum { get; set; }
        public string JobTitleName { get; set; }
    }

    public class DisponibiliteResult
    {
        public string date { get; set; }
        public decimal disponibilite { get; set; }
        public decimal hrs_dispo { get; set; }
        public decimal Sal_Basis { get; set; }
        
    }


    public class AddEmployeeRequest
    {
        public int taskId { get; set; }
        public int projectId { get; set; }
        public int employeeNumber { get; set; }
        public string employeeName { get; set; }
        public string createdBy { get; set; }
        public string currentUserName { get; set; }
        public int assignementID { get; set; }
        public string comment { get; set; }        
        public bool ToReplace { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsWeekly { get; set; }
        public int OldEmployeeId { get; set; }        
        public List<WeekValueWithDate> weeks { get; set; }
    }











}