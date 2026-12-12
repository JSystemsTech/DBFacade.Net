using DbFacade.DataLayer.Models;
using DbFacade.Extensions;
using System;

namespace RealisticExampleProject.DataLayer.Models.Data
{
    public sealed class Employee : IDbDataModel
    {
        public Guid Guid { get; private set; }
        public string FirstName { get; private set; }
        public string MiddleName { get; private set; }
        public string LastName { get; private set; }
        public string AddressLine1 { get; private set; }
        public string AddressLine2 { get; private set; }
        public string AddressCity { get; private set; }
        public string AddressState { get; private set; }
        public string AddressZIP { get; private set; }
        public string HomePhone { get; private set; }
        public string MobilePhone { get; private set; }
        public string Email { get; private set; }
        public void Init(IDataCollection data)
        {
            Guid = data.GetValue<Guid>("Guid");
            FirstName = data.GetValue<string>("FirstName");
            MiddleName = data.GetValue<string>("MiddleName");
            LastName = data.GetValue<string>("LastName");
            AddressLine1 = data.GetValue<string>("AddressLine1");
            AddressLine2 = data.GetValue<string>("AddressLine2");
            AddressCity = data.GetValue<string>("AddressCity");
            AddressState = data.GetValue<string>("AddressState");
            AddressZIP = data.GetValue<string>("AddressZIP");
            HomePhone = data.GetValue<string>("HomePhone");
            MobilePhone = data.GetValue<string>("MobilePhone");
            Email = data.GetValue<string>("Email");
        }
    }
}