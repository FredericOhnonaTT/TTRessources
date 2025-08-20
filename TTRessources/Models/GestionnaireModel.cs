using System;
using System.Collections.Generic;

namespace TTRessources.Models
{


    // Représente une tâche affectée à un employé
    public class TacheEmployeViewModel
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public string TaskNumber { get; set; }
        public int is_approved { get; set; }
        public string id_assignement { get; set; }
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
        public decimal budget_de_base_Task { get; set; }
        public decimal HPC_Task { get; set; }
        public decimal Cumul_task { get; set; }
        public decimal Budget_actuel_Task { get; set; }
        public decimal HeuresReportees_Task { get; set; }


    }
      

    // Représente un employé assigné au projet
    public class EmployeViewModel
    {
        public int EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public List<ProjetTacheViewModel> Projets { get; set; } = new List<ProjetTacheViewModel>();
        
        // Total de toutes les heures (toutes tâches, tous projets)
        public TacheEmployeViewModel Total { get; set; } = new TacheEmployeViewModel();
        public TotalEmployeHeuresViewModel TotalEmploye { get; set; }

        public decimal HBudgeteesEmploye { get; set; }
        public decimal HProjeteesEmploye { get; set; }
        public decimal HCumuleesEmploye { get; set; }
        public decimal HPCEmploye { get; set; }
        
        public decimal Disponibilite1 { get; set; }
        public decimal Disponibilite2 { get; set; }
        public decimal Disponibilite3 { get; set; }
        public decimal Disponibilite4 { get; set; }
        public decimal Disponibilite5 { get; set; }
        public decimal Disponibilite6 { get; set; }
        public decimal Disponibilite7 { get; set; }
        public decimal Disponibilite8 { get; set; }
        public decimal Disponibilite9 { get; set; }
        public decimal Disponibilite10 { get; set; }
        public decimal Disponibilite11 { get; set; }
        public decimal Disponibilite12 { get; set; }



    }

   
    public class ProjetTacheViewModel
    {
        public int ProjectId { get; set; }
        public string ProjectNumber { get; set; }
        public string ProjectName { get; set; }
        public int Permission { get; set; }
        public List<TacheEmployeViewModel> Tasks { get; set; } = new List<TacheEmployeViewModel>();

        // total des heures par semaine
        public TacheEmployeViewModel Total { get; set; } = new TacheEmployeViewModel();

        public bool is_approvedProjet { get; set; }
        public TotalProjetHeuresViewModel TotalProjet { get; set; }
        public decimal HBudgeteesProjet { get; set; }
        public decimal HProjeteesProjet { get; set; }
        public decimal HCumuleesProjet { get; set; }
        public decimal HPCProjet { get; set; }      
    }

    public class TaskApproval
    {
        public int TaskId { get; set; }
        public string AssignementId { get; set; }
    }

    public class ApprovalRequest
    {
        public int EmpNumber { get; set; }
        public int ProjectId { get; set; }
        public int CurrentUserNumber { get; set; }
        public string CurrentUserName { get; set; }
        public List<TaskApproval> Tasks { get; set; }
    }

    public class TotalEmployeHeuresViewModel
    {
        public decimal TotalHeure1_Employe { get; set; }
        public decimal TotalHeure2_Employe { get; set; }
        public decimal TotalHeure3_Employe { get; set; }
        public decimal TotalHeure4_Employe { get; set; }
        public decimal TotalHeure5_Employe { get; set; }
        public decimal TotalHeure6_Employe { get; set; }
        public decimal TotalHeure7_Employe { get; set; }
        public decimal TotalHeure8_Employe { get; set; }
        public decimal TotalHeure9_Employe { get; set; }
        public decimal TotalHeure10_Employe { get; set; }
        public decimal TotalHeure11_Employe { get; set; }
        public decimal TotalHeure12_Employe { get; set; }
    }

    public class TotalProjetHeuresViewModel
    {
        public decimal TotalHeure1_Projet { get; set; }
        public decimal TotalHeure2_Projet { get; set; }
        public decimal TotalHeure3_Projet { get; set; }
        public decimal TotalHeure4_Projet { get; set; }
        public decimal TotalHeure5_Projet { get; set; }
        public decimal TotalHeure6_Projet { get; set; }
        public decimal TotalHeure7_Projet { get; set; }
        public decimal TotalHeure8_Projet { get; set; }
        public decimal TotalHeure9_Projet { get; set; }
        public decimal TotalHeure10_Projet { get; set; }
        public decimal TotalHeure11_Projet { get; set; }
        public decimal TotalHeure12_Projet { get; set; }
    }





}
