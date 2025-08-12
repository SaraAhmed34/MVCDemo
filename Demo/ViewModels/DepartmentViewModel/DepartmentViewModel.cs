namespace Demo.Presentation.ViewModels.DepartmentViewModel
{
    public class DepartmentViewModel
    {
       
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = null!;
        public string Code { get; set; } = string.Empty;
        public DateOnly DateOfCreation { get; set; }
    }
}
