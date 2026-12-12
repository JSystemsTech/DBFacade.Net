using DbFacade.DataLayer.CommandConfig;
using DbFacade.DataLayer.ConnectionService;
using DbFacade.DataLayer.Models;
using DbFacade.Extensions;
using Microsoft.Extensions.Logging;
using RealisticExampleProject.DataLayer.Models.Data;
using RealisticExampleProject.Services;
using System;

namespace RealisticExampleProject.DataLayer
{
    public sealed class DomainFacade
    {
        private IConnectionStringService ConnectionStringService;
        private IApplicationLogger Logger;
        private SqlDbConnectionProvider ConnectionProvider;
        public DomainFacade(IConnectionStringService connectionStringService, IApplicationLogger logger) { 
            ConnectionStringService = connectionStringService;
            Logger = logger;
            ConnectionProvider = new SqlDbConnectionProvider();
            ConnectionProvider.BindConnectionString(ConnectionStringService.GetConnectionString);
            ConnectionProvider.BindErrorHandler(errorInfo => {
                //Skip logging Validation errors since that is treaded more like a warning than a true error.
                bool isValidationError = errorInfo.ExceptionType == DbExecutionExceptionType.ValidationError;
                if (!isValidationError) {
                    Logger.LogError(errorInfo.Error, "An Error occured connecting to sql database");
                }
            });            
        }
        public IDbResponse UpdateEmployee(Action<UpdateEmployeeParameters> buildParameters)
        {
            UpdateEmployeeParameters parameters = new UpdateEmployeeParameters();
            buildParameters(parameters);
            return UpdateEmployeeMethod.Execute(parameters);
        }
        private IDbCommandMethod UpdateEmployeeMethod => ConnectionProvider.DbConnectionConfig.Dbo.DefineEndpoint("UpdateEmployee", o => {
            o.ConnectionStringId = "ConnectionString1";
            o.AsStoredProcedure("UpdateEmployee");
            o.WithParameters<UpdateEmployeeParameters>(p => {
                p.AddInput("Guid", m => m.Guid);
                p.AddInput("FirstName", m => m.FirstName);
                p.AddInput("MiddleName", m => m.MiddleName);
                p.AddInput("LastName", m => m.LastName);
                p.AddInput("AddressLine1", m => m.AddressLine1);
                p.AddInput("AddressLine2", m => m.AddressLine2);
                p.AddInput("AddressCity", m => m.AddressCity);
                p.AddInput("AddressState", m => m.AddressState);
                p.AddInput("AddressZIP", m => m.AddressZIP);
                p.AddInput("HomePhone", m => m.HomePhone);
                p.AddInput("MobilePhone", m => m.MobilePhone);
                p.AddInput("Email", m => m.Email);
                p.AddOutput<string>("ResponseMessage");
            });
        });

    }
}