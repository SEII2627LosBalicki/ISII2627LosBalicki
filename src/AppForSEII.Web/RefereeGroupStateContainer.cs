using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class RefereeGroupStateContainer
{
    public RefereeGroupForCreateDTO RefereeGroup { get; private set; } = new RefereeGroupForCreateDTO()
    {
        Referees = new List<RefereeAssignedToForCreateDTO>()
    };

    public List<RefereeForRefereeGroupDTO> SelectedReferees { get; private set;} = new List<RefereeForRefereeGroupDTO>();

    public int NumberOfReferees => SelectedReferees.Count;

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();

    public void AddReferee(RefereeForRefereeGroupDTO referee)
    {
        // Before adding a referee we check whether it has already been added
        if (!SelectedReferees.Any(r => r.Id == referee.Id))
        {
            SelectedReferees.Add(referee);
            RefereeGroup.Referees.Add(new RefereeAssignedToForCreateDTO()
            {
                RefereeId = referee.Id
            });
        }
        NotifyStateChanged();
    }

    public void RemoveReferee(RefereeForRefereeGroupDTO referee)
    {
        SelectedReferees.RemoveAll(r => r.Id == referee.Id);

        var assigned = RefereeGroup.Referees.FirstOrDefault(r => r.RefereeId == referee.Id);
        if (assigned != null)
        {
            RefereeGroup.Referees.Remove(assigned);
        }
        NotifyStateChanged();
    }

    public void ClearReferees()
    {
        SelectedReferees.Clear();
        RefereeGroup.Referees.Clear();
        NotifyStateChanged();
    }

    // The referee group has been created, so we start again from scratch
    public void RefereeGroupProcessed()
    {
        RefereeGroup = new RefereeGroupForCreateDTO()
        {
            Referees = new List<RefereeAssignedToForCreateDTO>()
        };
        SelectedReferees = new List<RefereeForRefereeGroupDTO>();
        NotifyStateChanged();
    }
}