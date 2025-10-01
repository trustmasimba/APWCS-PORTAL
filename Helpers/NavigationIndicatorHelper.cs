using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Helpers
{
    public static class NavigationIndicatorHelper
    {
        public static string MakeActiveClass(this IUrlHelper urlHelper, string controller, string action)
        {
            try
            {
                string result = "background-color: #03787C; color: white";
                string controllerName = urlHelper.ActionContext.RouteData.Values["controller"].ToString();
                string methodName = urlHelper.ActionContext.RouteData.Values["action"].ToString();
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("GetContributions") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "Index";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Declaration") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "Declaration";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("GetReport") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "ReportRequest";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("SaveRecords") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "Declaration";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("GetContributionUploadStatisticPerYear") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "ContributionsStatistic";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Preview") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "Declaration";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("CheckPeriod") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Contributions") == true)
                {
                    methodName = "Declaration";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("AddEmployee") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Employees") == true)
                {
                    methodName = "AddEmployee";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("UpdateEmployee") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Employees") == true)
                {
                    methodName = "Active";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("GetPersonAddrAndID") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Employees") == true)
                {
                    methodName = "ManageEmployment";
                }

                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("MyDependants") == true)
                    //&& urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("EditAsync") == true)
                {
                    methodName = "Index";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("UpdateEmployment") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Employees") == true)
                {
                    methodName = "ManageEmployment";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("AddEmployments") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Employees") == true)
                {
                    methodName = "ManageEmployment";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Assign") == true &&
                    urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Users") == true)
                {
                    methodName = "Index";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Revoke") == true &&
                 urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Users") == true)
                {
                    methodName = "ListUsers";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Add") == true &&
                 urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Role") == true)
                {
                    methodName = "Index";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Edit") == true &&
                 urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Role") == true)
                {
                    methodName = "Index";
                }
                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("Delete") == true &&
                 urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Role") == true)
                {
                    methodName = "Index";
                }

                if (urlHelper.ActionContext.RouteData.Values["action"].ToString().Equals("EmployeeStatement") == true &&
                 urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Index") == true)
                {
                    methodName = "Index";
                }


                if (string.IsNullOrEmpty(controllerName)) return null;
                if (controllerName.Equals(controller, StringComparison.OrdinalIgnoreCase))
                {
                    if (methodName.Equals(action, StringComparison.OrdinalIgnoreCase))
                    {
                        return result;
                    }
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string DropAngleClass(this IUrlHelper urlHelper, string controller, string action)
        {
            try
            {
                string result = "fa-angle-down";
                string controllerName = urlHelper.ActionContext.RouteData.Values["controller"].ToString();
                string methodName = urlHelper.ActionContext.RouteData.Values["action"].ToString();
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("UploadP4") == true)
                {
                    controllerName = "Contributions";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("EmployeeStatement") == true)
                {
                    controllerName = "ManageEmployments";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Role") == true)
                {
                    controllerName = "Users";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Claims") == true)
                {
                    controllerName = "DisplayPrincipalMemberDetails";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("EmployeeContributions") == true)
                {
                    controllerName = "MemberContributions";
                }

                if (string.IsNullOrEmpty(controllerName)) return null;
                if (controllerName.Equals(controller, StringComparison.OrdinalIgnoreCase))
                {
                  return result;
                }
                return "fa-angle-left";
            }
            catch (Exception)
            {
                return "fa-angle-left";
            }
        }


        public static string ParentOpenClass(this IUrlHelper urlHelper, string controller, string action)
        {
            try
            {
                string result = "menu-open treeview-menu-visible";
                string controllerName = urlHelper.ActionContext.RouteData.Values["controller"].ToString();
                string methodName = urlHelper.ActionContext.RouteData.Values["action"].ToString();
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("UploadP4") == true)
                {
                    controllerName = "Contributions";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("EmployeeStatement") == true)
                {
                    controllerName = "ManageEmployments";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Role") == true)
                {
                    controllerName = "Users";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("Claims") == true)
                {
                    controllerName = "DisplayPrincipalMemberDetails";
                }
                if (urlHelper.ActionContext.RouteData.Values["controller"].ToString().Equals("EmployeeContributions") == true)
                {
                    controllerName = "MemberContributions";
                }
                if (string.IsNullOrEmpty(controllerName)) return null;
                if (controllerName.Equals(controller, StringComparison.OrdinalIgnoreCase))
                {
                    //if (methodName.Equals(action, StringComparison.OrdinalIgnoreCase))
                    //{
                    return result;
                    //}
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
