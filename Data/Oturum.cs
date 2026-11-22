using System;
using System.Collections.Generic;
using System.Text;

namespace etkinlikApp.Data
{
    public static class Oturum
    {
        public static string Rol { get; set; }
        public static Models.Kullanici? GirişYapanKullanıcı { get; set; }//Misafir kullanıcılar için null değer alabilir. Bu nedenle nullable olarak tanımlandı.
        public static bool GirişYapmışMı => GirişYapanKullanıcı != null;
        public static bool AdminMi
        {
            get { return GirişYapanKullanıcı != null && GirişYapanKullanıcı.KullaniciAdi == "admin"; }
        }
    }
}
