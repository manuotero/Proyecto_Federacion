
namespace core.data{
    public enum Relation
    {
        FATHER,
        MOTHER,
        TUTOR
    }

    public enum Role
    {
        CLUB,
        ADMIN
    }

    public record Club(
        int? ClubId,
        string Cif,
        string Name,
        string? Email,
        bool Active,
        DateTime Created
    );

    public record User(
        int? UserId,
        string Username,
        string? Password,
        Role Role,
        bool Active,
        bool NewUser,
        DateTime Created,
        int? ClubId
    );
}