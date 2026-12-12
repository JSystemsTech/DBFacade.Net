using System;

namespace RealisticExampleProject.DataLayer.Models.Data
{
    public sealed class GetEmployeeParameters
    {
        public Guid? Guid { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}