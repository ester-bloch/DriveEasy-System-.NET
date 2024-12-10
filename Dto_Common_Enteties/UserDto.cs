namespace Dto_Common_Enteties
{
    public class UserDto
    {
        public short Id { get; set; }

        public string? Name { get; set; }

        public string? Tz { get; set; }
        public string? Cvv { get; set; }

        public string? Phonenumber { get; set; }

        public string? Password { get; set; }

        public string? CreditNumber { get; set; }

        public DateOnly? ExpireDate { get; set; }

        public short? UserTypesId { get; set; }

      //  public virtual UsersType? UserTypes { get; set; }
        public string? UserTypesDescription{ get; set; }

    }
}
