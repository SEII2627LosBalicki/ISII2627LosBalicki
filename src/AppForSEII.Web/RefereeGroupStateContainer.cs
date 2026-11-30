using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class RefereeGroupStateContainer
{
    public RefereeGroupForCreateDTO RefereeGroup { get; private set; } = new RefereeGroupForCreateDTO()
    {
        Referees = new List<RefereeForRefereeGroupDTO>()
    };

    public List<RefereeForRefereeGroupDTO> SelectedReferees { get; private set;} = new List<RefereeForRefereeGroupDTO>();

    
    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();
}