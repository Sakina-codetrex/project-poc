using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Common
{
    public class Constants
    {
        public static int SuccessCode = 200; 
        public static int DataErrorCode = 404;
        public static int ExceptionCode = 500;
        public static string FailureMessage = "Failure";
        public static string GetAllUsersProc = "GetAllUsersProc";

        public static string GetAllEmployeeProc = "GetAllEmployeeProc";
        public static string GetAllStudentProc = "GetAllStudentProc";
        public static string GetAllCustomerProc = "GetAllCustomerProc";
        public static string GetAllVendorProc = "GetAllVendorProc";
        public static string GetAllSchoolProc = "GetAllSchoolProc";
        public static string DeleteSchoolProc = "DeleteSchoolByIdProc";
        public static string DeleteVendorProc = "DeleteVendorByIdProc";
        public static string DeleteUsreProc = "DeleteUserByIdProc";
        public static string DeleteStudentProc = "DeleteStudentByIdProc";
        public static string DeleteCustomerProc = "DeleteCustomerByIdProc";
        public static string DeleteEmployeeProc = "DeleteEmployeeByIdProc";
        
        public static string RegisterVendorProc = "RegisterVendorProc";
        public static string RegisterStudentProc = "RegisterStudentProc";
        public static string RegisterEmployeeProc = "RegisterEmployeeProc";
        public static string RegisterCustomerProc = "RegisterCustomerProc";
        public static string RegisterSchoolProc = "RegisterSchoolProc";

        public static string GetCountryProc = "USP_Get_Country";
        public static string GetStateProc = "USP_Get_State";
        public static string GetCityProc = "USP_Get_City";



    }
}

