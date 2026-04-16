using CollectionsManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Views.TemplateSelectors
{
    internal class AdditionalInfoTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EntryTemplate { get; set; }
        public DataTemplate PickerTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            var info = item as AdditionalInfoViewModel;

            if (info == null)
                return EntryTemplate;

            return info.DataType == "enum"
                ? PickerTemplate
                : EntryTemplate;
        }
    }
}
