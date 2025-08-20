

using System;
using System.Collections.Generic;

namespace TTRessources.Models
{
    public class TTRessourceProjet
    {
        public string project_id { get; set; }
        public string project_number { get; set; }
        public string project_start_date { get; set; }
        public string project_end_date { get; set; }
        public string project_desc { get; set; }
        public string hrs_budget { get; set; }
        public string heures_restant { get; set; }
        public string hrs_itd { get; set; }
        public string hrs_projetees { get; set; }
        public List<empActive> listEmp {  get; set; }        

    }


    public class TTRessourceOpportunities
    {
        public string project_id { get; set; }
        public string project_number { get; set; }
        public string project_start_date { get; set; }
        public string project_end_date { get; set; }
        public string project_desc { get; set; }
        public string hrs_budget { get; set; }
        public string heures_restant { get; set; }
        public string hrs_itd { get; set; }
        public string hrs_projetees { get; set; }
        public List<empActive> listEmp { get; set; }        

    }

    public class TTRessourceViewModel
    {        
        public List<TTRessourceProjet> Liste_Des_Projets { get; set; }
        public List<TTRessourceOpportunities> Liste_Des_Opportunities { get; set; }
    }

    public class projectTask
    {
        public string project_id { get; set; }
        public string task_id { get; set; }
        public string task_number { get; set; }
        public string task_name { get; set; }        
        public DateTime task_start_date { get; set; }
        public DateTime task_end_date { get; set; }
        public string hrs_budget { get; set; }

        public string project_number { get; set; }
        public string hrs_ptd { get; set; }
        public string hrs_qtd { get; set; }
        public string hrs_ytd { get; set; }
        public string hrs_itd { get; set; }
        public string creation_date { get; set; }
        public string Period_Week_Date { get; set; }
        public string pa_period_end_date { get; set; }
        public string task_lvl { get; set; }        
        
        public  int timeSpan { get; set; }
        public string cumulHeures { get; set; }
        public string HPC { get; set; }
        public string budget_actuel { get; set; }
        public string budget_de_base { get; set; }
        public string hasAssigments { get; set; }

        public string Budget_actuel_Font { get; set; }

    }
      
     public class EmpRessource 
    {

        public string id { get; set; }
        public string name { get; set; }
    }

    public class empActive
    {
        public string empName {  get; set; }
        public string empNumber { get; set; }
    }


    public class TasksByProject
    {
        public int project_id { get; set; }
        public int task_id { get; set; }
        public string task_number { get; set; }
        public string task_name { get; set; }        
        public decimal budget_de_base_Task { get; set; }
        public decimal HPC_Task { get; set; }
        public decimal Cumul_task { get; set; }        
        public decimal Budget_actuel_Task { get; set; }
        public decimal Totalheure1_Task { get; set; }        
        public decimal Totalheure2_Task { get; set; }
        public decimal Totalheure3_Task { get; set; }
        public decimal Totalheure4_Task { get; set; }
        public decimal Totalheure5_Task { get; set; }
        public decimal Totalheure6_Task { get; set; }
        public decimal Totalheure7_Task { get; set; }
        public decimal Totalheure8_Task { get; set; }
        public decimal Totalheure9_Task { get; set; }
        public decimal Totalheure10_Task { get; set; }
        public decimal Totalheure11_Task { get; set; }
        public decimal Totalheure12_Task { get; set; }


        public List<EmployeeModel> Employees { get; set; } = new List<EmployeeModel>(); // Liste des employés

    }

    public class UpdateEmployeeResult
    {
        public bool Success { get; set; }
        public List<WeekValueWithDate> Weeks { get; set; }
        public decimal HPC { get; set; }
        public decimal HPlanifies { get; set; }
        public int IsApproved { get; set; }
        public decimal HPCTask { get; set; }
        public decimal HPlanifiesTask { get; set; }
        public int BossNbr { get; set; }
        public string Bossname { get; set; }
        public decimal HBudgeteesProjet { get; set; }
        public decimal HProjeteesProjet { get; set; }
        public decimal HCumuleesProjet { get; set; }
        public decimal HPCProjet { get; set; }
    }

    public class AddEmployeeResult
    {
        public bool Success { get; set; }
        public List<WeekValueWithDate> Weeks { get; set; }
        public decimal HPC { get; set; }
        public decimal HPlanifies { get; set; }
        public int IsApproved { get; set; }
        public decimal HPCTask { get; set; }
        public decimal HPlanifiesTask { get; set; }
        public int AssignementId { get; set; }
        public int BossNbr { get; set; }
        public string Bossname { get; set; }
        public int is_approved { get; set; }
        public decimal HBudgeteesProjet { get; set; }
        public decimal HProjeteesProjet { get; set; }
        public decimal HCumuleesProjet { get; set; }
        public decimal HPCProjet { get; set; }

        public EmployeViewModel EmployeeTotal { get; set; } 
        public EmployeViewModel OldEmployeeTotal { get; set; } 
        public ProjetTacheViewModel ProjectTotal { get; set; }
        public ProjetTacheViewModel OldProjectTotal { get; set; }


    }
    public class DeleteEmployeeResult
    {
        public decimal HPCTask { get; set; }
        public decimal HPlanifiesTask { get; set; }
        public decimal HBudgeteesProjet { get; set; }
        public decimal HProjeteesProjet { get; set; }
        public decimal HCumuleesProjet { get; set; }
        public decimal HPCProjet { get; set; }

    }


}
