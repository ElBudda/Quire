using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Quire.Pages;



public class IndexModel : PageModel
{
    public Guid InstanceId { get; } = Guid.NewGuid();
       

    //AMOUNT OF CONTAINERS
    [Display(Name = "Containers")]
    [BindProperty(SupportsGet = true)]
    [Range(1, 10000, ErrorMessage="Please enter a valid amount of containers")]
    public int Containers {get; set;} = 1;
 

    //TONS PER CONTAINER
    [Display(Name = "Tons per container")]
    [BindProperty(SupportsGet = true)]
    [Range(0.01, 50, ErrorMessage="Please enter a valid amount of tons per container")]
    public decimal TonsPerContainer {get; set;} = 23m;

    //COMMISSION PER TON
    [Display(Name = "Commission per ton")]
    [BindProperty(SupportsGet = true)]
    [Range(0.01, 100, ErrorMessage="Please enter a valid amount of commission per ton")]
    public decimal CommissionPerTon {get; set;} = 2.5m;


    //Computed properties
    public decimal TotalTonnage =>  TonsPerContainer * Containers;

    public decimal TotalCommission => TotalTonnage * CommissionPerTon ;

}
