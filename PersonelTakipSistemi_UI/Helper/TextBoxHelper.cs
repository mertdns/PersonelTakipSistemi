using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_UI.Helper
{
    public class TextBoxHelper
    {
        public static void MetinKutulariniTemizle(params TextBoxBase[] elemanlar)
        {
            foreach (var item in elemanlar)
            {
                item.Clear();
            }
        }
    }
}
