using System;
using System.Collections.Generic;
using System.Text;

namespace AvaloniaApplication1.Services
{
    public class Validation
    {


        public static bool ValidateTextField(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            if (text.Length <= 3 ) return false;
            return true;
        }

        public static bool ValidateDropDown(string text)
        {
            return !string.IsNullOrEmpty(text);
        }


    }


}
