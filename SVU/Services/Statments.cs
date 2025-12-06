using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SVU.Services
{
    public enum Statments
    {
        [Display(Name = "Courses Got Seccisfully")]
        Success,
        [Display(Name = "No Internet Connection")]
        NoInternetConnection,
        [Display(Name = "Log In Failed")]
        LogInFailed,
        [Display(Name = "No Data")]
        NoData,
    }
}
