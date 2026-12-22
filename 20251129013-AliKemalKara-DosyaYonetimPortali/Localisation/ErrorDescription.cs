using Microsoft.AspNetCore.Identity;

namespace FilePortal.Localisation
{
    // Identity'nin İngilizce hata mesajlarını Türkçeye çevirir (Program.cs'te AddErrorDescriber ile eklenir)
    public class ErrorDescription : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new() { Code = "DuplicateUserName", Description = $"{userName}, kullanıcı adı kayıtlıdır!" };
        }
        public override IdentityError DuplicateEmail(string email)
        {
            return new() { Code = "DuplicateEmail", Description = $"{email}, e-posta adresi kayıtlıdır!" };
        }
        public override IdentityError InvalidUserName(string? userName)
        {
            return new() { Code = "InvalidUserName", Description = "Kullanıcı adı sadece harf, rakam ve - . _ karakterlerinden oluşabilir!" };
        }
        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new() { Code = "PasswordRequiresNonAlphanumeric", Description = "Parola en az bir alfanumerik olmayan karakter (!, *, . gibi) içermelidir!" };
        }
        public override IdentityError PasswordRequiresDigit()
        {
            return new() { Code = "PasswordRequiresDigit", Description = "Parola en az bir rakam (0-9) içermelidir!" };
        }
        public override IdentityError PasswordTooShort(int length)
        {
            return new() { Code = "PasswordTooShort", Description = $"Parola en az {length} karakter olmalıdır!" };
        }
        public override IdentityError PasswordRequiresLower()
        {
            return new() { Code = "PasswordRequiresLower", Description = "Parolada en az bir küçük harf ('a'-'z') olmalıdır!" };
        }
        public override IdentityError PasswordRequiresUpper()
        {
            return new() { Code = "PasswordRequiresUpper", Description = "Parolada en az bir büyük harf ('A'-'Z') olmalıdır!" };
        }
        public override IdentityError PasswordMismatch()
        {
            return new() { Code = "PasswordMismatch", Description = "Mevcut parola hatalı!" };
        }
        public override IdentityError DuplicateRoleName(string role)
        {
            return new() { Code = "DuplicateRoleName", Description = $"{role}, rol adı kayıtlıdır!" };
        }
    }
}
