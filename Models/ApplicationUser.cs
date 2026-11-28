using Microsoft.AspNetCore.Identity;
namespace Week5.Models;
public class ApplicationUser : IdentityUser { public string FirstName {get;set;} = ""; public string LastName {get;set;} = ""; }
public class Student { public int Id {get;set;} public string FirstName {get;set;} = ""; public string LastName {get;set;} = ""; }
