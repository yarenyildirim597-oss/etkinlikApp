using System;
using System.Collections.Generic;
using System.Text;

namespace etkinlikApp.Data
{
    public static class Oturum
    {
        public static string KullaniciAdi => GirisYapanKullanıcı?.KullaniciAdi;
        public static string Rol { get; set; }
        public static Models.Kullanici? GirisYapanKullanıcı { get; set; }//Misafir kullanıcılar için null değer alabilir. Bu nedenle nullable olarak tanımlandı.
        public static bool GirisYapmışMı => GirisYapanKullanıcı != null;
        public static bool AdminMi
        {
            // Kullanıcı adına değil, kullanıcının AdminMi bilgisine bakılır.
            get { return GirisYapanKullanıcı?.AdminMi == true; }
        }

    }
}
