using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BarkBuddy.ViewModels;

namespace BarkBuddy.Views.Register
{
    public class RegisterTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Step1 { get; set; }
        public DataTemplate Step2 { get; set; }
        public DataTemplate Step3 { get; set; }
        public DataTemplate Step4 { get; set; }
        public DataTemplate Step5 { get; set; }
        public DataTemplate Step6 { get; set; }
        public DataTemplate Step7 { get; set; }
        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            return (RegisterStep)item switch
            {
                RegisterStep.Step1 => Step1,
                RegisterStep.Step2 => Step2,
                RegisterStep.Step3 => Step3,
                RegisterStep.Step4 => Step4,
                RegisterStep.Step5 => Step5,
                RegisterStep.Step6 => Step6,
                _ => Step7
            };
        }
    }
}
