using AppForSEII.Web.API;
namespace AppForSEII.Web;

public class TeamStateContainer
{
    public TeamForCreateDTO Team { get; private set; } = new();
    public List<UserForTeamDTO> SelectedUsers {get; private set; } = new();

    public void AddPlayerToTeam(UserForTeamDTO user)
    {
        if (!Team.InvitedPlayers.Any (p => p.Id == user.Id))
        {
            Team.InvitedPlayers.Add(new TeamInvitationDTO()
            {
                Id = user.Id,
                Name = user.Name,
                Surname = user.Surname,
                Age = user.Age
            });
            SelectedUsers.Add(user);
        }
    }

    public void RemovePlayerFromTeam(UserForTeamDTO user)
    {
        var invited = Team.InvitedPlayers.FirstOrDefault(p => p.Id == user.Id);
        if (invited != null)
            Team.InvitedPlayers.Remove(invited);
        SelectedUsers.Remove(user);
    }

    public void ClearTeam()
    {
        Team = new();
        SelectedUsers = new();
    }
}